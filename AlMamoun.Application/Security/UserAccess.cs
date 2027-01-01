using AlMamoun.Domain.Branches;
using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Domain.Security;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Security;

/// <summary>
/// صلاحيات المستخدم الحالي، تُقرأ مرة واحدة لكل طلب. العملية بلا مستخدم لها كل الصلاحيات:
/// ما يعمل في الخلفية، والـ API ما دام الدخول غير مطلوب.
/// </summary>
public sealed class UserAccess(
    IRepository<UserPermission> permissions,
    IRepository<StoreTransferType> transferTypes,
    IRepository<Option> options,
    IRepository<Branch> branches,
    IRepository<User> users,
    UserCards cards,
    ICurrentUser currentUser)
{
    private PermissionLevels? _current;

    /// <summary>لعملية فُحصت صلاحيتها من قبل وتعمل على ملف آخر، مثل السنة الجديدة: المستخدم قد لا يكون معروفاً فيه.</summary>
    public void Trust() => _current = PermissionLevels.All;

    public async Task<PermissionLevels> LoadAsync(CancellationToken ct) =>
        _current ??= currentUser.UserId == Guid.Empty ? PermissionLevels.All : await LoadCurrentAsync(currentUser.UserId, ct);

    private async Task<PermissionLevels> LoadCurrentAsync(Guid userId, CancellationToken ct)
    {
        var levels = await LoadAsync(userId, await cards.LoadAsync(ct), ct);
        if (levels.HasAll)
            return levels;
        var all = await options.IsOnAsync(OptionNames.BranchesAreEnabled, ct) ? await branches.Query().AsNoTracking().ToListAsync(ct) : [];
        int? cardUser = await options.IsOnAsync(OptionNames.CardPermissionsAreEnabled, ct)
            ? await users.Query().Where(u => u.Id == userId).Select(u => u.Number).FirstOrDefaultAsync(ct)
            : null;
        return levels.Limit(all.Count < 2 ? null : new BranchReach(all, levels), cardUser);
    }

    /// <summary>صلاحيات أي مستخدم أو دور، مع كل أدواره.</summary>
    public async Task<PermissionLevels> LoadAsync(Guid id, UserTree tree, CancellationToken ct)
    {
        if (tree.IsAdmin(id))
            return PermissionLevels.All;
        var owners = tree.AllRolesOf(id).Append(id).ToList();
        var entries = await permissions.Query().Where(p => (p.System == UserPermission.MainSystem || p.System == UserPermission.OwnSystem) && owners.Contains(p.UserId))
            .Select(p => new { p.UserId, p.ReportId, p.SubId, p.PermType, p.Permission }).ToListAsync(ct);
        var transfers = await transferTypes.Query().Select(t => new { t.OutTypeId, t.InTypeId }).ToListAsync(ct);
        return PermissionLevels.Of(entries.Select(p => new PermissionEntry((long)p.ReportId, p.SubId, p.PermType, p.Permission, p.UserId == id)),
            await options.IsOnAsync(OptionNames.LowestPermissionWins, ct), transfers.Select(t => (t.OutTypeId, t.InTypeId)));
    }
}
