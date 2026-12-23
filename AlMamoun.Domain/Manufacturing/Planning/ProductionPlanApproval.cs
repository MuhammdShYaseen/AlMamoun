namespace AlMamoun.Domain.Manufacturing.Planning;

/// <summary>موافقة على خطة الإنتاج. الجدول: ProductionPlanApproval000</summary>
public class ProductionPlanApproval : AggregateRoot
{
    public Guid UserId { get; private set; }  // UserGuid
    public int Approval { get; private set; }
    public Guid ParentId { get; private set; }  // ParentGuid

    private ProductionPlanApproval() { }

    public ProductionPlanApproval(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(Guid? userId = null, int? approval = null)
    {
        UserId = userId ?? UserId;
        Approval = approval ?? Approval;
    }
}
