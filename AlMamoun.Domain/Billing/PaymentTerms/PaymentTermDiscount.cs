namespace AlMamoun.Domain.Billing.PaymentTerms;

/// <summary>حسم التعجيل: لمن يدفع خلال عدد من الأيام. الجدول: ti000</summary>
/// <remarks>لا يقرؤه أي إجراء في الأصل، بل شاشته، فيُعرض هنا ولا يُطبَّق وحده.</remarks>
public class PaymentTermDiscount : Entity
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public int Days { get; private set; }
    public decimal DiscountRatio { get; private set; }
    public decimal DiscountValue { get; private set; }  // DiscountVal
    public Guid DiscountAccountId { get; private set; }  // DiscountAccGUID

    private PaymentTermDiscount() { }

    /// <param name="ratio">نسبة من صافي الفاتورة.</param>
    /// <param name="value">مبلغ بالعملة الأساسية، يضاف إلى النسبة.</param>
    public PaymentTermDiscount(int days, decimal ratio, decimal value, Guid accountId)
    {
        Ensure(days >= 0 && ratio is >= 0 and <= 100 && value >= 0 && (ratio > 0 || value > 0), "PaymentTermDiscount", Messages.PaymentTermDiscountInvalid);
        Days = days;
        DiscountRatio = ratio;
        DiscountValue = value;
        DiscountAccountId = accountId;
    }

    public decimal AmountOf(decimal net) => Math.Min(net, net * DiscountRatio / 100 + DiscountValue);

    internal PaymentTermDiscount Copy() => new(Days, DiscountRatio, DiscountValue, DiscountAccountId);

    internal void AttachTo(Guid parentId) => ParentId = parentId;
}
