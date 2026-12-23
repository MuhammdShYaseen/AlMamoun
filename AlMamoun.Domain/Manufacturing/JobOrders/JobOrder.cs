namespace AlMamoun.Domain.Manufacturing.JobOrders;

/// <summary>أمر تشغيل. الجدول: JobOrder000</summary>
public class JobOrder : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public string Name { get; private set; } = string.Empty;
    public Guid FormId { get; private set; }  // FormGuid
    public Guid ProductionLine { get; private set; }
    public Guid Account { get; private set; }
    public Guid Store { get; private set; }
    public decimal PlannedProductionQuantity { get; private set; }  // PlannedProductionQty
    public DateTime StartDate { get; private set; } = NoDate;
    public DateTime EndDate { get; private set; } = NoDate;
    public decimal OperatingMachinesHours { get; private set; }
    public decimal ActualProductionQuantity { get; private set; }  // ActualProductionQty
    public decimal IsActive { get; private set; }
    public int Security { get; private set; }  // Security (float)
    public Guid InBillId { get; private set; }  // InBillGuid
    public Guid GlobalCostsEntry { get; private set; }
    public Guid Branch { get; private set; }
    public Guid CostCenterId { get; private set; }  // CostCenter
    public Guid DerivationEntryId { get; private set; }  // DerivationEntryGuid

    private JobOrder() { }

    public JobOrder(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? name = null, Guid? formId = null, Guid? productionLine = null,
        Guid? account = null, Guid? store = null, decimal? plannedProductionQuantity = null,
        DateTime? startDate = null, DateTime? endDate = null, decimal? operatingMachinesHours = null,
        decimal? actualProductionQuantity = null, decimal? isActive = null, int? security = null,
        Guid? inBillId = null, Guid? globalCostsEntry = null, Guid? branch = null, Guid? costCenterId = null,
        Guid? derivationEntryId = null)
    {
        Number = number ?? Number;
        Name = NotBlank(name, Name, 250);
        FormId = formId ?? FormId;
        ProductionLine = productionLine ?? ProductionLine;
        Account = account ?? Account;
        Store = store ?? Store;
        PlannedProductionQuantity = plannedProductionQuantity ?? PlannedProductionQuantity;
        StartDate = startDate ?? StartDate;
        EndDate = endDate ?? EndDate;
        OperatingMachinesHours = operatingMachinesHours ?? OperatingMachinesHours;
        ActualProductionQuantity = actualProductionQuantity ?? ActualProductionQuantity;
        IsActive = isActive ?? IsActive;
        Security = security ?? Security;
        InBillId = inBillId ?? InBillId;
        GlobalCostsEntry = globalCostsEntry ?? GlobalCostsEntry;
        Branch = branch ?? Branch;
        CostCenterId = costCenterId ?? CostCenterId;
        DerivationEntryId = derivationEntryId ?? DerivationEntryId;
    }
}
