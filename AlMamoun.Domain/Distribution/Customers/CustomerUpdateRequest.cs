namespace AlMamoun.Domain.Distribution.Customers;

/// <summary>طلب تعديل بيانات زبون من الموزع. الجدول: DistCustUpdates000</summary>
public class CustomerUpdateRequest : AggregateRoot
{
    public Guid DistributorId { get; private set; }  // DistGuid
    public Guid CustomerId { get; private set; }  // CustGuid
    public string Barcode { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string Area { get; private set; } = string.Empty;
    public string Street { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public string Mobile { get; private set; } = string.Empty;
    public string PersonalName { get; private set; } = string.Empty;
    public string Notes { get; private set; } = string.Empty;
    public Guid CustomerTypeId { get; private set; }  // CustTypeGuid
    public Guid TradeChannelId { get; private set; }  // TradeChannelGuid
    public int Contracted { get; private set; }
    public int New { get; private set; }
    public DateTime Date { get; private set; } = NoDate;
    public decimal GpsX { get; private set; }  // GPSX
    public decimal GpsY { get; private set; }  // GPSY

    private CustomerUpdateRequest() { }

    public CustomerUpdateRequest(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? distributorId = null, Guid? customerId = null, string? barcode = null, string? name = null,
        string? area = null, string? street = null, string? phone = null, string? mobile = null,
        string? personalName = null, string? notes = null, Guid? customerTypeId = null, Guid? tradeChannelId = null,
        int? contracted = null, int? @new = null, DateTime? date = null, decimal? gpsX = null, decimal? gpsY = null)
    {
        DistributorId = distributorId ?? DistributorId;
        CustomerId = customerId ?? CustomerId;
        Barcode = Limit(barcode, Barcode, 250);
        Name = NotBlank(name, Name, 250);
        Area = Limit(area, Area, 250);
        Street = Limit(street, Street, 250);
        Phone = Limit(phone, Phone, 30);
        Mobile = Limit(mobile, Mobile, 30);
        PersonalName = Limit(personalName, PersonalName, 250);
        Notes = Limit(notes, Notes, 250);
        CustomerTypeId = customerTypeId ?? CustomerTypeId;
        TradeChannelId = tradeChannelId ?? TradeChannelId;
        Contracted = contracted ?? Contracted;
        New = @new ?? New;
        Date = date ?? Date;
        GpsX = gpsX ?? GpsX;
        GpsY = gpsY ?? GpsY;
    }
}
