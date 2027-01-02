using System.Net;
using System.Threading.RateLimiting;
using AlMamoun.Contracts.Common;
using AlMamoun.Kernel.Resources;
using AlMamoun.Presentation.Hosting;

namespace AlMamoun.Presentation.Security;

/// <summary>ما يُسمح به من الشبكة.</summary>
internal static class Network
{
    /// <summary>اسم حدّ محاولات الدخول.</summary>
    public const string LoginLimit = "login";

    /// <summary>هل الطلب من جهاز السيرفر نفسه؟ لا تضع أمام الـ API وسيطاً (proxy) على الجهاز نفسه، فتصير كل الطلبات منه.</summary>
    public static bool IsLocal(HttpContext context) => context.Connection.RemoteIpAddress is { } address && IPAddress.IsLoopback(address);

    /// <summary>كلمة المرور والجلسة لا تمران على الشبكة إلا مشفّرتين، مهما كانت إعدادات المنافذ.</summary>
    public static Task RequireHttpsAsync(HttpContext context, RequestDelegate next)
    {
        context.Response.Headers.XContentTypeOptions = "nosniff";
        return context.Request.IsHttps || IsLocal(context)
            ? next(context)
            : context.WriteErrorAsync(StatusCodes.Status403Forbidden, new ApiError("HttpsRequired", Messages.HttpsRequired));
    }

    public static void AddLoginLimit(this IServiceCollection services, int perMinute) => services.AddRateLimiter(options =>
    {
        options.AddPolicy(LoginLimit, context => RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "", _ => new FixedWindowRateLimiterOptions { PermitLimit = Math.Max(perMinute, 1), Window = TimeSpan.FromMinutes(1) }));
        options.OnRejected = (rejected, _) => new ValueTask(
            rejected.HttpContext.WriteErrorAsync(StatusCodes.Status429TooManyRequests, new ApiError("TooManyLogins", Messages.TooManyLogins)));
    });
}
