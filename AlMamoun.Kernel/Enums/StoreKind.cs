namespace AlMamoun.Kernel.Enums;

/// <summary>نوع المستودع.</summary>
public enum StoreKind : byte
{
    /// <summary>عادي</summary>
    Normal = 0,
    /// <summary>تجميعي: يجمع مستودعات أخرى في التقارير، ولا تُسجّل عليه مواد</summary>
    Collective = 1
}
