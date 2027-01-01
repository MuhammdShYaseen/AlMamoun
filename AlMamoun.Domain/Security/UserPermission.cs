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

    /// <summary>قيمة System لصلاحيات هذا البرنامج. غيرها لبرامج أخرى على القاعدة نفسها.</summary>
    public const int MainSystem = 1;
    /// <summary>صلاحيات الشاشات التي لا رقم معروفاً لها في القاعدة الأصلية. قيمتها خاصة بالمأمون، فلا يقرؤها غيره.</summary>
    public const int OwnSystem = 1000;
    /// <summary>ما بعد هذا الرقم في PermissionSubject خاص بالمأمون.</summary>
    private const int OwnSubjects = 0x7A000000;
    /// <summary>أعلى درجة، وهي درجة المدير. المصدر: fnGetMaxSecurityLevel.</summary>
    public const int MaxLevel = 3;
    /// <summary>موروثة من الأدوار: لا أثر للسطر نفسه.</summary>
    public const int Inherited = -1;
    /// <summary>ممنوعة: تغلب كل درجة أخرى من الأدوار.</summary>
    public const int Denied = -2;

    private static int SystemOf(PermissionSubject subject) => (int)subject > OwnSubjects ? OwnSystem : MainSystem;

    private UserPermission() { }

    public UserPermission(Guid userId, PermissionSubject subject, Guid subId, PermissionOperation operation) : this(userId)
    {
        ReportId = (int)subject;
        SubId = subId;
        System = SystemOf(subject);
        PermType = (int)operation;
    }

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
