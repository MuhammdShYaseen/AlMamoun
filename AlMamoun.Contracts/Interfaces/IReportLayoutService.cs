using AlMamoun.Contracts.DTOs.Settings;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>أشكال التقارير عند المستخدم الحالي: الأشكال المحفوظة، وآخر حالة لكل شاشة، وترتيب أنماط الفواتير.</summary>
public interface IReportLayoutService
{
    /// <summary>أشكال المستخدم وما شاركه غيره، لتقرير واحد أو لكل التقارير.</summary>
    Task<IReadOnlyList<ReportLayoutResponse>> GetListAsync(int? reportId = null, CancellationToken ct = default);

    /// <summary>شكل واحد مع محتواه.</summary>
    Task<ReportLayoutDetails> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(ReportLayoutRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, ReportLayoutRequest request, CancellationToken ct = default);

    /// <summary>حذف. لا يحذفه إلا صاحبه.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);

    /// <summary>آخر حالة تركها المستخدم في التقرير. المصدر هو النمط الذي فُتح له التقرير إن وُجد.</summary>
    Task<ReportStateResponse> GetStateAsync(int reportId, Guid? sourceId = null, CancellationToken ct = default);

    /// <summary>حفظ حالة التقرير مكان السابقة.</summary>
    Task SaveStateAsync(int reportId, ReportStateRequest request, Guid? sourceId = null, CancellationToken ct = default);

    /// <summary>إعادة التقرير إلى حالته الأولى.</summary>
    Task ClearStateAsync(int reportId, Guid? sourceId = null, CancellationToken ct = default);

    /// <summary>ترتيب أنماط الفواتير في تقرير. لا يظهر فيه نمط لم يُرتّب.</summary>
    Task<IReadOnlyList<BillTypeOrderResponse>> GetBillTypeOrderAsync(string reportName, string category = "", CancellationToken ct = default);

    /// <summary>حفظ الترتيب. القائمة المرسلة تحل محل السابقة كلها.</summary>
    Task SetBillTypeOrderAsync(string reportName, IReadOnlyList<Guid> billTypeIds, string category = "", CancellationToken ct = default);
}
