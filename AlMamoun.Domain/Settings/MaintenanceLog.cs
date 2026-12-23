namespace AlMamoun.Domain.Settings;

/// <summary>سجل صيانة. الجدول: MaintenanceLog000</summary>
public class MaintenanceLog : AggregateRoot
{
    public DateTime StartLogTime { get; private set; } = DateTime.Now;
    public DateTime EndLogTime { get; private set; } = NoDate;
    public int SequenceNumber { get; private set; }  // Id
    public string Parameters { get; private set; } = string.Empty;
    public Guid UserId { get; private set; }  // UserGUID
    public string Computer { get; private set; } = string.Empty;
    public string CloseReason { get; private set; } = string.Empty;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        DateTime? startLogTime = null, DateTime? endLogTime = null, int? sequenceNumber = null,
        string? parameters = null, Guid? userId = null, string? computer = null, string? closeReason = null)
    {
        StartLogTime = startLogTime ?? StartLogTime;
        EndLogTime = endLogTime ?? EndLogTime;
        SequenceNumber = sequenceNumber ?? SequenceNumber;
        Parameters = Limit(parameters, Parameters);
        UserId = userId ?? UserId;
        Computer = Limit(computer, Computer, 250);
        CloseReason = Limit(closeReason, CloseReason, 250);
    }

    private readonly List<MaintenanceLogItem> _items = [];

    public IReadOnlyList<MaintenanceLogItem> Items => _items;

    public void AddItem(MaintenanceLogItem item)
    {
        item.AttachTo(Id);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);
}
