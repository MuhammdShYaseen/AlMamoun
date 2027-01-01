using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>المواد.</summary>
[ApiController, Screen]
[Route("api/materials")]
public sealed class MaterialsController(IMaterialService service) : ControllerBase
{
    /// <summary>قائمة المواد. البحث في الرمز والاسم والباركود وخصائص المادة.</summary>
    [HttpGet]
    public Task<PagedResult<MaterialResponse>> GetList([FromQuery] MaterialFilter filter, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        service.GetListAsync(filter, page, pageSize, ct);

    /// <summary>بطاقة مادة كاملة مع أسعار بيعها الفعلية.</summary>
    [HttpGet("{id:guid}")]
    public Task<MaterialDetails> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>المادة ووحدتها من الباركود، أو من كامل الرمز أو الاسم.</summary>
    [HttpGet("find")]
    public Task<IReadOnlyList<MaterialMatch>> Find(string value, CancellationToken ct) =>
        service.FindAsync(value, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(MaterialRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, MaterialRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>تعديل حقول كل المواد المختارة معاً، وإعادة توليد رموزها وأسمائها.</summary>
    [HttpPut("bulk")]
    public Task<MaterialBulkResult> UpdateMany(MaterialBulkRequest request, CancellationToken ct) =>
        service.UpdateManyAsync(request, ct);

    /// <summary>نسخ حسابات مادة أخرى بدل حسابات المادة الحالية.</summary>
    [HttpPost("{id:guid}/copy-accounts")]
    public Task CopyAccounts(Guid id, Guid sourceId, CancellationToken ct) =>
        service.CopyAccountsAsync(id, sourceId, ct);

    /// <summary>استبدال حساب بآخر في حسابات كل المواد والمجموعات. تعيد عدد السجلات المعدّلة.</summary>
    [HttpPost("replace-account")]
    public Task<int> ReplaceAccount(Guid accountId, Guid newAccountId, CancellationToken ct) =>
        service.ReplaceAccountAsync(accountId, newAccountId, ct);

    /// <summary>حذف. يُرفض إذا كانت المادة مستخدمة.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
