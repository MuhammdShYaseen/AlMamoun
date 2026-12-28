namespace AlMamoun.Domain.Accounting.Payments;

/// <summary>ربط دفعة بدين. الجدول: bp000</summary>
public class DebtSettlement : AggregateRoot
{
    public Guid DebtLineId { get; private set; }  // DebtGUID
    public Guid PaymentLineId { get; private set; }  // PayGUID

    /// <summary>1 إذا كانت الدفعة دفعة طلبية، لا سطر قيد.</summary>
    public int PayType { get; private set; }

    /// <summary>ما سُدّد من الدين، بالعملة الأساسية وبسعر الدين.</summary>
    public decimal Value { get; private set; }  // Val
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public int PaymentCategory { get; private set; }  // RecType

    /// <summary>1 إذا كان الدين دفعة طلبية، لا سطر قيد.</summary>
    public int DebitType { get; private set; }

    /// <summary>فاتورة الدين. الربط بها يبقى بعد حذف قيدها، ليُنقل إلى قيدها الجديد.</summary>
    public Guid ParentDebitId { get; private set; }  // ParentDebitGUID
    /// <summary>فاتورة الدفعة، كمرتجع يُسدَّد به مبيع.</summary>
    public Guid ParentPayId { get; private set; }  // ParentPayGUID

    /// <summary>ما أُخذ من الدفعة، بالعملة الأساسية وبسعر الدفعة. الأصل يتركه صفراً في الدفعة الأولى.</summary>
    public decimal PayValue { get; private set; }  // PayVal
    public decimal PayCurrencyRate { get; private set; }  // PayCurVal

    /// <summary>ما أُخذ من سطر الدفعة.</summary>
    public decimal TakenFromPayment => PayValue == 0 ? Value : PayValue;

    private DebtSettlement() { }

    /// <summary>ربط داخل قيد واحد، كالدفعة الأولى من الفاتورة.</summary>
    public DebtSettlement(Guid debtLineId, Guid paymentLineId, decimal value, Guid currencyId, decimal currencyRate)
    {
        DebtLineId = NotEmpty(debtLineId);
        PaymentLineId = NotEmpty(paymentLineId);
        Value = PayValue = value;
        CurrencyId = currencyId;
        CurrencyRate = PayCurrencyRate = currencyRate;
    }

    /// <summary>يربط الدفعة بالدين بأكبر مبلغ ممكن، أو يعيد null إذا لم يبق في أحدهما شيء. المصدر: prcEntry_ConnectDebtPay.</summary>
    /// <param name="limit">لا يُربط أكثر منه، بعملة الحساب.</param>
    public static DebtSettlement? Match(DebtLine debt, DebtLine payment, decimal? limit = null)
    {
        Ensure(limit is null or > 0, "SettlementValue", Messages.SettlementValueInvalid);
        if (!debt.IsOpen || !payment.IsOpen)
            return null;
        var amount = Math.Min(debt.InCurrency, payment.InCurrency);
        amount = Math.Min(amount, limit ?? amount);
        return new DebtSettlement(debt.LineId, payment.LineId, debt.Take(amount), debt.CurrencyId, debt.Rate)
        {
            PayValue = payment.Take(amount), PayCurrencyRate = payment.Rate, ParentDebitId = debt.BillId, ParentPayId = payment.BillId
        };
    }

    /// <summary>الدين دفعة طلبية، ومعرّفها في DebtLineId.</summary>
    public DebtSettlement OnOrderPayment()
    {
        DebitType = 1;
        return this;
    }

    /// <summary>يربط الدفعات بالديون بالترتيب المعطى: أول دين بأول دفعة. المصدر: prcEntry_AutoDebtPay.</summary>
    public static List<DebtSettlement> MatchInOrder(IReadOnlyList<DebtLine> debts, IReadOnlyList<DebtLine> payments)
    {
        var result = new List<DebtSettlement>();
        for (int d = 0, p = 0; d < debts.Count && p < payments.Count;)
        {
            if (Match(debts[d], payments[p]) is { } settlement)
                result.Add(settlement);
            if (!debts[d].IsOpen)
                d++;
            if (!payments[p].IsOpen)
                p++;
        }
        return result;
    }

    /// <summary>ينقل الربط إلى سطر آخر بعد إعادة توليد القيد. ما لا يُمرّر يبقى كما هو.</summary>
    public void Relink(Guid? debtLineId = null, Guid? paymentLineId = null)
    {
        DebtLineId = NotEmpty(debtLineId ?? DebtLineId);
        PaymentLineId = NotEmpty(paymentLineId ?? PaymentLineId);
    }

    /// <summary>ربط جديد بالقيم نفسها، بدل ربط حُذف مع قيده القديم.</summary>
    public DebtSettlement Copy() => new()
    {
        DebtLineId = DebtLineId, PaymentLineId = PaymentLineId, PayType = PayType, Value = Value, CurrencyId = CurrencyId, CurrencyRate = CurrencyRate,
        PaymentCategory = PaymentCategory, DebitType = DebitType, ParentDebitId = ParentDebitId, ParentPayId = ParentPayId, PayValue = PayValue,
        PayCurrencyRate = PayCurrencyRate
    };
}
