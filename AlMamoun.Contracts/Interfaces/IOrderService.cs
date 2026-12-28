using AlMamoun.Contracts.DTOs.Orders;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>طلبيات البيع والشراء.</summary>
public interface IOrderService
{
    /// <summary>الطلبيات، الأحدث أولاً.</summary>
    Task<PagedResult<OrderSummary>> GetListAsync(OrderFilter filter, int page = 1, int pageSize = 100, CancellationToken ct = default);

    /// <summary>الطلبية مع معلوماتها ووثائقها، وأين وصلت كمياتها.</summary>
    Task<OrderDetails> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>أصل الطلبية وكل ما قُسّم منه.</summary>
    Task<OrderNode> GetTreeAsync(Guid id, CancellationToken ct = default);

    /// <summary>طلبية جديدة، كل كمياتها في الحالة الأولى. تنبّه إذا كانت ستجعل حساب الزبون يتجاوز سقفه.</summary>
    Task<SaveResult> CreateAsync(OrderRequest request, CancellationToken ct = default);

    /// <summary>استبدال الطلبية، وتُلغى موافقاتها السابقة. يُرفض بعد نقل أي كمية منها أو تقسيمها.</summary>
    Task<SaveResult> UpdateAsync(Guid id, OrderRequest request, CancellationToken ct = default);

    /// <summary>تعديل معلومات الطلبية المفتوحة، ولو نُقلت كمياتها.</summary>
    Task UpdateInfoAsync(Guid id, OrderInfoRequest request, CancellationToken ct = default);

    /// <summary>تسجيل ما أُنجز من الوثائق. الوثيقة التي لا تُرسل تبقى كما هي.</summary>
    Task UpdateDocumentsAsync(Guid id, IReadOnlyList<OrderDocumentUpdate> documents, CancellationToken ct = default);

    /// <summary>طلبية جديدة ببعض كميات هذه.</summary>
    Task<SaveResult> DivideAsync(Guid id, OrderDivideRequest request, CancellationToken ct = default);

    /// <summary>إنهاء الطلبية ولو بقيت منها كميات. المقسّمة تُنهى حين تغطي الطلبيات المقسّمة منها كمياتها.</summary>
    Task FinishAsync(Guid id, CancellationToken ct = default);

    /// <summary>إلغاء الطلبية. ما قُسّم إليها يعود إلى أصلها.</summary>
    Task CancelAsync(Guid id, CancellationToken ct = default);

    /// <summary>إعادة فتح طلبية منتهية أو ملغاة.</summary>
    Task ReopenAsync(Guid id, CancellationToken ct = default);

    /// <summary>يُرفض إذا كانت للطلبية فواتير مولّدة أو طلبيات مقسّمة.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
