using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>بطاقات حسم الزبائن، وأنماطها وحالاتها.</summary>
[ApiController, Screen(PermissionSubject.DiscountCards)]
[Route("api/discount-cards")]
public sealed class DiscountCardsController(IDiscountCardService service) : ControllerBase
{
    /// <summary>البطاقات، الأحدث أولاً. لأحدث بطاقة لزبون أرسل معرّفه وخذ الأولى.</summary>
    /// <param name="search">الرمز كاملاً، أو جزء من اسم الزبون.</param>
    /// <param name="validOn">الصالحة في هذا اليوم فقط: غير مقفلة وضمن تاريخها.</param>
    [HttpGet]
    public Task<PagedResult<DiscountCardResponse>> GetList(string? search = null, Guid? customerId = null, Guid? cardTypeId = null, Guid? statusId = null,
        DateTime? validOn = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        service.GetListAsync(search, customerId, cardTypeId, statusId, validOn, page, pageSize, ct);

    /// <summary>بطاقة واحدة.</summary>
    [HttpGet("{id:guid}")]
    public Task<DiscountCardResponse> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(DiscountCardRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, DiscountCardRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذف. يُرفض إذا كان السجل مستعملاً.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);

    /// <summary>قفل البطاقة أو فتحها. المقفلة لا تعطي حسماً.</summary>
    [HttpPut("{id:guid}/locked")]
    public Task SetLocked(Guid id, bool isLocked, CancellationToken ct) =>
        service.SetLockedAsync(id, isLocked, ct);

    /// <summary>الحسم الذي تعطيه البطاقة لأقلام فاتورة. لا يحفظ شيئاً.</summary>
    [HttpPost("{id:guid}/calculate"), Screen]
    public Task<DiscountCalculation> Calculate(Guid id, DiscountCalculationRequest request, CancellationToken ct) =>
        service.CalculateAsync(id, request, ct);

    /// <summary>أنماط البطاقات.</summary>
    [HttpGet("types")]
    public Task<IReadOnlyList<DiscountCardTypeResponse>> GetTypes(CancellationToken ct) =>
        service.GetTypesAsync(ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost("types")]
    public Task<Guid> CreateType(DiscountCardTypeRequest request, CancellationToken ct) =>
        service.CreateTypeAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("types/{id:guid}")]
    public Task UpdateType(Guid id, DiscountCardTypeRequest request, CancellationToken ct) =>
        service.UpdateTypeAsync(id, request, ct);

    /// <summary>حذف. يُرفض إذا كان السجل مستعملاً.</summary>
    [HttpDelete("types/{id:guid}")]
    public Task DeleteType(Guid id, CancellationToken ct) =>
        service.DeleteTypeAsync(id, ct);

    /// <summary>حالات البطاقات.</summary>
    [HttpGet("statuses")]
    public Task<IReadOnlyList<DiscountCardStatusResponse>> GetStatuses(CancellationToken ct) =>
        service.GetStatusesAsync(ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost("statuses")]
    public Task<Guid> CreateStatus(DiscountCardStatusRequest request, CancellationToken ct) =>
        service.CreateStatusAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("statuses/{id:guid}")]
    public Task UpdateStatus(Guid id, DiscountCardStatusRequest request, CancellationToken ct) =>
        service.UpdateStatusAsync(id, request, ct);

    /// <summary>حذف. يُرفض إذا كان السجل مستعملاً.</summary>
    [HttpDelete("statuses/{id:guid}")]
    public Task DeleteStatus(Guid id, CancellationToken ct) =>
        service.DeleteStatusAsync(id, ct);
}
