namespace AlMamoun.Kernel.Enums;

/// <summary>ما يربط بند الشرط المحفوظ بالبند الذي بعده.</summary>
public enum ConditionLink
{
    /// <summary>آخر بند في الشرط أو قبل إغلاق القوس. أي قيمة أخرى في القاعدة تُعامل مثله.</summary>
    None = -1,
    And = 0,
    Or = 1
}
