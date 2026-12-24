using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>الفواتير.</summary>
[ApiController]
[Route("api/bills")]
public sealed class BillsController(IBillService service) : ControllerBase
{
    /// <summary>قائمة الفواتير، الأحدث أولاً.</summary>
    [HttpGet]
    public Task<PagedResult<BillSummary>> GetList(Guid? billTypeId = null, Guid? customerId = null, DateTime? from = null,
        DateTime? to = null, bool? isPosted = null, Guid? branchId = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        service.GetListAsync(billTypeId, customerId, from, to, isPosted, branchId, page, pageSize, ct);

    /// <summary>فاتورة كاملة مع أقلامها.</summary>
    [HttpGet("{id:guid}")]
    public Task<BillResponse> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة فاتورة. تُرحّل ويُولّد قيدها حسب خيارات النمط.</summary>
    [HttpPost]
    public Task<SaveResult> Create(BillRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>استبدال محتوى الفاتورة، مع بقاء رقمها ونمطها.</summary>
    [HttpPut("{id:guid}")]
    public Task<SaveResult> Update(Guid id, BillRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذف الفاتورة مع أثرها في المستودع وقيدها.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);

    /// <summary>ترحيل إلى المستودع.</summary>
    [HttpPost("{id:guid}/post")]
    public Task<SaveResult> Post(Guid id, CancellationToken ct) =>
        service.PostAsync(id, ct);

    /// <summary>فك الترحيل من المستودع.</summary>
    [HttpPost("{id:guid}/unpost")]
    public Task<SaveResult> Unpost(Guid id, CancellationToken ct) =>
        service.UnpostAsync(id, ct);

    /// <summary>توليد قيد الفاتورة، أو إعادة توليده.</summary>
    [HttpPost("{id:guid}/entry")]
    public Task<SaveResult> GenerateEntry(Guid id, CancellationToken ct) =>
        service.GenerateEntryAsync(id, ct);

    /// <summary>حذف قيد الفاتورة مع بقائها.</summary>
    [HttpDelete("{id:guid}/entry")]
    public Task DeleteEntry(Guid id, CancellationToken ct) =>
        service.DeleteEntryAsync(id, ct);
}
