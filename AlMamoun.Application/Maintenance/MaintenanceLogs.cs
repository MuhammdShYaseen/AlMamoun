using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Maintenance;

/// <summary>سطور سجل الصيانة بالقيم التي يكتبها البرنامج الأصلي.</summary>
public static class MaintenanceLogs
{
    public const int BillSource = 0x10010000;
    public const int AccountSource = 0x10017000;
    public const int MaterialSource = 0x10019000;
    public const int CostCenterSource = 0x1001B000;
    public const int StoreSource = 0x1001D000;

    private const string Completed = "3";
    /// <summary>أكثر ما يُسجّل من التفاصيل في عملية واحدة.</summary>
    private const int MaxItems = 500;

    public static MaintenanceLog Create(MaintenanceOperation operation, DateTime started, Guid userId, string parameters = "")
    {
        var log = new MaintenanceLog();
        log.Update(startLogTime: started, endLogTime: DateTime.Now, sequenceNumber: (int)operation, parameters: parameters,
            userId: userId, computer: Environment.MachineName, closeReason: Completed);
        return log;
    }

    public static void Add(this MaintenanceLog log, MaintenanceSeverity severity, Guid sourceId, int sourceType, string notes)
    {
        if (log.Items.Count >= MaxItems)
            return;
        var item = new MaintenanceLogItem();
        item.Update(severity: (byte)severity, logTime: DateTime.Now, errorSourceId1: sourceId, errorSourceType1: sourceType, notes: notes);
        log.AddItem(item);
    }
}
