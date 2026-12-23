using AlMamoun.Application.Common;

namespace AlMamoun.Presentation.Security;

/// <summary>لا يوجد تسجيل دخول بعد، فتُسجّل العمليات دون مستخدم.</summary>
public sealed class CurrentUser : ICurrentUser
{
    public Guid UserId => Guid.Empty;
}
