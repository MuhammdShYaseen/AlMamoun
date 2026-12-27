namespace AlMamoun.Kernel.Enums;

/// <summary>كيف تُوزَّع كلفة الاعتماد على أقلام الفاتورة. المصدر: repDailyTurnOver.</summary>
/// <remarks>الطرق من 1 إلى 8: الكمية بالوحدة الأولى مضروبة برقم مكتوب في حقل من بطاقة المادة، مثل وزن الوحدة أو حجمها.</remarks>
public enum CostApportionment
{
    Dimensions = 1,
    Origin = 2,
    Position = 3,
    Company = 4,
    Color = 5,
    Provenance = 6,
    Quality = 7,
    Model = 8,
    /// <summary>حسب الكمية بالوحدة الأولى</summary>
    Quantity = 9,
    /// <summary>حسب قيمة القلم</summary>
    Value = 10
}
