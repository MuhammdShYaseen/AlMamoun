using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>
/// فواتير التجميع: تُخرج المكوّنات، وتُدخل المادة المجمّعة بكلفتها، وتبيعها إذا كان في النمط نمط بيع.
/// فواتيرها تُحفظ وتُرحّل وتُحذف معاً، وتظهر في الفواتير للقراءة.
/// </summary>
[ApiController, Screen]
[Route("api/assembly-bills")]
public sealed class AssemblyBillsController(IAssemblyBillService service) : ControllerBase
{
    /// <summary>قائمة فواتير التجميع، الأحدث أولاً.</summary>
    /// <param name="materialId">مادة مجمّعة أو مكوّن.</param>
    [HttpGet]
    public Task<PagedResult<AssemblyBillSummary>> GetList(Guid? typeId = null, Guid? materialId = null, Guid? customerId = null,
        DateTime? from = null, DateTime? to = null, bool? isPosted = null, Guid? branchId = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        service.GetListAsync(typeId, materialId, customerId, from, to, isPosted, branchId, page, pageSize, ct);

    /// <summary>فاتورة تجميع مع فواتيرها كاملة ومكوّنات كل مادة.</summary>
    [HttpGet("{id:guid}")]
    public Task<AssemblyBillResponse> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة، مع الترحيل والقيد حسب خيارات كل نمط.</summary>
    [HttpPost]
    public Task<SaveResult> Create(AssemblyBillRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>استبدال فاتورة التجميع كلها. تبقى مرحّلة ولها قيد إذا كانت كذلك.</summary>
    [HttpPut("{id:guid}")]
    public Task<SaveResult> Update(Guid id, AssemblyBillRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذفها مع فواتيرها وقيودها وأثرها في المستودعات.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);

    /// <summary>ترحيل فواتيرها إلى المستودعات.</summary>
    [HttpPost("{id:guid}/post")]
    public Task<SaveResult> Post(Guid id, CancellationToken ct) =>
        service.PostAsync(id, ct);

    /// <summary>فك ترحيل فواتيرها.</summary>
    [HttpPost("{id:guid}/unpost")]
    public Task<SaveResult> Unpost(Guid id, CancellationToken ct) =>
        service.UnpostAsync(id, ct);

    /// <summary>توليد قيود فواتيرها من جديد، لكل نمط يولّد قيداً.</summary>
    [HttpPost("{id:guid}/entries")]
    public Task<SaveResult> GenerateEntries(Guid id, CancellationToken ct) =>
        service.GenerateEntriesAsync(id, ct);
}
