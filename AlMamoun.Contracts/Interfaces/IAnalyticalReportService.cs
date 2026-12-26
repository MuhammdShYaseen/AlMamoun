using AlMamoun.Contracts.DTOs.Settings;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>تصميم التقارير التحليلية: مجموعات، وتقارير، وبنود كل تقرير.</summary>
public interface IAnalyticalReportService
{
    /// <summary>كل المجموعات وتقاريرها، دون البنود.</summary>
    Task<IReadOnlyList<AnalyticalReportGroupResponse>> GetGroupsAsync(CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateGroupAsync(AnalyticalReportGroupRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateGroupAsync(Guid id, AnalyticalReportGroupRequest request, CancellationToken ct = default);

    /// <summary>حذف المجموعة. يُرفض إذا كانت فيها تقارير.</summary>
    Task DeleteGroupAsync(Guid id, CancellationToken ct = default);

    /// <summary>تقرير واحد مع بنوده.</summary>
    Task<AnalyticalReportDetails> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(AnalyticalReportRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, AnalyticalReportRequest request, CancellationToken ct = default);

    /// <summary>حذف التقرير مع بنوده.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
