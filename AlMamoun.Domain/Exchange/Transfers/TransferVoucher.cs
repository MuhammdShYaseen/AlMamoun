namespace AlMamoun.Domain.Exchange.Transfers;

/// <summary>حوالة. الجدول: TrnTransferVoucher000</summary>
public class TransferVoucher : AggregateRoot, IBranchCard
{
    public int Type { get; private set; }
    public int Number { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string OriginalCode { get; private set; } = string.Empty;
    public Guid SourceBranch { get; private set; }
    public DateTime Date { get; private set; } = NoDate;
    public DateTime DueDate { get; private set; } = NoDate;
    public string StatementNumber { get; private set; } = string.Empty;
    public Guid DestinationBranch { get; private set; }
    public Guid SenderId { get; private set; }  // SenderGUID
    public Guid Receiver1Id { get; private set; }  // Receiver1_GUID
    public Guid Receiver2Id { get; private set; }  // Receiver2_GUID
    public Guid Receiver3Id { get; private set; }  // Receiver3_GUID
    public int PayType { get; private set; }
    public Guid AccountId { get; private set; }  // AccountGUID
    public TransferState State { get; private set; }
    public decimal Amount { get; private set; }
    public decimal MustPaidAmount { get; private set; }
    public decimal Wages { get; private set; }
    public decimal PaidWages { get; private set; }
    public decimal WagesDiscount { get; private set; }  // WagesDisc
    public decimal WagesExtra { get; private set; }
    public decimal ReturnWages { get; private set; }
    public decimal NotPaidWages { get; private set; }
    public decimal NetWages { get; private set; }
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public int WagesType { get; private set; }
    public DateTime SendDate { get; private set; } = NoDate;
    public int Approved { get; private set; }
    public string Notes { get; private set; } = string.Empty;
    public int Security { get; private set; }
    public int InternalNumber { get; private set; }  // InternalNum (float)
    public long BranchMask { get; private set; }  // branchMask
    public int Cashed { get; private set; }
    public int Paid { get; private set; }  // paid
    public int Notified { get; private set; }
    public decimal MustCashedAmount { get; private set; }
    public int IsFromStatement { get; private set; }
    public Guid StatementId { get; private set; }  // StatementGuid
    public TransferState PreviousState { get; private set; }
    public Guid IncomingStatementPaidId { get; private set; }  // InStatementPayedGuid
    public int IsReturned { get; private set; }
    public Guid CashAccountId { get; private set; }  // CashAccGuid
    public int IsFromReturned { get; private set; }
    public DateTime TransferTime { get; private set; } = NoDate;  // TrnTime
    public int LockFlag { get; private set; }
    public Guid PayCurrency { get; private set; }
    public decimal PayCurrencyRate { get; private set; }  // PayCurrencyVal
    public Guid ExchangeCurrency { get; private set; }  // exchangeCurrency
    public decimal ExchangeCurrencyRate { get; private set; }  // exchangeCurrencyVal
    public decimal DestinationBranchWages { get; private set; }  // DestBranchWages
    public decimal DestinationRecordedAmount { get; private set; }  // DestRecordedAmount
    public Guid WagesTypeId { get; private set; }  // WagesTypeGuid
    public Guid OutStatementId { get; private set; }  // OutStatementGuid
    public int AgentPaid { get; private set; }
    public int SourceType { get; private set; }
    public int DestinationType { get; private set; }
    public Guid AgentBranch { get; private set; }
    public decimal WagesCost { get; private set; }
    public string PayVoucherCode { get; private set; } = string.Empty;
    public Guid DestinationId { get; private set; }  // DestinationGUID
    public int Number2 { get; private set; }
    public string Reason { get; private set; } = string.Empty;
    public int Closed { get; private set; }
    public Guid SenderUserId { get; private set; }  // SenderUserGuid
    public Guid ReceiverUserId { get; private set; }  // RecieverUserGuid
    public int PrintTimes { get; private set; }
    public string CashReceiptCode { get; private set; } = string.Empty;  // CashRecieptCode
    public Guid UpdatedReceiver1 { get; private set; }  // UpdatedReciever1
    public Guid UpdatedReceiver2 { get; private set; }  // UpdatedReciever2
    public Guid SenderCenterId { get; private set; }  // SenderCenterGuid
    public Guid ReceiverCenterId { get; private set; }  // RecieverCenterGuid
    public int PayPrintTimes { get; private set; }
    public bool IsRecycled { get; private set; }
    public decimal RoundAmount { get; private set; }
    public decimal ReturnAmount { get; private set; }
    public bool LocalCurrencyWages { get; private set; }  // bLocalCurrencyWages
    public bool DiscountAllWages { get; private set; }  // bDiscountAllWages
    public decimal WagesRatio { get; private set; }
    public bool InverseExchangeCurrencyRate { get; private set; }  // InverseExchangeCurrencyVal
    public bool InverseCashCurrencyRate { get; private set; }  // InverseCashCurrencyVal
    public Guid BankOrderId { get; private set; }  // BankOrderGuid
    public Guid CommissionCurrencyId { get; private set; }  // CommissionCurrencyGUID
    public int CanBePaidAtDestinationBranchOnly { get; private set; }  // CanBePayidAtDistBranchOnly

    private TransferVoucher() { }

    public TransferVoucher(Guid sourceBranch, Guid destinationBranch)
    {
        SourceBranch = NotEmpty(sourceBranch);
        DestinationBranch = NotEmpty(destinationBranch);
    }

    public void SetBranches(long mask) => BranchMask = mask;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? code = null, string? originalCode = null, DateTime? date = null,
        DateTime? dueDate = null, string? statementNumber = null, DateTime? sendDate = null, int? approved = null,
        string? notes = null, int? security = null, int? internalNumber = null, long? branchMask = null,
        int? notified = null, int? isFromStatement = null, Guid? statementId = null,
        Guid? incomingStatementPaidId = null, int? isReturned = null, int? isFromReturned = null,
        DateTime? transferTime = null, int? lockFlag = null, Guid? outStatementId = null,
        string? payVoucherCode = null, int? number2 = null, string? reason = null, int? closed = null,
        int? printTimes = null, string? cashReceiptCode = null, int? payPrintTimes = null, bool? isRecycled = null,
        Guid? bankOrderId = null, int? canBePaidAtDestinationBranchOnly = null)
    {
        Number = number ?? Number;
        Code = Limit(code, Code, 100);
        OriginalCode = Limit(originalCode, OriginalCode, 100);
        Date = date ?? Date;
        DueDate = dueDate ?? DueDate;
        StatementNumber = Limit(statementNumber, StatementNumber, 100);
        SendDate = sendDate ?? SendDate;
        Approved = approved ?? Approved;
        Notes = Limit(notes, Notes, 100);
        Security = security ?? Security;
        InternalNumber = internalNumber ?? InternalNumber;
        BranchMask = branchMask ?? BranchMask;
        Notified = notified ?? Notified;
        IsFromStatement = isFromStatement ?? IsFromStatement;
        StatementId = statementId ?? StatementId;
        IncomingStatementPaidId = incomingStatementPaidId ?? IncomingStatementPaidId;
        IsReturned = isReturned ?? IsReturned;
        IsFromReturned = isFromReturned ?? IsFromReturned;
        TransferTime = transferTime ?? TransferTime;
        LockFlag = lockFlag ?? LockFlag;
        OutStatementId = outStatementId ?? OutStatementId;
        PayVoucherCode = Limit(payVoucherCode, PayVoucherCode, 100);
        Number2 = number2 ?? Number2;
        Reason = Limit(reason, Reason, 250);
        Closed = closed ?? Closed;
        PrintTimes = printTimes ?? PrintTimes;
        CashReceiptCode = Limit(cashReceiptCode, CashReceiptCode, 100);
        PayPrintTimes = payPrintTimes ?? PayPrintTimes;
        IsRecycled = isRecycled ?? IsRecycled;
        BankOrderId = bankOrderId ?? BankOrderId;
        CanBePaidAtDestinationBranchOnly = canBePaidAtDestinationBranchOnly ?? CanBePaidAtDestinationBranchOnly;
    }

