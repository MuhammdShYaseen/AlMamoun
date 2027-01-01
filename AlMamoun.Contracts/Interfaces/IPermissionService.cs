using AlMamoun.Contracts.DTOs.Security;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>صلاحيات المستخدمين والأدوار.</summary>
public interface IPermissionService
{
    /// <summary>هل يفتح المستخدم الحالي شاشة؟ العملية التي لا صلاحية لها في الشاشة مفتوحة.</summary>
    Task EnsureScreenAsync(PermissionSubject screen, PermissionOperation operation, CancellationToken ct = default);

    /// <summary>صلاحيات المستخدم الحالي، ليخفي الـ client ما لا يحق له.</summary>
    Task<MyPermissions> GetMineAsync(CancellationToken ct = default);

    /// <summary>كل الصلاحيات لمستخدم أو دور، المعيّن منها وغير المعيّن. للمدير وحده.</summary>
    Task<UserPermissions> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>يعيّن الصلاحيات المرسلة، وما لم يُرسل يبقى كما هو. للمدير وحده.</summary>
    Task SetAsync(Guid id, IReadOnlyList<PermissionItem> items, CancellationToken ct = default);
}
