namespace AlMamoun.Contracts.Common;

/// <summary>شكل رد السيرفر عند الخطأ.</summary>
/// <param name="Code">رمز ثابت لا يتغير مع اللغة.</param>
/// <param name="Message">نص بلغة المستخدم.</param>
/// <param name="Errors">تفاصيل الحقول الخاطئة في الطلب، إن وجدت.</param>
public sealed record ApiError(string Code, string Message, IReadOnlyList<string>? Errors = null);
