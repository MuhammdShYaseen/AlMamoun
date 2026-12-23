namespace AlMamoun.Domain.Distribution.Customers;

/// <summary>تعديل تغطية زبون. الجدول: DistCoverageUpdate000</summary>
public class CustomerCoverageUpdate : AggregateRoot
{
    public Guid DistributorId { get; private set; }  // DistGuid
    public Guid CustomerId { get; private set; }  // CustGuid

    private CustomerCoverageUpdate() { }

    public CustomerCoverageUpdate(Guid distributorId, Guid customerId)
    {
        DistributorId = NotEmpty(distributorId);
        CustomerId = NotEmpty(customerId);
    }
}
