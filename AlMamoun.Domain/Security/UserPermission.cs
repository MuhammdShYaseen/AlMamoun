namespace AlMamoun.Domain.Security;

/// <summary>صلاحية. الجدول: ui000</summary>
public class UserPermission : AggregateRoot
{
    public Guid UserId { get; private set; }  // UserGUID
    public decimal ReportId { get; private set; }
    public Guid SubId { get; private set; }
    public int System { get; private set; }
    public int PermType { get; private set; }
    public int Permission { get; private set; }

    private UserPermission() { }

    public UserPermission(Guid userId)
    {
        UserId = NotEmpty(userId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        decimal? reportId = null, Guid? subId = null, int? system = null, int? permType = null, int? permission = null)
    {
        ReportId = reportId ?? ReportId;
        SubId = subId ?? SubId;
        System = system ?? System;
        PermType = permType ?? PermType;
        Permission = permission ?? Permission;
    }
}
