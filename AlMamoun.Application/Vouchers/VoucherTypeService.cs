using AlMamoun.Contracts.DTOs.Vouchers;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Accounting.Payments;

namespace AlMamoun.Application.Vouchers;

/// <summary>أنماط السندات: قبض، دفع، يومية...</summary>
public sealed class VoucherTypeService(
    IRepository<JournalEntryType> types, IRepository<PaymentVoucher> vouchers, IUnitOfWork unitOfWork) : IVoucherTypeService
{
    public async Task<IReadOnlyList<VoucherTypeResponse>> GetAllAsync(CancellationToken ct = default) =>
        await types.Query().AsNoTracking().OrderBy(t => t.SortNumber)
            .Select(t => new VoucherTypeResponse(t.Id, t.Name, t.LatinName, t.DefaultAccountId, t.Detailed, t.AutoPost,
                t.ForceCostCenter, t.IsUsingAddedValue))
            .ToListAsync(ct);

    public Task<Guid> CreateAsync(VoucherTypeRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = new JournalEntryType(request.Name ?? "");
            type.Update(sortNumber: await types.Query().NextNumberAsync(t => t.SortNumber, ct),
                acceptCostAccount: true, detailed: true, autoPost: true);
            Apply(type, request);
            await types.AddAsync(type, ct);
            return type.Id;
        }, ct);

    public Task UpdateAsync(Guid id, VoucherTypeRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            Apply(await types.GetRequiredAsync(id, ct), request);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = await types.GetRequiredAsync(id, ct);
            type.EnsureCanDelete(await vouchers.Query().AnyAsync(v => v.TypeId == id, ct));
            types.Remove(type);
            return true;
        }, ct);

    private static void Apply(JournalEntryType type, VoucherTypeRequest request) =>
        type.Update(name: request.Name, latinName: request.LatinName, defaultAccountId: request.DefaultAccountId,
            detailed: request.Detailed, autoPost: request.AutoPost, forceCostCenter: request.ForceCostCenter,
            costForBothAccount: request.CostForBothAccounts, isUsingAddedValue: request.UsesVat);
}
