namespace AlMamoun.Kernel.Enums;

/// <summary>ما حدث لقيد شهر عند توليد قيود التخصيص.</summary>
public enum AllotmentMonthStatus
{
    Generated = 0,
    /// <summary>حلّ محل قيد سابق، وأخذ رقمه.</summary>
    Regenerated = 1,
    /// <summary>للشهر قيد من قبل، ولم يُطلب استبداله.</summary>
    AlreadyGenerated = 2
}
