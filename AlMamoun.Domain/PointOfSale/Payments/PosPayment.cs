namespace AlMamoun.Domain.PointOfSale.Payments;

/// <summary>دفعة طلب نقطة البيع. الجدول: POSPaymentsPackage000</summary>
public class PosPayment : AggregateRoot
{
    public Guid DeferredAccount { get; private set; }
    public decimal DeferredAmount { get; private set; }
    public decimal ReturnVoucherValue { get; private set; }
    public string ReturnVoucherNumber { get; private set; } = string.Empty;
    public Guid ReturnVoucherId { get; private set; }  // ReturnVoucherID
    public decimal RoundedValue { get; private set; }
    public int PayType { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? deferredAccount = null, decimal? deferredAmount = null, decimal? returnVoucherValue = null,
        string? returnVoucherNumber = null, Guid? returnVoucherId = null, decimal? roundedValue = null,
        int? payType = null)
    {
        DeferredAccount = deferredAccount ?? DeferredAccount;
        DeferredAmount = deferredAmount ?? DeferredAmount;
        ReturnVoucherValue = returnVoucherValue ?? ReturnVoucherValue;
        ReturnVoucherNumber = Limit(returnVoucherNumber, ReturnVoucherNumber, 250);
        ReturnVoucherId = returnVoucherId ?? ReturnVoucherId;
        RoundedValue = roundedValue ?? RoundedValue;
        PayType = payType ?? PayType;
    }
}
