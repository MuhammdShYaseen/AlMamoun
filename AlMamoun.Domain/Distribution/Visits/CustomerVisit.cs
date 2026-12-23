namespace AlMamoun.Domain.Distribution.Visits;

/// <summary>زيارة زبون. الجدول: DistVi000</summary>
public class CustomerVisit : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid TripId { get; private set; }  // TripGUID
    public Guid CustomerId { get; private set; }  // CustomerGUID
    public DateTime StartTime { get; private set; } = NoDate;
    public DateTime FinishTime { get; private set; } = NoDate;
    public int State { get; private set; }
    public int EntryStockOfCustomer { get; private set; }  // EntryStockOfCust
    public int EntryVisibility { get; private set; }
    public bool UseCustomerBarcode { get; private set; }  // UseCustBarcode
    public bool UseCustomerGps { get; private set; }  // UseCustGPS

    private CustomerVisit() { }

    public CustomerVisit(Guid tripId, Guid customerId)
    {
        TripId = NotEmpty(tripId);
        CustomerId = NotEmpty(customerId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, DateTime? startTime = null, DateTime? finishTime = null, int? state = null,
        int? entryStockOfCustomer = null, int? entryVisibility = null, bool? useCustomerBarcode = null,
        bool? useCustomerGps = null)
    {
        Number = number ?? Number;
        StartTime = startTime ?? StartTime;
        FinishTime = finishTime ?? FinishTime;
        State = state ?? State;
        EntryStockOfCustomer = entryStockOfCustomer ?? EntryStockOfCustomer;
        EntryVisibility = entryVisibility ?? EntryVisibility;
        UseCustomerBarcode = useCustomerBarcode ?? UseCustomerBarcode;
        UseCustomerGps = useCustomerGps ?? UseCustomerGps;
    }
}
