using AlMamoun.Application.Bills;
using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Contracts.DTOs.Stores;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Inventory.Stores;

namespace AlMamoun.Application.Stores;

/// <summary>أنماط المناقلات. كل نمط هو نمطا فاتورتين، إخراج وإدخال، بالاسم نفسه.</summary>
public sealed class StoreTransferTypeService(
    IRepository<StoreTransferType> transferTypes,
    IRepository<BillType> types,
    BillTypeService billTypes,
    IUnitOfWork unitOfWork) : IStoreTransferTypeService
{
    public async Task<IReadOnlyList<StoreTransferTypeResponse>> GetAllAsync(CancellationToken ct = default) =>
        await (
            from t in transferTypes.Query()
            join output in types.Query() on t.OutTypeId equals output.Id
            join input in types.Query() on t.InTypeId equals input.Id
            orderby output.SortNumber
            select new StoreTransferTypeResponse(t.Id, output.Name, output.LatinName, output.Abbreviation, output.SortNumber,
                output.Id, input.Id, output.DefaultStoreId, input.DefaultStoreId)).ToListAsync(ct);

    public async Task<StoreTransferTypeDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var t = await transferTypes.GetRequiredAsync(id, ct);
        return new StoreTransferTypeDetails(t.Id, await billTypes.GetAsync(t.OutTypeId, ct), await billTypes.GetAsync(t.InTypeId, ct),
            t.ExtraBelongsToIn, t.ExtraBelongsToOut, t.DiscountBelongsToIn, t.DiscountBelongsToOut, t.ClassBelongsToIn, t.ClassBelongsToOut);
    }

    public Task<Guid> CreateAsync(StoreTransferTypeRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var number = await types.Query().Where(t => t.Group == BillTypeGroup.TransferInput || t.Group == BillTypeGroup.TransferOutput)
                .NextNumberAsync(t => t.SortNumber, ct);
            var output = await AddTypeAsync(BillKind.Output, BillTypeGroup.TransferOutput, number, request, request.Out, ct);
            var input = await AddTypeAsync(BillKind.Input, BillTypeGroup.TransferInput, number, request, request.In, ct);
            var type = new StoreTransferType(output.Id, input.Id);
            type.Update(true, true, true, true, true, true);
            Apply(type, request);
            await transferTypes.AddAsync(type, ct);
            return type.Id;
        }, ct);

    public Task UpdateAsync(Guid id, StoreTransferTypeRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = await transferTypes.GetRequiredAsync(id, ct);
            await billTypes.ApplyAsync(await types.GetRequiredAsync(type.OutTypeId, ct), Merge(request, request.Out), ct);
            await billTypes.ApplyAsync(await types.GetRequiredAsync(type.InTypeId, ct), Merge(request, request.In), ct);
            Apply(type, request);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = await transferTypes.GetRequiredAsync(id, ct);
            var (output, input) = (await types.GetRequiredAsync(type.OutTypeId, ct), await types.GetRequiredAsync(type.InTypeId, ct));
            await billTypes.EnsureCanDeleteAsync(input, ct, typeof(StoreTransferType));
            await billTypes.RemoveAsync(output, ct, typeof(StoreTransferType));
            await billTypes.RemoveAsync(input, ct, typeof(StoreTransferType));
            transferTypes.Remove(type);
            return true;
        }, ct);

    private async Task<BillType> AddTypeAsync(
        BillKind kind, BillTypeGroup group, int number, StoreTransferTypeRequest request, BillTypeRequest? options, CancellationToken ct)
    {
        var type = new BillType(request.Name ?? "");
        type.UseDefaultsOf(kind);
        type.Update(group: group, sortNumber: number);
        type.SetPosting(noEntry: true);
        await billTypes.ApplyAsync(type, Merge(request, options), ct);
        await types.AddAsync(type, ct);
        return type;
    }

    /// <summary>الاسم والرقم مشتركان بين النمطين دائماً.</summary>
    private static BillTypeRequest Merge(StoreTransferTypeRequest shared, BillTypeRequest? options) => (options ?? new BillTypeRequest()) with
    {
        Name = shared.Name, LatinName = shared.LatinName, Abbreviation = shared.Abbreviation, LatinAbbreviation = shared.LatinAbbreviation,
        SortNumber = shared.SortNumber
    };

    private static void Apply(StoreTransferType type, StoreTransferTypeRequest r) =>
        type.Update(r.ExtraBelongsToIn, r.ExtraBelongsToOut, r.DiscountBelongsToIn, r.DiscountBelongsToOut, r.ClassBelongsToIn, r.ClassBelongsToOut);
}
