namespace AlMamoun.Kernel.Enums;

/// <summary>وحدة الكميات في تقارير المواد. القيم من UseUnit في تقارير القاعدة.</summary>
public enum ReportUnit
{
    First = 0,
    /// <summary>الأولى للمادة التي لا وحدة ثانية لها.</summary>
    Second = 1,
    Third = 2,
    /// <summary>الوحدة الافتراضية في بطاقة كل مادة.</summary>
    Default = 3,
    /// <summary>الوحدة المكتوبة في كل قلم.</summary>
    Billed = 4
}
