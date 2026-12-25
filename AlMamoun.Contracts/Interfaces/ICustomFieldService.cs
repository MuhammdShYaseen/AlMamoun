using AlMamoun.Contracts.DTOs.Settings;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>
/// تعريف الحقول الإضافية: مجموعات من الحقول تُربط بالمواد أو الزبائن أو الفواتير أو السندات أو مراكز الكلفة أو المستودعات.
/// القيم نفسها تُقرأ وتُحفظ مع البطاقة أو المستند.
/// </summary>
public interface ICustomFieldService
{
    /// <summary>كل المجموعات مع حقولها، أو المجموعة المرتبطة ببطاقة معينة فقط.</summary>
    Task<IReadOnlyList<CustomFieldGroupResponse>> GetGroupsAsync(CustomFieldTarget? target = null, CancellationToken ct = default);

    /// <summary>مجموعة واحدة مع حقولها.</summary>
    Task<CustomFieldGroupResponse> GetGroupAsync(Guid id, CancellationToken ct = default);

    /// <summary>إضافة مجموعة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateGroupAsync(CustomFieldGroupRequest request, CancellationToken ct = default);

    /// <summary>تعديل مجموعة أو ربطها أو ترتيب حقولها: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateGroupAsync(Guid id, CustomFieldGroupRequest request, CancellationToken ct = default);

    /// <summary>حذف مجموعة مع حقولها. يُرفض إذا كانت حقولها مستعملة في شرط محفوظ.</summary>
    /// <param name="withValues">يلزم إذا كانت في الحقول قيم محفوظة، لأنها تُحذف معها.</param>
    Task DeleteGroupAsync(Guid id, bool withValues = false, CancellationToken ct = default);

    /// <summary>إضافة حقل إلى مجموعة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> AddFieldAsync(Guid groupId, CustomFieldRequest request, CancellationToken ct = default);

    /// <summary>تعديل حقل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateFieldAsync(Guid id, CustomFieldRequest request, CancellationToken ct = default);

    /// <summary>حذف حقل. يُرفض إذا كان مستعملاً في شرط محفوظ.</summary>
    /// <param name="withValues">يلزم إذا كانت فيه قيم محفوظة، لأنها تُحذف معه.</param>
    Task DeleteFieldAsync(Guid id, bool withValues = false, CancellationToken ct = default);
}
