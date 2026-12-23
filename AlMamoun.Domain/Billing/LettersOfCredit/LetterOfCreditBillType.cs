namespace AlMamoun.Domain.Billing.LettersOfCredit;

/// <summary>نمط فاتورة اعتماد. الجدول: lbt000</summary>
public class LetterOfCreditBillType : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public int SortNumber { get; private set; }  // SortNum
    public Guid BillTypeId { get; private set; }  // BillTypeGUID

    private LetterOfCreditBillType() { }

    public LetterOfCreditBillType(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? name = null, string? latinName = null, int? sortNumber = null, Guid? billTypeId = null)
    {
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        SortNumber = sortNumber ?? SortNumber;
        BillTypeId = billTypeId ?? BillTypeId;
    }

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE0070", Messages.LetterOfCreditTypeInUse, Name);

    public void ChangeBillType(Guid newBillTypeId, bool isUsed, bool newBillTypeIsUsed)
    {
        Ensure(!isUsed, "MamE0071", Messages.LetterOfCreditTypeChangeInUse, Name);
        Ensure(!newBillTypeIsUsed, "MamE0073", Messages.LetterOfCreditBillTypeTaken);
        BillTypeId = newBillTypeId;
    }
}
