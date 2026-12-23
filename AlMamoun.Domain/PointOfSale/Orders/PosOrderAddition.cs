namespace AlMamoun.Domain.PointOfSale.Orders;

/// <summary>إضافة على الطلب. الجدول: POSOrderAdded000</summary>
public class PosOrderAddition : Entity
{
    public int Number { get; private set; }  // Number (float)
    public Guid ParentId { get; private set; }  // ParentID
    public decimal Value { get; private set; }
    public Guid AccountId { get; private set; }  // AccountID
    public string Notes { get; private set; } = string.Empty;
    public int OrderType { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        decimal? value = null, Guid? accountId = null, string? notes = null, int? orderType = null)
    {
        Value = value ?? Value;
        AccountId = accountId ?? AccountId;
        Notes = Limit(notes, Notes, 250);
        OrderType = orderType ?? OrderType;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
