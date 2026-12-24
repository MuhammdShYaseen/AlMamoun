namespace AlMamoun.Kernel.Enums;

/// <summary>نوع السعر المعتمد.</summary>
public enum MaterialPriceType
{
    Cost = 0x2,
    Whole = 0x4,
    Half = 0x8,
    Export = 0x10,
    Vendor = 0x20,
    Retail = 0x40,
    EndUser = 0x80,
    /// <summary>آخر سعر شراء</summary>
    LastPrice = 0x200
}
