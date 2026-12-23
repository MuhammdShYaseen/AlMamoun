namespace AlMamoun.Domain.Exchange.Operations;

/// <summary>مركز كلفة صندوق مستخدم. الجدول: TRNUSERCASHCOST000</summary>
public class UserCashCostCenter : AggregateRoot
{
    public Guid UserId { get; private set; }  // UserGUID
    public Guid CostCenterId { get; private set; }  // CostGUID
    public Guid ExchangeTypeId { get; private set; }  // ExchangeTypeGuid

    private UserCashCostCenter() { }

    public UserCashCostCenter(Guid userId, Guid costCenterId)
    {
        UserId = NotEmpty(userId);
        CostCenterId = NotEmpty(costCenterId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(Guid? exchangeTypeId = null)
    {
        ExchangeTypeId = exchangeTypeId ?? ExchangeTypeId;
    }
}
