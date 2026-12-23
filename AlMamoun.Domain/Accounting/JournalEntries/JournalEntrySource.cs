namespace AlMamoun.Domain.Accounting.JournalEntries;

/// <summary>رابط القيد بالمستند الذي ولّده. الجدول: er000</summary>
public class JournalEntrySource : AggregateRoot
{
    public Guid JournalEntryId { get; private set; }  // EntryGUID
    public Guid SourceId { get; private set; }  // ParentGUID
    public JournalEntrySourceType SourceType { get; private set; }  // ParentType
    public int SourceNumber { get; private set; }  // ParentNumber

    private JournalEntrySource() { }

    public JournalEntrySource(Guid journalEntryId, Guid sourceId, JournalEntrySourceType sourceType)
    {
        JournalEntryId = NotEmpty(journalEntryId);
        SourceId = NotEmpty(sourceId);
        SourceType = sourceType;
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? sourceNumber = null)
    {
        SourceNumber = sourceNumber ?? SourceNumber;
    }
}
