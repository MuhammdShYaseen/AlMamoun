namespace AlMamoun.Domain.Printing;

/// <summary>قيمة تظهر في العمود. العمود الواحد يتسع لعدة قيم فوق بعضها. الجدول: BLItems000</summary>
public class BillLayoutColumnField : Entity
{
    public int Line { get; private set; }  // Y
    public int Field { get; private set; }  // FldIndex
    public Guid ColumnId { get; private set; }  // ParentGUID

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? line = null, int? field = null)
    {
        Line = line ?? Line;
        Field = field ?? Field;
    }

    internal void AttachTo(Guid parentId) => ColumnId = parentId;
}
