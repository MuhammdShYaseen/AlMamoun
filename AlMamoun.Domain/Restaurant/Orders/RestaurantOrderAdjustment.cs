namespace AlMamoun.Domain.Restaurant.Orders;

/// <summary>حسم أو ضريبة على الطلب. الجدول: RestDiscTax000</summary>
public class RestaurantOrderAdjustment : Entity
{
    public int Number { get; private set; }  // Number (float)
    public Guid ParentId { get; private set; }  // ParentID
    public int Type { get; private set; }
    public int IsPercent { get; private set; }
    public decimal Value { get; private set; }
    public Guid AccountId { get; private set; }  // AccountID
    public string Notes { get; private set; } = string.Empty;
    public int OfferIndex { get; private set; }
    public Guid DepartmentId { get; private set; }  // DepartmentID
    public Guid ParentTaxId { get; private set; }  // ParentTaxID

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? type = null, int? isPercent = null, decimal? value = null, Guid? accountId = null, string? notes = null,
        int? offerIndex = null, Guid? departmentId = null, Guid? parentTaxId = null)
    {
        Type = type ?? Type;
        IsPercent = isPercent ?? IsPercent;
        Value = value ?? Value;
        AccountId = accountId ?? AccountId;
        Notes = Limit(notes, Notes, 250);
        OfferIndex = offerIndex ?? OfferIndex;
        DepartmentId = departmentId ?? DepartmentId;
        ParentTaxId = parentTaxId ?? ParentTaxId;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
