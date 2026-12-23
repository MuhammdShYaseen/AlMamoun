namespace AlMamoun.Domain.Exchange.Transfers;

/// <summary>زبون محظور. الجدول: TrnBlackList000</summary>
public class BlacklistedCustomer : AggregateRoot
{
    public string CustomerName { get; private set; } = string.Empty;
    public string CustomerNumber { get; private set; } = string.Empty;
    public DateTime AddingDate { get; private set; } = NoDate;
    public DateTime LastModifyingDate { get; private set; } = NoDate;
    public bool IsActivated { get; private set; }  // bIsActivated

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? customerName = null, string? customerNumber = null, DateTime? addingDate = null,
        DateTime? lastModifyingDate = null, bool? isActivated = null)
    {
        CustomerName = Limit(customerName, CustomerName, 250);
        CustomerNumber = Limit(customerNumber, CustomerNumber, 250);
        AddingDate = addingDate ?? AddingDate;
        LastModifyingDate = lastModifyingDate ?? LastModifyingDate;
        IsActivated = isActivated ?? IsActivated;
    }
}
