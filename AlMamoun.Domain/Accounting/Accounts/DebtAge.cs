namespace AlMamoun.Domain.Accounting.Accounts;

/// <summary>
/// جزء من رصيد افتتاحي بتاريخه الأصلي في الملف السابق. يكتبه تدوير السنة، حتى لا يصير عمر الديون كلها من أول السنة. الجدول: Ages000
/// </summary>
public class DebtAge : AggregateRoot
{
    /// <summary>سطر القيد الافتتاحي، أو قلم فاتورة أول المدة.</summary>
    public Guid ReferenceId { get; private set; }  // RefGUID
    public DateTime Date { get; private set; } = NoDate;
    /// <summary>بالعملة الأساسية، وللبضاعة كمية.</summary>
    public decimal Value { get; private set; }  // Val
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public DebtAgeType Type { get; private set; }

    private DebtAge() { }

    public DebtAge(DebtAgeType type, Guid referenceId, DateTime date, decimal value, Guid currencyId = default, decimal currencyRate = 0)
    {
        Type = type;
        ReferenceId = NotEmpty(referenceId);
        Date = date;
        Value = value;
        CurrencyId = currencyId;
        CurrencyRate = currencyRate;
    }
}
