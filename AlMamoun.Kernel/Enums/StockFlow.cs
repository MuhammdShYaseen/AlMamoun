namespace AlMamoun.Kernel.Enums;

/// <summary>كيف يُجمع الإدخال والإخراج في ترتيب الأسطر؟ القيم من repCustMaxMove.</summary>
public enum StockFlow
{
    /// <summary>الإدخال والإخراج معاً</summary>
    Both = 0,
    /// <summary>الإدخال ناقص الإخراج، للموردين</summary>
    In = 1,
    /// <summary>الإخراج ناقص الإدخال، فالمرتجع يُطرح من المبيعات</summary>
    Out = 2
}
