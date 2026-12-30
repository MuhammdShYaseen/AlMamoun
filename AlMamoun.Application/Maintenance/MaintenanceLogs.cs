using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Maintenance;

/// <summary>سطور سجل الصيانة بالقيم التي يكتبها البرنامج الأصلي. أرقام العمليات من 1000 فما فوق خاصة بالمأمون.</summary>
internal static class MaintenanceLogs
{
    public const int RebuildStock = 3;
    public const int RebuildBalances = 7;
    public const int RepriceBills = 15;
    public const int Renumber = 16;
    public const int RegenerateEntries = 1001;
    public const int MoveMovements = 1002;

    public const int DeleteCards = 1003;
    public const int ChangeCodes = 1004;

    public const int BillSource = 0x10010000;
    public const int AccountSource = 0x10017000;
    public const int MaterialSource = 0x10019000;

    public const byte Changed = 1;
    public const byte Corrected = 2;
    public const byte Problem = 3;

    private const string Completed = "3";
    /// <summary>أكثر ما يُسجّل من التفاصيل في عملية واحدة.</summary>
    private const int MaxItems = 500;

    public static MaintenanceLog Create(int operation, DateTime started, Guid userId, string parameters = "")
    {
        var log = new MaintenanceLog();
        log.Update(startLogTime: started, endLogTime: DateTime.Now, sequenceNumber: operation, parameters: parameters,
            userId: userId, computer: Environment.MachineName, closeReason: Completed);
        return log;
    }

    public static void Add(this MaintenanceLog log, byte severity, Guid sourceId, int sourceType, string notes)
    {
        if (log.Items.Count >= MaxItems)
            return;
        var item = new MaintenanceLogItem();
        item.Update(severity: severity, logTime: DateTime.Now, errorSourceId1: sourceId, errorSourceType1: sourceType, notes: notes);
        log.AddItem(item);
    }
}
