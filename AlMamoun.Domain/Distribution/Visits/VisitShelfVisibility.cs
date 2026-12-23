namespace AlMamoun.Domain.Distribution.Visits;

/// <summary>ظهور مجموعة على رفوف الزبون. الجدول: DistCg000</summary>
public class VisitShelfVisibility : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid CustomerId { get; private set; }  // CustomerGUID
    public Guid GroupId { get; private set; }  // GroupGUID
    public DateTime Date { get; private set; } = NoDate;
    public decimal Visibility { get; private set; }
    public Guid CompanyId { get; private set; }  // CompanyGUID
    public Guid VisitId { get; private set; }  // VisitGUID

    private VisitShelfVisibility() { }

    public VisitShelfVisibility(Guid visitId, Guid customerId)
    {
        VisitId = NotEmpty(visitId);
        CustomerId = NotEmpty(customerId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, Guid? groupId = null, DateTime? date = null, decimal? visibility = null,
        Guid? companyId = null)
    {
        Number = number ?? Number;
        GroupId = groupId ?? GroupId;
        Date = date ?? Date;
        Visibility = visibility ?? Visibility;
        CompanyId = companyId ?? CompanyId;
    }
}
