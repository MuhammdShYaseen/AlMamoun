namespace AlMamoun.Kernel.Enums;

/// <summary>كيف يُحسب تاريخ الاستحقاق من تاريخ الفاتورة. المصدر: fnGetDueDate.</summary>
public enum DueDateRule
{
    /// <summary>دون قاعدة: الاستحقاق يوم الفاتورة</summary>
    None = 0,
    /// <summary>بعد عدد من الأيام</summary>
    AfterDays = 2,
    /// <summary>يوم معيّن من شهر الفاتورة</summary>
    DayOfMonth = 3,
    /// <summary>يوم معيّن من الشهر التالي</summary>
    DayOfNextMonth = 4,
    /// <summary>يوم من أسبوع الفاتورة، والأسبوع يبدأ بالسبت: 1 السبت و7 الجمعة</summary>
    DayOfWeek = 5,
    /// <summary>يوم من الأسبوع التالي</summary>
    DayOfNextWeek = 6,
    /// <summary>آخر شهر الفاتورة</summary>
    EndOfMonth = 7,
    /// <summary>آخر الشهر التالي</summary>
    EndOfNextMonth = 8
}
