namespace AlMamoun.Domain.Manufacturing.JobOrders;

/// <summary>ساعات عمل عامل. الجدول: DirectLaborAllocationDetail000</summary>
public class DirectLaborAllocationItem : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid JobOrderDistributedCost { get; private set; }
    public Guid Employee { get; private set; }
    public decimal WorkingHours { get; private set; }
    public decimal WorkingHourCost { get; private set; }

    private DirectLaborAllocationItem() { }

    public DirectLaborAllocationItem(Guid jobOrderDistributedCost, Guid employee)
    {
        JobOrderDistributedCost = NotEmpty(jobOrderDistributedCost);
        Employee = NotEmpty(employee);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, decimal? workingHours = null, decimal? workingHourCost = null)
    {
        Number = number ?? Number;
        WorkingHours = workingHours ?? WorkingHours;
        WorkingHourCost = workingHourCost ?? WorkingHourCost;
    }
}
