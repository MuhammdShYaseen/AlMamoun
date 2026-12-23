namespace AlMamoun.Domain.Restaurant.Setup;

/// <summary>ضريبة أو رسم في المطعم. الجدول: RestTaxes000</summary>
public class RestaurantTax : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public string Name { get; private set; } = string.Empty;
    public int IsPercent { get; private set; }
    public decimal Value { get; private set; }
    public Guid AccountId { get; private set; }  // AccountID
    public int OrderType { get; private set; }
    public Guid DepartmentId { get; private set; }  // DepartmentID

    private RestaurantTax() { }

    public RestaurantTax(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? name = null, int? isPercent = null, decimal? value = null, Guid? accountId = null,
        int? orderType = null, Guid? departmentId = null)
    {
        Number = number ?? Number;
        Name = NotBlank(name, Name, 250);
        IsPercent = isPercent ?? IsPercent;
        Value = value ?? Value;
        AccountId = accountId ?? AccountId;
        OrderType = orderType ?? OrderType;
        DepartmentId = departmentId ?? DepartmentId;
    }
}
