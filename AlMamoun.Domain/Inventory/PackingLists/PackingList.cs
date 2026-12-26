namespace AlMamoun.Domain.Inventory.PackingLists;

/// <summary>قائمة تعبئة: ما في كل كرتونة من مواد فاتورة أو شحنة. لا أثر لها في المستودعات ولا في الحسابات. الجدول: km000</summary>
/// <remarks>الأصل لا يحوي أي إجراء يحسبها، فمعاني الكمية والوزن والأبعاد لكل كرتونة مستنتجة من أعمدة الجدولين.</remarks>
public class PackingList : AggregateRoot, IBranchDocument
{
    public int Number { get; private set; }  // Number (float)
    public string Code { get; private set; } = string.Empty;
    public DateTime Date { get; private set; } = NoDate;
    public string Notes { get; private set; } = string.Empty;

    /// <summary>عدد الكراتين المختلفة: الكرتونة التي فيها أكثر من مادة تُحسب مرة واحدة.</summary>
    public decimal TotalCartons { get; private set; }  // TotalCtn

    /// <summary>مجموع الكميات بالوحدة الأولى لكل مادة.</summary>
    public decimal TotalQuantity { get; private set; }  // TotalQty
    public int Security { get; private set; }

    // حقول حرة يسميها المستخدم في الواجهة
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

    /// <summary>الفاتورة التي تُعبّأ موادها، أو Guid.Empty.</summary>
    public Guid BillId { get; private set; }  // BillGUID
    public Guid BranchId { get; private set; }  // BranchGUID

    private readonly List<PackingListItem> _items = [];

    public IReadOnlyList<PackingListItem> Items => _items;

    private PackingList() { }

    public PackingList(int number, DateTime date, Guid branchId)
    {
        Number = number;
        Date = date;
        BranchId = branchId;
        Security = 1;
    }

    public void SetBranch(Guid branchId) => BranchId = branchId;

    public void MoveToBranch(Guid branchId, int number)
    {
        BranchId = branchId;
        Number = number;
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(string? code = null, DateTime? date = null, string? notes = null, Guid? billId = null)
    {
        Code = Limit(code, Code, 100);
        Date = date ?? Date;
        Notes = Limit(notes, Notes, 250);
        BillId = billId ?? BillId;
    }

    /// <summary>الحقول الحرة. القائمة null تبقى كما هي، والأقصر من عدد الحقول تفرغ ما بعدها.</summary>
    public void SetFreeFields(IReadOnlyList<decimal>? numbers, IReadOnlyList<string>? texts, IReadOnlyList<DateTime?>? dates)
    {
        EnsureCount(numbers?.Count, 5);
        EnsureCount(texts?.Count, 4);
        EnsureCount(dates?.Count, 3);
        if (numbers is not null)
            (Number1, Number2, Number3, Number4, Number5) = (numbers.ElementAtOrDefault(0), numbers.ElementAtOrDefault(1),
                numbers.ElementAtOrDefault(2), numbers.ElementAtOrDefault(3), numbers.ElementAtOrDefault(4));
        if (texts is not null)
        {
            Str1 = Limit(texts.ElementAtOrDefault(0) ?? "", Str1, 100);
            Str2 = Limit(texts.ElementAtOrDefault(1) ?? "", Str2, 100);
            Str3 = Limit(texts.ElementAtOrDefault(2) ?? "", Str3, 100);
            Str4 = Limit(texts.ElementAtOrDefault(3) ?? "", Str4, 100);
        }
        if (dates is not null)
            (Date1, Date2, Date3) = (dates.ElementAtOrDefault(0) ?? NoDate, dates.ElementAtOrDefault(1) ?? NoDate, dates.ElementAtOrDefault(2) ?? NoDate);
    }

    internal static void EnsureCount(int? count, int max) =>
        Ensure(count is null || count <= max, "TooManyValues", Messages.TooManyValues, max);

    /// <summary>يستبدل الأسطر كلها، ويعيد حساب المجاميع.</summary>
    /// <param name="unitFactor">كم وحدة أولى في وحدة السطر.</param>
    public void SetItems(IReadOnlyList<PackingListItem> items, Func<PackingListItem, decimal> unitFactor)
    {
        _items.Clear();
        for (var i = 0; i < items.Count; i++)
            items[i].AttachTo(Id, i + 1);
        _items.AddRange(items);
        TotalQuantity = items.Sum(i => i.TotalQuantity * unitFactor(i));
        TotalCartons = CountCartons(items);
    }

    private static decimal CountCartons(IEnumerable<PackingListItem> items)
    {
        var (count, last) = (0m, 0m);
        foreach (var item in items.Where(i => i.CartonCount > 0).OrderBy(i => i.FromNumber))
        {
            var from = Math.Max(item.FromNumber, last + 1);
            if (item.ToNumber < from)
                continue;
            count += item.ToNumber - from + 1;
            last = item.ToNumber;
        }
        return count;
    }
}
