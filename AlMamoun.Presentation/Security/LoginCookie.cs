using System.Security.Claims;
using AlMamoun.Application.Security;
using AlMamoun.Contracts.Common;
using AlMamoun.Domain.Security;
using AlMamoun.Kernel.Resources;
using AlMamoun.Presentation.Hosting;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Presentation.Security;

/// <summary>جلسة الدخول في cookie مشفّر لا يقرؤه JavaScript. يُفحص الحساب مع كل طلب، فالإيقاف وتغيير كلمة المرور يعملان فوراً.</summary>
public sealed class LoginCookie(IHttpContextAccessor accessor) : ILoginSession
{
    private const string Stamp = "stamp";
    private const string Scheme = CookieAuthenticationDefaults.AuthenticationScheme;

    private HttpContext Context => accessor.HttpContext ?? throw new InvalidOperationException("There is no HTTP request.");

    public Task StartAsync(UserLogin login, string userName, bool isPersistent) => Context.SignInAsync(Scheme, new ClaimsPrincipal(new ClaimsIdentity(
    [
        new Claim(ClaimTypes.NameIdentifier, login.Id.ToString()), new Claim(ClaimTypes.Name, userName),
        new Claim(Stamp, login.SecurityStamp.ToString())
    ], Scheme)), new AuthenticationProperties { IsPersistent = isPersistent });

    public Task EndAsync() => Context.SignOutAsync(Scheme);

    internal static void Register(IServiceCollection services, AuthOptions auth)
    {
        if (auth.KeysFolder.Length > 0 && OperatingSystem.IsWindows())
            // بمفتاح الجهاز لا الحساب، فالمجلد نفسه يجب ألا يقرأه إلا حساب الخدمة. انظر Install-Service.ps1
            services.AddDataProtection().SetApplicationName("AlMamoun").PersistKeysToFileSystem(new DirectoryInfo(auth.KeysFolder)).ProtectKeysWithDpapi(protectToLocalMachine: true);
        services.AddHttpContextAccessor();
        services.AddScoped<ILoginSession, LoginCookie>();
        services.AddAuthentication(Scheme).AddCookie(Scheme, options =>
        {
            options.Cookie.Name = "AlMamoun.Auth";
            options.Cookie.HttpOnly = true;
            options.Cookie.SameSite = SameSiteMode.Strict;
            options.ExpireTimeSpan = TimeSpan.FromHours(8);
            options.SlidingExpiration = true;
            options.Events.OnValidatePrincipal = ValidateAsync;
            // الـ API يرد بخطأ، ولا يحوّل إلى صفحة دخول
            options.Events.OnRedirectToLogin = c => c.HttpContext.WriteErrorAsync(StatusCodes.Status401Unauthorized, new ApiError("LoginRequired", Messages.LoginRequired));
            options.Events.OnRedirectToAccessDenied = c => c.HttpContext.WriteErrorAsync(StatusCodes.Status403Forbidden, new ApiError("LoginForbidden", Messages.LoginForbidden));
        });
        services.AddScoped<IAuthorizationHandler, AdminHandler>();
        var authorization = services.AddAuthorizationBuilder()
            .AddPolicy(AdminOnlyAttribute.PolicyName, policy => policy.RequireAuthenticatedUser().AddRequirements(new AdminRequirement()));
        if (auth.Required)
            authorization.SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
    }

    private static async Task ValidateAsync(CookieValidatePrincipalContext context)
    {
        var logins = context.HttpContext.RequestServices.GetRequiredService<ILoginStore>();
        if (Guid.TryParse(context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
            && Guid.TryParse(context.Principal.FindFirstValue(Stamp), out var stamp)
            && await logins.Query().AnyAsync(l => l.Id == id && l.SecurityStamp == stamp && l.IsActive, context.HttpContext.RequestAborted))
            return;
        context.RejectPrincipal();
        await context.HttpContext.SignOutAsync(Scheme);
    }
}
