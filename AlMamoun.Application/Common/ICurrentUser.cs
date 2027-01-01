namespace AlMamoun.Application.Common;

/// <summary>المستخدم الذي ينفذ العملية. تنفذه طبقة الـ API، لأنها هي التي تعرف من سجّل الدخول.</summary>
public interface ICurrentUser
{
    /// <summary>معرّف المستخدم في us000، أو Guid.Empty إذا لم يُسجّل الدخول.</summary>
    Guid UserId { get; }

    /// <summary>الجهاز الذي جاء منه الطلب.</summary>
    string Computer => Environment.MachineName;
}
