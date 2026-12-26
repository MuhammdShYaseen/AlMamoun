using AlMamoun.Contracts.DTOs.Settings;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>اختصارات لوحة المفاتيح، وهي مشتركة بين كل المستخدمين.</summary>
public interface IShortcutService
{
    /// <summary>كل الاختصارات، أو اختصارات شاشة واحدة.</summary>
    Task<IReadOnlyList<ShortcutResponse>> GetAllAsync(int? type = null, CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(ShortcutRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, ShortcutRequest request, CancellationToken ct = default);

    /// <summary>حذف.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
