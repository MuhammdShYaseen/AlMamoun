using System.Globalization;

namespace AlMamoun.Domain.Settings.Conditions;

/// <summary>بند في الشرط: مقارنة حقل بقيمة، أو قوس. الجدول: CondItems000</summary>
public class SavedConditionItem : Entity
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public string Value { get; private set; } = string.Empty;  // SearchStr

    /// <summary>رقم من MaterialConditionField أو CustomerConditionField أو BillConditionField أو VoucherConditionField حسب نوع الشرط، أو رقم حقل إضافي.</summary>
    public int FieldNumber { get; private set; }  // FieldNum

    public ConditionOperator Operator { get; private set; }  // CondType
    public ConditionLink Link { get; private set; }
    public int Number { get; private set; }

    public bool IsOpenBracket => FieldNumber == (int)MaterialConditionField.OpenBracket;
    public bool IsCustomField => FieldNumber >= CustomFieldTables.FirstConditionNumber;
    public bool IsCloseBracket => FieldNumber == (int)MaterialConditionField.CloseBracket;

    /// <summary>القيمة رقماً مع إهمال فواصل الآلاف، أو null إذا لم تكن رقماً.</summary>
    public decimal? NumericValue =>
        decimal.TryParse(Value.Replace(",", ""), NumberStyles.Float, CultureInfo.InvariantCulture, out var number) ? number : null;

    /// <summary>القيمة تاريخاً، أو null إذا لم تكن كذلك.</summary>
    public DateTime? DateValue =>
        DateTime.TryParseExact(Value.Trim(), [DateFormat, "yyyy-MM-dd"], CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? date : null;

    /// <summary>صيغة التاريخ في الشروط القديمة: اليوم ثم الشهر بلا أصفار.</summary>
    private const string DateFormat = "d-M-yyyy";

    private SavedConditionItem() { }

    public SavedConditionItem(int fieldNumber, ConditionOperator @operator, string value, ConditionLink link)
    {
        FieldNumber = fieldNumber;
        Operator = @operator;
        Value = Limit(value, Value, 250);
        Link = link;
    }

    internal void NormalizeDate()
    {
        Ensure(DateValue is not null, "ConditionValue", Messages.ConditionValueNotDate, Value);
        Value = DateValue!.Value.ToString(DateFormat, CultureInfo.InvariantCulture);
    }

    internal void AttachTo(Guid parentId, int number, ConditionLink link)
    {
        ParentId = parentId;
        Number = number;
        Link = link;
    }
}
