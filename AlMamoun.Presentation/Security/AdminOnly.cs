using AlMamoun.Application.Common;
using AlMamoun.Application.Security;
using Microsoft.AspNetCore.Authorization;

namespace AlMamoun.Presentation.Security;

/// <summary>للمدير وحده، حتى لو كان الـ API مفتوحاً لغيره: من يعيّن كلمات المرور يملك البرنامج كله.</summary>
public sealed class AdminOnlyAttribute() : AuthorizeAttribute(PolicyName)
{
    internal const string PolicyName = "Admin";
}

internal sealed class AdminRequirement : IAuthorizationRequirement;

/// <summary>يُقرأ من القاعدة مع كل طلب، فسحب الإدارة يعمل فوراً.</summary>
internal sealed class AdminHandler(UserCards cards, ICurrentUser currentUser) : AuthorizationHandler<AdminRequirement>
{
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, AdminRequirement requirement)
    {
        if (await cards.IsAdminAsync(currentUser.UserId, CancellationToken.None))
            context.Succeed(requirement);
    }
}
