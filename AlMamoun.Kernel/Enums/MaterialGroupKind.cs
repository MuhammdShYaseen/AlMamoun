namespace AlMamoun.Kernel.Enums;

/// <summary>نوع مجموعة المواد.</summary>
public enum MaterialGroupKind : byte
{
    /// <summary>عادية</summary>
    Normal = 0,
    /// <summary>تجميعية: قائمة مواد من مجموعات مختلفة، للتقارير والاختيار فقط</summary>
    Collective = 1
}
