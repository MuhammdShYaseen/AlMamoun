namespace AlMamoun.Domain.Billing.LettersOfCredit;

/// <summary>حقل كلفة في نمط الاعتماد. الجدول: lbtf000</summary>
public class LetterOfCreditField : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public Guid ParentId { get; private set; }  // ParentGUID
    public int FieldId { get; private set; }
    public int Ord { get; private set; }

    private LetterOfCreditField() { }

    public LetterOfCreditField(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? name = null, string? latinName = null, Guid? parentId = null, int? fieldId = null, int? ord = null)
    {
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        ParentId = parentId ?? ParentId;
        FieldId = fieldId ?? FieldId;
        Ord = ord ?? Ord;
    }
}
