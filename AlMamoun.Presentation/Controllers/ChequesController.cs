using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Cheques;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>الشيكات والأوراق المالية.</summary>
[ApiController, Screen]
[Route("api/cheques")]
public sealed class ChequesController(IChequeService service) : ControllerBase
{
    /// <summary>قائمة الشيكات حسب تاريخ الاستحقاق.</summary>
    /// <param name="billId">أوراق فاتورة واحدة.</param>
    /// <param name="search">الرقم المكتوب على الورقة أو رقمها الداخلي كاملاً، أو جزء من الاسم المكتوب عليها.</param>
    [HttpGet]
    public Task<PagedResult<ChequeSummary>> GetList(ChequeDirection? direction = null, ChequeState? state = null, Guid? accountId = null,
        DateTime? dueFrom = null, DateTime? dueTo = null, Guid? branchId = null, Guid? typeId = null, Guid? billId = null, string? search = null, int page = 1,
        int pageSize = 100, CancellationToken ct = default) =>
        service.GetListAsync(direction, state, accountId, dueFrom, dueTo, branchId, typeId, billId, search, page, pageSize, ct);

    /// <summary>شيك واحد مع سجل عملياته والعمليات الممكنة الآن.</summary>
    [HttpGet("{id:guid}")]
    public Task<ChequeResponse> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة شيك مع قيده.</summary>
    [HttpPost]
    public Task<SaveResult> Create(ChequeRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو. قيد الإصدار يُعاد توليده برقمه.</summary>
    [HttpPut("{id:guid}")]
    public Task<SaveResult> Update(Guid id, ChequeUpdateRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>توليد قيد عملية نُفّذت دون قيد. رقم العملية من سجل الشيك.</summary>
    [HttpPost("{id:guid}/operations/{number:int}/entry")]
    public Task<SaveResult> GenerateOperationEntry(Guid id, int number, ChequeOperationEntryRequest request, CancellationToken ct) =>
        service.GenerateOperationEntryAsync(id, number, request, ct);

    /// <summary>حذف قيد عملية مع بقائها.</summary>
    [HttpDelete("{id:guid}/operations/{number:int}/entry")]
    public Task DeleteOperationEntry(Guid id, int number, CancellationToken ct) =>
        service.DeleteOperationEntryAsync(id, number, ct);

    /// <summary>تغيير سرية أوراق نمط في مدة، ومعها قيودها إذا طُلب. تعيد عدد الأوراق.</summary>
    [HttpPut("security")]
    public Task<int> SetSecurity(ChequeSecurityRequest request, CancellationToken ct) =>
        service.SetSecurityAsync(request, ct);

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
