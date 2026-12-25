using AlMamoun.Kernel.Enums;

namespace AlMamoun.Kernel.Rules;

/// <summary>الجداول التي تُربط بها مجموعات الحقول الإضافية، وترقيم الحقول في الشروط المحفوظة.</summary>
public static class CustomFieldTables
{
    /// <summary>الأعمدة الثابتة في جدول القيم: معرّف السجل، ومعرّف صاحبه، وجدول صاحبه.</summary>
    private const int FixedColumns = 3;

    /// <summary>يبدأ به اسم كل جدول قيم، وبعده رقم. المصدر: trg_CFGroup000_Insert.</summary>
    public const string ValueTablePrefix = "CF_Value";

    /// <summary>أول رقم للحقول الإضافية في بنود الشروط. المصدر: fnGetCustFld.</summary>
    public const int FirstConditionNumber = 2000;

    private static readonly Dictionary<CustomFieldTarget, string> Names = new()
    {
        [CustomFieldTarget.Material] = "mt000",
        [CustomFieldTarget.Customer] = "cu000",
        [CustomFieldTarget.Bill] = "bu000",
        [CustomFieldTarget.Voucher] = "py000",
        [CustomFieldTarget.CostCenter] = "co000",
        [CustomFieldTarget.Store] = "st000"
    };

    public static string NameOf(CustomFieldTarget target) => Names[target];

    /// <summary>أسماء جداول القيم محفوظة كبيانات في القاعدة، فلا يُنشأ جدول ولا يُعدّل ولا يُحذف إلا بعد هذا الفحص.</summary>
    public static bool IsValueTable(string name) =>
        name.StartsWith(ValueTablePrefix, StringComparison.OrdinalIgnoreCase) && name.Length > ValueTablePrefix.Length
        && name.AsSpan(ValueTablePrefix.Length).IndexOfAnyExceptInRange('0', '9') < 0;

    /// <summary>null إذا كان الجدول غير مدعوم.</summary>
    public static CustomFieldTarget? TargetOf(string table) =>
        Names.Where(n => n.Value.Equals(table.Trim(), StringComparison.OrdinalIgnoreCase)).Select(n => (CustomFieldTarget?)n.Key).FirstOrDefault();

    /// <summary>رقم الحقل في الشرط هو ترتيب عموده في جدول القيم، لا معرّفه.</summary>
    public static int ConditionNumberOf(int columnId) => FirstConditionNumber + columnId - FixedColumns - 1;
}
