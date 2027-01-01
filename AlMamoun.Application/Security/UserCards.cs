using AlMamoun.Domain.Billing.Discounts;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Messaging;
using AlMamoun.Domain.Orders;
using AlMamoun.Domain.Security;

namespace AlMamoun.Application.Security;

/// <summary>
/// ما يشترك فيه المستخدم والدور: الاسم وإسناد الأدوار والحذف، وبقاء مدير يستطيع الدخول.
/// المصدر: triggers الجدولين us000 و rt000. علامة Dirty يقرؤها البرنامج القديم ليعيد حساب الصلاحيات إذا عادت القاعدة إليه.
/// </summary>
public sealed class UserCards(
    IRepository<User> users,
    IRepository<UserRole> links,
    IRepository<UserPermission> permissions,
    IRepository<UserDiscountLimit> limits,
    IRepository<MaterialAccounts> accounts,
    IRepository<CardPermission> cardPermissions,
    IRepository<ReceivedMessage> messages,
    IRepository<MessageView> messageViews,
    IRepository<OrderTypeMessageRecipient> orderRecipients,
    ILoginStore logins)
{
    public async Task<UserTree> LoadAsync(CancellationToken ct) => new(
        await users.Query().Select(u => new UserNode(u.Id, u.Type, u.LoginName, u.Admin)).ToListAsync(ct),
        (await links.Query().Select(l => new { l.UserId, l.RoleId }).ToListAsync(ct)).Select(l => (l.UserId, l.RoleId)));

    public async Task<bool> IsAdminAsync(Guid userId, CancellationToken ct) => userId != Guid.Empty && (await LoadAsync(ct)).IsAdmin(userId);

    public async Task<User> GetAsync(Guid id, int type, CancellationToken ct) =>
        await users.GetRequiredAsync(id, ct) is var user && user.Type == type ? user : throw RepositoryExtensions.NotFound<User>();

    public async Task<User> AddAsync(string? name, int type, CancellationToken ct)
    {
        await EnsureNameIsFreeAsync(name, Guid.Empty, ct);
        var user = new User(name?.Trim() ?? "");
        user.Update(number: await users.Query().NextNumberAsync(u => u.Number, ct), type: type, isDirty: true);
        await users.AddAsync(user, ct);
        return user;
    }

    /// <summary>الاسم والإدارة والأدوار، ثم علامة إعادة الحساب على كل من يتأثر. القيمة null تُبقي الحالية.</summary>
    public async Task ApplyAsync(User user, string? name, bool? isAdmin, IReadOnlyList<Guid>? roleIds, UserTree tree, CancellationToken ct)
    {
        await EnsureNameIsFreeAsync(name, user.Id, ct);
        user.Update(loginName: name?.Trim(), admin: isAdmin);
        await ChangeAsync(tree, () =>
        {
            tree.Set(new UserNode(user.Id, user.Type, user.LoginName, user.Admin));
            if (roleIds is not null)
                tree.SetRoles(user.Id, roleIds);
        }, ct);
        if (roleIds is not null)
            await SetRolesAsync(user, roleIds, tree, ct);
        await MarkChangedAsync(user, tree, ct);
    }

    /// <summary>علامة إعادة الحساب على المستخدم، أو على كل من تحت الدور.</summary>
    public async Task MarkChangedAsync(User user, UserTree tree, CancellationToken ct)
    {
        user.Update(isDirty: true);
        if (user.Type != User.RoleType)
            return;
        var under = tree.AllUnder(user.Id).ToList();
        foreach (var child in await users.Query().Where(u => under.Contains(u.Id)).ToListAsync(ct))
            child.Update(isDirty: true);
    }

    private async Task SetRolesAsync(User user, IReadOnlyList<Guid> roleIds, UserTree tree, CancellationToken ct)
    {
        var wanted = roleIds.ToHashSet();
        if (wanted.Any(id => tree.Find(id)?.Type != User.RoleType))
            throw RepositoryExtensions.NotFound<User>();
        if (tree.AllRolesOf(user.Id).Contains(user.Id))
            throw new DomainException("MamE0120", Messages.RoleCycle, user.LoginName);
        var current = await links.Query().Where(l => l.UserId == user.Id).ToListAsync(ct);
        links.RemoveRange(current.Where(l => !wanted.Contains(l.RoleId)));
        await links.AddRangeAsync(wanted.Except(current.Select(l => l.RoleId)).Select(id => new UserRole(id, user.Id)), ct);
    }

    public async Task RemoveAsync(User user, CancellationToken ct)
    {
        var tree = await LoadAsync(ct);
        user.EnsureCanDelete(tree.ChildrenOf(user.Id).Any());
        await ChangeAsync(tree, () => tree.Remove(user.Id), ct);
        links.RemoveRange(await links.Query().Where(l => l.UserId == user.Id).ToListAsync(ct));
        permissions.RemoveRange(await permissions.Query().Where(p => p.UserId == user.Id).ToListAsync(ct));
        limits.RemoveRange(await limits.Query().Where(l => l.UserId == user.Id).ToListAsync(ct));
        accounts.RemoveRange(await accounts.Query().Where(a => a.ObjectId == user.Id).ToListAsync(ct));
        messages.RemoveRange(await messages.Query().Where(m => m.ReceiverId == user.Id).ToListAsync(ct));
        messageViews.RemoveRange(await messageViews.Query().Where(v => v.UserId == user.Id).ToListAsync(ct));
        orderRecipients.RemoveRange(await orderRecipients.Query().Where(r => r.ReceiverId == user.Id).ToListAsync(ct));
        // رقمه قد يأخذه مستخدم جديد، فلا يجوز أن يرث بطاقاته
        foreach (var row in await cardPermissions.Query().ToListAsync(ct))
            row.Set(user.Number, false);
        users.Remove(user);
    }

    /// <summary>ينفّذ التغيير على الشجرة، ويرفضه إذا لم يبقَ بعده مدير يستطيع الدخول.</summary>
    /// <param name="stoppedId">مستخدم سيُوقف مع هذا التغيير.</param>
    public async Task ChangeAsync(UserTree tree, Action change, CancellationToken ct, Guid stoppedId = default)
    {
        var active = await logins.Query().Where(l => l.IsActive).Select(l => l.Id).ToListAsync(ct);
        var hadAdmin = tree.Admins.Any(a => active.Contains(a.Id));
        change();
        if (hadAdmin && !tree.Admins.Any(a => a.Id != stoppedId && active.Contains(a.Id)))
            throw new DomainException("LastAdmin", Messages.LastAdmin);
    }

    private async Task EnsureNameIsFreeAsync(string? name, Guid ownId, CancellationToken ct)
    {
        var wanted = name?.Trim();
        if (!string.IsNullOrEmpty(wanted) && await users.Query().AnyAsync(u => u.LoginName == wanted && u.Id != ownId, ct))
            throw new DomainException("CodeUsed", Messages.UserNameTaken, wanted);
    }
}
