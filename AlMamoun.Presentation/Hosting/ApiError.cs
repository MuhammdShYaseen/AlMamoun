namespace AlMamoun.Presentation.Hosting;

/// <summary>شكل الرد عند الخطأ.</summary>
/// <param name="Code">رمز ثابت لا يتغير مع اللغة.</param>
/// <param name="Message">نص بلغة المستخدم.</param>
/// <param name="Errors">تفاصيل الحقول الخاطئة في الطلب، إن وجدت.</param>
public sealed record ApiError(string Code, string Message, IReadOnlyList<string>? Errors = null);

internal static class ApiErrorExtensions
{
    public static Task WriteErrorAsync(this HttpContext context, int status, ApiError error)
    {
        context.Response.StatusCode = status;
        return context.Response.WriteAsJsonAsync(error);
    }
}
