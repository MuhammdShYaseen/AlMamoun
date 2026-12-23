namespace AlMamoun.Domain.Billing.PaymentTerms;

/// <summary>دفعة ضمن شروط الدفع. الجدول: ti000</summary>
public class PaymentTermInstallment : Entity
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public int Days { get; private set; }
    public decimal DiscountRatio { get; private set; }
    public decimal DiscountValue { get; private set; }  // DiscountVal
    public Guid DiscountAccountId { get; private set; }  // DiscountAccGUID

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? days = null, decimal? discountRatio = null, decimal? discountValue = null, Guid? discountAccountId = null)
    {
        Days = days ?? Days;
        DiscountRatio = discountRatio ?? DiscountRatio;
        DiscountValue = discountValue ?? DiscountValue;
        DiscountAccountId = discountAccountId ?? DiscountAccountId;
    }

    internal void AttachTo(Guid parentId)
    {
        ParentId = parentId;
    }
}
