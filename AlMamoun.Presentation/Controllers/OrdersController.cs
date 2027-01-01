using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Orders;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>طلبيات البيع والشراء.</summary>
[ApiController, Screen]
[Route("api/orders")]
public sealed class OrdersController(IOrderService service) : ControllerBase
{
    /// <summary>الطلبيات، الأحدث أولاً.</summary>
    [HttpGet]
    public Task<PagedResult<OrderSummary>> GetList([FromQuery] OrderFilter filter, CancellationToken ct, int page = 1, int pageSize = 100) =>
        service.GetListAsync(filter, page, pageSize, ct);

    /// <summary>الطلبية مع معلوماتها ووثائقها، وأين وصلت كمياتها.</summary>
    [HttpGet("{id:guid}")]
    public Task<OrderDetails> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>أصل الطلبية وكل ما قُسّم منه.</summary>
    [HttpGet("{id:guid}/tree")]
    public Task<OrderNode> GetTree(Guid id, CancellationToken ct) =>
        service.GetTreeAsync(id, ct);

    /// <summary>طلبية جديدة، كل كمياتها في الحالة الأولى.</summary>
    [HttpPost]
    public Task<SaveResult> Create(OrderRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>استبدال الطلبية، وتُلغى موافقاتها السابقة. يُرفض بعد نقل أي كمية منها أو تقسيمها.</summary>
    [HttpPut("{id:guid}")]
    public Task<SaveResult> Update(Guid id, OrderRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>معلومات الطلبية المفتوحة: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}/info")]
    public Task UpdateInfo(Guid id, OrderInfoRequest request, CancellationToken ct) =>
        service.UpdateInfoAsync(id, request, ct);

    /// <summary>ما أُنجز من الوثائق. الوثيقة التي لا تُرسل تبقى كما هي.</summary>
    [HttpPut("{id:guid}/documents")]
    public Task UpdateDocuments(Guid id, IReadOnlyList<OrderDocumentUpdate> documents, CancellationToken ct) =>
        service.UpdateDocumentsAsync(id, documents, ct);

    /// <summary>طلبية جديدة ببعض كميات هذه.</summary>
    [HttpPost("{id:guid}/divide")]
    public Task<SaveResult> Divide(Guid id, OrderDivideRequest request, CancellationToken ct) =>
        service.DivideAsync(id, request, ct);

    /// <summary>إنهاء الطلبية ولو بقيت منها كميات.</summary>
    [HttpPost("{id:guid}/finish")]
    public Task Finish(Guid id, CancellationToken ct) =>
        service.FinishAsync(id, ct);

    /// <summary>إلغاء الطلبية. ما قُسّم إليها يعود إلى أصلها.</summary>
    [HttpPost("{id:guid}/cancel")]
    public Task Cancel(Guid id, CancellationToken ct) =>
        service.CancelAsync(id, ct);

    /// <summary>إعادة فتح طلبية منتهية أو ملغاة.</summary>
    [HttpPost("{id:guid}/reopen")]
    public Task Reopen(Guid id, CancellationToken ct) =>
        service.ReopenAsync(id, ct);

    /// <summary>يُرفض إذا كانت للطلبية فواتير مولّدة أو طلبيات مقسّمة.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
