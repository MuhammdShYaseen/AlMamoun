namespace AlMamoun.Domain.Inventory.PackingLists;

/// <summary>قائمة تعبئة. الجدول: km000</summary>
public class PackingList : AggregateRoot, IBranchDocument
{
    public int Number { get; private set; }  // Number (float)
    public string Code { get; private set; } = string.Empty;
    public DateTime Date { get; private set; } = NoDate;
    public string Notes { get; private set; } = string.Empty;
    public decimal TotalCartons { get; private set; }  // TotalCtn
    public decimal TotalQuantity { get; private set; }  // TotalQty
    public int Security { get; private set; }
    public decimal Number1 { get; private set; }  // Num1
    public decimal Number2 { get; private set; }  // Num2
    public decimal Number3 { get; private set; }  // Num3
    public decimal Number4 { get; private set; }  // Num4
    public decimal Number5 { get; private set; }  // Num5
    public string Str1 { get; private set; } = string.Empty;
    public string Str2 { get; private set; } = string.Empty;
    public string Str3 { get; private set; } = string.Empty;
    public string Str4 { get; private set; } = string.Empty;
    public DateTime Date1 { get; private set; } = NoDate;
    public DateTime Date2 { get; private set; } = NoDate;
    public DateTime Date3 { get; private set; } = NoDate;
    public Guid BillId { get; private set; }  // BillGUID
    public Guid BranchId { get; private set; }  // BranchGUID

    public void SetBranch(Guid branchId) => BranchId = branchId;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? code = null, DateTime? date = null, string? notes = null,
        decimal? totalCartons = null, decimal? totalQuantity = null, int? security = null, decimal? number1 = null,
        decimal? number2 = null, decimal? number3 = null, decimal? number4 = null, decimal? number5 = null,
        string? str1 = null, string? str2 = null, string? str3 = null, string? str4 = null, DateTime? date1 = null,
        DateTime? date2 = null, DateTime? date3 = null, Guid? billId = null, Guid? branchId = null)
    {
        Number = number ?? Number;
        Code = Limit(code, Code, 100);
        Date = date ?? Date;
        Notes = Limit(notes, Notes, 250);
        TotalCartons = totalCartons ?? TotalCartons;
        TotalQuantity = totalQuantity ?? TotalQuantity;
        Security = security ?? Security;
        Number1 = number1 ?? Number1;
        Number2 = number2 ?? Number2;
        Number3 = number3 ?? Number3;
        Number4 = number4 ?? Number4;
        Number5 = number5 ?? Number5;
        Str1 = Limit(str1, Str1, 100);
        Str2 = Limit(str2, Str2, 100);
        Str3 = Limit(str3, Str3, 100);
        Str4 = Limit(str4, Str4, 100);
        Date1 = date1 ?? Date1;
        Date2 = date2 ?? Date2;
        Date3 = date3 ?? Date3;
        BillId = billId ?? BillId;
        BranchId = branchId ?? BranchId;
    }

    private readonly List<PackingListItem> _items = [];

    public IReadOnlyList<PackingListItem> Items => _items;

    public void AddItem(PackingListItem item)
    {
        item.AttachTo(Id, _items.Count == 0 ? 1 : _items.Max(x => x.Number) + 1);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);
}
