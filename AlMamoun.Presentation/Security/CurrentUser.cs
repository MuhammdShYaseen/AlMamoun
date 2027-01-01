using System.Net;
using System.Security.Claims;
using AlMamoun.Application.Common;

namespace AlMamoun.Presentation.Security;

/// <summary>المستخدم من الـ cookie. ما يعمل في الخلفية، ومن لم يسجّل الدخول، بلا مستخدم.</summary>
public sealed class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public Guid UserId =>
        accessor.HttpContext?.User is { Identity.IsAuthenticated: true } user
        && Guid.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : Guid.Empty;

    public string Computer =>
        accessor.HttpContext?.Connection.RemoteIpAddress is { } address && !IPAddress.IsLoopback(address) ? address.ToString() : Environment.MachineName;
}
