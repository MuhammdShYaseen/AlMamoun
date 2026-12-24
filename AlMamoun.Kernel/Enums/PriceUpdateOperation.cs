namespace AlMamoun.Kernel.Enums;

/// <summary>العملية في تعديل الأسعار بالجملة. المصدر: repUpdateMatPrice.</summary>
public enum PriceUpdateOperation
{
    /// <summary>السعر الجديد هو السعر المصدر نفسه</summary>
    Copy = 1,
    /// <summary>السعر المصدر + القيمة. القيمة السالبة تنقصه</summary>
    Add = 2,
    /// <summary>القيمة نسبة مئوية من السعر المصدر: 110 تزيده 10%</summary>
    Percent = 3,
    /// <summary>السعر المصدر × القيمة</summary>
    Multiply = 6,
    /// <summary>المواد التي سعرها المصدر يساوي القيمة، يصبح سعرها القيمة الجديدة</summary>
    Replace = 4,
    /// <summary>السعر الجديد هو القيمة</summary>
    Set = 5
}
