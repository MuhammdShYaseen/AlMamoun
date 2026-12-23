namespace AlMamoun.Domain.Manufacturing.Operations;

/// <summary>الفاتورة التي ولّدتها عملية التصنيع.</summary>
public enum ManufacturingBillType
{
    /// <summary>إدخال المواد الجاهزة</summary>
    ReadyInput = 0,
    /// <summary>إخراج المواد الأولية</summary>
    RawOutput = 1,
    /// <summary>إخراج المواد نصف المصنعة</summary>
    SemiReadyOutput = 2
}
