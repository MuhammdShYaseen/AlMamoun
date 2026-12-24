namespace AlMamoun.Kernel.Enums;

/// <summary>معنى أسعار البيع في بطاقة المادة. أي قيمة أخرى في القاعدة تُعامل مثل MaxPrice. المصدر: vwMtPrices.</summary>
public enum MaterialPriceBasis
{
    /// <summary>أسعار حقيقية</summary>
    Fixed = 15,
    /// <summary>نسب ربح مئوية فوق أعلى سعر شراء</summary>
    MaxPrice = 120,
    /// <summary>نسب ربح مئوية فوق السعر الوسطي</summary>
    AveragePrice = 121,
    /// <summary>نسب ربح مئوية فوق آخر سعر شراء</summary>
    LastPrice = 122
}
