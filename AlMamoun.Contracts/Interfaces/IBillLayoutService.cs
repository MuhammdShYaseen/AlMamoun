using AlMamoun.Contracts.DTOs.Printing;
using AlMamoun.Kernel.Enums;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>تنسيقات طباعة الفواتير، وما يستعمله المستخدم منها لكل نمط.</summary>
public interface IBillLayoutService
{
    /// <summary>القائمة.</summary>
    Task<IReadOnlyList<BillLayoutSummary>> GetListAsync(CancellationToken ct = default);

    /// <summary>سجل واحد كاملاً.</summary>
    Task<BillLayoutDetails> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(BillLayoutRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, BillLayoutRequest request, CancellationToken ct = default);

    /// <summary>حذف.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);

    /// <summary>التنسيق الذي يطبع به المستخدم الحالي فواتير النمط.</summary>
    Task<BillPrintOptionResponse> GetOptionAsync(Guid billTypeId, CancellationToken ct = default);

    /// <summary>اختيار التنسيق ونسخه الإضافية.</summary>
    Task SetOptionAsync(Guid billTypeId, BillPrintOptionRequest request, CancellationToken ct = default);

    /// <summary>إلغاء الاختيار.</summary>
    Task ClearOptionAsync(Guid billTypeId, CancellationToken ct = default);
}
