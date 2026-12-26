using AlMamoun.Contracts.DTOs.Stores;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>قوائم التعبئة: ما في كل كرتونة. لا أثر لها في المستودعات ولا في الحسابات.</summary>
public interface IPackingListService
{
    /// <summary>قوائم التعبئة، الأحدث أولاً.</summary>
    /// <param name="search">جزء من الرمز أو الملاحظات.</param>
    Task<PagedResult<PackingListSummary>> GetListAsync(Guid? billId = null, Guid? materialId = null, DateTime? from = null, DateTime? to = null,
        string? search = null, Guid? branchId = null, int page = 1, int pageSize = 100, CancellationToken ct = default);

    /// <summary>قائمة كاملة، مع ما يخالف فاتورتها.</summary>
    Task<PackingListDetails> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(PackingListRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, PackingListRequest request, CancellationToken ct = default);

    /// <summary>حذف القائمة مع أسطرها.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
