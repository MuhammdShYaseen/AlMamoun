namespace AlMamoun.Domain.PointOfSale.Sessions;

/// <summary>إعداد نقطة بيع. الجدول: PosConfig000</summary>
public class PosStation : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public string HostName { get; private set; } = string.Empty;
    public DateTime ZeroDate { get; private set; } = NoDate;
    public Guid SalesBillTypeId { get; private set; }  // SalesBT
    public Guid SalesReturnBillTypeId { get; private set; }  // RSalesBT
    public Guid ExternalSalesBillTypeId { get; private set; }  // ExSalesBT
    public Guid ExternalSalesReturnBillTypeId { get; private set; }  // ExRSalesBT
    public Guid CashAccountId { get; private set; }  // CashAccID
    public Guid MediatorAccountId { get; private set; }  // MediatorAccID
    public Guid ZeroCashAccountId { get; private set; }  // ZeroCashAccID
    public Guid AdjustAccountId { get; private set; }  // AdjustAccID
    public Guid EarnestReceiveAccountId { get; private set; }  // EarnestReceiveAccID
    public Guid EarnestRetrieveAccountId { get; private set; }  // EarnestRetrieveAccID
    public Guid ZeroCashEntryId { get; private set; }  // ZeroCashEntryID
    public Guid ExceedAdjustEntryId { get; private set; }  // ExceedAdjustEntryID
    public Guid LossAdjustEntryId { get; private set; }  // LossAdjustEntryID
    public Guid EarnestReceiveEntryId { get; private set; }  // EarnestReceiveEntryID
    public Guid EarnestRetrieveEntryId { get; private set; }  // EarnestRetrieveEntryID
    public Guid TransferType { get; private set; }
    public Guid ReserveStore { get; private set; }
    public Guid BranchId { get; private set; }  // BranchID
    public Guid ReturnVoucherType { get; private set; }
    public Guid TaxType { get; private set; }
    public string Password { get; private set; } = string.Empty;
    public int UseGroupsBillTypes { get; private set; }  // UseGroupsBT
    public int UseExclusiveBillTypes { get; private set; }  // UseExclusiveBT
    public Guid ExtBranchId { get; private set; }  // ExtBranchID
    public decimal CeNumber { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? hostName = null, DateTime? zeroDate = null, Guid? salesBillTypeId = null,
        Guid? salesReturnBillTypeId = null, Guid? externalSalesBillTypeId = null,
        Guid? externalSalesReturnBillTypeId = null, Guid? cashAccountId = null, Guid? mediatorAccountId = null,
        Guid? zeroCashAccountId = null, Guid? adjustAccountId = null, Guid? earnestReceiveAccountId = null,
        Guid? earnestRetrieveAccountId = null, Guid? zeroCashEntryId = null, Guid? exceedAdjustEntryId = null,
        Guid? lossAdjustEntryId = null, Guid? earnestReceiveEntryId = null, Guid? earnestRetrieveEntryId = null,
        Guid? transferType = null, Guid? reserveStore = null, Guid? branchId = null, Guid? returnVoucherType = null,
        Guid? taxType = null, string? password = null, int? useGroupsBillTypes = null,
        int? useExclusiveBillTypes = null, Guid? extBranchId = null, decimal? ceNumber = null)
    {
        Number = number ?? Number;
        HostName = Limit(hostName, HostName, 256);
        ZeroDate = zeroDate ?? ZeroDate;
        SalesBillTypeId = salesBillTypeId ?? SalesBillTypeId;
        SalesReturnBillTypeId = salesReturnBillTypeId ?? SalesReturnBillTypeId;
        ExternalSalesBillTypeId = externalSalesBillTypeId ?? ExternalSalesBillTypeId;
        ExternalSalesReturnBillTypeId = externalSalesReturnBillTypeId ?? ExternalSalesReturnBillTypeId;
        CashAccountId = cashAccountId ?? CashAccountId;
        MediatorAccountId = mediatorAccountId ?? MediatorAccountId;
        ZeroCashAccountId = zeroCashAccountId ?? ZeroCashAccountId;
        AdjustAccountId = adjustAccountId ?? AdjustAccountId;
        EarnestReceiveAccountId = earnestReceiveAccountId ?? EarnestReceiveAccountId;
        EarnestRetrieveAccountId = earnestRetrieveAccountId ?? EarnestRetrieveAccountId;
        ZeroCashEntryId = zeroCashEntryId ?? ZeroCashEntryId;
        ExceedAdjustEntryId = exceedAdjustEntryId ?? ExceedAdjustEntryId;
        LossAdjustEntryId = lossAdjustEntryId ?? LossAdjustEntryId;
        EarnestReceiveEntryId = earnestReceiveEntryId ?? EarnestReceiveEntryId;
        EarnestRetrieveEntryId = earnestRetrieveEntryId ?? EarnestRetrieveEntryId;
        TransferType = transferType ?? TransferType;
        ReserveStore = reserveStore ?? ReserveStore;
        BranchId = branchId ?? BranchId;
        ReturnVoucherType = returnVoucherType ?? ReturnVoucherType;
        TaxType = taxType ?? TaxType;
        Password = Limit(password, Password, 256);
        UseGroupsBillTypes = useGroupsBillTypes ?? UseGroupsBillTypes;
        UseExclusiveBillTypes = useExclusiveBillTypes ?? UseExclusiveBillTypes;
        ExtBranchId = extBranchId ?? ExtBranchId;
        CeNumber = ceNumber ?? CeNumber;
    }
}
