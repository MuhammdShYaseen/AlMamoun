using AlMamoun.Application.Currencies;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.JournalEntries;

namespace AlMamoun.Application.JournalEntries;

/// <summary>
/// قيود اليومية. القيد المولّد من فاتورة أو سند أو شيك يُقرأ من هنا، لكنه يُعدّل ويُحذف عبر مستنده.
/// </summary>
public sealed class JournalEntryService(
    IRepository<JournalEntry> entries,
    IRepository<JournalEntrySource> sources,
    IRepository<Account> accounts,
    Ledger ledger,
    CurrencyService currencies,
    IUnitOfWork unitOfWork)
{
    // ── القراءة ──────────────────────────────────────────────────────────────

    public async Task<JournalEntryResponse> GetAsync(Guid id, CancellationToken ct = default)
    {
        var entry = await entries.Query().AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, ct)
            ?? throw RepositoryExtensions.NotFound<JournalEntry>();
        return (await ToResponsesAsync([entry], ct))[0];
    }

    /// <summary>القيود المولّدة من فاتورة أو سند أو شيك.</summary>
    public async Task<IReadOnlyList<JournalEntryResponse>> GetByDocumentAsync(Guid documentId, CancellationToken ct = default) =>
        await ToResponsesAsync(await ledger.GetByDocumentAsync(documentId, ct), ct);

    public Task<PagedResult<JournalEntrySummary>> GetListAsync(
        DateTime? from = null, DateTime? to = null, bool? isPosted = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        entries.Query().AsNoTracking().IgnoreAutoIncludes()
            .Where(e => (from == null || e.Date >= from) && (to == null || e.Date <= to))
            .Where(e => isPosted == null || e.IsPosted == isPosted)
            .OrderByDescending(e => e.Date).ThenByDescending(e => e.Number)
            .Select(e => new JournalEntrySummary(e.Id, e.Number, e.Date, e.Notes, e.Debit, e.Credit, e.IsPosted))
            .ToPagedAsync(page, pageSize, ct);

    // ── التعديل ──────────────────────────────────────────────────────────────

    public Task<SaveResult> CreateAsync(JournalEntryRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
            await AddAsync(request, await ledger.NextNumberAsync(request.BranchId ?? Guid.Empty, ct), ct), ct);

    /// <summary>يستبدل القيد كاملاً بقيد جديد يحمل الرقم نفسه.</summary>
    /// <returns>معرّف القيد الجديد: معرّف القيد القديم لم يعد موجوداً.</returns>
    public Task<SaveResult> ReplaceAsync(Guid id, JournalEntryRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var old = await GetManualAsync(id, ct);
            await ledger.DeleteAsync(old, ct);
            return await AddAsync(request, old.Number, ct);
        }, ct);

    public Task<SaveResult> PostAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var entry = await entries.GetRequiredAsync(id, ct);
            return new SaveResult(entry.Id, entry.Number, await ledger.PostAsync(entry, ct));
        }, ct);

    public Task UnpostAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await ledger.UnpostAsync(await entries.GetRequiredAsync(id, ct), ct);
            return true;
        }, ct);

    /// <summary>يفك ترحيل القيد إذا كان مرحّلاً، ثم يحذفه.</summary>
    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await ledger.DeleteAsync(await GetManualAsync(id, ct), ct);
            return true;
        }, ct);

    // ── أدوات ────────────────────────────────────────────────────────────────

    private async Task<SaveResult> AddAsync(JournalEntryRequest request, int number, CancellationToken ct)
    {
        var (currencyId, rate) = await currencies.ResolveAsync(request.CurrencyId, request.CurrencyRate, request.Date, ct);
        var entry = new JournalEntry(request.Date);
        entry.Update(type: 1, number: number, notes: request.Notes, currencyRate: rate, security: 1,
            branchId: request.BranchId, currencyId: currencyId);
        foreach (var line in request.Lines)
            entry.AddLine(ToLine(line, request.Date, currencyId, rate));

        await entries.AddAsync(entry, ct);
        return new SaveResult(entry.Id, number, request.Post ? await ledger.PostAsync(entry, ct) : []);
    }

    /// <summary>المبالغ تُخزّن بالعملة الأساسية.</summary>
    internal static JournalEntryLine ToLine(EntryLineRequest line, DateTime date, Guid currencyId, decimal rate) =>
        new(line.AccountId, date, line.Debit * rate, line.Credit * rate, line.Notes, rate,
            currencyId: currencyId, costCenterId: line.CostCenterId, contraAccountId: line.ContraAccountId);

    private async Task<JournalEntry> GetManualAsync(Guid id, CancellationToken ct)
    {
        var entry = await entries.GetRequiredAsync(id, ct);
        if (await sources.Query().AnyAsync(s => s.JournalEntryId == id, ct))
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
            return new JournalEntryResponse(e.Id, e.Number, e.Date, e.Notes, e.Debit, e.Credit, e.IsPosted, e.CurrencyId, e.CurrencyRate,
                link?.SourceId ?? Guid.Empty, link?.SourceType.ToString() ?? "",
                [.. e.Lines.OrderBy(l => l.Number).Select(l =>
                {
                    var account = names.GetValueOrDefault(l.AccountId);
                    return new EntryLineResponse(l.Number, l.AccountId, account?.Code ?? "",
                        account is null ? "" : LocalName.Of(account.Name, account.LatinName),
                        l.Debit, l.Credit, l.Notes, l.CostCenterId, l.ContraAccountId);
                })]);
        })];
    }
}
