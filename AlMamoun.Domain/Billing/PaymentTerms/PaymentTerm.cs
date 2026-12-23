namespace AlMamoun.Domain.Billing.PaymentTerms;

/// <summary>شرط دفع واستحقاق. الجدول: pt000</summary>
public class PaymentTerm : AggregateRoot
{
    public PaymentTermOwner OwnerType { get; private set; }  // Type
    public Guid OwnerId { get; private set; }  // RefGUID
    public int Term { get; private set; }
    public int Days { get; private set; }
    public bool IsDisabled { get; private set; }  // Disable
    public long CalculationOptions { get; private set; }  // CalcOptions
    public Guid CustomerAccountId { get; private set; }  // CustAcc
    public decimal Debit { get; private set; }
    public decimal Credit { get; private set; }
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public DateTime DueDate { get; private set; } = NoDate;
    public bool IsTransferred { get; private set; }  // IsTransfered
    public Guid TypeId { get; private set; }  // TypeGuid
    public DateTime OriginDate { get; private set; } = NoDate;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        PaymentTermOwner? ownerType = null, Guid? ownerId = null, int? term = null, int? days = null,
        bool? isDisabled = null, long? calculationOptions = null, Guid? customerAccountId = null,
        decimal? debit = null, decimal? credit = null, Guid? currencyId = null, decimal? currencyRate = null,
        DateTime? dueDate = null, bool? isTransferred = null, Guid? typeId = null, DateTime? originDate = null)
    {
        OwnerType = ownerType ?? OwnerType;
        OwnerId = ownerId ?? OwnerId;
        Term = term ?? Term;
        Days = days ?? Days;
        IsDisabled = isDisabled ?? IsDisabled;
        CalculationOptions = calculationOptions ?? CalculationOptions;
        CustomerAccountId = customerAccountId ?? CustomerAccountId;
        Debit = debit ?? Debit;
        Credit = credit ?? Credit;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        DueDate = dueDate ?? DueDate;
        IsTransferred = isTransferred ?? IsTransferred;
        TypeId = typeId ?? TypeId;
        OriginDate = originDate ?? OriginDate;
    }

    private readonly List<PaymentTermInstallment> _installments = [];

    public IReadOnlyList<PaymentTermInstallment> Installments => _installments;

    public void AddInstallment(PaymentTermInstallment installment)
    {
        installment.AttachTo(Id);
        _installments.Add(installment);
    }

    public void RemoveInstallment(Guid id) => _installments.RemoveAll(x => x.Id == id);
}
