using AlMamoun.Contracts.DTOs.Orders;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Orders;

namespace AlMamoun.Application.Orders;

/// <summary>تقييم الموردين ومعاييره. المصدر: prcEvalSupplier.</summary>
public sealed class SupplierEvaluationService(
    IRepository<SupplierEvaluation> evaluations,
    IRepository<SupplierEvaluationCriterion> criteria,
    IRepository<Customer> customers,
    IRepository<Bill> bills,
    IRepository<BillType> types,
    IUnitOfWork unitOfWork) : ISupplierEvaluationService
{
    // ── المعايير ─────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<EvaluationCriterionResponse>> GetCriteriaAsync(CancellationToken ct = default) =>
        await criteria.Query().OrderBy(c => c.Number)
            .Select(c => new EvaluationCriterionResponse(c.Id, c.Number, c.Name, c.LatinName, c.Importance, c.LowDegree, c.Selected != 0)).ToListAsync(ct);

    public Task<Guid> CreateCriterionAsync(EvaluationCriterionRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var criterion = new SupplierEvaluationCriterion(request.Name ?? "", await criteria.Query().NextNumberAsync(c => c.Number, ct));
            Apply(criterion, request);
            await criteria.AddAsync(criterion, ct);
            return criterion.Id;
        }, ct);

    public Task UpdateCriterionAsync(Guid id, EvaluationCriterionRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            Apply(await criteria.GetRequiredAsync(id, ct), request);
            return true;
        }, ct);

    private static void Apply(SupplierEvaluationCriterion criterion, EvaluationCriterionRequest r) =>
        criterion.Update(r.Name, r.LatinName, r.Importance, r.LowDegree, r.IsSelected);

    public Task DeleteCriterionAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var criterion = await criteria.GetRequiredAsync(id, ct);
            if (await evaluations.Query().AnyAsync(e => e.Items.Any(i => i.CriterionId == id), ct))
                throw new DomainException("InUse", Messages.CardInUse, criterion);
            criteria.Remove(criterion);
            return true;
        }, ct);

    // ── التقييمات ────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<SupplierEvaluationResponse>> GetListAsync(SupplierEvaluationFilter filter, CancellationToken ct = default)
    {
        var f = filter;
        var query = evaluations.Query().AsNoTracking()
            .Where(e => (f.SupplierId == null || e.SupplierCustomerId == f.SupplierId) && (f.OrderTypeId == null || e.OrderTypeId == f.OrderTypeId)
                && (f.OrderNumber == null || e.OrderNumber == f.OrderNumber) && (f.From == null || e.Date >= f.From) && (f.To == null || e.Date <= f.To))
            .OrderByDescending(e => e.Date).ThenByDescending(e => e.Number).AsQueryable();
        if (f.Last is > 0 and var last)
            query = query.Take(last);
        return await ToResponsesAsync(await query.ToListAsync(ct), ct);
    }

    public async Task<SupplierEvaluationResponse> GetAsync(Guid id, CancellationToken ct = default) =>
        (await ToResponsesAsync([await evaluations.GetRequiredAsync(id, ct)], ct))[0];

    private async Task<IReadOnlyList<SupplierEvaluationResponse>> ToResponsesAsync(IReadOnlyList<SupplierEvaluation> found, CancellationToken ct)
    {
        var criterionOf = await criteria.Query().AsNoTracking().ToDictionaryAsync(c => c.Id, ct);
        return [.. found.Select(e => new SupplierEvaluationResponse(e.Id, e.Number, e.SupplierCustomerId, e.SupplierName, e.OrderTypeId, e.OrderTypeName, e.OrderNumber,
            e.Date, e.Remarks, e.Score(criterionOf.GetValueOrDefault), [.. e.Items.Select(i =>
            {
                var criterion = criterionOf.GetValueOrDefault(i.CriterionId);
                return (Number: criterion?.Number ?? 0, Row: new SupplierDegreeResponse(i.CriterionId, criterion is null ? "" : LocalName.Of(criterion.Name, criterion.LatinName),
                    criterion?.Importance ?? 0, i.Degree, i.Degree < (criterion?.LowDegree ?? 0), i.Remarks));
            }).OrderBy(x => x.Number).Select(x => x.Row)]))];
    }

    public Task<Guid> CreateAsync(SupplierEvaluationRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var evaluation = new SupplierEvaluation(await evaluations.Query().NextNumberAsync(e => e.Number, ct));
            await ApplyAsync(evaluation, request with { Date = request.Date ?? DateTime.Today, Degrees = request.Degrees ?? [] }, ct);
            if (evaluation.SupplierCustomerId == Guid.Empty)
                throw new DomainException("Required", Messages.ValueRequired, nameof(request.SupplierId));
            await evaluations.AddAsync(evaluation, ct);
            return evaluation.Id;
        }, ct);

    public Task UpdateAsync(Guid id, SupplierEvaluationRequest request, CancellationToken ct = default) =>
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

    private async Task ApplyAsync(SupplierEvaluation evaluation, SupplierEvaluationRequest r, CancellationToken ct)
    {
        evaluation.Update(r.Date, r.Remarks);
        var supplierId = r.SupplierId;
        if (r.OrderId == Guid.Empty)
            evaluation.SetOrder(Guid.Empty, "", 0);
        else if (r.OrderId is { } orderId)
        {
            var order = await bills.GetRequiredAsync(orderId, ct);
            var type = await types.GetRequiredAsync(order.BillTypeId, ct);
            type.EnsureIsOrder();
            if (type.OrderDirection != OrderDirection.Purchase || (supplierId is not null && supplierId != order.CustomerId))
                throw new DomainException("EvaluationOrder", Messages.EvaluationOrderInvalid, order.Number);
            supplierId = order.CustomerId;
            evaluation.SetOrder(type.Id, LocalName.Of(type.Name, type.LatinName), order.Number);
        }
        if (supplierId is { } id)
            evaluation.SetSupplier(id, (await customers.GetRequiredAsync(id, ct)).CustomerName);
        if (r.Degrees is not null)
        {
            await criteria.LoadRequiredAsync(r.Degrees.Select(d => d.CriterionId), ct);
            evaluation.SetItems(r.Degrees.Select(d => (d.CriterionId, d.Degree, d.Remarks)));
        }
    }
}
