namespace AlMamoun.Domain.Settings;

/// <summary>سجل عام يختلف معناه بحسب نوعه: أسماء الحقول التي غيّرها المستخدم، ومستندات التدوير الافتتاحية، وإشارات القاعدة. الجدول: mc000</summary>
public class GeneralRecord : AggregateRoot
{
    /// <summary>اسم حقل غيّره المستخدم: رقم الحقل في Number، والاسم في Text1 والاسم اللاتيني في Text2. المصدر: fnGetCustDefPeiceCond.</summary>
    public const int FieldNameType = 8;

    public int Type { get; private set; }
    public int Number { get; private set; }
    public int Item { get; private set; }
    public decimal ParentType { get; private set; }
    public decimal ParentNumber { get; private set; }
    public string Text1 { get; private set; } = string.Empty;  // Asc1
    public string Text2 { get; private set; } = string.Empty;  // Asc2
    public string Text3 { get; private set; } = string.Empty;  // Asc3
    public string Text4 { get; private set; } = string.Empty;  // Asc4
    public string Text5 { get; private set; } = string.Empty;  // Asc5
    public decimal Value1 { get; private set; }  // Num1
    public decimal Value2 { get; private set; }  // Num2
    public decimal Value3 { get; private set; }  // Num3
    public decimal Value4 { get; private set; }  // Num4
    public decimal Value5 { get; private set; }  // Num5
    public decimal Value6 { get; private set; }  // Num6
    public decimal Value7 { get; private set; }  // Num7
    public decimal Value8 { get; private set; }  // Num8
    public DateTime Date1 { get; private set; } = NoDate;
    public DateTime Date2 { get; private set; } = NoDate;
    public DateTime Date3 { get; private set; } = NoDate;

    private GeneralRecord() { }

    public static GeneralRecord ForFieldName(int field, string? name, string? latinName)
    {
        Ensure(field > 0, "Required", Messages.ValueRequired, nameof(field));
        var record = new GeneralRecord { Type = FieldNameType, Number = field };
        record.Rename(name, latinName);
        return record;
    }

    /// <summary>الاسم الذي لا يُمرَّر يبقى كما هو.</summary>
    public void Rename(string? name, string? latinName)
    {
        Text1 = Limit(name, Text1, 250);
        Text2 = Limit(latinName, Text2, 250);
    }
}
