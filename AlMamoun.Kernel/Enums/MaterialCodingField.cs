namespace AlMamoun.Kernel.Enums;

/// <summary>خاصية المادة التي يدخل رمزها أو اسمها في توليد رمز المادة واسمها. المصدر: prcReGenerateMatCodeAndName.</summary>
public enum MaterialCodingField
{
    /// <summary>الاسم الحالي بعد حذف قيم الخصائص منه. لتوليد الاسم فقط.</summary>
    Name = 0,
    Dimensions = 3,
    Origin = 11,
    Position = 12,
    Company = 13,
    Group = 14,
    Color = 15,
    Provenance = 16,
    Quality = 17,
    Model = 18
}
