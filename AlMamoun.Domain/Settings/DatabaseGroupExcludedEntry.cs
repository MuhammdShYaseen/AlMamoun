namespace AlMamoun.Domain.Settings;

/// <summary>قيد مستبعد من الدمج. الجدول: dbcdd</summary>
/// <remarks>لا يوجد عمود GUID في هذا الجدول: المعرّف Id غير مخزّن فيه.</remarks>
public class DatabaseGroupExcludedEntry : AggregateRoot
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid JournalEntryId { get; private set; }  // EntryGUID

    private DatabaseGroupExcludedEntry() { }

    public DatabaseGroupExcludedEntry(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(Guid? journalEntryId = null)
    {
        JournalEntryId = journalEntryId ?? JournalEntryId;
    }
}
