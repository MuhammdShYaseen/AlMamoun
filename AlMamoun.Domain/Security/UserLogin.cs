namespace AlMamoun.Domain.Security;

/// <summary>
/// كلمة مرور المستخدم في برنامجنا. المستخدم نفسه في us000، ومعرّف هذا السجل هو معرّفه.
/// الجدول UserLogins في القاعدة نفسها وليس من جداول البرنامج القديم، وكلمة المرور القديمة في us000 لا تُقرأ ولا تتغير.
/// </summary>
public class UserLogin : Entity
{
    public const int MinPasswordLength = 8;
    public const int LockMinutes = 15;
    private const int AllowedFailures = 5;

    public string PasswordHash { get; private set; } = string.Empty;
    /// <summary>يتغير مع كلمة المرور، فتنتهي كل الجلسات المفتوحة.</summary>
    public Guid SecurityStamp { get; private set; } = Guid.NewGuid();
    public bool IsActive { get; private set; } = true;
    public int FailedAttempts { get; private set; }
    public DateTime? LockedUntil { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? LastLoginAt { get; private set; }

    private UserLogin() { }

    /// <param name="userId">المستخدم في us000.</param>
    public UserLogin(Guid userId, DateTime now)
    {
        UseId(userId);
        CreatedAt = now;
    }

    /// <summary>تُفحص قبل تشفيرها، لأن الدومين لا يحفظ إلا البصمة.</summary>
    public static void EnsureAcceptable(string password, string userName)
    {
        Ensure(password.Length >= MinPasswordLength, "Password", Messages.PasswordTooShort, MinPasswordLength);
        Ensure(!password.Equals(userName, StringComparison.OrdinalIgnoreCase), "Password", Messages.PasswordIsUserName);
    }

    public void SetPassword(string hash)
    {
        PasswordHash = NotBlank(hash, PasswordHash);
        SecurityStamp = Guid.NewGuid();
        (FailedAttempts, LockedUntil) = (0, null);
    }

    /// <summary>ينهي جلساته فوراً، وتبقى كلمة مروره.</summary>
    public void Stop() => (IsActive, SecurityStamp) = (false, Guid.NewGuid());

    /// <summary>يعيد المستخدم الموقوف، ويفتح المقفل بسبب المحاولات الخاطئة.</summary>
    public void Resume() => (IsActive, FailedAttempts, LockedUntil) = (true, 0, null);

    /// <summary>البصمة نفسها بطريقة أحدث: الجلسات تبقى.</summary>
    public void UpgradeHash(string hash) => PasswordHash = NotBlank(hash, PasswordHash);

    public void EnsureNotLocked(DateTime now) => Ensure(LockedUntil is not { } until || until <= now, "LoginLocked", Messages.LoginLocked,
        LockedUntil is { } end ? (int)Math.Ceiling((end - now).TotalMinutes) : 0);

    public void RecordFailure(DateTime now)
    {
        if (++FailedAttempts < AllowedFailures)
            return;
        (FailedAttempts, LockedUntil) = (0, now.AddMinutes(LockMinutes));
    }

    public void RecordLogin(DateTime now) => (FailedAttempts, LockedUntil, LastLoginAt) = (0, null, now);
}
