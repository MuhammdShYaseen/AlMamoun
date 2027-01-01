using AlMamoun.Contracts.DTOs.Security;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Billing.Discounts;
using AlMamoun.Domain.Messaging;
using AlMamoun.Domain.Printing;
using AlMamoun.Domain.Security;
using AlMamoun.Domain.Settings;
using AlMamoun.Domain.Settings.Customization;

namespace AlMamoun.Application.Security;

/// <summary>
/// المستخدمون. المصدر: prcGetAllUsers و prcUsersSorting و repGetUsersList و prcGetUserGroups و prcCopyUsersPermession و trg_us000_delete.
/// كلمة المرور والإيقاف في ILoginStore، فتُحفظ بعد المستخدم لا معه.
/// </summary>
public sealed class UserService(
    IRepository<User> users,
    IRepository<UserPermission> permissions,
    IRepository<UserDiscountLimit> limits,
    IRepository<FavoriteAccount> favorites,
    UserCards cards,
    ILoginStore logins,
    IPasswordHash passwords,
    ICurrentUser currentUser,
    IUsageChecker usage,
    IUnitOfWork unitOfWork) : IUserService
{
    /// <summary>ما يخص المستخدم وحده فلا يمنع حذفه: يُحذف معه، أو إعدادات عرض، أو سجل دخوله.</summary>
    private static readonly Type[] Personal =
    [
        typeof(UserRole), typeof(UserPermission), typeof(UserDiscountLimit), typeof(FavoriteAccount), typeof(Option), typeof(UserOption),
        typeof(DesktopSchedule), typeof(ReportLayout), typeof(ReportState), typeof(OrderAlertSettings), typeof(UserLog), typeof(MessageLog), typeof(MessageView),
        typeof(PrintStyle), typeof(BillPrintOption), typeof(BillLayout)
    ];

    public async Task<IReadOnlyList<UserResponse>> GetAllAsync(UserFilter filter, CancellationToken ct = default)
    {
        var tree = await cards.LoadAsync(ct);
        var passwordOf = await logins.Query().AsNoTracking().ToDictionaryAsync(l => l.Id, ct);
        var all = await users.Query().AsNoTracking().Where(u => u.Type == User.UserType).OrderBy(u => u.Number).ThenBy(u => u.LoginName).ToListAsync(ct);
        return [.. all
            .Where(u => filter.RoleId is not { } roleId || tree.AllRolesOf(u.Id).Contains(roleId))
            .Where(u => !filter.WithoutRole || (!tree.IsAdmin(u.Id) && !tree.DirectRolesOf(u.Id).Any()))
            .Where(u => !filter.WithoutPassword || !passwordOf.ContainsKey(u.Id))
            .Select(u => ToResponse(u, tree, passwordOf.GetValueOrDefault(u.Id)))];
    }

    public async Task<UserDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var u = await cards.GetAsync(id, User.UserType, ct);
        var tree = await cards.LoadAsync(ct);
        return new UserDetails(ToResponse(u, tree, await FindLoginAsync(id, ct)), u.Admin,
            [.. tree.AllRolesOf(id).Select(r => tree.Find(r)!).OrderBy(r => r.Name).Select(ToName)],
            u.FirstName, u.LastName, u.Email, u.WebSite, u.Organization, u.Department, u.Responsibility, u.Address, u.Phone1, u.Phone2);
    }

    public Task<Guid> CreateAsync(UserRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var tree = await cards.LoadAsync(ct);
            var user = await cards.AddAsync(request.UserName, User.UserType, ct);
            await ApplyAsync(user, request, tree, ct);
            return user.Id;
        }, ct);

    public Task UpdateAsync(Guid id, UserRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await ApplyAsync(await cards.GetAsync(id, User.UserType, ct), request, await cards.LoadAsync(ct), ct);
            return true;
        }, ct);

    private Task ApplyAsync(User user, UserRequest r, UserTree tree, CancellationToken ct)
    {
        user.Update(firstName: r.FirstName, lastName: r.LastName, email: r.Email, webSite: r.WebSite, organization: r.Organization,
            department: r.Department, responsibility: r.Responsibility, address: r.Address, phone1: r.Phone1, phone2: r.Phone2);
        return cards.ApplyAsync(user, r.UserName, r.IsAdmin, r.RoleIds, tree, ct);
    }

    public async Task SetPasswordAsync(Guid id, SetPasswordRequest request, CancellationToken ct = default)
    {
        var user = await cards.GetAsync(id, User.UserType, ct);
        UserLogin.EnsureAcceptable(request.NewPassword, user.LoginName);
        var login = await FindLoginAsync(id, ct);
        if (login is null)
            logins.Add(login = new UserLogin(id, DateTime.Now));
        login.SetPassword(passwords.Create(request.NewPassword));
        await logins.SaveAsync(ct);
    }

    public async Task StopAsync(Guid id, CancellationToken ct = default)
    {
        EnsureNotCurrent(id);
        var login = await GetLoginAsync(id, ct);
        await cards.ChangeAsync(await cards.LoadAsync(ct), () => { }, ct, stoppedId: id);
        login.Stop();
        await logins.SaveAsync(ct);
    }

    public async Task ResumeAsync(Guid id, CancellationToken ct = default)
    {
        (await GetLoginAsync(id, ct)).Resume();
        await logins.SaveAsync(ct);
    }

    public Task CopyAsync(Guid id, CopyUserRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var user = await cards.GetAsync(id, User.UserType, ct);
            var source = await cards.GetAsync(request.SourceUserId, User.UserType, ct);
            // النسخ من المستخدم نفسه لا يغيّر شيئاً، ولا يجوز أن يحذف ما ينسخ منه
            if (source.Id == id)
                return false;
            if (request.Permissions)
            {
                var tree = await cards.LoadAsync(ct);
                await cards.ApplyAsync(user, null, null, [.. tree.DirectRolesOf(source.Id).Select(r => r.Id)], tree, ct);
                permissions.RemoveRange(await permissions.Query().Where(p => p.UserId == id).ToListAsync(ct));
                await permissions.AddRangeAsync((await permissions.Query().AsNoTracking().Where(p => p.UserId == source.Id).ToListAsync(ct)).Select(p =>
                {
                    var copy = new UserPermission(id);
                    copy.Update(p.ReportId, p.SubId, p.System, p.PermType, p.Permission);
                    return copy;
                }), ct);
            }
            if (request.Limits)
            {
                user.Update(maxDiscount: source.MaxDiscount, minPrice: source.MinPrice, isDirty: true);
                limits.RemoveRange(await limits.Query().Where(l => l.UserId == id).ToListAsync(ct));
                await limits.AddRangeAsync((await limits.Query().AsNoTracking().Where(l => l.UserId == source.Id).ToListAsync(ct)).Select(l =>
                {
                    var copy = new UserDiscountLimit(id, l.BillTypeId);
                    copy.Update(l.Discount, l.MinPrice);
                    return copy;
                }), ct);
            }
            if (request.FavoriteAccounts)
            {
                favorites.RemoveRange(await favorites.Query().Where(f => f.UserId == id).ToListAsync(ct));
                await favorites.AddRangeAsync((await favorites.Query().AsNoTracking().Where(f => f.UserId == source.Id).ToListAsync(ct))
                    .Where(f => f.AccountId != Guid.Empty || f.CostCenterId != Guid.Empty).Select(f =>
                    {
                        var copy = new FavoriteAccount(f.AccountId, id, f.CostCenterId);
                        copy.Update(number: f.Number);
                        return copy;
                    }), ct);
            }
            return true;
        }, ct);

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        EnsureNotCurrent(id);
        await unitOfWork.ExecuteAsync(async () =>
        {
            var user = await cards.GetAsync(id, User.UserType, ct);
            if (await usage.IsUsedAsync<User>(id, ct, Personal))
                throw new DomainException("InUse", Messages.UserInUse, user.LoginName);
            await cards.RemoveAsync(user, ct);
            favorites.RemoveRange(await favorites.Query().Where(f => f.UserId == id).ToListAsync(ct));
            return true;
        }, ct);
        if (await FindLoginAsync(id, ct) is { } login)
        {
            logins.Remove(login);
            await logins.SaveAsync(ct);
        }
    }

    private void EnsureNotCurrent(Guid id)
    {
        if (id == currentUser.UserId)
            throw new DomainException("UserIsYou", Messages.UserIsYou);
    }

    private Task<UserLogin?> FindLoginAsync(Guid id, CancellationToken ct) => logins.Query().FirstOrDefaultAsync(l => l.Id == id, ct);

    private async Task<UserLogin> GetLoginAsync(Guid id, CancellationToken ct)
    {
        var user = await cards.GetAsync(id, User.UserType, ct);
        return await FindLoginAsync(id, ct) ?? throw new DomainException("NoPassword", Messages.UserHasNoPassword, user.LoginName);
    }

    private static RoleName ToName(UserNode node) => new(node.Id, node.Name);

    private static UserResponse ToResponse(User u, UserTree tree, UserLogin? login) => new(
        u.Id, u.Number, u.LoginName, u.DisplayName, tree.IsAdmin(u.Id), [.. tree.DirectRolesOf(u.Id).Select(ToName)],
        login is not null, login is { IsActive: false }, login?.LockedUntil > DateTime.Now ? login.LockedUntil : null, login?.LastLoginAt);
}
