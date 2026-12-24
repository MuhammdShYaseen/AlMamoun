namespace AlMamoun.Domain.Distribution.Distributors;

/// <summary>تسوية يومية لموزع. الجدول: DistPaid000</summary>
public class DistributorSettlement : AggregateRoot, IBranchDocument
{
    public int Number { get; private set; }
    public Guid DistributorId { get; private set; }  // DistGUID
    public DateTime Date { get; private set; } = NoDate;
    public decimal NetLoadValue { get; private set; }
    public decimal BonusValue { get; private set; }
    public decimal DiscountValue { get; private set; }
    public decimal DebtsGranted { get; private set; }
    public decimal DebtsCollected { get; private set; }
    public Guid AccountPaidId { get; private set; }  // AccPaidGuid
    public Guid EntryId { get; private set; }  // EntryGuid
    public int Security { get; private set; }
    public int EntryNumber { get; private set; }
    public bool ClosePaidState { get; private set; }
    public Guid SalesmanId { get; private set; }  // SalesManGuid
    public Guid SalesmanStoreId { get; private set; }  // SalesManStoreGuid
    public Guid EntryTypeId { get; private set; }  // EntryTypeGuid
    public Guid BranchId { get; private set; }  // BranchGuid

    private DistributorSettlement() { }

    public DistributorSettlement(Guid distributorId)
    {
        DistributorId = NotEmpty(distributorId);
    }

    public void SetBranch(Guid branchId) => BranchId = branchId;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, DateTime? date = null, decimal? netLoadValue = null, decimal? bonusValue = null,
        decimal? discountValue = null, decimal? debtsGranted = null, decimal? debtsCollected = null,
        Guid? accountPaidId = null, Guid? entryId = null, int? security = null, int? entryNumber = null,
        bool? closePaidState = null, Guid? salesmanId = null, Guid? salesmanStoreId = null, Guid? entryTypeId = null,
        Guid? branchId = null)
    {
        Number = number ?? Number;
        Date = date ?? Date;
        NetLoadValue = netLoadValue ?? NetLoadValue;
        BonusValue = bonusValue ?? BonusValue;
        DiscountValue = discountValue ?? DiscountValue;
        DebtsGranted = debtsGranted ?? DebtsGranted;
        DebtsCollected = debtsCollected ?? DebtsCollected;
        AccountPaidId = accountPaidId ?? AccountPaidId;
        EntryId = entryId ?? EntryId;
        Security = security ?? Security;
        EntryNumber = entryNumber ?? EntryNumber;
        ClosePaidState = closePaidState ?? ClosePaidState;
        SalesmanId = salesmanId ?? SalesmanId;
        SalesmanStoreId = salesmanStoreId ?? SalesmanStoreId;
        EntryTypeId = entryTypeId ?? EntryTypeId;
        BranchId = branchId ?? BranchId;
    }
}
