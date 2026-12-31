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
    UserCards cards,
    ICurrentUser currentUser)
{
    private PermissionLevels? _current;

    /// <summary>لعملية فُحصت صلاحيتها من قبل وتعمل على ملف آخر، مثل السنة الجديدة: المستخدم قد لا يكون معروفاً فيه.</summary>
    public void Trust() => _current = PermissionLevels.All;

    public async Task<PermissionLevels> LoadAsync(CancellationToken ct) =>
        _current ??= currentUser.UserId == Guid.Empty ? PermissionLevels.All : await LoadAsync(currentUser.UserId, await cards.LoadAsync(ct), ct);

    /// <summary>صلاحيات أي مستخدم أو دور، مع كل أدواره.</summary>
    public async Task<PermissionLevels> LoadAsync(Guid id, UserTree tree, CancellationToken ct)
    {
        if (tree.IsAdmin(id))
            return PermissionLevels.All;
        var owners = tree.AllRolesOf(id).Append(id).ToList();
        var entries = await permissions.Query().Where(p => p.System == UserPermission.MainSystem && owners.Contains(p.UserId))
            .Select(p => new { p.UserId, p.ReportId, p.SubId, p.PermType, p.Permission }).ToListAsync(ct);
        var transfers = await transferTypes.Query().Select(t => new { t.OutTypeId, t.InTypeId }).ToListAsync(ct);
        return PermissionLevels.Of(entries.Select(p => new PermissionEntry((long)p.ReportId, p.SubId, p.PermType, p.Permission, p.UserId == id)),
            await options.IsOnAsync(OptionNames.LowestPermissionWins, ct), transfers.Select(t => (t.OutTypeId, t.InTypeId)));
    }
}
