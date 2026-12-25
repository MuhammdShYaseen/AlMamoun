using AlMamoun.Contracts.DTOs.Branches;
using AlMamoun.Domain.Branches;
using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Application.Branches;

/// <summary>أقسام البيع. المصدر: prcGetItemSalesman و POSGetItemsPrinterID.</summary>
public sealed class DepartmentService(
    IRepository<Department> departments,
    IRepository<DepartmentGroup> departmentGroups,
    IRepository<MaterialGroup> materialGroups,
    BranchAccess branches,
    IUsageChecker usage,
    IUnitOfWork unitOfWork) : IDepartmentService
{
    public async Task<IReadOnlyList<DepartmentResponse>> GetAllAsync(Guid? branchId = null, CancellationToken ct = default) =>
        await departments.Query().AsNoTracking().Where(d => branchId == null || d.BranchId == branchId).OrderBy(d => d.Code)
            .Select(d => new DepartmentResponse(d.Id, d.Number, d.Code, d.Name, d.LatinName, d.ParentId, d.BranchId, d.PrinterId, d.Notes))
            .ToListAsync(ct);

    public async Task<DepartmentDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var d = await departments.GetRequiredAsync(id, ct);
        var groups = await (
            from i in departmentGroups.Query().AsNoTracking()
            join g in materialGroups.Query() on i.GroupId equals g.Id
            where i.ParentId == id
            orderby i.Number
            select new { g.Id, g.Code, g.Name, g.LatinName }).ToListAsync(ct);
        return new DepartmentDetails(d.Id, d.Number, d.Code, d.Name, d.LatinName, d.ParentId, d.BranchId, d.PrinterId, d.Notes, d.Security,
            groups.ConvertAll(g => new DepartmentGroupResponse(g.Id, g.Code, LocalName.Of(g.Name, g.LatinName))));
    }

    public Task<Guid> CreateAsync(DepartmentRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await departments.EnsureCodeIsFreeAsync(request.Code, Guid.Empty, ct);
            var department = new Department(request.Code ?? "", request.Name ?? "");
            department.Update(number: await departments.Query().NextNumberAsync(d => d.Number, ct), security: 1);
            Apply(department, request, await branches.ResolveAsync(request.BranchId, Guid.Empty, ct));
            if (request.ParentId is { } parentId)
                await MoveAsync(department, parentId, ct);
            await departments.AddAsync(department, ct);
            await SetGroupsAsync(department.Id, request.MaterialGroupIds, ct);
            return department.Id;
        }, ct);

    public Task UpdateAsync(Guid id, DepartmentRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await departments.EnsureCodeIsFreeAsync(request.Code, id, ct);
            await branches.EnsureUsableAsync(request.BranchId, ct);
            Apply(await departments.GetRequiredAsync(id, ct), request, request.BranchId);
            await SetGroupsAsync(id, request.MaterialGroupIds, ct);
            return true;
        }, ct);

    public Task MoveAsync(Guid id, Guid newParentId, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await MoveAsync(await departments.GetRequiredAsync(id, ct), newParentId, ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var department = await departments.GetRequiredAsync(id, ct);
            if (await departments.Query().AnyAsync(d => d.ParentId == id, ct))
                throw new DomainException("InUse", Messages.CardInUse, department);
            await usage.EnsureNotUsedAsync(department, ct);
            await SetGroupsAsync(id, [], ct);
            departments.Remove(department);
            return true;
        }, ct);

    private async Task MoveAsync(Department department, Guid newParentId, CancellationToken ct) =>
        department.MoveTo(newParentId, await departments.LoadParentsAsync(d => new CardParent(d.Id, d.ParentId), ct));

    /// <param name="requested">null تُبقي المجموعات الحالية.</param>
    private async Task SetGroupsAsync(Guid departmentId, IReadOnlyList<Guid>? requested, CancellationToken ct)
    {
        if (requested is null)
            return;
        var wanted = requested.Distinct().ToList();
        // قسم المادة يُعرف من مجموعتها المباشرة، والمجموعة التجميعية ليست مجموعة مباشرة لأي مادة
        foreach (var group in (await materialGroups.LoadRequiredAsync(wanted, ct)).Values)
            group.EnsureHoldsCards();
        departmentGroups.RemoveRange(await departmentGroups.Query().Where(g => g.ParentId == departmentId).ToListAsync(ct));
        await departmentGroups.AddRangeAsync(wanted.Select((groupId, i) => new DepartmentGroup(departmentId, groupId, i + 1)), ct);
    }

    private static void Apply(Department department, DepartmentRequest r, Guid? branchId) =>
        department.Update(code: r.Code, name: r.Name, latinName: r.LatinName, security: r.Security, notes: r.Notes, branchId: branchId,
            printerId: r.PrinterId);
}
