using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using Microsoft.AspNetCore.Mvc;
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

/// <summary>يفحص صلاحية الشاشة قبل العملية، ويكتبها في سجل العمليات بعد نجاحها.</summary>
internal sealed class ScreenFilter(IPermissionService permissions, IUserLogService log, ILogger<ScreenFilter> logger) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var http = context.HttpContext;
        var metadata = context.ActionDescriptor.EndpointMetadata;
        // آخرها هو الأقرب إلى العملية
        var screen = metadata.OfType<ScreenAttribute>().LastOrDefault();
        var operation = (screen ?? new ScreenAttribute()).OperationOf(http.Request.Method);
        if (screen?.Subject is { } subject)
            await permissions.EnsureScreenAsync(subject, operation, http.RequestAborted);

        var done = await next();
        var logged = screen?.Subject ?? (metadata.OfType<AdminOnlyAttribute>().Any() ? PermissionSubject.UserCards : null);
        if (logged is { } target && operation != PermissionOperation.Browse && done is { Exception: null, Canceled: false })
            await RecordAsync(target, operation, IdOf(context, done), http);
    }

    /// <summary>العملية تمّت وحُفظت، فلا يجوز أن يفشل الرد بسبب السجل.</summary>
    private async Task RecordAsync(PermissionSubject screen, PermissionOperation operation, Guid recordId, HttpContext http)
    {
        try
        {
            await log.RecordScreenAsync(screen, operation, recordId, $"{http.Request.Method} {http.Request.Path}", CancellationToken.None);
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Could not write the operations log");
        }
    }

    /// <summary>معرّف ما أُضيف من الرد، أو أول معرّف في العنوان.</summary>
    private static Guid IdOf(ActionExecutingContext context, ActionExecutedContext done) =>
        done.Result is ObjectResult { Value: Guid added } ? added : context.ActionArguments.Values.OfType<Guid>().FirstOrDefault();
}
