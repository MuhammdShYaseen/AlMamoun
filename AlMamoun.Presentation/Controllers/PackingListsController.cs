using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Stores;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>قوائم التعبئة: ما في كل كرتونة. لا أثر لها في المستودعات ولا في الحسابات.</summary>
[ApiController, Screen(PermissionSubject.PackingLists)]
[Route("api/packing-lists")]
public sealed class PackingListsController(IPackingListService service) : ControllerBase
{
    /// <summary>قوائم التعبئة، الأحدث أولاً.</summary>
    /// <param name="search">جزء من الرمز أو الملاحظات.</param>
    [HttpGet]
    public Task<PagedResult<PackingListSummary>> GetList(Guid? billId = null, Guid? materialId = null, DateTime? from = null, DateTime? to = null,
        string? search = null, Guid? branchId = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        service.GetListAsync(billId, materialId, from, to, search, branchId, page, pageSize, ct);

    /// <summary>قائمة كاملة، مع ما يخالف فاتورتها.</summary>
    [HttpGet("{id:guid}")]
    public Task<PackingListDetails> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(PackingListRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, PackingListRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذف القائمة مع أسطرها.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
