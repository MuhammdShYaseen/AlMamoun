using System.Security.Claims;
using AlMamoun.Application.Common;

namespace AlMamoun.Presentation.Security;

/// <summary>المستخدم المربوط بمفتاح الدخول.</summary>
public sealed class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public Guid UserId =>
        Guid.TryParse(accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : Guid.Empty;
}
