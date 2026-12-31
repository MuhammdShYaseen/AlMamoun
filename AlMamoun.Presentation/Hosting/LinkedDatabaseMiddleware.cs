using AlMamoun.Application.Security;
using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Resources;

namespace AlMamoun.Presentation.Hosting;

/// <summary>الترويسة X-Database تقرأ الطلب من ملف مرتبط أو من قاعدة دمج، دون تغيير الملف الحالي. القراءة وحدها مسموحة.</summary>
public sealed class LinkedDatabaseMiddleware(RequestDelegate next)
{
    public const string Header = "X-Database";

    public async Task InvokeAsync(HttpContext context, ILinkedFileService files, UserAccess access)
    {
        var name = Uri.UnescapeDataString(context.Request.Headers[Header].ToString());
        if (name.Length > 0)
        {
            if (!HttpMethods.IsGet(context.Request.Method))
            {
                await context.WriteErrorAsync(StatusCodes.Status400BadRequest, new ApiError("LinkedReadOnly", Messages.LinkedFileReadOnly));
                return;
            }
            // صلاحيات المستخدم من ملفه هو، لا من الملف الذي يقرأ منه
            await access.LoadAsync(context.RequestAborted);
            await files.OpenAsync(name, context.RequestAborted);
        }
        await next(context);
    }
}
