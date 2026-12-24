namespace AlMamoun.Domain.Inventory.Stores;

/// <summary>بطاقة إعادة تكليف مواد. الجدول: RecostMaterials000</summary>
public class MaterialRecost : AggregateRoot, IBranchDocument
{
    public int Number { get; private set; }
    public Guid InBillId { get; private set; }  // InBillGuid
    public Guid OutBillId { get; private set; }  // OutBillGuid
    public Guid StoreId { get; private set; }  // StoreGuid
    public Guid BranchId { get; private set; }  // BranchGuid
    public int Security { get; private set; }
    public DateTime Date { get; private set; } = NoDate;

    public void SetBranch(Guid branchId) => BranchId = branchId;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, Guid? inBillId = null, Guid? outBillId = null, Guid? storeId = null,
        Guid? branchId = null, int? security = null, DateTime? date = null)
    {
        Number = number ?? Number;
        InBillId = inBillId ?? InBillId;
        OutBillId = outBillId ?? OutBillId;
        StoreId = storeId ?? StoreId;
        BranchId = branchId ?? BranchId;
        Security = security ?? Security;
        Date = date ?? Date;
    }
}
