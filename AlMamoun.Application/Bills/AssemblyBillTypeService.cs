using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Domain.Billing.BillTypes;

namespace AlMamoun.Application.Bills;

/// <summary>أنماط فواتير التجميع. الاسم والرقم مشتركان بين النمط ونمطي فاتورتيه.</summary>
public sealed class AssemblyBillTypeService(
    IRepository<AssemblyBillType> assemblyTypes,
    IRepository<BillType> types,
    BillTypeService billTypes,
    IUnitOfWork unitOfWork) : IAssemblyBillTypeService
{
    public async Task<IReadOnlyList<AssemblyBillTypeResponse>> GetAllAsync(CancellationToken ct = default) =>
        await (
            from t in assemblyTypes.Query()
            join output in types.Query() on t.OutTypeId equals output.Id
            join input in types.Query() on t.InTypeId equals input.Id
            orderby output.SortNumber
            select new AssemblyBillTypeResponse(t.Id, t.Name, t.LatinName, t.Abbreviation, output.SortNumber, output.Id, input.Id, t.FinalTypeId,
                output.DefaultStoreId, input.DefaultStoreId)).ToListAsync(ct);

    public async Task<AssemblyBillTypeDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var t = await assemblyTypes.GetRequiredAsync(id, ct);
        return new AssemblyBillTypeDetails(t.Id, await billTypes.GetAsync(t.OutTypeId, ct), await billTypes.GetAsync(t.InTypeId, ct), t.FinalTypeId);
    }

    public Task<Guid> CreateAsync(AssemblyBillTypeRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var number = await types.Query().Where(t => t.Group == BillTypeGroup.AssemblyInput || t.Group == BillTypeGroup.AssemblyOutput)
                .NextNumberAsync(t => t.SortNumber, ct);
            var output = await AddTypeAsync(BillKind.Output, BillTypeGroup.AssemblyOutput, number, request, request.Out, ct);
            var input = await AddTypeAsync(BillKind.Input, BillTypeGroup.AssemblyInput, number, request, request.In, ct);
            var type = new AssemblyBillType(output.Id, input.Id, request.Name ?? "");
            await ApplyAsync(type, request, ct);
            await assemblyTypes.AddAsync(type, ct);
            return type.Id;
        }, ct);

    public Task UpdateAsync(Guid id, AssemblyBillTypeRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = await assemblyTypes.GetRequiredAsync(id, ct);
            await billTypes.ApplyAsync(await types.GetRequiredAsync(type.OutTypeId, ct), Merge(request, request.Out), ct);
            await billTypes.ApplyAsync(await types.GetRequiredAsync(type.InTypeId, ct), Merge(request, request.In), ct);
            await ApplyAsync(type, request, ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = await assemblyTypes.GetRequiredAsync(id, ct);
            var (output, input) = (await types.GetRequiredAsync(type.OutTypeId, ct), await types.GetRequiredAsync(type.InTypeId, ct));
            await billTypes.EnsureCanDeleteAsync(input, ct, typeof(AssemblyBillType));
            await billTypes.RemoveAsync(output, ct, typeof(AssemblyBillType));
            await billTypes.RemoveAsync(input, ct, typeof(AssemblyBillType));
            assemblyTypes.Remove(type);
            return true;
        }, ct);

    private async Task<BillType> AddTypeAsync(
        BillKind kind, BillTypeGroup group, int number, AssemblyBillTypeRequest request, BillTypeRequest? options, CancellationToken ct)
    {
        var type = new BillType(request.Name ?? "");
        type.UseDefaultsOf(kind);
        type.Update(group: group, sortNumber: number);
        type.SetPosting(noEntry: true);
        // المادة المجمّعة تدخل بكلفة مكوّناتها، فيجب أن يصل ذلك إلى سعرها الوسطي
        type.SetEffects(affectsCostPrice: kind == BillKind.Input);
        await billTypes.ApplyAsync(type, Merge(request, options), ct);
        await types.AddAsync(type, ct);
        return type;
    }

    private static BillTypeRequest Merge(AssemblyBillTypeRequest shared, BillTypeRequest? options) => (options ?? new BillTypeRequest()) with
    {
        Name = shared.Name, LatinName = shared.LatinName, Abbreviation = shared.Abbreviation, LatinAbbreviation = shared.LatinAbbreviation,
        SortNumber = shared.SortNumber
    };

    private async Task ApplyAsync(AssemblyBillType type, AssemblyBillTypeRequest r, CancellationToken ct)
    {
        type.Update(r.Name, r.LatinName, r.Abbreviation, r.LatinAbbreviation);
        if (r.FinalTypeId is { } finalTypeId)
            type.SetFinalType(finalTypeId == Guid.Empty ? null : await types.GetRequiredAsync(finalTypeId, ct));
    }
}
