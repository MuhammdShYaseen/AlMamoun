using AlMamoun.Contracts.DTOs.Settings;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>الشروط المحفوظة على المواد والزبائن. تُطبَّق بإرسال معرّفها في قوائم المواد والزبائن وتعديل الأسعار ورصيد المواد.</summary>
public interface ISavedConditionService
{
    /// <summary>كل الشروط، أو شروط نوع واحد.</summary>
    Task<IReadOnlyList<SavedConditionResponse>> GetAllAsync(SavedConditionKind? kind = null, CancellationToken ct = default);

    /// <summary>شرط واحد مع بنوده.</summary>
    Task<SavedConditionDetails> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(SavedConditionRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, SavedConditionRequest request, CancellationToken ct = default);

    /// <summary>حذف. يُرفض إذا كان الشرط مستعملاً في عرض.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
