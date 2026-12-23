namespace AlMamoun.Domain.Distribution.Visits;

/// <summary>قائمة مواد مطلوبة لتصنيف زبائن. الجدول: DistRequiredMaterials000</summary>
public class RequiredMaterialsList : AggregateRoot
{
    public int Number { get; private set; }
    public Guid CustomerClassId { get; private set; }  // CustClassGuid
    public DateTime StartDate { get; private set; } = NoDate;
    public DateTime EndDate { get; private set; } = NoDate;
    public Guid CustomerTypeId { get; private set; }  // CustomerTypeGUID
    public Guid MaterialTemplateId { get; private set; }  // MaterialTemplateGUID
    public Guid TradeChannelId { get; private set; }  // TradeChannelGUID

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, Guid? customerClassId = null, DateTime? startDate = null, DateTime? endDate = null,
        Guid? customerTypeId = null, Guid? materialTemplateId = null, Guid? tradeChannelId = null)
    {
        Number = number ?? Number;
        CustomerClassId = customerClassId ?? CustomerClassId;
        StartDate = startDate ?? StartDate;
        EndDate = endDate ?? EndDate;
        CustomerTypeId = customerTypeId ?? CustomerTypeId;
        MaterialTemplateId = materialTemplateId ?? MaterialTemplateId;
        TradeChannelId = tradeChannelId ?? TradeChannelId;
    }

    private readonly List<RequiredMaterialItem> _items = [];

    public IReadOnlyList<RequiredMaterialItem> Items => _items;

    public void AddItem(RequiredMaterialItem item)
    {
        item.AttachTo(Id, _items.Count == 0 ? 1 : _items.Max(x => x.Number) + 1);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);
}
