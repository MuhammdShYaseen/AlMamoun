namespace AlMamoun.Kernel.Enums;

/// <summary>أثر الحساب التصحيحي في الأنشطة التشغيلية، وأثره في وجهته عكسه.</summary>
public enum CorrectiveEffect
{
    Decrease = 0,
    /// <summary>مثل الاهتلاك: مصروف لم يُدفع نقداً، فيُعاد إلى الأنشطة التشغيلية.</summary>
    Increase = 1
}
