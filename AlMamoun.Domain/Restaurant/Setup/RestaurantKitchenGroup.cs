namespace AlMamoun.Domain.Restaurant.Setup;

/// <summary>مجموعة مواد تطبع في مطبخ. الجدول: RestKGR000</summary>
public class RestaurantKitchenGroup : AggregateRoot
{
    public Guid GroupId { get; private set; }  // GroupID
    public Guid KitchenId { get; private set; }  // KitchenID
    public int Type { get; private set; }

    private RestaurantKitchenGroup() { }

    public RestaurantKitchenGroup(Guid groupId, Guid kitchenId)
    {
        GroupId = NotEmpty(groupId);
        KitchenId = NotEmpty(kitchenId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? type = null)
    {
        Type = type ?? Type;
    }
}
