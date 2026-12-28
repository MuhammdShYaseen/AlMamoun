using AlMamoun.Contracts.DTOs.Budgets;
using AlMamoun.Domain.Accounting.Budgets;

namespace AlMamoun.Application.Budgets;

/// <summary>شجرة الفترات.</summary>
public sealed class BudgetPeriodService(
    IRepository<BudgetPeriod> periods,
    IUsageChecker usage,
    IUnitOfWork unitOfWork) : IBudgetPeriodService
{
    // المصدر: prcGetPeriodList و fnGetPeriodList
    public async Task<IReadOnlyList<BudgetPeriodResponse>> GetListAsync(
        Guid? parentId = null, bool leavesOnly = false, bool descending = false, CancellationToken ct = default)
    {
        var all = await periods.Query().AsNoTracking().ToListAsync(ct);
        var ordered = descending
            ? all.OrderByDescending(p => p.StartDate).ThenByDescending(p => p.EndDate).ThenBy(p => p.Code, StringComparer.Ordinal)
            : all.OrderBy(p => p.StartDate).ThenBy(p => p.EndDate).ThenBy(p => p.Code, StringComparer.Ordinal);
        var children = ordered.ToLookup(p => p.ParentId);
        var result = new List<BudgetPeriodResponse>();
        var seen = new HashSet<Guid>();
        if (parentId is { } id && id != Guid.Empty)
            Add(all.Find(p => p.Id == id) ?? throw RepositoryExtensions.NotFound<BudgetPeriod>(), 0);
        else
            foreach (var root in children[Guid.Empty])
                Add(root, 0);
        if (!leavesOnly)
            return result;
        // الفترات الأخيرة تتبع التاريخ وحده، لا ترتيب الشجرة
        var place = ordered.Select((p, index) => (p.Id, index)).ToDictionary(p => p.Id, p => p.index);
        return [.. result.Where(p => p.DescendantCount == 0).OrderBy(p => place[p.Id])];

        int Add(BudgetPeriod period, int level)
        {
            if (!seen.Add(period.Id))
                return 0;
            var place = result.Count;
            result.Add(ToResponse(period, level, 0));
            var count = children[period.Id].Sum(c => Add(c, level + 1));
            result[place] = ToResponse(period, level, count);
            return count + 1;
        }
    }

    private static BudgetPeriodResponse ToResponse(BudgetPeriod p, int level, int descendants) =>
        new(p.Id, p.Code, p.Name, p.LatinName, p.StartDate, p.EndDate, p.ParentId, level, descendants);

    public async Task<BudgetPeriodDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var p = await periods.GetRequiredAsync(id, ct);
        return new BudgetPeriodDetails(p.Id, p.Number, p.Code, p.Name, p.LatinName, p.Notes, p.StartDate, p.EndDate, p.ParentId, p.Security);
    }

    public Task<Guid> CreateAsync(BudgetPeriodRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await periods.EnsureCodeIsFreeAsync(request.Code, Guid.Empty, ct);
            var period = new BudgetPeriod(request.Code ?? "", request.Name ?? "");
            if (request.StartDate is null || request.EndDate is null)
                throw new DomainException("Required", Messages.ValueRequired,
                    request.StartDate is null ? nameof(request.StartDate) : nameof(request.EndDate));
            period.Update(number: await periods.Query().NextNumberAsync(p => p.Number, ct), security: 1);
            await ApplyAsync(period, request, ct);
            await periods.AddAsync(period, ct);
            return period.Id;
        }, ct);

    public Task UpdateAsync(Guid id, BudgetPeriodRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await periods.EnsureCodeIsFreeAsync(request.Code, id, ct);
            var period = await periods.GetRequiredAsync(id, ct);
            await ApplyAsync(period, request, ct);
            if (request.StartDate is not null || request.EndDate is not null)
                foreach (var child in await periods.Query().Where(p => p.ParentId == id).ToListAsync(ct))
                    period.EnsureContains(child);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var period = await periods.GetRequiredAsync(id, ct);
            period.EnsureCanDelete(await periods.Query().AnyAsync(p => p.ParentId == id, ct), await usage.IsUsedAsync<BudgetPeriod>(id, ct));
            periods.Remove(period);
            return true;
        }, ct);

    private async Task ApplyAsync(BudgetPeriod period, BudgetPeriodRequest r, CancellationToken ct)
    {
        period.Update(code: r.Code, name: r.Name, latinName: r.LatinName, security: r.Security, notes: r.Notes, startDate: r.StartDate, endDate: r.EndDate);
        if (r.ParentId is { } parentId)
            period.MoveTo(parentId, await periods.LoadParentsAsync(p => new CardParent(p.Id, p.ParentId), ct));
        if (period.ParentId != Guid.Empty && (r.ParentId is not null || r.StartDate is not null || r.EndDate is not null))
            (await periods.GetRequiredAsync(period.ParentId, ct)).EnsureContains(period);
    }
}
