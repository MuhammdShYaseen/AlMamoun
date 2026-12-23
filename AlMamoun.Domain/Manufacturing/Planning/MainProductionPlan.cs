namespace AlMamoun.Domain.Manufacturing.Planning;

/// <summary>الخطة الإنتاجية الرئيسية. الجدول: MainProductionPlan000</summary>
public class MainProductionPlan : AggregateRoot
{
    public int Number { get; private set; }
    public Guid ParentId { get; private set; }  // ParentGuid

    private MainProductionPlan() { }

    public MainProductionPlan(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? number = null)
    {
        Number = number ?? Number;
    }

    private readonly List<MainProductionPlanItem> _items = [];

    public IReadOnlyList<MainProductionPlanItem> Items => _items;

    public void AddItem(MainProductionPlanItem item)
    {
        item.AttachTo(Id);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);
}
