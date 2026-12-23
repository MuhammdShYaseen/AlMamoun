namespace AlMamoun.Domain.Hospital.Care;

/// <summary>مستهلكات مريض. الجدول: hosConsumedMaster000</summary>
public class PatientConsumption : AggregateRoot
{
    public Guid FileId { get; private set; }  // FileGUID
    public Guid CurrencyId { get; private set; }  // CurrencyGuid
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public string Notes { get; private set; } = string.Empty;
    public int Security { get; private set; }
    public DateTime Date { get; private set; } = NoDate;
    public Guid BillId { get; private set; }  // BillGuid

    private PatientConsumption() { }

    public PatientConsumption(Guid fileId)
    {
        FileId = NotEmpty(fileId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? currencyId = null, decimal? currencyRate = null, string? notes = null, int? security = null,
        DateTime? date = null, Guid? billId = null)
    {
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        Notes = Limit(notes, Notes, 100);
        Security = security ?? Security;
        Date = date ?? Date;
        BillId = billId ?? BillId;
    }

    private readonly List<PatientConsumptionItem> _items = [];

    public IReadOnlyList<PatientConsumptionItem> Items => _items;

    public void AddItem(PatientConsumptionItem item)
    {
        item.AttachTo(Id, _items.Count == 0 ? 1 : _items.Max(x => x.Number) + 1);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);
}
