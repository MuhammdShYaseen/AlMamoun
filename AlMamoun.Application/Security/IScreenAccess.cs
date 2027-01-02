namespace AlMamoun.Application.Security;

/// <summary>صلاحيات الشاشات، تفحصها طبقة الـ API مع كل طلب. ليست في Contracts لأن الـ client لا يستدعيها.</summary>
public interface IScreenAccess
{
    /// <summary>هل يفتح المستخدم الحالي شاشة؟ العملية التي لا صلاحية لها في الشاشة مفتوحة.</summary>
    Task EnsureScreenAsync(PermissionSubject screen, PermissionOperation operation, CancellationToken ct = default);
}

/// <summary>سجل عمليات الشاشات، تكتبه طبقة الـ API بعد نجاح الطلب.</summary>
public interface IScreenLog
{
    /// <summary>يسجّل عملية نجحت في شاشة. ما لا يغيّر شيئاً لا يُسجّل.</summary>
    Task RecordScreenAsync(PermissionSubject screen, PermissionOperation operation, Guid recordId, string path, CancellationToken ct = default);
}
