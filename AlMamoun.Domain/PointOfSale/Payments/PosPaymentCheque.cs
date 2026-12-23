namespace AlMamoun.Domain.PointOfSale.Payments;

/// <summary>شيك أو قسيمة ضمن الدفعة. الجدول: POSPaymentsPackageCheck000</summary>
public class PosPaymentCheque : AggregateRoot
{
    public Guid ParentId { get; private set; }  // ParentID
    public string Name { get; private set; } = string.Empty;
    public decimal Paid { get; private set; }
    public string Number { get; private set; } = string.Empty;
    public Guid Type { get; private set; }
    public string Notes { get; private set; } = string.Empty;
    public Guid CreditAccountId { get; private set; }  // CreditAccID
    public Guid DebitAccountId { get; private set; }  // DebitAccID
    public Guid CurrencyId { get; private set; }  // CurrencyID
    public decimal CurrencyRate { get; private set; }  // CurrencyValue
    public int NewVoucher { get; private set; }
    public Guid ChildId { get; private set; }  // ChildID

    private PosPaymentCheque() { }

    public PosPaymentCheque(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? parentId = null, string? name = null, decimal? paid = null, string? number = null, Guid? type = null,
        string? notes = null, Guid? creditAccountId = null, Guid? debitAccountId = null, Guid? currencyId = null,
        decimal? currencyRate = null, int? newVoucher = null, Guid? childId = null)
    {
        ParentId = parentId ?? ParentId;
        Name = NotBlank(name, Name, 250);
        Paid = paid ?? Paid;
        Number = Limit(number, Number, 250);
        Type = type ?? Type;
        Notes = Limit(notes, Notes, 250);
        CreditAccountId = creditAccountId ?? CreditAccountId;
        DebitAccountId = debitAccountId ?? DebitAccountId;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        NewVoucher = newVoucher ?? NewVoucher;
        ChildId = childId ?? ChildId;
    }
}
