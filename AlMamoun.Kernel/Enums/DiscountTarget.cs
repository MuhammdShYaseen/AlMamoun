namespace AlMamoun.Kernel.Enums;

/// <summary>ما يخصه بند الحسم التفصيلي. المصدر: fnGetDiscountMats.</summary>
public enum DiscountTarget
{
    Material = 0,
    /// <summary>كل مواد المجموعة نفسها، دون المجموعات التي تحتها</summary>
    MaterialGroup = 1
}
