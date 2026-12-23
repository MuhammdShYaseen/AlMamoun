namespace AlMamoun.Domain.Manufacturing.Planning;

/// <summary>محضر انحراف الاستهلاك. الجدول: expQtyRepHdr000</summary>
public class ConsumptionVariance : AggregateRoot
{
    public int Number { get; private set; }
    public DateTime StartDate { get; private set; } = NoDate;
    public DateTime EndDate { get; private set; } = NoDate;
    public Guid CostCenter { get; private set; }
    public Guid GroupId { get; private set; }  // GrpGuid
    public Guid RepSourceId { get; private set; }  // RepSrcGuid
    public int SemiMaterialRequiredFlag { get; private set; }  // SemiMatReqFlag
    public int SecLevel { get; private set; }
    public Guid InBillId { get; private set; }  // InBillGuid
    public Guid InBillTypeId { get; private set; }  // InBillTypeGuid
    public Guid InStoreId { get; private set; }  // InStoreGuid
    public DateTime InRepDate { get; private set; } = NoDate;
    public Guid InAgentAccount { get; private set; }  // InAgentAcc
    public Guid OutBillId { get; private set; }  // OutBillGuid
    public Guid OutBillTypeId { get; private set; }  // OutBillTypeGuid
    public Guid OutStoreId { get; private set; }  // OutStoreGuid
    public DateTime OutRepDate { get; private set; } = NoDate;
    public Guid OutAgentAccount { get; private set; }  // OutAgentAcc
    public int InGenerateBill { get; private set; }  // InGenBill
    public int OutGenerateBill { get; private set; }  // OutGenBill

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, DateTime? startDate = null, DateTime? endDate = null, Guid? costCenter = null,
        Guid? groupId = null, Guid? repSourceId = null, int? semiMaterialRequiredFlag = null, int? secLevel = null,
        Guid? inBillId = null, Guid? inBillTypeId = null, Guid? inStoreId = null, DateTime? inRepDate = null,
        Guid? inAgentAccount = null, Guid? outBillId = null, Guid? outBillTypeId = null, Guid? outStoreId = null,
        DateTime? outRepDate = null, Guid? outAgentAccount = null, int? inGenerateBill = null,
        int? outGenerateBill = null)
    {
        Number = number ?? Number;
        StartDate = startDate ?? StartDate;
        EndDate = endDate ?? EndDate;
        CostCenter = costCenter ?? CostCenter;
        GroupId = groupId ?? GroupId;
        RepSourceId = repSourceId ?? RepSourceId;
        SemiMaterialRequiredFlag = semiMaterialRequiredFlag ?? SemiMaterialRequiredFlag;
        SecLevel = secLevel ?? SecLevel;
        InBillId = inBillId ?? InBillId;
        InBillTypeId = inBillTypeId ?? InBillTypeId;
        InStoreId = inStoreId ?? InStoreId;
        InRepDate = inRepDate ?? InRepDate;
        InAgentAccount = inAgentAccount ?? InAgentAccount;
        OutBillId = outBillId ?? OutBillId;
        OutBillTypeId = outBillTypeId ?? OutBillTypeId;
        OutStoreId = outStoreId ?? OutStoreId;
        OutRepDate = outRepDate ?? OutRepDate;
        OutAgentAccount = outAgentAccount ?? OutAgentAccount;
        InGenerateBill = inGenerateBill ?? InGenerateBill;
        OutGenerateBill = outGenerateBill ?? OutGenerateBill;
    }

    private readonly List<ConsumptionVarianceItem> _items = [];

    public IReadOnlyList<ConsumptionVarianceItem> Items => _items;

    public void AddItem(ConsumptionVarianceItem item)
    {
        item.AttachTo(Id);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);
}
