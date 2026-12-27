namespace AlMamoun.Domain.Billing.LettersOfCredit;

/// <summary>نمط اعتماد: بنود الكلفة التي تُوزَّع على أقلام فواتير نمط واحد. الجدول: lbt000</summary>
public class LetterOfCreditBillType : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public int SortNumber { get; private set; }  // SortNum
    public Guid BillTypeId { get; private set; }  // BillTypeGUID

    private readonly List<LetterOfCreditField> _fields = [];

    public IReadOnlyList<LetterOfCreditField> Fields => _fields;

    private LetterOfCreditBillType() { }

    /// <param name="billTypeIsUsed">هل لنمط الفاتورة نمط اعتماد آخر؟</param>
    public LetterOfCreditBillType(string name, Guid billTypeId, int sortNumber, bool billTypeIsUsed)
    {
        Ensure(!billTypeIsUsed, "MamE0072", Messages.LetterOfCreditBillTypeTaken);
        Name = NotBlank(name, Name, 250);
        BillTypeId = NotEmpty(billTypeId);
        SortNumber = sortNumber;
    }

    public override string ToString() => Name;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(string? name = null, string? latinName = null, int? sortNumber = null)
    {
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        SortNumber = sortNumber ?? SortNumber;
    }

    /// <summary>البنود بترتيبها الجديد. ما ليس في القائمة يُحذف، فافحصه قبلها بـ EnsureCanDelete.</summary>
    public void SetFields(IReadOnlyList<LetterOfCreditField> fields)
    {
        if (fields.GroupBy(f => f.Name).FirstOrDefault(g => g.Count() > 1) is { } repeated)
            throw new DomainException("LetterOfCreditField", Messages.LetterOfCreditFieldRepeated, repeated.Key);
        _fields.RemoveAll(f => !fields.Contains(f));
        for (var i = 0; i < fields.Count; i++)
        {
            fields[i].AttachTo(Id, i + 1);
            if (!_fields.Contains(fields[i]))
                _fields.Add(fields[i]);
        }
    }

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE0070", Messages.LetterOfCreditTypeInUse, Name);

    public void ChangeBillType(Guid newBillTypeId, bool isUsed, bool newBillTypeIsUsed)
    {
        Ensure(!isUsed, "MamE0071", Messages.LetterOfCreditTypeChangeInUse, Name);
        Ensure(!newBillTypeIsUsed, "MamE0073", Messages.LetterOfCreditBillTypeTaken);
        BillTypeId = NotEmpty(newBillTypeId);
    }
}
