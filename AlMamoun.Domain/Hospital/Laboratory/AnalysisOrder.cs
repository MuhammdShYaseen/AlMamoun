namespace AlMamoun.Domain.Hospital.Laboratory;

/// <summary>طلب تحاليل. الجدول: hosAnalysisOrder000</summary>
public class AnalysisOrder : AggregateRoot, IBranchDocument
{
    public int Number { get; private set; }  // Number (float)
    public string Code { get; private set; } = string.Empty;
    public Guid FileId { get; private set; }  // FileGUID
    public Guid PatientId { get; private set; }  // PatientGUID
    public Guid AccountId { get; private set; }  // AccGUID
    public DateTime Date { get; private set; } = NoDate;
    public int Status { get; private set; }
    public string Notes { get; private set; } = string.Empty;
    public int Security { get; private set; }
    public Guid PayId { get; private set; }  // PayGuid
    public decimal Total { get; private set; }
    public Guid BillId { get; private set; }  // BillGuid
    public Guid CurrencyId { get; private set; }  // CurrencyGuid
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public Guid BranchId { get; private set; }

    private AnalysisOrder() { }

    public AnalysisOrder(Guid patientId)
    {
        PatientId = NotEmpty(patientId);
    }

    public void SetBranch(Guid branchId) => BranchId = branchId;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? code = null, Guid? fileId = null, Guid? accountId = null, DateTime? date = null,
        int? status = null, string? notes = null, int? security = null, Guid? payId = null, decimal? total = null,
        Guid? billId = null, Guid? currencyId = null, decimal? currencyRate = null, Guid? branchId = null)
    {
        Number = number ?? Number;
        Code = Limit(code, Code, 100);
        FileId = fileId ?? FileId;
        AccountId = accountId ?? AccountId;
        Date = date ?? Date;
        Status = status ?? Status;
        Notes = Limit(notes, Notes, 250);
        Security = security ?? Security;
        PayId = payId ?? PayId;
        Total = total ?? Total;
        BillId = billId ?? BillId;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        BranchId = branchId ?? BranchId;
    }

    private readonly List<AnalysisOrderItem> _items = [];

    public IReadOnlyList<AnalysisOrderItem> Items => _items;

    public void AddItem(AnalysisOrderItem item)
    {
        item.AttachTo(Id, _items.Count == 0 ? 1 : _items.Max(x => x.Number) + 1);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);
}