    /// <summary>المرسل والمستلمون والفروع. يعدّل القيم الممررة فقط.</summary>
    public void SetParties(
        int? type = null, Guid? senderId = null, Guid? receiver1Id = null, Guid? receiver2Id = null,
        Guid? receiver3Id = null, int? payType = null, int? wagesType = null, int? agentPaid = null,
        int? sourceType = null, int? destinationType = null, Guid? agentBranch = null, Guid? destinationId = null,
        Guid? senderUserId = null, Guid? receiverUserId = null, Guid? updatedReceiver1 = null,
        Guid? updatedReceiver2 = null, Guid? senderCenterId = null, Guid? receiverCenterId = null)
    {
        Type = type ?? Type;
        SenderId = senderId ?? SenderId;
        Receiver1Id = receiver1Id ?? Receiver1Id;
        Receiver2Id = receiver2Id ?? Receiver2Id;
        Receiver3Id = receiver3Id ?? Receiver3Id;
        PayType = payType ?? PayType;
        WagesType = wagesType ?? WagesType;
        AgentPaid = agentPaid ?? AgentPaid;
        SourceType = sourceType ?? SourceType;
        DestinationType = destinationType ?? DestinationType;
        AgentBranch = agentBranch ?? AgentBranch;
        DestinationId = destinationId ?? DestinationId;
        SenderUserId = senderUserId ?? SenderUserId;
        ReceiverUserId = receiverUserId ?? ReceiverUserId;
        UpdatedReceiver1 = updatedReceiver1 ?? UpdatedReceiver1;
        UpdatedReceiver2 = updatedReceiver2 ?? UpdatedReceiver2;
        SenderCenterId = senderCenterId ?? SenderCenterId;
        ReceiverCenterId = receiverCenterId ?? ReceiverCenterId;
    }

