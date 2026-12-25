using System.Globalization;

namespace AlMamoun.Domain.Settings.CustomFields;

/// <summary>
/// حقل إضافي، وقيمه في عمود من جدول مجموعته. القيمة نص أو int أو decimal أو DateTime أو bool حسب النوع، و null تعني فارغاً. الجدول: CFFlds000
/// </summary>
public class CustomField : AggregateRoot
{
    /// <summary>طول عمود النص. المصدر: trg_CFlds000_Insert.</summary>
    private const int TextLength = 255;

    /// <summary>صيغة التاريخ في بنود الشروط، لأن البرنامج الأصلي يقرؤها هكذا. المصدر: fnGetCustFldCondStr.</summary>
    private const string ConditionDateFormat = "dd-MM-yyyy";

    public int Number { get; private set; }
    public CustomFieldType FieldType { get; private set; }  // FldType
    public Guid CustomFieldGroupId { get; private set; }  // GGuid
    /// <summary>تنسيق العرض. معناه في واجهة البرنامج الأصلي، ولا يستعمله أي إجراء.</summary>
    public int Format { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public int SortNumber { get; private set; }
    public bool IsMandatory { get; private set; }  // Mandatory (int)
    public string ColumnName { get; private set; } = string.Empty;
    public string TextDefaultValue { get; private set; } = string.Empty;
    public int IntDefaultValue { get; private set; }
    public decimal FloatDefaultValue { get; private set; }
    public bool IsUnique { get; private set; }  // IsUnique (int)

    private CustomField() { }

    /// <param name="number">رقم لم يأخذه حقل آخر في المجموعة، ومنه اسم العمود.</param>
    public CustomField(Guid groupId, CustomFieldType type, string name, int number, int sortNumber)
    {
        Ensure(Enum.IsDefined(type), "Required", Messages.ValueRequired, nameof(type));
        CustomFieldGroupId = NotEmpty(groupId);
        FieldType = type;
        Name = NotBlank(name, Name, 250);
        Number = number;
        SortNumber = sortNumber;
        // الطباعة في البرنامج الأصلي تعرف التاريخ من أول أربعة أحرف في اسم العمود: Date. المصدر: PrcGetCFBillRecToPrint
        ColumnName = $"{type}{number}";
    }

    public override string ToString() => Name;

    public bool IsText => FieldType is not (CustomFieldType.Integer or CustomFieldType.Decimal or CustomFieldType.Amount
        or CustomFieldType.Date or CustomFieldType.YesNo);

    /// <summary>ما يُحفظ في العمود بدل القيمة الفارغة. النص يُحفظ فارغاً لا NULL، حتى تشمله شروط النفي.</summary>
    public object? EmptyValue => IsText ? string.Empty : null;

    /// <summary>قيمة الحقل في البطاقة الجديدة، أو null. التاريخ ليست له قيمة افتراضية.</summary>
    public object? DefaultValue => FieldType switch
    {
        // القيمة التي لا تتكرر لا تكون افتراضية
        _ when IsUnique => null,
        CustomFieldType.Date => null,
        CustomFieldType.Integer => IntDefaultValue == 0 && !IsMandatory ? null : IntDefaultValue,
        CustomFieldType.YesNo => IntDefaultValue != 0,
        CustomFieldType.Decimal or CustomFieldType.Amount => FloatDefaultValue == 0 && !IsMandatory ? null : FloatDefaultValue,
        _ => TextDefaultValue.Length == 0 ? null : TextDefaultValue
    };

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    /// <param name="defaultValue">بالصيغة التي يقبلها Parse. النص الفارغ يلغي القيمة الافتراضية.</param>
    public void Update(
        string? name = null, string? latinName = null, int? format = null, bool? isMandatory = null, bool? isUnique = null,
        string? defaultValue = null)
    {
        Name = NotBlank(name, Name, 250);
        // الطباعة في البرنامج الأصلي تضع الاسم بين علامتي اقتباس داخل الاستعلام. المصدر: bill_print
        Ensure(!Name.Contains('"'), "CustomFieldName", Messages.CustomFieldNameInvalid, Name);
        LatinName = Limit(latinName, LatinName, 250);
        Format = format ?? Format;
        IsMandatory = isMandatory ?? IsMandatory;
        IsUnique = isUnique ?? IsUnique;
        if (defaultValue is not null)
            SetDefault(Parse(defaultValue));
    }

    public void MoveTo(int sortNumber) => SortNumber = sortNumber;

    /// <summary>يحوّل النص إلى قيمة الحقل. النص الفارغ يعطي null. الأرقام دون اعتبار للغة، والتاريخ yyyy-MM-dd أو dd-MM-yyyy.</summary>
    public object? Parse(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return null;
        if (IsText)
            return Limit(text, string.Empty, TextLength, Name);

        text = text.Trim();
        object? value = FieldType switch
        {
            CustomFieldType.Integer => int.TryParse(text.Replace(",", ""), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var number)
                ? number : null,
            CustomFieldType.Date => DateTime.TryParseExact(text, ["yyyy-MM-dd", "yyyy-MM-ddTHH:mm:ss", "d-M-yyyy"],
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) && date.Year >= 1753 ? date : null,
            CustomFieldType.YesNo => text switch { "1" => true, "0" => false, _ => bool.TryParse(text, out var flag) ? flag : null },
            _ => decimal.TryParse(text.Replace(",", ""), NumberStyles.Float, CultureInfo.InvariantCulture, out var amount) ? amount : null
        };
        Ensure(value is not null, "CustomFieldValue", Messages.CustomFieldValueInvalid, text, this);
        return value;
    }

    /// <summary>قيمة العمود كما يعرفها الحقل: النص الفارغ يصير null، والرقم في حقل YesNo يصير true أو false.</summary>
    public object? Read(object? stored) => stored switch
    {
        null or "" => null,
        int number when FieldType == CustomFieldType.YesNo => number != 0,
        _ => stored
    };

    /// <summary>عكس Parse.</summary>
    public static string? Write(object? value) => value switch
    {
        null => null,
        bool flag => flag ? "true" : "false",
        DateTime date => date.ToString(date.TimeOfDay == TimeSpan.Zero ? "yyyy-MM-dd" : "yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture),
        decimal number => number.ToString("0.############################", CultureInfo.InvariantCulture),
        IFormattable number => number.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString()
    };

    /// <summary>قيمة بند الشرط بالصيغة التي يقرؤها البرنامج الأصلي. البحث بجزء من النص يبقى كما كتبه المستخدم.</summary>
    public string ToConditionValue(ConditionOperator @operator, string text) =>
        @operator < ConditionOperator.Equal || IsText ? text : Parse(text) switch
        {
            null => throw new DomainException("ConditionValue", Messages.CustomFieldValueInvalid, text, this),
            bool flag => flag ? "1" : "0",
            DateTime date => date.ToString(ConditionDateFormat, CultureInfo.InvariantCulture),
            var value => Write(value)!
        };

    private void SetDefault(object? value)
    {
        Ensure(FieldType != CustomFieldType.Date || value is null, "CustomFieldDefault", Messages.CustomFieldNoDefault, this);
        TextDefaultValue = Limit(value as string ?? "", TextDefaultValue, 250);
        IntDefaultValue = value switch { int number => number, true => 1, _ => 0 };
        FloatDefaultValue = value as decimal? ?? 0;
    }
}
