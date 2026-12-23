namespace AlMamoun.Domain.PointOfSale.Orders;

/// <summary>حسم على الطلب. الجدول: POSOrderDiscount000</summary>
public class PosOrderDiscount : Entity
{
    public int Number { get; private set; }  // Number (float)
    public int Type { get; private set; }
    public Guid ParentId { get; private set; }  // ParentID
    public decimal Value { get; private set; }
    public Guid AccountId { get; private set; }  // AccountID
    public string Notes { get; private set; } = string.Empty;
    public int OrderType { get; private set; }
    public int SpecialOffer { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? type = null, decimal? value = null, Guid? accountId = null, string? notes = null, int? orderType = null,
        int? specialOffer = null)
    {
        Type = type ?? Type;
        Value = value ?? Value;
        AccountId = accountId ?? AccountId;
        Notes = Limit(notes, Notes, 250);
        OrderType = orderType ?? OrderType;
        SpecialOffer = specialOffer ?? SpecialOffer;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