    /// <summary>الأجور والعمولات. يعدّل القيم الممررة فقط.</summary>
    public void SetWages(
        decimal? wages = null, decimal? paidWages = null, decimal? wagesDiscount = null, decimal? wagesExtra = null,
        decimal? returnWages = null, decimal? notPaidWages = null, decimal? netWages = null,
        decimal? destinationBranchWages = null, Guid? wagesTypeId = null, decimal? wagesCost = null,
        bool? localCurrencyWages = null, bool? discountAllWages = null, decimal? wagesRatio = null,
        Guid? commissionCurrencyId = null)
    {
        Wages = wages ?? Wages;
        PaidWages = paidWages ?? PaidWages;
        WagesDiscount = wagesDiscount ?? WagesDiscount;
        WagesExtra = wagesExtra ?? WagesExtra;
        ReturnWages = returnWages ?? ReturnWages;
        NotPaidWages = notPaidWages ?? NotPaidWages;
        NetWages = netWages ?? NetWages;
        DestinationBranchWages = destinationBranchWages ?? DestinationBranchWages;
        WagesTypeId = wagesTypeId ?? WagesTypeId;
        WagesCost = wagesCost ?? WagesCost;
        LocalCurrencyWages = localCurrencyWages ?? LocalCurrencyWages;
        DiscountAllWages = discountAllWages ?? DiscountAllWages;
        WagesRatio = wagesRatio ?? WagesRatio;
        CommissionCurrencyId = commissionCurrencyId ?? CommissionCurrencyId;
    }

