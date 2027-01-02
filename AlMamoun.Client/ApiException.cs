using System.Net;

namespace AlMamoun.Client;

/// <summary>عملية رفضها السيرفر، أو لم تصل إليه. النص بلغة المستخدم وجاهز للعرض.</summary>
/// <param name="code">رمز ثابت لا يتغير مع اللغة، كما في ApiError.</param>
/// <param name="status">null إذا لم يرد السيرفر.</param>
public sealed class ApiException(string code, string message, HttpStatusCode? status = null, IReadOnlyList<string>? errors = null, Exception? inner = null) : Exception(message, inner)
{
    public string Code { get; } = code;
    public HttpStatusCode? Status { get; } = status;
    /// <summary>الحقول الخاطئة في الطلب، إن وجدت.</summary>
    public IReadOnlyList<string> Errors { get; } = errors ?? [];
}
