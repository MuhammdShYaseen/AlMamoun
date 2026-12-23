namespace AlMamoun.Domain.Distribution.Customers;

/// <summary>بيانات التوزيع لزبون. الجدول: DistCe000</summary>
public class DistributionCustomer : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid CustomerId { get; private set; }  // CustomerGUID
    public Guid TradeChannelId { get; private set; }  // TradeChannelGUID
    public Guid CustomerTypeId { get; private set; }  // CustomerTypeGUID
    public int State { get; private set; }
    public string Contract { get; private set; } = string.Empty;
    public int Contracted { get; private set; }
    public int OrderInRoute { get; private set; }
    public DateTime ContractDate { get; private set; } = NoDate;
    public string Notes { get; private set; } = string.Empty;
    public Guid StoreId { get; private set; }  // StoreGuid

    private DistributionCustomer() { }

    public DistributionCustomer(Guid customerId)
    {
        CustomerId = NotEmpty(customerId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, Guid? tradeChannelId = null, Guid? customerTypeId = null, int? state = null,
        string? contract = null, int? contracted = null, int? orderInRoute = null, DateTime? contractDate = null,
        string? notes = null, Guid? storeId = null)
    {
        Number = number ?? Number;
        TradeChannelId = tradeChannelId ?? TradeChannelId;
        CustomerTypeId = customerTypeId ?? CustomerTypeId;
        State = state ?? State;
        Contract = Limit(contract, Contract, 250);
        Contracted = contracted ?? Contracted;
        OrderInRoute = orderInRoute ?? OrderInRoute;
        ContractDate = contractDate ?? ContractDate;
        Notes = Limit(notes, Notes, 250);
        StoreId = storeId ?? StoreId;
    }
}
