namespace AlMamoun.Domain.Restaurant.Orders;

/// <summary>طاولة مرتبطة بالطلب. الجدول: RestOrderTable000</summary>
public class RestaurantOrderTable : Entity
{
    public int Number { get; private set; }  // Number (float)
    public Guid ParentId { get; private set; }  // ParentID
    public Guid TableId { get; private set; }  // TableID
    public string Code { get; private set; } = string.Empty;
    public int Cover { get; private set; }

    private RestaurantOrderTable() { }

    public RestaurantOrderTable(Guid tableId)
    {
        TableId = NotEmpty(tableId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(string? code = null, int? cover = null)
    {
        Code = Limit(code, Code, 250);
        Cover = cover ?? Cover;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
