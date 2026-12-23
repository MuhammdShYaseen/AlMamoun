namespace AlMamoun.Domain.PointOfSale.Sessions;

/// <summary>إعداد مستخدم نقطة البيع. الجدول: POSUserBills000</summary>
public class PosUserSettings : AggregateRoot
{
    public int Type { get; private set; }
    public Guid UserId { get; private set; }  // UserID
    public Guid ConfigId { get; private set; }  // ConfigID
    public string Name { get; private set; } = string.Empty;
    public Guid SalesId { get; private set; }  // SalesID
    public Guid ReturnedId { get; private set; }  // ReturnedID
    public Guid BranchId { get; private set; }  // BranchID
    public int UsePoint { get; private set; }
    public Guid PrintId { get; private set; }  // PrintID
    public int PrintCopy { get; private set; }
    public int EntryNumber { get; private set; }  // EntryNumber (float)
    public DateTime ZeroingDate { get; private set; } = NoDate;

    private PosUserSettings() { }

    public PosUserSettings(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? type = null, Guid? userId = null, Guid? configId = null, string? name = null, Guid? salesId = null,
        Guid? returnedId = null, Guid? branchId = null, int? usePoint = null, Guid? printId = null,
        int? printCopy = null, int? entryNumber = null, DateTime? zeroingDate = null)
    {
        Type = type ?? Type;
        UserId = userId ?? UserId;
        ConfigId = configId ?? ConfigId;
        Name = NotBlank(name, Name, 250);
        SalesId = salesId ?? SalesId;
        ReturnedId = returnedId ?? ReturnedId;
        BranchId = branchId ?? BranchId;
        UsePoint = usePoint ?? UsePoint;
        PrintId = printId ?? PrintId;
        PrintCopy = printCopy ?? PrintCopy;
        EntryNumber = entryNumber ?? EntryNumber;
        ZeroingDate = zeroingDate ?? ZeroingDate;
    }
}
