using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AlMamoun.Presentation.Security;

/// <summary>
/// صلاحية الشاشة. العملية من نوع الطلب: GET استعراض، وPOST إدخال، وPUT تعديل، وDELETE حذف، إلا إذا ذُكرت.
/// ما على العملية يغلب ما على الـ controller. ودون شاشة يعني أن الخدمة نفسها تفحص الصلاحية، أو أنها مفتوحة لمن سجّل الدخول.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class ScreenAttribute : Attribute
{
    public ScreenAttribute() { }

    public ScreenAttribute(PermissionSubject subject) => Subject = subject;

    public ScreenAttribute(PermissionSubject subject, PermissionOperation operation) : this(subject) => Operation = operation;

    public PermissionSubject? Subject { get; }
    public PermissionOperation? Operation { get; }

    public PermissionOperation OperationOf(string method) => Operation ?? (
        HttpMethods.IsGet(method) ? PermissionOperation.Browse
        : HttpMethods.IsPost(method) ? PermissionOperation.Enter
        : HttpMethods.IsDelete(method) ? PermissionOperation.Delete
        : PermissionOperation.Modify);
}

internal sealed class ScreenFilter(IPermissionService permissions) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        // آخرها هو الأقرب إلى العملية
        if (context.ActionDescriptor.EndpointMetadata.OfType<ScreenAttribute>().LastOrDefault() is { Subject: { } subject } screen)
            await permissions.EnsureScreenAsync(subject, screen.OperationOf(context.HttpContext.Request.Method), context.HttpContext.RequestAborted);
        await next();
    }
}
