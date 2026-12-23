namespace AlMamoun.Domain.Restaurant.Setup;

/// <summary>مطبخ. الجدول: RestKitchen000</summary>
public class RestaurantKitchen : CardEntity
{
    public string Chief { get; private set; } = string.Empty;
    public string Work { get; private set; } = string.Empty;
    public string Notes { get; private set; } = string.Empty;
    public int PrinterId { get; private set; }  // PrinterID
    public long BranchMask { get; private set; }

    private RestaurantKitchen() { }

    public RestaurantKitchen(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        string? chief = null, string? work = null, string? notes = null, int? printerId = null,
        long? branchMask = null)
    {
        SetCard(code, name, latinName, number, security);
        Chief = Limit(chief, Chief, 250);
        Work = Limit(work, Work, 250);
        Notes = Limit(notes, Notes, 250);
        PrinterId = printerId ?? PrinterId;
        BranchMask = branchMask ?? BranchMask;
    }
}
