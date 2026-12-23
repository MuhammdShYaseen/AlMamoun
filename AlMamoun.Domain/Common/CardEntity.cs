namespace AlMamoun.Domain.Common;

/// <summary>
/// بطاقة تعريف (حساب، مادة، مستودع...): كل جدول فيه الأعمدة الخمسة التالية معاً.
/// </summary>
public abstract class CardEntity : AggregateRoot
{
    public int Number { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;

    /// <summary>درجة السرية المطلوبة لرؤية البطاقة.</summary>
    public int Security { get; private set; }

    /// <summary>طول الرمز كما في قاعدة البيانات.</summary>
    protected virtual int CodeLength => 100;

    /// <summary>طول الاسم كما في قاعدة البيانات.</summary>
    protected virtual int NameLength => 250;

    public override string ToString() => $"{Code} - {Name}";

    protected void SetCard(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null)
    {
        Code = Limit(code, Code, CodeLength);
        Name = NotBlank(name, Name, NameLength);
        LatinName = Limit(latinName, LatinName, NameLength);
        Number = number ?? Number;
        Security = security ?? Security;
    }
}
