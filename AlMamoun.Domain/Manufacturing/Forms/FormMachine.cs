namespace AlMamoun.Domain.Manufacturing.Forms;

/// <summary>آلة في عملية التصنيع. الجدول: ManMachines000</summary>
public class FormMachine : Entity
{
    public Guid MachineId { get; private set; }  // MachineGuid
    public decimal ExecutionTime { get; private set; }  // ExcutionTime
    public decimal CostPerHour { get; private set; }
    public string Note { get; private set; } = string.Empty;
    public Guid ParentId { get; private set; }  // ParentGuid
    public string MachineName { get; private set; } = string.Empty;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? machineId = null, decimal? executionTime = null, decimal? costPerHour = null, string? note = null,
        string? machineName = null)
    {
        MachineId = machineId ?? MachineId;
        ExecutionTime = executionTime ?? ExecutionTime;
        CostPerHour = costPerHour ?? CostPerHour;
        Note = Limit(note, Note, 250);
        MachineName = Limit(machineName, MachineName, 250);
    }

    internal void AttachTo(Guid parentId)
    {
        ParentId = parentId;
    }
}
