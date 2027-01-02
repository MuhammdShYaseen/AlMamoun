using AlMamoun.Application.Budgets;
using AlMamoun.Application.Closing;
using AlMamoun.Application.Security;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Accounting.Payments;

namespace AlMamoun.Application.JournalEntries;

/// <summary>
/// ما تشترك فيه كل الخدمات التي تنتج قيوداً: تحميل الحسابات، وحفظ القيد، وترحيله، وحذفه.
/// لا يحفظ بنفسه: الحفظ يتم في نهاية IUnitOfWork.ExecuteAsync.
/// </summary>
public sealed class Ledger(
    IRepository<JournalEntry> entries,
    IRepository<JournalEntrySource> sources,
    IRepository<DebtSettlement> settlements,
    IRepository<Account> accounts,
    IRepository<CompositeAccountItem> accountItems,
    IRepository<CostCenter> costCenters,
    IRepository<CostCenterItem> costCenterItems,
    IRepository<DistributionRatioOverride> documentRatios,
    IRepository<AccountReconciliation> reconciliations,
    BranchAccess branches,
    BudgetGuard budgets,
    DocumentLock documentLock,
    DocumentAccess access)
{
    /// <summary>
    /// يحمّل الحسابات المطلوبة ومعها كل ما يتصل بها: الآباء (لتحديث أرصدتهم)، وفروع الحساب التوزيعي، وحساب الضريبة.
    /// </summary>
    /// <param name="documentIds">المستندات التي قد تحدد نسب توزيع خاصة بها.</param>
    internal async Task<LedgerData> LoadAsync(
        IEnumerable<Guid> accountIds, IEnumerable<Guid> costCenterIds, IEnumerable<Guid> documentIds, CancellationToken ct)
    {
        var data = new LedgerData();

        var documents = documentIds.ToList();
        if (documents.Count > 0)
            data.DocumentRatios.AddRange(await documentRatios.Query().Where(r => documents.Contains(r.ParentId)).ToListAsync(ct));

        var next = NotLoaded(accountIds.Concat(data.DocumentRatios.Select(r => r.ItemId)), data.Accounts);
        while (next.Count > 0)
        {
            var found = await accounts.Query().Where(a => next.Contains(a.Id)).ToListAsync(ct);
            Register(next, found, data.Accounts);

            var distributive = found.Where(a => a.Type == AccountType.Distributive).Select(a => a.Id).ToList();
            var items = distributive.Count == 0
                ? []
                : await accountItems.Query().Where(i => distributive.Contains(i.ParentId)).ToListAsync(ct);
            data.AccountItems.AddRange(items);

            next = NotLoaded(found.SelectMany(a => new[] { a.ParentId, a.AddedValueAccountId })
                .Concat(items.Select(i => i.ItemAccountId)), data.Accounts);
        }

        next = NotLoaded(costCenterIds
            .Concat(data.Accounts.Values.Where(a => a is not null).Select(a => a!.CostCenterId))
            .Concat(data.DocumentRatios.Select(r => r.ItemId)), data.CostCenters);
        while (next.Count > 0)
        {
            var found = await costCenters.Query().Where(c => next.Contains(c.Id)).ToListAsync(ct);
            Register(next, found, data.CostCenters);

            var distributive = found.Where(c => c.Type == CostCenterType.Distributive).Select(c => c.Id).ToList();
            var items = distributive.Count == 0
                ? []
                : await costCenterItems.Query().Where(i => distributive.Contains(i.ParentId)).ToListAsync(ct);
            data.CostCenterItems.AddRange(items);

            next = NotLoaded(found.Select(c => c.ParentId).Concat(items.Select(i => i.ItemCostCenterId)), data.CostCenters);
        }
        return data;
    }

    internal Task<int> NextNumberAsync(Guid branchId, CancellationToken ct) => NumberOrNextAsync(null, branchId, ct);

    internal Task<int> NumberOrNextAsync(int? wanted, Guid branchId, CancellationToken ct) =>
        entries.Query().Where(e => branchId == Guid.Empty || e.BranchId == branchId).NumberOrNextAsync(wanted, e => e.Number, ct);

    /// <summary>يضيف القيد المولّد مع ربطه بالمستند، ويرحّله إذا طُلب ذلك.</summary>
    internal async Task<IReadOnlyList<DomainWarning>> AddAsync(
        GeneratedEntry generated, bool post, CancellationToken ct, JournalEntryType? type = null, Guid voucherAccountId = default)
    {
        await documentLock.EnsureOpenAsync(generated.Entry, ct);
        await entries.AddAsync(generated.Entry, ct);
        await sources.AddAsync(generated.Source, ct);
        await settlements.AddRangeAsync(generated.Settlements, ct);
        if (post)
            return await PostAsync(generated.Entry, ct, type, voucherAccountId);
        await CheckAsync(generated.Entry, ct);
        return [];
    }

    /// <summary>فحص قيد يُحفظ دون ترحيل.</summary>
    internal async Task CheckAsync(JournalEntry entry, CancellationToken ct) =>
        (await LoadForAsync(entry, ct)).Posting.Check(entry);

    internal async Task<IReadOnlyList<DomainWarning>> PostAsync(
        JournalEntry entry, CancellationToken ct, JournalEntryType? type = null, Guid voucherAccountId = default)
    {
        await documentLock.EnsureOpenAsync(entry, ct);
        var data = await LoadForAsync(entry, ct);
        await branches.EnsureCardsAllowedAsync(entry.BranchId, entry.Lines.Select(l => l.AccountId).Distinct().Select(data.FindAccount).OfType<IBranchCard>(), ct);
        var warnings = data.Posting.Post(entry, DateTime.Now, type, voucherAccountId);
        budgets.Track(entry);
        var checkedTo = await LoadCheckedToAsync(entry, ct);
        await EnsureCanChangeReconciledAsync(entry, checkedTo, data, ct);
        return [.. warnings, .. AccountReconciliation.CheckPosting(entry, checkedTo, data.FindAccount),
            .. await budgets.CheckPostedAsync(entry, ct)];
    }

    internal async Task UnpostAsync(JournalEntry entry, CancellationToken ct)
    {
        await documentLock.EnsureOpenAsync(entry, ct);
        var data = await LoadForAsync(entry, ct);
        if (!await access.IsAllowedAsync(PermissionSubject.ChangeReconciled, ct))
            await EnsureCanChangeReconciledAsync(entry, await LoadCheckedToAsync(entry, ct), data, ct);
        data.Posting.Unpost(entry);
        budgets.Track(entry);
    }

    private Task<Dictionary<Guid, DateTime>> LoadCheckedToAsync(JournalEntry entry, CancellationToken ct)
    {
        var accountIds = entry.Lines.Select(l => l.AccountId).Distinct().ToList();
        return reconciliations.Query().Where(r => accountIds.Contains(r.AccountId)).GroupBy(r => r.AccountId)
            .Select(g => new { g.Key, Date = g.Max(r => r.CheckedToDate) }).ToDictionaryAsync(g => g.Key, g => g.Date, ct);
    }

    /// <summary>الترحيل وفكه قبل تاريخ مطابقة الحساب يحتاج صلاحية، ومن يملكها يصله تنبيه فقط. المصدر: trg_ce000_CheckConstraints.</summary>
    private async Task EnsureCanChangeReconciledAsync(
        JournalEntry entry, IReadOnlyDictionary<Guid, DateTime> checkedTo, LedgerData data, CancellationToken ct)
    {
        foreach (var line in entry.Lines)
            if (checkedTo.TryGetValue(line.AccountId, out var date) && line.Date < date && !await access.IsAllowedAsync(PermissionSubject.ChangeReconciled, ct))
                throw new DomainException("MamE0151", Messages.EntryReconciledDenied, data.FindAccount(line.AccountId)?.ToString() ?? "", date.ToString("yyyy-MM-dd"));
    }

    /// <summary>سرية قيود مستندات تغيّرت سريتها.</summary>
    internal async Task SetSecurityAsync(IQueryable<Guid> documentIds, int security, CancellationToken ct)
    {
        foreach (var entry in await entries.Query().Where(e => e.Security != security
            && sources.Query().Any(s => s.JournalEntryId == e.Id && documentIds.Contains(s.SourceId))).ToListAsync(ct))
            entry.ChangeSecurity(security);
    }

    /// <summary>القيود المولّدة من مستند.</summary>
    /// <param name="sourceType">null لكل قيود المستند، أو نوع واحد منها. للورقة المالية قيد إصدار وقيد لكل عملية.</param>
    internal async Task<List<JournalEntry>> GetByDocumentAsync(
        Guid documentId, CancellationToken ct, JournalEntrySourceType? sourceType = null)
    {
        var ids = await sources.Query()
            .Where(s => s.SourceId == documentId && (sourceType == null || s.SourceType == sourceType)).Select(s => s.JournalEntryId).ToListAsync(ct);
        return await entries.Query().Where(e => ids.Contains(e.Id)).OrderBy(e => e.Number).ToListAsync(ct);
    }

    /// <summary>يحذف قيود المستند.</summary>
    /// <returns>رقم أول قيد محذوف، ليأخذه القيد البديل. ويعيد null إذا لم يكن للمستند قيد.</returns>
    internal async Task<int?> DeleteByDocumentAsync(Guid documentId, CancellationToken ct, JournalEntrySourceType? sourceType = null)
    {
        var generated = await GetByDocumentAsync(documentId, ct, sourceType);
        foreach (var entry in generated)
            await DeleteAsync(entry, ct);
        return generated.FirstOrDefault()?.Number;
    }

    /// <summary>يفك ترحيل القيد، ثم يحذفه مع ربطه بالمستند وبالديون. المصدر: prcEntry_delete و trg_ce000_delete و trg_en000_delete.</summary>
    internal async Task DeleteAsync(JournalEntry entry, CancellationToken ct)
    {
        await access.EnsureNotReviewedAsync(entry, ct);
        if (entry.IsPosted)
            await UnpostAsync(entry, ct);
        else
            await documentLock.EnsureOpenAsync(entry, ct);

        var lineIds = entry.Lines.Select(l => l.Id).ToList();
        settlements.RemoveRange(await settlements.Query()
            .Where(s => (lineIds.Contains(s.DebtLineId) && s.ParentDebitId == Guid.Empty)
                     || (lineIds.Contains(s.PaymentLineId) && s.ParentPayId == Guid.Empty)).ToListAsync(ct));
        sources.RemoveRange(await sources.Query().Where(s => s.JournalEntryId == entry.Id).ToListAsync(ct));
        entries.Remove(entry);
    }

    internal async Task DeleteAsync(Guid entryId, CancellationToken ct)
    {
        if (entryId != Guid.Empty && await entries.GetByIdAsync(entryId, ct) is { } entry)
            await DeleteAsync(entry, ct);
    }

    private Task<LedgerData> LoadForAsync(JournalEntry entry, CancellationToken ct) =>
        LoadAsync(entry.Lines.SelectMany(l => new[] { l.AccountId, l.ContraAccountId }),
            entry.Lines.Select(l => l.CostCenterId), [], ct);

    private static List<Guid> NotLoaded<T>(IEnumerable<Guid> ids, Dictionary<Guid, T> loaded) =>
        [.. ids.Where(id => id != Guid.Empty && !loaded.ContainsKey(id)).Distinct()];

    private static void Register<T>(List<Guid> ids, List<T> found, Dictionary<Guid, T?> loaded) where T : AggregateRoot
    {
        foreach (var id in ids)
            loaded[id] = found.Find(e => e.Id == id);
    }
}
