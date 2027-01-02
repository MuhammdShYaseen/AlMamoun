using AlMamoun.Contracts.DTOs.Security;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Domain.Common;
using AlMamoun.Kernel.Resources;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AlMamoun.Presentation.Controllers;

/// <summary>تسجيل الدخول. الجلسة في cookie اسمه AlMamoun.Auth.</summary>
[ApiController]
[Route("api/auth")]
public sealed class AuthController(IAuthService service) : ControllerBase
{
    /// <summary>المستخدم الآن، وهل يلزم إنشاء المدير الأول.</summary>
    [HttpGet, AllowAnonymous]
    public Task<SessionResponse> GetSession(CancellationToken ct) => service.GetSessionAsync(ct);

    /// <summary>كلمة مرور المدير الأول، من جهاز السيرفر نفسه، حتى لا يسبق إليها أحد على الشبكة. بعد قاعدة جديدة أو استعادة نسخة من البرنامج القديم.</summary>
    [HttpPost("first-admin"), AllowAnonymous, EnableRateLimiting(Network.LoginLimit)]
    public Task<SignedInUser> CreateFirstAdmin(FirstAdminRequest request, CancellationToken ct) =>
        Network.IsLocal(HttpContext)
            ? service.CreateFirstAdminAsync(request, ct)
            : throw new DomainException("SetupLocal", Messages.SetupLocalOnly);

    [HttpPost("login"), AllowAnonymous, EnableRateLimiting(Network.LoginLimit)]
    public Task<SignedInUser> Login(LoginRequest request, CancellationToken ct) => service.LoginAsync(request, ct);

    [HttpPost("logout"), AllowAnonymous]
    public Task Logout(CancellationToken ct) => service.LogoutAsync(ct);

    /// <summary>تغيير المستخدم كلمة مروره. تنتهي جلساته على الأجهزة الأخرى.</summary>
    [HttpPost("password")]
    public Task ChangePassword(ChangePasswordRequest request, CancellationToken ct) => service.ChangePasswordAsync(request, ct);
}
