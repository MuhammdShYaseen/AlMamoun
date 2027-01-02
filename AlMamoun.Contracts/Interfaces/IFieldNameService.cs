using AlMamoun.Contracts.DTOs.Settings;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>أسماء الحقول التي غيّرها المستخدم، مثل أسماء الأسعار والحقول الحرة.</summary>
public interface IFieldNameService
{
    /// <summary>الأسماء التي غيّرها المستخدم. ما ليس فيها يبقى باسمه الأصلي.</summary>
    Task<IReadOnlyList<FieldNameResponse>> GetListAsync(CancellationToken ct = default);

    /// <summary>تغيير اسم حقل.</summary>
    Task SetAsync(int field, FieldNameRequest request, CancellationToken ct = default);

    /// <summary>إعادة الحقل إلى اسمه الأصلي.</summary>
    Task ResetAsync(int field, CancellationToken ct = default);
}
