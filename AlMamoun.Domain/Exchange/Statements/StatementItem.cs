namespace AlMamoun.Domain.Exchange.Statements;

/// <summary>حوالة في كشف. الجدول: TrnStatementItems000</summary>
public class StatementItem : Entity
{
    public int Number { get; private set; }
    public int Type { get; private set; }
    public Guid ParentId { get; private set; }  // ParentGUID
    public string Code { get; private set; } = string.Empty;
    public string OriginalCode { get; private set; } = string.Empty;
    public DateTime Date { get; private set; } = NoDate;
    public DateTime DueDate { get; private set; } = NoDate;
    public string StatementNumber { get; private set; } = string.Empty;
    public Guid SenderId { get; private set; }  // SenderGUID
    public Guid Receiver1Id { get; private set; }  // Receiver1_GUID
    public Guid Receiver2Id { get; private set; }  // Receiver2_GUID
    public Guid Receiver3Id { get; private set; }  // Receiver3_GUID
    public int PayType { get; private set; }
    public Guid AccountId { get; private set; }  // AccountGUID
    public decimal Amount { get; private set; }
    public decimal Wages { get; private set; }
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public int WagesType { get; private set; }
    public string Notes { get; private set; } = string.Empty;
    public long BranchMask { get; private set; }  // branchMask
    public decimal Discount { get; private set; }
    public decimal MustCashedAmount { get; private set; }
    public decimal MustPaidAmount { get; private set; }
    public int IsVoucherGenerated { get; private set; }
    public int VoucherState { get; private set; }
    public Guid TransferVoucherId { get; private set; }  // TransferVoucherGuid
    public Guid CreditAccount { get; private set; }  // CreditAcc
    public decimal NetWages { get; private set; }
    public decimal Amount2 { get; private set; }
    public Guid CurrencyId2 { get; private set; }  // CurrencyGUID2
    public decimal CurrencyRate2 { get; private set; }  // CurrencyVal2
    public decimal WagesCost { get; private set; }
    public Guid DestinationId { get; private set; }  // DestinationGUID
    public Guid SourceBranch { get; private set; }
    public Guid DestinationBranch { get; private set; }
    public int DestinationType { get; private set; }
    public string Reason { get; private set; } = string.Empty;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? type = null, string? code = null, string? originalCode = null, DateTime? date = null,
        DateTime? dueDate = null, string? statementNumber = null, Guid? senderId = null, Guid? receiver1Id = null,
        Guid? receiver2Id = null, Guid? receiver3Id = null, int? payType = null, Guid? accountId = null,
        decimal? amount = null, decimal? wages = null, Guid? currencyId = null, decimal? currencyRate = null,
        int? wagesType = null, string? notes = null, long? branchMask = null, decimal? discount = null,
        decimal? mustCashedAmount = null, decimal? mustPaidAmount = null, int? isVoucherGenerated = null,
        int? voucherState = null, Guid? transferVoucherId = null, Guid? creditAccount = null,
        decimal? netWages = null, decimal? amount2 = null, Guid? currencyId2 = null, decimal? currencyRate2 = null,
        decimal? wagesCost = null, Guid? destinationId = null, Guid? sourceBranch = null,
        Guid? destinationBranch = null, int? destinationType = null, string? reason = null)
    {
        Type = type ?? Type;
        Code = Limit(code, Code, 100);
        OriginalCode = Limit(originalCode, OriginalCode, 100);
        Date = date ?? Date;
        DueDate = dueDate ?? DueDate;
        StatementNumber = Limit(statementNumber, StatementNumber, 100);
        SenderId = senderId ?? SenderId;
        Receiver1Id = receiver1Id ?? Receiver1Id;
        Receiver2Id = receiver2Id ?? Receiver2Id;
        Receiver3Id = receiver3Id ?? Receiver3Id;
        PayType = payType ?? PayType;
        AccountId = accountId ?? AccountId;
        Amount = amount ?? Amount;
        Wages = wages ?? Wages;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        WagesType = wagesType ?? WagesType;
        Notes = Limit(notes, Notes, 100);
        BranchMask = branchMask ?? BranchMask;
        Discount = discount ?? Discount;
        MustCashedAmount = mustCashedAmount ?? MustCashedAmount;
        MustPaidAmount = mustPaidAmount ?? MustPaidAmount;
        IsVoucherGenerated = isVoucherGenerated ?? IsVoucherGenerated;
        VoucherState = voucherState ?? VoucherState;
        TransferVoucherId = transferVoucherId ?? TransferVoucherId;
        CreditAccount = creditAccount ?? CreditAccount;
        NetWages = netWages ?? NetWages;
        Amount2 = amount2 ?? Amount2;
        CurrencyId2 = currencyId2 ?? CurrencyId2;
        CurrencyRate2 = currencyRate2 ?? CurrencyRate2;
        WagesCost = wagesCost ?? WagesCost;
        DestinationId = destinationId ?? DestinationId;
        SourceBranch = sourceBranch ?? SourceBranch;
        DestinationBranch = destinationBranch ?? DestinationBranch;
        DestinationType = destinationType ?? DestinationType;
        Reason = Limit(reason, Reason, 250);
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
