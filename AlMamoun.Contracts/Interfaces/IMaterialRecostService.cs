using AlMamoun.Contracts.DTOs.Costing;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>بطاقات إعادة تكليف المواد: تغيّر السعر الوسطي دون الكمية.</summary>
public interface IMaterialRecostService
{
    /// <summary>قائمة البطاقات.</summary>
    Task<PagedResult<MaterialRecostSummary>> GetListAsync(DateTime? from = null, DateTime? to = null, int page = 1, int pageSize = 100, CancellationToken ct = default);

    /// <summary>بطاقة واحدة مع موادها وكلفتها القديمة والجديدة.</summary>
    Task<MaterialRecostDetails> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>تكليف الكمية الموجودة كلها بكلفة جديدة. للتعديل: احذف البطاقة وأضف غيرها.</summary>
    Task<SaveResult> CreateAsync(MaterialRecostRequest request, CancellationToken ct = default);

    /// <summary>حذف البطاقة مع فاتورتيها، وإعادة حساب السعر الوسطي لموادها من الفواتير.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
