using AlMamoun.Application.Currencies;
using AlMamoun.Application.JournalEntries;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Accounting.Payments;

namespace AlMamoun.Application.Vouchers;

/// <summary>سندات القبض والدفع واليومية. يُحفظ السند ومعه قيده، ويُرحّل القيد إذا كان النمط يرحّل آلياً.</summary>
public sealed class VoucherService(
    IRepository<PaymentVoucher> vouchers,
    IRepository<JournalEntryType> types,
    Ledger ledger,
    CurrencyService currencies,
    IUnitOfWork unitOfWork)
{
    public async Task<VoucherResponse> GetAsync(Guid id, CancellationToken ct = default) =>
        await Responses(vouchers.Query().Where(v => v.Id == id)).FirstOrDefaultAsync(ct)
            ?? throw RepositoryExtensions.NotFound<PaymentVoucher>();

    public Task<PagedResult<VoucherResponse>> GetListAsync(
        Guid? typeId = null, DateTime? from = null, DateTime? to = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        Responses(vouchers.Query()
                .Where(v => typeId == null || v.TypeId == typeId)
                .Where(v => (from == null || v.Date >= from) && (to == null || v.Date <= to))
                .OrderByDescending(v => v.Date).ThenByDescending(v => v.Number))
            .ToPagedAsync(page, pageSize, ct);

    public Task<SaveResult> CreateAsync(VoucherRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = await types.GetRequiredAsync(request.TypeId, ct);
            var voucher = new PaymentVoucher(type.Id);
            voucher.Update(security: 1, number: await vouchers.Query().Where(v => v.TypeId == type.Id).NextNumberAsync(v => v.Number, ct));
            await vouchers.AddAsync(voucher, ct);
            return await SaveAsync(voucher, type, request, null, ct);
        }, ct);

    /// <summary>يعدّل السند ويعيد توليد قيده بالرقم نفسه. نمط السند لا يتغير.</summary>
    public Task<SaveResult> UpdateAsync(Guid id, VoucherRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var voucher = await vouchers.GetRequiredAsync(id, ct);
            var type = await types.GetRequiredAsync(voucher.TypeId, ct);
            var oldNumber = await ledger.DeleteByDocumentAsync(id, ct);
            return await SaveAsync(voucher, type, request, oldNumber, ct);
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var voucher = await vouchers.GetRequiredAsync(id, ct);
            await ledger.DeleteByDocumentAsync(id, ct);
            vouchers.Remove(voucher);
            return true;
        }, ct);

    private async Task<SaveResult> SaveAsync(
        PaymentVoucher voucher, JournalEntryType type, VoucherRequest request, int? entryNumber, CancellationToken ct)
    {
        var (currencyId, rate) = await currencies.ResolveAsync(request.CurrencyId ?? type.DefaultCurrencyId, request.CurrencyRate, request.Date, ct);
        voucher.Update(date: request.Date, notes: request.Notes, accountId: request.AccountId ?? type.DefaultAccountId,
            currencyId: currencyId, currencyRate: rate, branchId: request.BranchId ?? type.DefaultBranchId);

        var lines = request.Lines.Select(l => JournalEntryService.ToLine(l, request.Date, currencyId, rate)).ToList();
        var data = await ledger.LoadAsync(lines.Select(l => l.AccountId), [], [], ct);
        var generated = new PaymentVoucherEntryGenerator(data.FindAccount)
            .Generate(voucher, type, lines, entryNumber ?? await ledger.NextNumberAsync(voucher.BranchId, ct));

        var warnings = await ledger.AddAsync(generated, type.AutoPost, ct, type, voucher.AccountId);
        return new SaveResult(voucher.Id, voucher.Number, warnings);
    }

    private IQueryable<VoucherResponse> Responses(IQueryable<PaymentVoucher> query) =>
        from v in query.AsNoTracking()
        join t in types.Query() on v.TypeId equals t.Id
        select new VoucherResponse(v.Id, v.Number, v.Date, v.TypeId, t.Name, v.AccountId, v.Notes, v.CurrencyId, v.CurrencyRate);
}
