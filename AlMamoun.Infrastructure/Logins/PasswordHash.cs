using AlMamoun.Application.Security;
using Microsoft.AspNetCore.Identity;

namespace AlMamoun.Infrastructure.Logins;

/// <summary>PBKDF2 من ASP.NET Core Identity، بملح مختلف لكل بصمة.</summary>
public sealed class PasswordHash : IPasswordHash
{
    private static readonly PasswordHasher<object> Hasher = new();
    private static readonly object Nobody = new();

    public string Create(string password) => Hasher.HashPassword(Nobody, password);

    public (bool IsValid, bool IsOutdated) Check(string hash, string password)
    {
        var result = Hasher.VerifyHashedPassword(Nobody, hash, password);
        return (result != PasswordVerificationResult.Failed, result == PasswordVerificationResult.SuccessRehashNeeded);
    }
}
