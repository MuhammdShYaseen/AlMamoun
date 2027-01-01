using AlMamoun.Contracts.DTOs.Printing;
using AlMamoun.Kernel.Enums;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>ورق اللصاقات: قياس الورقة وتوزيع اللصاقات عليها.</summary>
public interface ILabelPaperService
{
    /// <summary>القائمة.</summary>
    Task<IReadOnlyList<LabelPaperResponse>> GetListAsync(CancellationToken ct = default);

    /// <summary>سجل واحد كاملاً.</summary>
    Task<LabelPaperResponse> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(LabelPaperRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, LabelPaperRequest request, CancellationToken ct = default);

    /// <summary>حذف.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