    /// <summary>المبالغ والعملات. يعدّل القيم الممررة فقط.</summary>
    public void SetAmounts(
        Guid? accountId = null, decimal? amount = null, decimal? mustPaidAmount = null, Guid? currencyId = null,
        decimal? currencyRate = null, int? cashed = null, int? paid = null, decimal? mustCashedAmount = null,
        Guid? cashAccountId = null, Guid? payCurrency = null, decimal? payCurrencyRate = null,
        Guid? exchangeCurrency = null, decimal? exchangeCurrencyRate = null,
        decimal? destinationRecordedAmount = null, decimal? roundAmount = null, decimal? returnAmount = null,
        bool? inverseExchangeCurrencyRate = null, bool? inverseCashCurrencyRate = null)
    {
        AccountId = accountId ?? AccountId;
        Amount = amount ?? Amount;
        MustPaidAmount = mustPaidAmount ?? MustPaidAmount;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        Cashed = cashed ?? Cashed;
        Paid = paid ?? Paid;
        MustCashedAmount = mustCashedAmount ?? MustCashedAmount;
        CashAccountId = cashAccountId ?? CashAccountId;
        PayCurrency = payCurrency ?? PayCurrency;
        PayCurrencyRate = payCurrencyRate ?? PayCurrencyRate;
        ExchangeCurrency = exchangeCurrency ?? ExchangeCurrency;
        ExchangeCurrencyRate = exchangeCurrencyRate ?? ExchangeCurrencyRate;
        DestinationRecordedAmount = destinationRecordedAmount ?? DestinationRecordedAmount;
        RoundAmount = roundAmount ?? RoundAmount;
        ReturnAmount = returnAmount ?? ReturnAmount;
        InverseExchangeCurrencyRate = inverseExchangeCurrencyRate ?? InverseExchangeCurrencyRate;
        InverseCashCurrencyRate = inverseCashCurrencyRate ?? InverseCashCurrencyRate;
    }

    private readonly List<TransferPartialPayment> _partialPayments = [];
    private readonly List<TransferHistoryEntry> _history = [];

    public IReadOnlyList<TransferPartialPayment> PartialPayments => _partialPayments;
    public IReadOnlyList<TransferHistoryEntry> History => _history;

    public void AddPartialPayment(TransferPartialPayment partialPayment)
    {
        partialPayment.AttachTo(Id);
        _partialPayments.Add(partialPayment);
    }

    public void RemovePartialPayment(Guid id) => _partialPayments.RemoveAll(x => x.Id == id);

    internal void AddHistory(TransferHistoryEntry history)
    {
        history.AttachTo(Id, _history.Count == 0 ? 1 : _history.Max(x => x.Number) + 1);
        _history.Add(history);
    }

    public bool IsClosed => State is TransferState.Closed or TransferState.Cancelled;

    /// <summary>
    /// ينقل الحوالة إلى حالة جديدة ويسجل الإجراء. المصدر: prcTrnSetVoucherState.
    /// القاعدة تحدد اسم الإجراء لكل انتقال، لكنها لا تقيّد الانتقالات نفسها.
    /// </summary>
    public void ChangeState(TransferState newState, Guid userId, Guid branchId, DateTime now)
    {
        Ensure(newState != State, "TransferState", Messages.TransferSameState);
        Ensure(!IsClosed, "TransferState", Messages.TransferClosed, State.ToText());

        PreviousState = State;
        State = newState;
        AddHistory(new TransferHistoryEntry(stateBefore: PreviousState, stateAfter: State,
            procType: ProcessOf(PreviousState, State), userId: userId, branch: branchId, dateTime: now));
    }

    private static TransferProcess ProcessOf(TransferState from, TransferState to) => (from, to) switch
    {
        (_, TransferState.SuspendedBeforeReceipt or TransferState.SuspendedBySender) => TransferProcess.Suspend,
        (TransferState.SuspendedBeforeReceipt, TransferState.NewCash) => TransferProcess.Reactivate,
        (TransferState.SuspendedBySender, TransferState.ReceivedFromSender) => TransferProcess.Reactivate,
        (_, TransferState.ReceivedFromSender) => TransferProcess.Receive,
        (_, TransferState.ReturnedInstantly) => TransferProcess.ReturnInstantly,
        (_, TransferState.ApprovedBySender) => TransferProcess.ApproveBySender,
        (_, TransferState.ApprovedByReceiver) => TransferProcess.ApproveByReceiver,
        (_, TransferState.Returned) => TransferProcess.Return,
        (_, TransferState.PaidToReceiver or TransferState.ReturnedToSender) => TransferProcess.Pay,
        (_, TransferState.SenderNotified or TransferState.ReceiverNotified) => TransferProcess.Notify,
        (_, TransferState.Closed) => TransferProcess.Close,
        (_, TransferState.Cancelled) => TransferProcess.Cancel,
        (_, TransferState.Rejected) => TransferProcess.Reject,
        (_, TransferState.PartiallyPaid) => TransferProcess.PayPart,
        _ => TransferProcess.None
    };
}
