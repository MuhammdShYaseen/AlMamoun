using AlMamoun.Contracts.DTOs.Security;
using AlMamoun.Domain.Security;

namespace AlMamoun.Application.Security;

/// <summary>تسجيل الدخول والخروج وكلمة المرور. المستخدمون من us000، وكلمات مرورهم من ILoginStore.</summary>
public sealed class AuthService(
    IRepository<User> users,
    UserCards cards,
    IUnitOfWork unitOfWork,
    ILoginStore logins,
    IPasswordHash passwords,
    ILoginSession session,
    ICurrentUser currentUser,
    OperationLog log) : IAuthService
{
    /// <summary>بصمة لا تطابق شيئاً: الاسم غير الموجود يأخذ وقت الموجود نفسه، فلا يُعرف من سرعة الرد.</summary>
    private static string? _unknown;

    public async Task<SessionResponse> GetSessionAsync(CancellationToken ct = default) =>
        new(!await HasAdminLoginAsync(ct), await FindCurrentAsync(ct) is { } current ? await ToResponseAsync(current.User, ct) : null);

    public async Task<SignedInUser> CreateFirstAdminAsync(FirstAdminRequest request, CancellationToken ct = default)
    {
        if (await HasAdminLoginAsync(ct))
            throw new DomainException("SetupDone", Messages.SetupDone);
        var tree = await cards.LoadAsync(ct);
        var name = request.UserName.Trim();
        UserLogin.EnsureAcceptable(request.Password, name);
        var user = await FindUserAsync(name, ct);
        if (user is null || !tree.IsAdmin(user.Id))
        {
            var admins = tree.Admins.Select(u => u.Name).Order().ToList();
            if (user is not null || admins.Count > 0)
                throw new DomainException("SetupNotAdmin", Messages.SetupNotAdmin, name, admins.Count > 0 ? string.Join("، ", admins) : "-");
            user = await AddAdminAsync(name, ct);
        }

        var now = DateTime.Now;
        // مستخدم كان مديراً دون كلمة مرور، أو أُعطي الإدارة وله كلمة مرور من قبل
        var login = await logins.Query().FirstOrDefaultAsync(l => l.Id == user.Id, ct);
        if (login is null)
            logins.Add(login = new UserLogin(user.Id, now));
        login.SetPassword(passwords.Create(request.Password));
        login.RecordLogin(now);
        await logins.SaveAsync(ct);
        await session.StartAsync(login, user.LoginName, isPersistent: false);
        await RecordAsync(UserLogEvent.Login, user.Id, user.LoginName, ct);
        return await ToResponseAsync(user, ct);
    }

    public async Task<SignedInUser> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var now = DateTime.Now;
        var user = await FindUserAsync(request.UserName.Trim(), ct);
        var login = user is null ? null : await logins.Query().FirstOrDefaultAsync(l => l.Id == user.Id && l.IsActive, ct);
        if (user is null || login is null)
        {
            passwords.Check(_unknown ??= passwords.Create(Guid.NewGuid().ToString()), request.Password);
            throw Failed();
        }

        login.EnsureNotLocked(now);
        var (isValid, isOutdated) = passwords.Check(login.PasswordHash, request.Password);
        if (!isValid)
        {
            login.RecordFailure(now);
            await logins.SaveAsync(ct);
            throw Failed();
        }
        if (isOutdated)
            login.UpgradeHash(passwords.Create(request.Password));
        login.RecordLogin(now);
        await logins.SaveAsync(ct);
        await session.StartAsync(login, user.LoginName, request.StaySignedIn);
        await RecordAsync(UserLogEvent.Login, user.Id, user.LoginName, ct);
        return await ToResponseAsync(user, ct);
    }

    public async Task LogoutAsync(CancellationToken ct = default)
    {
        var current = await FindCurrentAsync(ct);
        await session.EndAsync();
        if (current is { User: var user })
            await RecordAsync(UserLogEvent.Logout, user.Id, user.LoginName, ct);
    }

    private async Task RecordAsync(UserLogEvent happened, Guid userId, string name, CancellationToken ct)
    {
        if (!await log.IsOnAsync(ct))
            return;
        try
        {
            await unitOfWork.ExecuteAsync(async () =>
            {
                await log.RecordScreenAsync(UserLog.SessionScreen, happened, userId, name, ct, userId);
                return true;
            }, ct);
        }
        catch (DomainException)
        {
            // القاعدة مشغولة أو غير مجهزة للكتابة: الدخول نفسه تمّ
        }
    }

    public async Task ChangePasswordAsync(ChangePasswordRequest request, CancellationToken ct = default)
    {
        var (user, login) = await FindCurrentAsync(ct) ?? throw new DomainException("LoginRequired", Messages.LoginRequired);
        var now = DateTime.Now;
        // جهاز تُرك مفتوحاً لا يصلح لتخمين كلمة المرور
        login.EnsureNotLocked(now);
        if (!passwords.Check(login.PasswordHash, request.CurrentPassword).IsValid)
        {
            login.RecordFailure(now);
            await logins.SaveAsync(ct);
            throw new DomainException("PasswordWrong", Messages.PasswordWrong);
        }
        UserLogin.EnsureAcceptable(request.NewPassword, user.LoginName);
        login.SetPassword(passwords.Create(request.NewPassword));
        await logins.SaveAsync(ct);
        await session.StartAsync(login, user.LoginName, isPersistent: false);
        await RecordAsync(UserLogEvent.PasswordChange, user.Id, user.LoginName, ct);
    }

    private static DomainException Failed() => new("LoginFailed", Messages.LoginFailed);

    private async Task<bool> HasAdminLoginAsync(CancellationToken ct)
    {
        var admins = (await cards.LoadAsync(ct)).Admins.Select(u => u.Id).ToList();
        return admins.Count > 0 && await logins.Query().AnyAsync(l => admins.Contains(l.Id), ct);
    }

    private Task<User?> FindUserAsync(string name, CancellationToken ct) =>
        users.Query().AsNoTracking().Where(u => u.Type == User.UserType && u.LoginName == name).OrderBy(u => u.Number).FirstOrDefaultAsync(ct);

    private Task<User> AddAdminAsync(string name, CancellationToken ct) => unitOfWork.ExecuteAsync(async () =>
    {
        var user = await cards.AddAsync(name, User.UserType, ct);
        user.Update(admin: true);
        return user;
    }, ct);

    private async Task<(User User, UserLogin Login)?> FindCurrentAsync(CancellationToken ct)
    {
        var id = currentUser.UserId;
        return id != Guid.Empty
            && await logins.Query().FirstOrDefaultAsync(l => l.Id == id && l.IsActive, ct) is { } login
            && await users.Query().AsNoTracking().FirstOrDefaultAsync(u => u.Id == id && u.Type == User.UserType, ct) is { } user
                ? (user, login)
                : null;
    }

    private async Task<SignedInUser> ToResponseAsync(User user, CancellationToken ct) =>
        new(user.Id, user.LoginName, user.DisplayName, await cards.IsAdminAsync(user.Id, ct));
}
