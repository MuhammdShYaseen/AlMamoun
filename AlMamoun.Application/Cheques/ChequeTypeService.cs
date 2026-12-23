using AlMamoun.Contracts.DTOs.Cheques;
using AlMamoun.Domain.Cheques;

namespace AlMamoun.Application.Cheques;

/// <summary>أنماط الأوراق المالية.</summary>
public sealed class ChequeTypeService(IRepository<ChequeType> types, IRepository<Cheque> cheques, IUnitOfWork unitOfWork) : IChequeTypeService
{
    public async Task<IReadOnlyList<ChequeTypeResponse>> GetAllAsync(CancellationToken ct = default) =>
        await types.Query().AsNoTracking().OrderBy(t => t.SortNumber)
            .Select(t => new ChequeTypeResponse(t.Id, t.Name, t.LatinName, t.IsReceivable, t.IsPayable, t.CanCollect,
                t.CanEndorse, t.CanDiscount, t.AutoPost))
            .ToListAsync(ct);

    public Task<Guid> CreateAsync(ChequeTypeRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = new ChequeType(request.Name ?? "");
            type.Update(sortNumber: await types.Query().NextNumberAsync(t => t.SortNumber, ct), autoPost: true);
            type.SetOperations(autoEntry: true, isReceivable: true, isPayable: true, canReceiveOrPay: true, canReturn: true);
            Apply(type, request with { GeneratesEntries = request.GeneratesEntries ?? true });
            await types.AddAsync(type, ct);
            return type.Id;
        }, ct);

    public Task UpdateAsync(Guid id, ChequeTypeRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = await types.GetRequiredAsync(id, ct);
            Apply(type, request);
            type.EnsureDirections(
                hasPaidCheques: await cheques.Query().AnyAsync(c => c.ChequeTypeId == id && c.Direction == ChequeDirection.Paid, ct),
                hasReceivedCheques: await cheques.Query().AnyAsync(c => c.ChequeTypeId == id && c.Direction == ChequeDirection.Received, ct));
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = await types.GetRequiredAsync(id, ct);
            type.EnsureCanDelete(await cheques.Query().AnyAsync(c => c.ChequeTypeId == id, ct));
            types.Remove(type);
            return true;
        }, ct);

    private static void Apply(ChequeType type, ChequeTypeRequest request)
    {
        var entries = request.GeneratesEntries;
        type.Update(name: request.Name, latinName: request.LatinName, autoPost: request.AutoPost);
        type.SetOperations(isReceivable: request.IsReceivable, isPayable: request.IsPayable, canCollect: request.CanCollect,
            canEndorse: request.CanEndorse, canDiscount: request.CanDiscount, generateEntryOnDelivery: request.GenerateEntryOnDelivery,
            noEntry: !entries, canGenerateReceiveOrPayEntry: entries, canGenerateCollectionEntry: entries,
            canGenerateEndorsementEntry: entries, canGenerateDiscountEntry: entries, canGenerateReturnEntry: entries);
        type.SetDefaults(defaultReceiveAccountId: request.ReceivableAccountId, defaultPayAccountId: request.PayableAccountId,
            defaultReceiveOrPayAccountId: request.CashAccountId, defaultCollectionAccountId: request.CollectionAccountId,
            defaultEndorseAccountId: request.EndorsementAccountId, defaultUnderDiscountAccountId: request.UnderDiscountAccountId,
            defaultDiscountAccountId: request.DiscountAccountId, defaultCommissionAccountId: request.CommissionAccountId);
    }
}
