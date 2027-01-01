using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Stores;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>المناقلات بين المستودعات. فاتورتا المناقلة تُحفظان وتُرحّلان وتُحذفان معاً، وتظهران في الفواتير للقراءة.</summary>
[ApiController, Screen]
[Route("api/store-transfers")]
public sealed class StoreTransfersController(IStoreTransferService service) : ControllerBase
{
    /// <summary>قائمة المناقلات. المستودع والفرع يُطابقان جهة الإخراج أو جهة الإدخال.</summary>
    [HttpGet]
    public Task<PagedResult<StoreTransferSummary>> GetList(Guid? typeId = null, Guid? storeId = null, Guid? materialId = null,
        DateTime? from = null, DateTime? to = null, bool? isPosted = null, Guid? branchId = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        service.GetListAsync(typeId, storeId, materialId, from, to, isPosted, branchId, page, pageSize, ct);

    /// <summary>مناقلة واحدة مع فاتورتيها كاملتين.</summary>
    [HttpGet("{id:guid}")]
    public Task<StoreTransferResponse> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة، مع الترحيل والقيد حسب خيارات النمط.</summary>
    [HttpPost]
    public Task<SaveResult> Create(StoreTransferRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>استبدال المناقلة كلها. تبقى مرحّلة ولها قيد إذا كانت كذلك.</summary>
    [HttpPut("{id:guid}")]
    public Task<SaveResult> Update(Guid id, StoreTransferRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذف المناقلة مع فاتورتيها وقيديهما وأثرهما في المستودعات.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);

    /// <summary>ترحيل الفاتورتين إلى المستودعات.</summary>
    [HttpPost("{id:guid}/post")]
    public Task<SaveResult> Post(Guid id, CancellationToken ct) =>
        service.PostAsync(id, ct);

    /// <summary>فك ترحيل الفاتورتين.</summary>
    [HttpPost("{id:guid}/unpost")]
    public Task<SaveResult> Unpost(Guid id, CancellationToken ct) =>
        service.UnpostAsync(id, ct);

    /// <summary>توليد قيدي الفاتورتين من جديد.</summary>
    [HttpPost("{id:guid}/entry")]
    public Task<SaveResult> GenerateEntry(Guid id, CancellationToken ct) =>
        service.GenerateEntryAsync(id, ct);
}
