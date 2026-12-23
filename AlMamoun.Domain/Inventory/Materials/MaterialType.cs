namespace AlMamoun.Domain.Inventory.Materials;

/// <summary>نوع المادة.</summary>
public enum MaterialType
{
    /// <summary>مستودعية</summary>
    Stock = 0,
    /// <summary>خدمية: لا رصيد لها في المستودع</summary>
    Service = 1,
    /// <summary>أصل ثابت</summary>
    Asset = 2
}
