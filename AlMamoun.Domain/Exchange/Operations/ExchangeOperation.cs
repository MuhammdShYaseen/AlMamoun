namespace AlMamoun.Domain.Exchange.Operations;

/// <summary>عملية صرافة. الجدول: TrnExchange000</summary>
public class ExchangeOperation : AggregateRoot
{
    public int Number { get; private set; }
    public decimal CashAmount { get; private set; }
    public Guid CashCurrency { get; private set; }
    public decimal CashCurrencyRate { get; private set; }  // CashCurrencyVal
    public Guid CashAccount { get; private set; }  // CashAcc
    public decimal PayAmount { get; private set; }
    public Guid PayCurrency { get; private set; }
    public decimal PayCurrencyRate { get; private set; }  // PayCurrencyVal
    public Guid PayAccount { get; private set; }  // PayAcc
    public string Note { get; private set; } = string.Empty;
    public Guid BranchId { get; private set; }  // BranchGuid
    public DateTime Date { get; private set; } = NoDate;
    public Guid TypeId { get; private set; }  // TypeGuid
    public int Security { get; private set; }
    public Guid EntryId { get; private set; }  // EntryGuid
    public Guid VoucherId { get; private set; }  // VoucherGuid
    public decimal RoundValue { get; private set; }
    public int RoundDir { get; private set; }
    public int CustomerType { get; private set; }
    public decimal CashRoundAmount { get; private set; }
    public decimal PayRoundAmount { get; private set; }
    public decimal CashCurrencyBalance { get; private set; }  // CashCurBalance
    public decimal CashAverageValue { get; private set; }  // CashAvgVal
    public decimal PayCurrencyBalance { get; private set; }  // PayCurBalance
    public decimal PayAverageValue { get; private set; }  // PayAvgVal
    public int OpType { get; private set; }
    public Guid RoundCurrency { get; private set; }
    public decimal RoundCurrencyRate { get; private set; }  // RoundCurrencyVal
    public string CustomerName { get; private set; } = string.Empty;
    public string CustomerIdentityNo { get; private set; } = string.Empty;  // CutomerIdentityNo
    public string CashNote { get; private set; } = string.Empty;
    public string PayNote { get; private set; } = string.Empty;
    public bool Simple { get; private set; }  // bSimple
    public Guid EvaluationCurrency { get; private set; }  // EvlCurrency
    public decimal EvaluationCurrencyRate { get; private set; }  // EvlCurrencyVal
    public string Reason { get; private set; } = string.Empty;
    public int InternalNumber { get; private set; }
    public Guid CustomerId { get; private set; }  // CustomerGuid
    public decimal CommissionAmount { get; private set; }
    public decimal CommissionRatio { get; private set; }
    public decimal CommissionNet { get; private set; }
    public Guid CommissionCurrency { get; private set; }
    public Guid CancelEntryId { get; private set; }  // CancelEntryGuid
    public Guid UserId { get; private set; }  // UserGuid

    private ExchangeOperation() { }

    public ExchangeOperation(Guid typeId)
    {
        TypeId = NotEmpty(typeId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, decimal? cashAmount = null, Guid? cashCurrency = null, decimal? cashCurrencyRate = null,
        Guid? cashAccount = null, decimal? payAmount = null, Guid? payCurrency = null,
        decimal? payCurrencyRate = null, Guid? payAccount = null, string? note = null, Guid? branchId = null,
        DateTime? date = null, int? security = null, Guid? entryId = null, Guid? voucherId = null,
        decimal? roundValue = null, int? roundDir = null, int? customerType = null, decimal? cashRoundAmount = null,
        decimal? payRoundAmount = null, decimal? cashCurrencyBalance = null, decimal? cashAverageValue = null,
        decimal? payCurrencyBalance = null, decimal? payAverageValue = null, int? opType = null,
        Guid? roundCurrency = null, decimal? roundCurrencyRate = null, string? customerName = null,
        string? customerIdentityNo = null, string? cashNote = null, string? payNote = null, bool? simple = null,
        Guid? evaluationCurrency = null, decimal? evaluationCurrencyRate = null, string? reason = null,
        int? internalNumber = null, Guid? customerId = null, decimal? commissionAmount = null,
        decimal? commissionRatio = null, decimal? commissionNet = null, Guid? commissionCurrency = null,
        Guid? cancelEntryId = null, Guid? userId = null)
    {
        Number = number ?? Number;
        CashAmount = cashAmount ?? CashAmount;
        CashCurrency = cashCurrency ?? CashCurrency;
        CashCurrencyRate = cashCurrencyRate ?? CashCurrencyRate;
        CashAccount = cashAccount ?? CashAccount;
        PayAmount = payAmount ?? PayAmount;
        PayCurrency = payCurrency ?? PayCurrency;
        PayCurrencyRate = payCurrencyRate ?? PayCurrencyRate;
        PayAccount = payAccount ?? PayAccount;
        Note = Limit(note, Note, 250);
        BranchId = branchId ?? BranchId;
        Date = date ?? Date;
        Security = security ?? Security;
        EntryId = entryId ?? EntryId;
        VoucherId = voucherId ?? VoucherId;
        RoundValue = roundValue ?? RoundValue;
        RoundDir = roundDir ?? RoundDir;
        CustomerType = customerType ?? CustomerType;
        CashRoundAmount = cashRoundAmount ?? CashRoundAmount;
        PayRoundAmount = payRoundAmount ?? PayRoundAmount;
        CashCurrencyBalance = cashCurrencyBalance ?? CashCurrencyBalance;
        CashAverageValue = cashAverageValue ?? CashAverageValue;
        PayCurrencyBalance = payCurrencyBalance ?? PayCurrencyBalance;
        PayAverageValue = payAverageValue ?? PayAverageValue;
        OpType = opType ?? OpType;
        RoundCurrency = roundCurrency ?? RoundCurrency;
        RoundCurrencyRate = roundCurrencyRate ?? RoundCurrencyRate;
        CustomerName = Limit(customerName, CustomerName, 250);
        CustomerIdentityNo = Limit(customerIdentityNo, CustomerIdentityNo, 250);
        CashNote = Limit(cashNote, CashNote, 250);
        PayNote = Limit(payNote, PayNote, 250);
        Simple = simple ?? Simple;
        EvaluationCurrency = evaluationCurrency ?? EvaluationCurrency;
        EvaluationCurrencyRate = evaluationCurrencyRate ?? EvaluationCurrencyRate;
        Reason = Limit(reason, Reason, 100);
        InternalNumber = internalNumber ?? InternalNumber;
        CustomerId = customerId ?? CustomerId;
        CommissionAmount = commissionAmount ?? CommissionAmount;
        CommissionRatio = commissionRatio ?? CommissionRatio;
        CommissionNet = commissionNet ?? CommissionNet;
        CommissionCurrency = commissionCurrency ?? CommissionCurrency;
        CancelEntryId = cancelEntryId ?? CancelEntryId;
        UserId = userId ?? UserId;
    }

    private readonly List<ExchangeOperationItem> _items = [];

    public IReadOnlyList<ExchangeOperationItem> Items => _items;

    public void AddItem(ExchangeOperationItem item)
    {
        item.AttachTo(Id, _items.Count == 0 ? 1 : _items.Max(x => x.Number) + 1);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);
}
