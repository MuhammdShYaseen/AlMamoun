namespace AlMamoun.Domain.Accounting.Accounts;

/// <summary>فرع ضمن حساب تجميعي أو توزيعي مع نسبته. الجدول: ci000</summary>
public class CompositeAccountItem : AggregateRoot
{
    public int Item { get; private set; }
    public decimal Number1 { get; private set; }  // Num1
    public decimal Number2 { get; private set; }  // Num2
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid ItemAccountId { get; private set; }  // SonGUID

    private CompositeAccountItem() { }

    public CompositeAccountItem(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? item = null, decimal? number1 = null, decimal? number2 = null, Guid? itemAccountId = null)
    {
        Item = item ?? Item;
        Number1 = number1 ?? Number1;
        Number2 = number2 ?? Number2;
        ItemAccountId = itemAccountId ?? ItemAccountId;
    }
}
