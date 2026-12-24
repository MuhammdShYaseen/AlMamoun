using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Cheques;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>الشيكات والأوراق المالية.</summary>
[ApiController]
[Route("api/cheques")]
public sealed class ChequesController(IChequeService service) : ControllerBase
{
    /// <summary>قائمة الشيكات حسب تاريخ الاستحقاق.</summary>
    [HttpGet]
    public Task<PagedResult<ChequeSummary>> GetList(ChequeDirection? direction = null, ChequeState? state = null, Guid? accountId = null,
        DateTime? dueFrom = null, DateTime? dueTo = null, Guid? branchId = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        service.GetListAsync(direction, state, accountId, dueFrom, dueTo, branchId, page, pageSize, ct);

    /// <summary>شيك واحد مع سجل عملياته والعمليات الممكنة الآن.</summary>
    [HttpGet("{id:guid}")]
    public Task<ChequeResponse> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة شيك مع قيده.</summary>
    [HttpPost]
    public Task<SaveResult> Create(ChequeRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تنفيذ عملية: قبض، تحصيل، تظهير، خصم...</summary>
    [HttpPost("{id:guid}/operations")]
    public Task<SaveResult> Execute(Guid id, ChequeOperationRequest request, CancellationToken ct) =>
        service.ExecuteAsync(id, request, ct);

    /// <summary>إلغاء آخر عملية مع قيدها.</summary>
    [HttpDelete("{id:guid}/operations/last")]
    public Task CancelLastOperation(Guid id, CancellationToken ct) =>
        service.CancelLastOperationAsync(id, ct);

    /// <summary>توليد قيد إصدار الشيك، أو إعادة توليده.</summary>
    [HttpPost("{id:guid}/entry")]
    public Task<SaveResult> GenerateEntry(Guid id, CancellationToken ct) =>
        service.GenerateEntryAsync(id, ct);

    /// <summary>حذف قيد إصدار الشيك مع بقائه.</summary>
    [HttpDelete("{id:guid}/entry")]
    public Task DeleteEntry(Guid id, CancellationToken ct) =>
        service.DeleteEntryAsync(id, ct);

    /// <summary>حذف الشيك مع كل قيوده.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
