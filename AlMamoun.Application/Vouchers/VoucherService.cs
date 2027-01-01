using AlMamoun.Application.Currencies;
using AlMamoun.Application.JournalEntries;
using AlMamoun.Application.Payments;
using AlMamoun.Application.Security;
using AlMamoun.Application.Settings;
using AlMamoun.Contracts.DTOs.JournalEntries;
using AlMamoun.Contracts.DTOs.Security;
using AlMamoun.Contracts.DTOs.Vouchers;
using AlMamoun.Domain.Accounting.Allotments;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Accounting.Payments;

namespace AlMamoun.Application.Vouchers;

/// <summary>سندات القبض والدفع واليومية. يُحفظ السند ومعه قيده، ويُرحّل القيد إذا كان النمط يرحّل آلياً.</summary>
public sealed class VoucherService(
    IRepository<PaymentVoucher> vouchers,
    IRepository<JournalEntryType> types,
    IRepository<JournalEntry> entries,
    IRepository<JournalEntrySource> sources,
    IRepository<AllocationEntry> allocations,
    JournalEntrySelector selector,
    ConditionFilter conditions,
    CustomFieldEditor customFields,
    Ledger ledger,
    DebtLinks debtLinks,
    CurrencyService currencies,
    MainCards mainCards,
    BranchAccess branches,
    OperationLog log,
    DocumentAccess access,
    IUnitOfWork unitOfWork) : IVoucherService
{
    public async Task<VoucherResponse> GetAsync(Guid id, CancellationToken ct = default)
    {
        var voucher = await Responses(vouchers.Query().Where(v => v.Id == id)).FirstOrDefaultAsync(ct)
            ?? throw RepositoryExtensions.NotFound<PaymentVoucher>();
        await access.EnsureAsync(await types.GetRequiredAsync(voucher.TypeId, ct), PermissionOperation.Browse, voucher.Security, ct);
        await access.EnsureBranchAsync(voucher.BranchId, PermissionOperation.Browse, ct);
        return voucher with { CustomFields = await customFields.GetAsync(CustomFieldTarget.Voucher, id, ct, voucher.TypeId) };
    }

    public async Task<PagedResult<VoucherResponse>> GetListAsync(
        VoucherFilter? filter = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        await Responses((await access.VisibleAsync(await SelectAsync(filter ?? new VoucherFilter(), ct), ct)).OrderByDescending(v => v.Date).ThenByDescending(v => v.Number))
            .ToPagedAsync(page, pageSize, ct);

    public Task<SaveResult> CreateAsync(VoucherRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(() => AddAsync(request, ct), ct);

    /// <summary>يضيف السند ضمن عملية قائمة.</summary>
    internal async Task<SaveResult> AddAsync(VoucherRequest request, CancellationToken ct, Guid? id = null)
    {
        var type = await types.GetRequiredAsync(request.TypeId, ct);
        await access.EnsureAsync(type, PermissionOperation.Enter, request.Security ?? 1, ct);
        var voucher = new PaymentVoucher(type.Id);
        voucher.KeepImportedId(id);
        var branchId = await branches.ResolveAsync(request.BranchId, type.DefaultBranchId, ct);
        voucher.Update(security: 1, branchId: branchId, number: await NumberOrNextAsync(request.Number, type.Id, branchId, ct));
        await vouchers.AddAsync(voucher, ct);
        await log.RecordAsync(voucher, UserLogEvent.Add, ct);
        await customFields.SaveAsync(CustomFieldTarget.Voucher, voucher.Id, request.CustomFields, isNew: true, ct, type.Id);
        return await SaveAsync(voucher, type, request, null, [], ct);
    }

    public Task<SaveResult> UpdateAsync(Guid id, VoucherRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(() => ModifyAsync(id, request, ct), ct);

    /// <summary>يعمل داخل IUnitOfWork.ExecuteAsync.</summary>
    internal async Task<SaveResult> ModifyAsync(Guid id, VoucherRequest request, CancellationToken ct)
    {
        var voucher = await GetEditableAsync(id, ct);
        var type = await types.GetRequiredAsync(voucher.TypeId, ct);
        await access.EnsureAsync(type, PermissionOperation.Modify, voucher, ct, request.Security ?? 0);
        var branchId = await branches.ResolveAsync(request.BranchId, voucher.BranchId, ct);
        // لكل فرع أرقامه
        var isMoved = branchId != voucher.BranchId;
        if (isMoved || (request.Number is { } number && number != voucher.Number))
            voucher.Update(branchId: branchId, number: await NumberOrNextAsync(request.Number, type.Id, branchId, ct));
        await log.RecordAsync(voucher, UserLogEvent.Modify, ct);
        await customFields.SaveAsync(CustomFieldTarget.Voucher, id, request.CustomFields, isNew: false, ct, type.Id);
        var taken = await debtLinks.TakeAsync(await ledger.GetByDocumentAsync(id, ct), ct);
        var oldNumber = await ledger.DeleteByDocumentAsync(id, ct);
        return await SaveAsync(voucher, type, request, isMoved ? null : oldNumber, taken, ct);
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var voucher = await GetEditableAsync(id, ct);
            await access.EnsureAsync(await types.GetRequiredAsync(voucher.TypeId, ct), PermissionOperation.Delete, voucher, ct);
            await ledger.DeleteByDocumentAsync(id, ct);
            await customFields.DeleteAsync(CustomFieldTarget.Voucher, id, ct);
            await log.RecordAsync(voucher, UserLogEvent.Delete, ct);
            vouchers.Remove(voucher);
            return true;
        }, ct);

    // المصدر: prcPaysSetSecurity
    public Task<int> SetSecurityAsync(DocumentSecurityRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = await types.GetRequiredAsync(request.TypeId, ct);
            var (first, next, typeId, security) = (request.From.Date, request.To.Date.AddDays(1), request.TypeId, request.Security);
            await access.EnsureAsync(type, PermissionOperation.Modify, security, ct);
            // ما سريته أعلى من درجته لا يراه، فلا يغيّره
            var visible = await access.VisibleAsync(vouchers.Query().Where(v => v.TypeId == typeId && v.Date >= first && v.Date < next), ct);
            var changed = await visible.Where(v => v.Security != security).ToListAsync(ct);
            changed.ForEach(v => v.Update(security: security));
            foreach (var voucher in changed)
                await log.RecordAsync(voucher, UserLogEvent.Modify, ct);
            await unitOfWork.SaveChangesAsync(ct);
            if (request.IncludesEntries)
                await ledger.SetSecurityAsync(visible.Where(v => v.Security == security).Select(v => v.Id), security, ct);
            return changed.Count;
        }, ct);

    /// <summary>
    /// يعيد توليد قيد السند من أسطره كما أُدخلت: يحذف أسطر الحساب الرئيسي، ويعيد الضريبة إلى سطرها، ثم يولّد القيد بخيارات النمط الآن.
    /// المصدر: prcReGenEntry_Py.
    /// </summary>
    internal async Task<IReadOnlyList<DomainWarning>> RegenerateAsync(Guid id, CancellationToken ct)
    {
        var voucher = await GetEditableAsync(id, ct);
        var type = await types.GetRequiredAsync(voucher.TypeId, ct);
        var old = await ledger.GetByDocumentAsync(id, ct);
        var entry = old[0];
        var lines = entry.Lines.Where(l => l.ParentVatLineId == Guid.Empty && l.AccountId != voucher.AccountId).OrderBy(l => l.Number).Select(l =>
        {
            var taxes = entry.Lines.Where(x => x.ParentVatLineId == l.Id).ToList();
            return new JournalEntryLine(l.AccountId, l.Date, l.Debit + taxes.Sum(x => x.Debit), l.Credit + taxes.Sum(x => x.Credit), l.Notes, l.CurrencyRate, l.Class,
                l.Number1, l.Number2, l.VendorNumber, l.SalesmanNumber, l.CurrencyId, l.CostCenterId, l.ContraAccountId, l.AddedValue);
        }).ToList();

        var links = await debtLinks.TakeAsync(old, ct);
        var data = await ledger.LoadAsync(lines.Select(l => l.AccountId), [], [], ct);
        var generated = new PaymentVoucherEntryGenerator(data.FindAccount).Generate(voucher, type, lines, entry.Number);
        var wasPosted = entry.IsPosted;
        await ledger.DeleteByDocumentAsync(id, ct);
        var warnings = await ledger.AddAsync(generated, wasPosted, ct, type, voucher.AccountId);
        return [.. warnings, .. await debtLinks.RestoreAsync(links, generated.Entry, voucher.Id, ct)];
    }

    /// <summary>سند التخصيص يُعدّل ويُحذف من بطاقته.</summary>
    private async Task<PaymentVoucher> GetEditableAsync(Guid id, CancellationToken ct)
    {
        var voucher = await vouchers.GetRequiredAsync(id, ct);
        if (await Links.AnyAsync(s => s.SourceId == id && allocations.Query().Any(a => a.JournalEntryId == s.JournalEntryId), ct))
            throw new DomainException("EntryLinked", Messages.EntryLinkedToDocument, voucher.Number);
        return voucher;
    }

    private async Task<SaveResult> SaveAsync(
        PaymentVoucher voucher, JournalEntryType type, VoucherRequest request, int? entryNumber, IReadOnlyList<DebtLinks.Loose> links, CancellationToken ct)
    {
        var (currencyId, rate) = await currencies.ResolveAsync(request.CurrencyId ?? type.DefaultCurrencyId, request.CurrencyRate, request.Date, ct);
        voucher.Update(date: request.Date, notes: request.Notes, accountId: request.AccountId ?? type.DefaultAccountId,
            currencyId: currencyId, currencyRate: rate, security: request.Security);

        var lines = await JournalEntryService.ToLinesAsync(currencies, request.Lines, request.Date, currencyId, rate, ct);
        await branches.EnsureCardsAllowedAsync(voucher.BranchId, [type], ct);
        await mainCards.EnsureCostCentersAllowedAsync(lines.Select(l => l.CostCenterId), ct);
        var data = await ledger.LoadAsync(lines.Select(l => l.AccountId), [], [], ct);
        var generated = new PaymentVoucherEntryGenerator(data.FindAccount)
            .Generate(voucher, type, lines, entryNumber ?? await ledger.NextNumberAsync(voucher.BranchId, ct));

        var warnings = await ledger.AddAsync(generated, type.AutoPost, ct, type, voucher.AccountId);
        return new SaveResult(voucher.Id, voucher.Number, [.. warnings, .. await debtLinks.RestoreAsync(links, generated.Entry, voucher.Id, ct)]);
    }

    private Task<int> NumberOrNextAsync(int? wanted, Guid typeId, Guid branchId, CancellationToken ct) =>
        vouchers.Query().Where(v => v.TypeId == typeId && (branchId == Guid.Empty || v.BranchId == branchId)).NumberOrNextAsync(wanted, v => v.Number, ct);

    private async Task<IQueryable<PaymentVoucher>> SelectAsync(VoucherFilter f, CancellationToken ct)
    {
        var query = vouchers.Query();
        if (f.TypeId is { } typeId)
            query = query.Where(v => v.TypeId == typeId);
        if (f.Numbers is { Count: > 0 } numbers)
            query = query.Where(v => numbers.Contains(v.Number));
        if (f.From is { } from)
            query = query.Where(v => v.Date >= from);
        if (f.To is { } to)
            query = query.Where(v => v.Date <= to);
        if (f.BranchId is { } branchId)
            query = query.Where(v => v.BranchId == branchId);
        if (f.CurrencyId is { } currencyId)
            query = query.Where(v => v.CurrencyId == currencyId);
        query = await conditions.ApplyAsync(query, f.ConditionId, ct);

        // بقية الشروط على القيد. وبدونها يظهر السند حتى لو لم يكن له قيد
        var entryFilter = new JournalEntryFilter
        {
            IsPosted = f.IsPosted, AccountId = f.AccountId, CostCenterId = f.CostCenterId, Class = f.Class,
            AmountFrom = f.AmountFrom, AmountTo = f.AmountTo, Search = f.Search
        };
        if (entryFilter == new JournalEntryFilter())
            return query;

        var selected = from e in await selector.SelectAsync(entryFilter, ct)
                       join s in Links on e.Id equals s.JournalEntryId
                       select s.SourceId;
        return query.Where(v => selected.Contains(v.Id));
    }

    private IQueryable<JournalEntrySource> Links =>
        sources.Query().Where(s => s.SourceType == JournalEntrySourceType.PaymentVoucher);

    private IQueryable<VoucherResponse> Responses(IQueryable<PaymentVoucher> query) =>
        from v in query.AsNoTracking()
        join t in types.Query() on v.TypeId equals t.Id
        join x in from s in Links
                  join e in entries.Query().IgnoreAutoIncludes() on s.JournalEntryId equals e.Id
                  select new { s.SourceId, e.Id, e.Number, e.Debit, e.IsPosted }
            on v.Id equals x.SourceId into found
        from x in found.DefaultIfEmpty()
        select new VoucherResponse(v.Id, v.Number, v.Date, v.TypeId, LocalName.Of(t.Name, t.LatinName), v.AccountId, v.Notes,
            v.CurrencyId, v.CurrencyRate, v.BranchId, v.Security,
            (Guid?)x.Id ?? Guid.Empty, (int?)x.Number ?? 0, (decimal?)x.Debit ?? 0, (bool?)x.IsPosted ?? false);
}
