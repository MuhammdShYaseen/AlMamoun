namespace AlMamoun.Domain.Billing.Bills;

/// <summary>حسم أو إضافة على الفاتورة. الجدول: di000</summary>
public class BillAdjustment : Entity
{
    public int Number { get; private set; }
    public decimal Discount { get; private set; }
    public decimal Extra { get; private set; }
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public string Notes { get; private set; } = string.Empty;
    public int Flag { get; private set; }
    public string ClassName { get; private set; } = string.Empty;  // ClassPtr
    public Guid BillId { get; private set; }  // ParentGUID
    public Guid AccountId { get; private set; }  // AccountGUID
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public Guid CostCenterId { get; private set; }  // CostGUID
    public Guid ContraAccountId { get; private set; }  // ContraAccGUID
    public bool IsGeneratedByPayTerms { get; private set; }

    private BillAdjustment() { }

    public BillAdjustment(
        Guid accountId, decimal? discount = null, decimal? extra = null, decimal? currencyRate = null,
        string? notes = null, int? flag = null, string? className = null, Guid? currencyId = null,
        Guid? costCenterId = null, Guid? contraAccountId = null, bool? isGeneratedByPayTerms = null)
    {
        AccountId = NotEmpty(accountId);
        Discount = discount ?? Discount;
        Extra = extra ?? Extra;
        CurrencyRate = currencyRate ?? CurrencyRate;
        Notes = Limit(notes, Notes, 250);
        Flag = flag ?? Flag;
        ClassName = Limit(className, ClassName, 250);
        CurrencyId = currencyId ?? CurrencyId;
        CostCenterId = costCenterId ?? CostCenterId;
        ContraAccountId = contraAccountId ?? ContraAccountId;
        IsGeneratedByPayTerms = isGeneratedByPayTerms ?? IsGeneratedByPayTerms;
    }

    /// <param name="share">الحصة المأخوذة من المبلغ، من 1.</param>
    internal BillAdjustment Copy(decimal share = 1) =>
        new(AccountId, Discount * share, Extra * share, CurrencyRate, Notes, Flag, ClassName, CurrencyId, CostCenterId, ContraAccountId, IsGeneratedByPayTerms);

    internal object MergeKey =>
        (AccountId, ContraAccountId, CurrencyId, CurrencyRate, CostCenterId, Notes, ClassName, Flag, IsGeneratedByPayTerms);

    internal void Merge(BillAdjustment other)
    {
        Discount += other.Discount;
        Extra += other.Extra;
    }

    internal void Scale(decimal discountFactor, decimal extraFactor) => (Discount, Extra) = (Discount * discountFactor, Extra * extraFactor);

    internal void ReplaceAccount(Guid from, Guid to) =>
        (AccountId, ContraAccountId) = (AccountId == from ? to : AccountId, ContraAccountId == from ? to : ContraAccountId);

    internal void ChangeRate(decimal rate)
    {
        var factor = rate / (CurrencyRate == 0 ? 1 : CurrencyRate);
        (Discount, Extra, CurrencyRate) = (Discount * factor, Extra * factor, rate);
    }

    internal void AttachTo(Guid parentId, int number)
    {
        BillId = parentId;
        Number = number;
    }
}
