namespace AlMamoun.Domain.Distribution.Customers;

/// <summary>تصنيف زبون لقالب مواد. الجدول: DistCC000</summary>
public class CustomerClassification : AggregateRoot
{
    public int Number { get; private set; }
    public Guid CustomerId { get; private set; }  // CustGuid
    public Guid MaterialTemplateId { get; private set; }  // MatTemplateGuid
    public Guid CustomerClassId { get; private set; }  // CustClassGuid
    public Guid CustomerStateId { get; private set; }  // CustStateGuid
    public Guid MaterialShowId { get; private set; }  // MatShowGuid

    private CustomerClassification() { }

    public CustomerClassification(Guid customerId)
    {
        CustomerId = NotEmpty(customerId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, Guid? materialTemplateId = null, Guid? customerClassId = null,
        Guid? customerStateId = null, Guid? materialShowId = null)
    {
        Number = number ?? Number;
        MaterialTemplateId = materialTemplateId ?? MaterialTemplateId;
        CustomerClassId = customerClassId ?? CustomerClassId;
        CustomerStateId = customerStateId ?? CustomerStateId;
        MaterialShowId = materialShowId ?? MaterialShowId;
    }
}
