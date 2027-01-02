using AlMamoun.Application.Closing;
using AlMamoun.Application.Currencies;
using AlMamoun.Application.Payments;
using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.JournalEntries;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.Allotments;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Accounting.Payments;
using AlMamoun.Domain.Offers;

namespace AlMamoun.Application.JournalEntries;

/// <summary>
/// قيود اليومية. القيد المولّد من فاتورة أو سند أو شيك يُقرأ من هنا، لكنه يُعدّل ويُحذف عبر مستنده.
/// </summary>
public sealed class JournalEntryService(
    IRepository<JournalEntry> entries,
    IRepository<JournalEntrySource> sources,
    IRepository<SpecialOfferPeriodEntry> offerPeriods,
    IRepository<AllocationEntry> allocations,
    IRepository<JournalEntryType> types,
    IRepository<PaymentVoucher> vouchers,
    IRepository<Account> accounts,
    JournalEntrySelector selector,
    Ledger ledger,
    DebtLinks debtLinks,
    CurrencyService currencies,
    BranchAccess branches,
    OperationLog log,
    MainCards mainCards,
    DocumentLock documentLock,
    DocumentAccess access,
    IUnitOfWork unitOfWork) : IJournalEntryService
{
    // ── القراءة ──────────────────────────────────────────────────────────────

    public async Task<JournalEntryResponse> GetAsync(Guid id, CancellationToken ct = default)
    {
        var entry = await entries.Query().AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, ct)
            ?? throw RepositoryExtensions.NotFound<JournalEntry>();
        await access.EnsureAsync(entry, PermissionOperation.Browse, ct);
        return (await ToResponsesAsync([entry], ct))[0];
    }

    public async Task<IReadOnlyList<JournalEntryResponse>> GetByDocumentAsync(Guid documentId, CancellationToken ct = default)
    {
        var generated = await ledger.GetByDocumentAsync(documentId, ct);
        var ids = generated.ConvertAll(e => e.Id);
        var visible = await (await access.VisibleAsync(entries.Query().IgnoreAutoIncludes().Where(e => ids.Contains(e.Id)), ct)).Select(e => e.Id).ToListAsync(ct);
        return await ToResponsesAsync(generated.FindAll(e => visible.Contains(e.Id)), ct);
    }

    public async Task<PagedResult<JournalEntrySummary>> GetListAsync(
        JournalEntryFilter? filter = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        await (
            from e in await access.VisibleAsync(await selector.SelectAsync(filter, ct), ct)
            join s in sources.Query() on e.Id equals s.JournalEntryId into links
            from s in links.DefaultIfEmpty()
            orderby e.Date descending, e.Number descending
            select new JournalEntrySummary(e.Id, e.Number, e.Date, e.Notes, e.Debit, e.Credit, e.IsPosted, e.IsPrinted,
                s == null ? Guid.Empty : s.SourceId, s == null ? JournalEntrySourceType.None : s.SourceType,
                s == null ? 0 : s.SourceNumber))
            .ToPagedAsync(page, pageSize, ct);

    // ── التعديل ──────────────────────────────────────────────────────────────

    public Task<SaveResult> CreateAsync(JournalEntryRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await EnsureAsync(PermissionOperation.Enter, request, 1, ct);
            return await AddAsync(request, ct);
        }, ct);

    /// <summary>قيد يُحفظ مباشرة: صلاحية العملية، ومعها الترحيل إذا طُلب.</summary>
    private async Task EnsureAsync(PermissionOperation operation, JournalEntryRequest request, int security, CancellationToken ct)
    {
        security = Math.Max(security, request.Security ?? 0);
        await access.EnsureAsync(PermissionSubject.JournalEntry, operation, security, ct);
        if (request.Post)
            await access.EnsureAsync(PermissionSubject.JournalEntry, PermissionOperation.Post, security, ct);
    }

    /// <summary>يضيف القيد ضمن عملية قائمة.</summary>
    internal async Task<SaveResult> AddAsync(JournalEntryRequest request, CancellationToken ct, Guid? id = null)
    {
        var branchId = await branches.ResolveAsync(request.BranchId, Guid.Empty, ct);
        return await AddAsync(request, branchId, await ledger.NumberOrNextAsync(request.Number, branchId, ct), null, [], ct, id);
    }

    public Task<SaveResult> ReplaceAsync(Guid id, JournalEntryRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(() => ChangeAsync(id, request, null, ct), ct);

    /// <summary>يعمل داخل IUnitOfWork.ExecuteAsync. القيد الجديد يحل محل القديم.</summary>
    /// <param name="newId">معرّف القيد الجديد إذا كان مستورداً.</param>
    internal async Task<SaveResult> ChangeAsync(Guid id, JournalEntryRequest request, Guid? newId, CancellationToken ct)
    {
        var old = await GetManualAsync(id, ct);
        await EnsureAsync(PermissionOperation.Modify, request, old.Security, ct);
        await access.EnsureBranchAsync(old.BranchId, PermissionOperation.Modify, ct);
        var branchId = await branches.ResolveAsync(request.BranchId, old.BranchId, ct);
        var number = branchId == old.BranchId && (request.Number is null || request.Number == old.Number)
            ? old.Number
            : await ledger.NumberOrNextAsync(request.Number, branchId, ct);
        var links = await debtLinks.TakeAsync([old], ct);
        await ledger.DeleteAsync(old, ct);
        // القديم يُحذف من القاعدة قبل أن يأخذ الجديد معرّفه
        if (newId is not null)
            await unitOfWork.SaveChangesAsync(ct);
        return await AddAsync(request, branchId, number, old, links, ct, newId);
    }

    public Task UpdateNotesAsync(Guid id, EntryNotesRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var entry = await entries.GetRequiredAsync(id, ct);
            await access.EnsureAsync(entry, PermissionOperation.Modify, ct);
            await access.EnsureNotReviewedAsync(entry, ct);
            await log.RecordAsync(entry, UserLogEvent.Modify, ct);
            foreach (var line in request.Lines ?? [])
                entry.ChangeLineNotes(line.LineId, line.Notes);
            if (request.Notes is { } notes)
            {
                entry.ChangeNotes(notes);
                (await FindVoucherAsync(id, ct))?.Update(notes: notes);
            }
            return true;
        }, ct);

    public Task<int> AssignContraAccountsAsync(Guid id, bool overwrite = false, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var entry = await entries.GetRequiredAsync(id, ct);
            await access.EnsureAsync(entry, PermissionOperation.Modify, ct);
            await access.EnsureNotReviewedAsync(entry, ct);
            await log.RecordAsync(entry, UserLogEvent.Modify, ct);
            return entry.AssignContraAccounts(overwrite);
        }, ct);

    public Task MarkPrintedAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var entry = await entries.GetRequiredAsync(id, ct);
            await access.EnsureAsync(entry, PermissionOperation.Browse, ct);
            entry.MarkPrinted();
            return true;
        }, ct);

    public Task<SaveResult> PostAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var entry = await entries.GetRequiredAsync(id, ct);
            await access.EnsureAsync(entry, PermissionOperation.Post, ct);
            await log.RecordAsync(entry, UserLogEvent.Modify, ct, OperationLog.PostingNote(true));
            return new SaveResult(entry.Id, entry.Number, await PostAsync(entry, ct));
        }, ct);

    internal async Task<IReadOnlyList<DomainWarning>> PostAsync(JournalEntry entry, CancellationToken ct)
    {
        // إلزام مركز الكلفة يأتي من نمط السند أيضاً، ولا يشمل حسابه الرئيسي
        var voucher = await FindVoucherAsync(entry.Id, ct);
        var type = voucher is null ? null : await types.GetByIdAsync(voucher.TypeId, ct);
        return await ledger.PostAsync(entry, ct, type, voucher?.AccountId ?? Guid.Empty);
    }

    public Task UnpostAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var entry = await entries.GetRequiredAsync(id, ct);
            await access.EnsureAsync(entry, PermissionOperation.Post, ct);
            await log.RecordAsync(entry, UserLogEvent.Modify, ct, OperationLog.PostingNote(false));
            await ledger.UnpostAsync(entry, ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var entry = await GetManualAsync(id, ct);
            await access.EnsureAsync(PermissionSubject.JournalEntry, PermissionOperation.Delete, entry.Security, ct);
            await access.EnsureBranchAsync(entry.BranchId, PermissionOperation.Delete, ct);
            await log.RecordAsync(entry, UserLogEvent.Delete, ct);
            await ledger.DeleteAsync(entry, ct);
            return true;
        }, ct);

    // ── أدوات ────────────────────────────────────────────────────────────────

    /// <param name="old">القيد المستبدَل: يؤخذ منه ما لم يُرسل من حقول الرأس.</param>
    private async Task<SaveResult> AddAsync(
        JournalEntryRequest request, Guid branchId, int number, JournalEntry? old, IReadOnlyList<DebtLinks.Loose> links, CancellationToken ct, Guid? id = null)
    {
        var (currencyId, rate) = await currencies.ResolveAsync(request.CurrencyId, request.CurrencyRate, request.Date, ct);
        var entry = new JournalEntry(request.Date);
        entry.KeepImportedId(id);
        entry.Update(type: 1, number: number, notes: request.Notes ?? old?.Notes, currencyRate: rate, state: old?.State,
            security: request.Security ?? old?.Security ?? 1, number1: old?.Number1, number2: old?.Number2,
            branchId: branchId, currencyId: currencyId);
        foreach (var line in await ToLinesAsync(currencies, request.Lines, request.Date, currencyId, rate, ct))
            entry.AddLine(line);
        await mainCards.EnsureCostCentersAllowedAsync(entry.Lines.Select(l => l.CostCenterId), ct);

        await documentLock.EnsureOpenAsync(entry, ct);
        await entries.AddAsync(entry, ct);
        await log.RecordAsync(entry, old is null ? UserLogEvent.Add : UserLogEvent.Modify, ct);
        var warnings = await debtLinks.RestoreAsync(links, entry, entry.Id, ct);
        if (request.Post)
            return new SaveResult(entry.Id, number, [.. await ledger.PostAsync(entry, ct), .. warnings]);
        await ledger.CheckAsync(entry, ct);
        return new SaveResult(entry.Id, number, warnings);
    }

    /// <summary>المبالغ تُخزّن بالعملة الأساسية. السطر الذي لا يحدد عملته أو سعره يأخذهما من المستند.</summary>
    internal static async Task<List<JournalEntryLine>> ToLinesAsync(
        CurrencyService currencies, IReadOnlyList<EntryLineRequest> lines, DateTime date, Guid currencyId, decimal rate, CancellationToken ct)
    {
        var result = new List<JournalEntryLine>();
        foreach (var line in lines)
        {
            var lineDate = line.Date ?? date;
            var (lineCurrencyId, lineRate) = (currencyId, rate);
            if (line.CurrencyId is { } other && other != Guid.Empty && other != currencyId)
                (lineCurrencyId, lineRate) = await currencies.ResolveAsync(other, line.CurrencyRate, lineDate, ct);
            else if (line.CurrencyRate is { } own)
                (lineCurrencyId, lineRate) = await currencies.ResolveAsync(currencyId, own, lineDate, ct);

            result.Add(new(line.AccountId, lineDate, line.Debit * lineRate, line.Credit * lineRate, line.Notes, lineRate, line.Class,
                vendorNumber: line.VendorNumber, salesmanNumber: line.SalesmanNumber, currencyId: lineCurrencyId,
                costCenterId: line.CostCenterId, contraAccountId: line.ContraAccountId, addedValue: line.AddedValue));
        }
        return result;
    }

    /// <summary>سند القبض أو الدفع الذي ولّد القيد، إن وُجد.</summary>
    private async Task<PaymentVoucher?> FindVoucherAsync(Guid entryId, CancellationToken ct)
    {
        var links = sources.Query().Where(s => s.JournalEntryId == entryId && s.SourceType == JournalEntrySourceType.PaymentVoucher);
        return await vouchers.Query().FirstOrDefaultAsync(v => links.Any(s => s.SourceId == v.Id), ct);
    }

    private async Task<JournalEntry> GetManualAsync(Guid id, CancellationToken ct)
    {
        var entry = await entries.GetRequiredAsync(id, ct);
        // قيد الحسم المشروط وقيد التخصيص لا يُربطان في جدول المصادر، كالأصل، بل في جدوليهما
        if (await sources.Query().AnyAsync(s => s.JournalEntryId == id, ct) || await offerPeriods.Query().AnyAsync(p => p.EntryId == id, ct)
            || await allocations.Query().AnyAsync(a => a.JournalEntryId == id, ct))
            throw new DomainException("EntryLinked", Messages.EntryLinkedToDocument, entry.Number);
        return entry;
    }

    private async Task<List<JournalEntryResponse>> ToResponsesAsync(List<JournalEntry> list, CancellationToken ct)
    {
        var entryIds = list.Select(e => e.Id).ToList();
        var accountIds = list.SelectMany(e => e.Lines).Select(l => l.AccountId).Distinct().ToList();
        var links = await sources.Query().AsNoTracking().Where(s => entryIds.Contains(s.JournalEntryId)).ToListAsync(ct);
        var names = await accounts.Query().Where(a => accountIds.Contains(a.Id))
            .Select(a => new { a.Id, a.Code, a.Name, a.LatinName }).ToDictionaryAsync(a => a.Id, ct);

        return [.. list.Select(e =>
        {
            var link = links.Find(s => s.JournalEntryId == e.Id);
            return new JournalEntryResponse
            {
                Id = e.Id, Number = e.Number, Date = e.Date, Notes = e.Notes, Debit = e.Debit, Credit = e.Credit,
                IsPosted = e.IsPosted, PostedDate = e.PostedDate == Entity.NoDate ? null : e.PostedDate, IsPrinted = e.IsPrinted,
                CurrencyId = e.CurrencyId, CurrencyRate = e.CurrencyRate, BranchId = e.BranchId, Security = e.Security,
                TypeId = e.JournalEntryTypeId, SourceId = link?.SourceId ?? Guid.Empty,
                SourceType = link?.SourceType ?? JournalEntrySourceType.None, SourceNumber = link?.SourceNumber ?? 0,
                Lines = [.. e.Lines.OrderBy(l => l.Number).Select(l =>
                {
                    var account = names.GetValueOrDefault(l.AccountId);
                    return new EntryLineResponse
                    {
                        Id = l.Id, Number = l.Number, Date = l.Date, AccountId = l.AccountId, AccountCode = account?.Code ?? "",
                        AccountName = account is null ? "" : LocalName.Of(account.Name, account.LatinName),
                        Debit = l.Debit, Credit = l.Credit, Notes = l.Notes, CurrencyId = l.CurrencyId, CurrencyRate = l.CurrencyRate,
                        CostCenterId = l.CostCenterId, ContraAccountId = l.ContraAccountId, Class = l.Class,
                        VendorNumber = l.VendorNumber, SalesmanNumber = l.SalesmanNumber, AddedValue = l.AddedValue
                    };
                })]
            };
        })];
    }
}
