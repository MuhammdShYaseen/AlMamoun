using AlMamoun.Contracts.DTOs.Orders;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Orders;

namespace AlMamoun.Application.Orders;

/// <summary>تقييم عينات المواد. المصدر: prcEvalMatReport.</summary>
public sealed class MaterialEvaluationService(
    IRepository<MaterialEvaluation> evaluations,
    IRepository<Customer> customers,
    IRepository<Material> materials,
    IUnitOfWork unitOfWork) : IMaterialEvaluationService
{
    public async Task<IReadOnlyList<MaterialEvaluationResponse>> GetListAsync(MaterialEvaluationFilter filter, CancellationToken ct = default)
    {
        var f = filter;
        var found = await evaluations.Query().AsNoTracking()
            .Where(e => (f.SupplierId == null || e.SupplierCustomerId == f.SupplierId) && (f.MaterialId == null || e.MaterialId == f.MaterialId)
                && (f.Department == null || e.OrderDept == f.Department) && (f.SampleType == null || e.SampleType == f.SampleType)
                && (f.From == null || e.EvaluationDate >= f.From) && (f.To == null || e.EvaluationDate <= f.To))
            .OrderByDescending(e => e.EvaluationDate).ThenByDescending(e => e.Number).ToListAsync(ct);
        var byTest = f.TestType is not null || f.ResultOperator is not null || f.AndOperator is not null;
        return [.. found.Select(e => (Evaluation: e, Tests: e.Tests.Where(Matches).ToList())).Where(x => !byTest || x.Tests.Count > 0)
            .Select(x => ToResponse(x.Evaluation, x.Tests))];

        bool Matches(MaterialEvaluationTest test) => (f.TestType is null || string.Equals(test.TestType, f.TestType, StringComparison.OrdinalIgnoreCase))
            && (f.ResultOperator is not { } first || test.ResultIs(first, f.ResultValue ?? "")) && (f.AndOperator is not { } second || test.ResultIs(second, f.AndValue ?? ""));
    }

    public async Task<MaterialEvaluationResponse> GetAsync(Guid id, CancellationToken ct = default)
    {
        var evaluation = await evaluations.GetRequiredAsync(id, ct);
        return ToResponse(evaluation, evaluation.Tests);
    }

    private static MaterialEvaluationResponse ToResponse(MaterialEvaluation e, IEnumerable<MaterialEvaluationTest> tests) => new(
        e.Id, e.Number, e.SupplierCustomerId, e.SupplierName, e.MaterialId, e.MaterialName, e.SampleType, e.OrderDept, e.DeliverDate, e.EvaluationDate,
        Math.Abs((e.EvaluationDate.Date - e.DeliverDate.Date).Days), [.. tests.Select(t => new SampleTest
        {
            SampleNumber = t.SampleNumber, TestType = t.TestType, Result = t.TestResult, AcceptedState = t.AcceptedState, Remarks = t.Remarks
        }).OrderBy(t => t.SampleNumber, StringComparer.Ordinal).ThenBy(t => t.TestType, StringComparer.Ordinal)]);

    public Task<Guid> CreateAsync(MaterialEvaluationRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var evaluation = new MaterialEvaluation(await evaluations.Query().NextNumberAsync(e => e.Number, ct));
            await ApplyAsync(evaluation, request with
            {
                SupplierId = request.SupplierId ?? Guid.Empty, MaterialId = request.MaterialId ?? Guid.Empty, DeliveryDate = request.DeliveryDate ?? DateTime.Today,
                EvaluationDate = request.EvaluationDate ?? request.DeliveryDate ?? DateTime.Today
            }, ct);
            await evaluations.AddAsync(evaluation, ct);
            return evaluation.Id;
        }, ct);

    public Task UpdateAsync(Guid id, MaterialEvaluationRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await ApplyAsync(await evaluations.GetRequiredAsync(id, ct), request, ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            evaluations.Remove(await evaluations.GetRequiredAsync(id, ct));
            return true;
        }, ct);

    private async Task ApplyAsync(MaterialEvaluation evaluation, MaterialEvaluationRequest r, CancellationToken ct)
    {
        if (r.SupplierId is { } supplierId)
            evaluation.SetSupplier(supplierId, (await customers.GetRequiredAsync(supplierId, ct)).CustomerName);
        if (r.MaterialId is { } materialId && await materials.GetRequiredAsync(materialId, ct) is { } material)
            evaluation.SetMaterial(materialId, LocalName.Of(material.Name, material.LatinName));
        evaluation.Update(r.SampleType, r.Department, r.DeliveryDate, r.EvaluationDate);
        if (r.Tests is not null)
            evaluation.SetTests(r.Tests.Select(t => (t.SampleNumber, t.TestType, t.Result, t.AcceptedState, t.Remarks)));
    }
}
