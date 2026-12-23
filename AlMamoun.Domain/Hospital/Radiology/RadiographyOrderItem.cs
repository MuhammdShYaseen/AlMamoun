namespace AlMamoun.Domain.Hospital.Radiology;

/// <summary>صورة في الطلب. الجدول: hosRadioGraphyOrderDetail000</summary>
public class RadiographyOrderItem : Entity
{
    public int Number { get; private set; }  // Number (float)
    public Guid RadioGraphyId { get; private set; }  // RadioGraphyGUID
    public string Notes { get; private set; } = string.Empty;
    public string Result { get; private set; } = string.Empty;
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid MainRadioGraphy { get; private set; }
    public string State { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public decimal Discount { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? radioGraphyId = null, string? notes = null, string? result = null, Guid? mainRadioGraphy = null,
        string? state = null, decimal? price = null, decimal? discount = null)
    {
        RadioGraphyId = radioGraphyId ?? RadioGraphyId;
        Notes = Limit(notes, Notes, 250);
        Result = Limit(result, Result, 1000);
        MainRadioGraphy = mainRadioGraphy ?? MainRadioGraphy;
        State = Limit(state, State, 100);
        Price = price ?? Price;
        Discount = discount ?? Discount;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
