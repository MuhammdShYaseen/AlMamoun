namespace AlMamoun.Domain.Cheques;

/// <summary>محفظة أوراق مالية وحساباتها. الجدول: ChequesPortfolio000</summary>
public class ChequePortfolio : AggregateRoot
{
    public int Number { get; private set; }
    public Guid ReceiveAccountId { get; private set; }  // ReceiveAccGUID
    public Guid PayAccountId { get; private set; }  // PayAccGUID
    public Guid ReceivePayAccountId { get; private set; }  // ReceivePayAccGUID
    public Guid EndorsementAccountId { get; private set; }  // EndorsementAccGUID
    public Guid CollectionAccountId { get; private set; }  // CollectionAccGUID
    public Guid UnderDiscountingAccountId { get; private set; }  // UnderDiscountingAccGUID
    public Guid DiscountingAccountId { get; private set; }  // DiscountingAccGUID

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, Guid? receiveAccountId = null, Guid? payAccountId = null,
        Guid? receivePayAccountId = null, Guid? endorsementAccountId = null, Guid? collectionAccountId = null,
        Guid? underDiscountingAccountId = null, Guid? discountingAccountId = null)
    {
        Number = number ?? Number;
        ReceiveAccountId = receiveAccountId ?? ReceiveAccountId;
        PayAccountId = payAccountId ?? PayAccountId;
        ReceivePayAccountId = receivePayAccountId ?? ReceivePayAccountId;
        EndorsementAccountId = endorsementAccountId ?? EndorsementAccountId;
        CollectionAccountId = collectionAccountId ?? CollectionAccountId;
        UnderDiscountingAccountId = underDiscountingAccountId ?? UnderDiscountingAccountId;
        DiscountingAccountId = discountingAccountId ?? DiscountingAccountId;
    }
}
