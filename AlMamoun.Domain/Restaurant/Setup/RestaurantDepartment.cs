namespace AlMamoun.Domain.Restaurant.Setup;

/// <summary>قسم في المطعم. الجدول: RestDepartment000</summary>
public class RestaurantDepartment : CardEntity
{
    public Guid GuestId { get; private set; }  // GuestID
    public Guid DriverId { get; private set; }  // DriverID
    public Guid TableDesignId { get; private set; }  // TableDesignID
    public string Notes { get; private set; } = string.Empty;
    public long BranchMask { get; private set; }

    private RestaurantDepartment() { }

    public RestaurantDepartment(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        Guid? guestId = null, Guid? driverId = null, Guid? tableDesignId = null, string? notes = null,
        long? branchMask = null)
    {
        SetCard(code, name, latinName, number, security);
        GuestId = guestId ?? GuestId;
        DriverId = driverId ?? DriverId;
        TableDesignId = tableDesignId ?? TableDesignId;
        Notes = Limit(notes, Notes, 250);
        BranchMask = branchMask ?? BranchMask;
    }
}
