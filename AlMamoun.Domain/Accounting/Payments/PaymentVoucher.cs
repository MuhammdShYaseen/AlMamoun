namespace AlMamoun.Domain.Accounting.Payments;

/// <summary>سند دفع أو قبض أو يومية. الجدول: py000</summary>
public class PaymentVoucher : AggregateRoot, IBranchDocument
{
    public int Number { get; private set; }
    public DateTime Date { get; private set; } = NoDate;
    public string Notes { get; private set; } = string.Empty;
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public int Skip { get; private set; }
    public int Security { get; private set; }  // Security (float)
    public decimal Number1 { get; private set; }  // Num1
    public decimal Number2 { get; private set; }  // Num2
    public Guid TypeId { get; private set; }  // TypeGUID
    public Guid AccountId { get; private set; }  // AccountGUID
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public Guid BranchId { get; private set; }  // BranchGUID

    private PaymentVoucher() { }

    public PaymentVoucher(Guid typeId)
    {
        TypeId = NotEmpty(typeId);
    }

    public void SetBranch(Guid branchId) => BranchId = branchId;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, DateTime? date = null, string? notes = null, decimal? currencyRate = null,
        int? skip = null, int? security = null, decimal? number1 = null, decimal? number2 = null,
        Guid? accountId = null, Guid? currencyId = null, Guid? branchId = null)
    {
        Number = number ?? Number;
        Date = date ?? Date;
        Notes = Limit(notes, Notes, 1000);
        CurrencyRate = currencyRate ?? CurrencyRate;
        Skip = skip ?? Skip;
        Security = security ?? Security;
        Number1 = number1 ?? Number1;
        Number2 = number2 ?? Number2;
        AccountId = accountId ?? AccountId;
        CurrencyId = currencyId ?? CurrencyId;
        BranchId = branchId ?? BranchId;
    }
}
