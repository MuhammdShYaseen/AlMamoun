using AlMamoun.Contracts.DTOs.Settings;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>التقارير التي يضيفها المستخدم إلى القوائم مع ملفات تصميمها.</summary>
public interface ICustomReportService
{
    /// <summary>كل التقارير بترتيبها في القوائم، دون ملفات التصميم.</summary>
    Task<IReadOnlyList<CustomReportResponse>> GetAllAsync(CancellationToken ct = default);

    /// <summary>تقرير واحد مع ملف تصميمه.</summary>
    Task<CustomReportDetails> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(CustomReportRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, CustomReportRequest request, CancellationToken ct = default);

    /// <summary>حذف التقرير مع ملف تصميمه.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
