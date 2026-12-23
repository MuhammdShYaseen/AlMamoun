namespace AlMamoun.Domain.Exchange.Operations;

/// <summary>فئة في جرد الصندوق. الجدول: TrnUserBalanceByCatigoryDetails000</summary>
public class UserCashCountItem : Entity
{
    public Guid ParentId { get; private set; }  // ParentGuid
    public Guid CurrencyId { get; private set; }  // CurrGuid
    public Guid DetailId { get; private set; }  // DetailGuid
    public int Number { get; private set; }  // Number (float)

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(Guid? currencyId = null, Guid? detailId = null)
    {
        CurrencyId = currencyId ?? CurrencyId;
        DetailId = detailId ?? DetailId;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
