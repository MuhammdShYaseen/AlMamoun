namespace AlMamoun.Domain.Inventory.PackingLists;

/// <summary>سطر في قائمة التعبئة. الجدول: ki000</summary>
public class PackingListItem : Entity
{
    public int Number { get; private set; }
    public decimal FromNumber { get; private set; }  // FromNum
    public decimal ToNumber { get; private set; }  // ToNum
    public int Unit { get; private set; }  // Unity
    public decimal Quantity { get; private set; }  // Qty
    public string Notes { get; private set; } = string.Empty;
    public decimal Weight { get; private set; }
    public decimal XDim { get; private set; }
    public decimal YDim { get; private set; }
    public decimal ZDim { get; private set; }
    public decimal Number1 { get; private set; }  // Num1
    public decimal Number2 { get; private set; }  // Num2
    public decimal Number3 { get; private set; }  // Num3
    public decimal Number4 { get; private set; }  // Num4
    public decimal Number5 { get; private set; }  // Num5
    public decimal Number6 { get; private set; }  // Num6
    public string Str1 { get; private set; } = string.Empty;
    public string Str2 { get; private set; } = string.Empty;
    public string Str3 { get; private set; } = string.Empty;
    public string Str4 { get; private set; } = string.Empty;
    public DateTime Date1 { get; private set; } = NoDate;
    public DateTime Date2 { get; private set; } = NoDate;
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid MaterialId { get; private set; }  // MatGUID

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        decimal? fromNumber = null, decimal? toNumber = null, int? unit = null, decimal? quantity = null,
        string? notes = null, decimal? weight = null, decimal? xDim = null, decimal? yDim = null,
        decimal? zDim = null, decimal? number1 = null, decimal? number2 = null, decimal? number3 = null,
        decimal? number4 = null, decimal? number5 = null, decimal? number6 = null, string? str1 = null,
        string? str2 = null, string? str3 = null, string? str4 = null, DateTime? date1 = null, DateTime? date2 = null,
        Guid? materialId = null)
    {
        FromNumber = fromNumber ?? FromNumber;
        ToNumber = toNumber ?? ToNumber;
        Unit = unit ?? Unit;
        Quantity = quantity ?? Quantity;
        Notes = Limit(notes, Notes, 250);
        Weight = weight ?? Weight;
        XDim = xDim ?? XDim;
        YDim = yDim ?? YDim;
        ZDim = zDim ?? ZDim;
        Number1 = number1 ?? Number1;
        Number2 = number2 ?? Number2;
        Number3 = number3 ?? Number3;
        Number4 = number4 ?? Number4;
        Number5 = number5 ?? Number5;
        Number6 = number6 ?? Number6;
        Str1 = Limit(str1, Str1, 100);
        Str2 = Limit(str2, Str2, 100);
        Str3 = Limit(str3, Str3, 100);
        Str4 = Limit(str4, Str4, 100);
        Date1 = date1 ?? Date1;
        Date2 = date2 ?? Date2;
        MaterialId = materialId ?? MaterialId;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
