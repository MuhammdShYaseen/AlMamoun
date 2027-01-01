namespace AlMamoun.Domain.Printing;

/// <summary>تنسيق الطباعة الذي يستعمله المستخدم لنمط فاتورة، ونسخه الإضافية. المصدر: prcGetBillPrintOptions. الجدول: BPOptions000</summary>
public class BillPrintOption : AggregateRoot
{
    public Guid BillTypeId { get; private set; }  // BillTypeGUID
    public Guid UserId { get; private set; }  // UserGUID
    public Guid LayoutId { get; private set; }  // BillLayoutGUID

    private readonly List<BillPrintOptionCopy> _copies = [];
    public IReadOnlyList<BillPrintOptionCopy> Copies => _copies;

    private BillPrintOption() { }

    public BillPrintOption(Guid billTypeId, Guid userId, Guid layoutId)
    {
        BillTypeId = NotEmpty(billTypeId);
        UserId = userId;
        LayoutId = NotEmpty(layoutId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? layoutId = null)
    {
        LayoutId = layoutId ?? LayoutId;
    }

    /// <summary>القائمة الممررة تحل محل السابقة كلها.</summary>
    public void SetCopies(IReadOnlyList<BillPrintOptionCopy> copies)
    {
        _copies.Clear();
        foreach (var item in copies)
            item.AttachTo(Id);
        _copies.AddRange(copies);
    }
}
