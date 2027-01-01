using AlMamoun.Contracts.DTOs.Printing;
using AlMamoun.Kernel.Enums;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>تصاميم اللصاقات: الحقول ومواضعها وخطوطها.</summary>
public interface ILabelDesignService
{
    /// <summary>القائمة.</summary>
    Task<IReadOnlyList<LabelDesignSummary>> GetListAsync(int? type = null, CancellationToken ct = default);

    /// <summary>سجل واحد كاملاً.</summary>
    Task<LabelDesignDetails> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(LabelDesignRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, LabelDesignRequest request, CancellationToken ct = default);

    /// <summary>حذف.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);

    /// <summary>نسخة من التصميم باسم آخر.</summary>
    Task<Guid> CopyAsync(Guid id, string name, CancellationToken ct = default);
}
