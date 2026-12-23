namespace AlMamoun.Domain.Settings;

/// <summary>ملف ضمن المجموعة. الجدول: dbcd</summary>
public class DatabaseGroupItem : AggregateRoot
{
    public Guid DatabaseGroupId { get; private set; }  // ParentGUID
    public int DatabaseId { get; private set; }  // dbid
    public int Order { get; private set; }  // order
    public bool ExcludeEntries { get; private set; }
    public bool ExcludeFirstPeriodBills { get; private set; }  // ExcludeFPBills

    private DatabaseGroupItem() { }

    public DatabaseGroupItem(Guid databaseGroupId, int databaseId)
    {
        DatabaseGroupId = NotEmpty(databaseGroupId);
        DatabaseId = databaseId;
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? order = null, bool? excludeEntries = null, bool? excludeFirstPeriodBills = null)
    {
        Order = order ?? Order;
        ExcludeEntries = excludeEntries ?? ExcludeEntries;
        ExcludeFirstPeriodBills = excludeFirstPeriodBills ?? ExcludeFirstPeriodBills;
    }
}
