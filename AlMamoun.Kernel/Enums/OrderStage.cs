namespace AlMamoun.Kernel.Enums;

/// <summary>كم أُنجز من الطلبية؟ المصدر: prcOrdersPostedRep.</summary>
public enum OrderStage
{
    /// <summary>كل كمياتها في الحالة الأولى</summary>
    NotMoved = 0,
    /// <summary>نُقل منها شيء ولم يُنجز كلها</summary>
    Partial = 1,
    /// <summary>أُنجزت كلها</summary>
    Fulfilled = 2
}
