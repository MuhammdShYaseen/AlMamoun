using AlMamoun.Contracts.DTOs.Security;
using AlMamoun.Domain.Security;

namespace AlMamoun.Application.Security;

/// <summary>الأدوار. المصدر: repUsersTree و prcGetRoleChildRoles و trg_rt000_CheckConstraints و trg_us000_delete.</summary>
public sealed class RoleService(IRepository<User> users, UserCards cards, IUnitOfWork unitOfWork) : IRoleService
{
    public async Task<IReadOnlyList<RoleResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var tree = await cards.LoadAsync(ct);
        return [.. (await users.Query().AsNoTracking().Where(u => u.Type == User.RoleType).OrderBy(u => u.LoginName).ToListAsync(ct))
            .Select(r => ToResponse(r, tree))];
    }

    public async Task<RoleDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var role = await cards.GetAsync(id, User.RoleType, ct);
        var tree = await cards.LoadAsync(ct);
        var children = tree.ChildrenOf(id).ToLookup(c => c.Type, c => new RoleName(c.Id, c.Name));
        return new RoleDetails(ToResponse(role, tree), [.. children[User.UserType]], [.. children[User.RoleType]]);
    }

    public Task<Guid> CreateAsync(RoleRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var tree = await cards.LoadAsync(ct);
            var role = await cards.AddAsync(request.Name, User.RoleType, ct);
            await cards.ApplyAsync(role, null, request.IsAdmin, request.RoleIds, tree, ct);
            return role.Id;
        }, ct);

    public Task UpdateAsync(Guid id, RoleRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await cards.ApplyAsync(await cards.GetAsync(id, User.RoleType, ct), request.Name, request.IsAdmin, request.RoleIds, await cards.LoadAsync(ct), ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await cards.RemoveAsync(await cards.GetAsync(id, User.RoleType, ct), ct);
            return true;
        }, ct);

    private static RoleResponse ToResponse(User r, UserTree tree) => new(
        r.Id, r.Number, r.LoginName, tree.IsAdmin(r.Id), [.. tree.DirectRolesOf(r.Id).Select(p => new RoleName(p.Id, p.Name))],
        tree.ChildrenOf(r.Id).Count(c => c.Type == User.UserType));
}
