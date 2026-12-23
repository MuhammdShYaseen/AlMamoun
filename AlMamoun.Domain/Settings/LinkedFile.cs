namespace AlMamoun.Domain.Settings;

/// <summary>ملف بيانات مرتبط لسنة أخرى. الجدول: MultiFiles000</summary>
/// <remarks>لا يوجد عمود GUID في هذا الجدول: المعرّف Id غير مخزّن فيه.</remarks>
public class LinkedFile : AggregateRoot
{
    public int Number { get; private set; }
    public int DatabaseId { get; private set; }  // dbID
    public string DbName { get; private set; } = string.Empty;  // DBName
    public DateTime StartDate { get; private set; } = NoDate;
    public DateTime EndDate { get; private set; } = NoDate;
    public string FileName { get; private set; } = string.Empty;
    public string FileLatinName { get; private set; } = string.Empty;
    public string ServerName { get; private set; } = string.Empty;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, int? databaseId = null, string? dbName = null, DateTime? startDate = null,
        DateTime? endDate = null, string? fileName = null, string? fileLatinName = null, string? serverName = null)
    {
        Number = number ?? Number;
        DatabaseId = databaseId ?? DatabaseId;
        DbName = Limit(dbName, DbName, 100);
        StartDate = startDate ?? StartDate;
        EndDate = endDate ?? EndDate;
        FileName = Limit(fileName, FileName, 100);
        FileLatinName = Limit(fileLatinName, FileLatinName, 100);
        ServerName = Limit(serverName, ServerName, 100);
    }
}
