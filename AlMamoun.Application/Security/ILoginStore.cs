using AlMamoun.Domain.Security;

namespace AlMamoun.Application.Security;

/// <summary>كلمات مرور المستخدمين. تنفذها طبقة الـ Infrastructure.</summary>
public interface ILoginStore
{
    IQueryable<UserLogin> Query();
    void Add(UserLogin login);
    void Remove(UserLogin login);
    Task SaveAsync(CancellationToken ct);
}

/// <summary>بصمة كلمة المرور. لا يمكن الرجوع منها إلى الكلمة.</summary>
public interface IPasswordHash
{
    string Create(string password);

    /// <returns>IsOutdated: صحيحة، لكن بصمتها بطريقة أقدم.</returns>
    (bool IsValid, bool IsOutdated) Check(string hash, string password);
}

/// <summary>جلسة المستخدم. تنفذها طبقة الـ API بـ cookie.</summary>
public interface ILoginSession
{
    Task StartAsync(UserLogin login, string userName, bool isPersistent);
    Task EndAsync();
}
