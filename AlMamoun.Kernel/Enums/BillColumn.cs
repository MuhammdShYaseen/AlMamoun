namespace AlMamoun.Kernel.Enums;

/// <summary>عمود في جدول مواد الفاتورة. لكل قيمة خاصية بالاسم نفسه في BillType تبدأ بـ Field.</summary>
public enum BillColumn
{
    /// <summary>اسم المادة</summary>
    Name,
    /// <summary>رمزها</summary>
    Code,
    LatinName,
    Barcode,
    Barcode2,
    Barcode3,
    Unit,
    UnitPrice,
    TotalPrice,
    Bonus,
    BonusDiscount,
    Store,
    /// <summary>مركز الكلفة</summary>
    CostCenter,
    /// <summary>الفئة</summary>
    Class,
    Length,
    Width,
    Height,
    DiscountValue,
    ExtraValue,
    DiscountRatio,
    ExtraRatio,
    Quantity,
    Quantity2,
    Quantity3,
    ProductionDate,
    ExpireDate,
    Notes,
    Vat,
    VatRatio,
    /// <summary>المواصفات</summary>
    Specification,
    Group,
    Size,
    /// <summary>الموقع</summary>
    Position,
    Origin,
    Company,
    Color,
    Provenance,
    Quality,
    Model,
    WholePrice,
    /// <summary>سعر نصف الجملة</summary>
    HalfPrice,
    VendorPrice,
    ExportPrice,
    RetailPrice,
    EndUserPrice,
    LastPrice,
    MaxPrice,
    AveragePrice,
    /// <summary>آخر سعر للزبون</summary>
    CustomerPrice,
    Unit1,
    Unit2,
    Unit2Factor,
    Unit3,
    Unit3Factor,
    DefaultUnit,
    /// <summary>معامل الوحدة الافتراضية</summary>
    DefaultUnitFactor,
    /// <summary>رصيد المادة</summary>
    CurrentQuantity,
    /// <summary>رصيدها في مستودع القلم</summary>
    CurrentStoreQuantity,
    MaxLimit,
    MinLimit,
    Type,
    Count
}
