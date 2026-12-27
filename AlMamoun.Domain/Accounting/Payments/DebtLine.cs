namespace AlMamoun.Domain.Accounting.Payments;

/// <summary>سطر قيد يُربط بغيره، ديناً كان أو دفعة، وما بقي منه دون ربط.</summary>
/// <param name="lineId">سطر القيد.</param>
/// <param name="currencyId">عملة الحساب. المطابقة بها، حتى يُغلق الدين بالمبلغ نفسه ولو تغيّر سعرها بين الدين والدفعة.</param>
/// <param name="rate">سعر عملة الحساب في هذا السطر.</param>
/// <param name="remaining">ما بقي بالعملة الأساسية.</param>
/// <param name="billId">فاتورة السطر، أو Guid.Empty.</param>
public sealed class DebtLine(Guid lineId, Guid currencyId, decimal rate, decimal remaining, Guid billId)
{
    public Guid LineId { get; } = lineId;
    public Guid CurrencyId { get; } = currencyId;
    public decimal Rate { get; } = rate == 0 ? 1 : rate;
    public decimal Remaining { get; private set; } = remaining;
    public Guid BillId { get; } = billId;

    public bool IsOpen => Remaining > Tolerance.Price;

    internal decimal InCurrency => Remaining / Rate;

    /// <summary>يأخذ المبلغ من المتبقي، ويعيده بالعملة الأساسية. الباقي كله يؤخذ كما هو، حتى لا يترك التحويل كسراً.</summary>
    internal decimal Take(decimal amount)
    {
        var value = amount >= InCurrency ? Remaining : amount * Rate;
        Remaining -= value;
        return value;
    }
}
