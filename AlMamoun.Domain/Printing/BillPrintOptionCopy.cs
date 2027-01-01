namespace AlMamoun.Domain.Printing;

/// <summary>تنسيق إضافي يُطبع مع الرئيسي. الجدول: BPOptionsDetails000</summary>
public class BillPrintOptionCopy : Entity
{
    public Guid OptionId { get; private set; }  // ParentGUID
    public Guid LayoutId { get; private set; }  // BillLayoutGUID

    private BillPrintOptionCopy() { }

    public BillPrintOptionCopy(Guid layoutId) => LayoutId = NotEmpty(layoutId);

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? layoutId = null)
    {
        LayoutId = layoutId ?? LayoutId;
    }

    internal void AttachTo(Guid parentId) => OptionId = parentId;
}
