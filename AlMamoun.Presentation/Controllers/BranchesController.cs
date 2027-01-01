using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Branches;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>الفروع، والبطاقات التي تظهر في كل فرع.</summary>
[ApiController, Screen(PermissionSubject.BranchCards)]
[Route("api/branches")]
public sealed class BranchesController(IBranchService service) : ControllerBase
{
    /// <summary>كل الفروع.</summary>
    [HttpGet]
    public Task<IReadOnlyList<BranchResponse>> GetAll(CancellationToken ct) =>
        service.GetAllAsync(ct);

    /// <summary>بطاقة فرع واحد كاملة.</summary>
    [HttpGet("{id:guid}")]
    public Task<BranchDetails> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد. مع الفرع الثاني تأخذ كل المستندات والبطاقات الموجودة الفرع الافتراضي.</summary>
    [HttpPost]
    public Task<Guid> Create(BranchRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, BranchRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>نقل تحت أب آخر. اتركه فارغاً ليصبح جذراً.</summary>
    [HttpPost("{id:guid}/move")]
    public Task Move(Guid id, Guid newParentId, CancellationToken ct) =>
        service.MoveAsync(id, newParentId, ct);

    /// <summary>حذف. يُرفض إذا كان الفرع مستعملاً.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);

    /// <summary>بطاقات نوع واحد، ومع كل منها هل تظهر في الفرع.</summary>
    [HttpGet("{id:guid}/cards/{kind}")]
    public Task<PagedResult<BranchCardResponse>> GetCards(
        Guid id, BranchCardKind kind, bool? linked = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        service.GetCardsAsync(id, kind, linked, page, pageSize, ct);

    /// <summary>ربط بطاقات بالفرع أو إلغاء ربطها.</summary>
    [HttpPost("{id:guid}/cards")]
    public Task UpdateCards(Guid id, BranchCardsRequest request, CancellationToken ct) =>
        service.UpdateCardsAsync(id, request, ct);

    /// <summary>الفروع التي تظهر فيها بطاقة واحدة.</summary>
    [HttpGet("of/{kind}/{cardId:guid}")]
    public Task<IReadOnlyList<Guid>> GetCardBranches(BranchCardKind kind, Guid cardId, CancellationToken ct) =>
        service.GetCardBranchesAsync(kind, cardId, ct);

    /// <summary>تحديد الفروع التي تظهر فيها بطاقة واحدة. القائمة تحل محل السابقة كلها.</summary>
    [HttpPut("of/{kind}/{cardId:guid}")]
    public Task SetCardBranches(BranchCardKind kind, Guid cardId, IReadOnlyList<Guid> branchIds, CancellationToken ct) =>
        service.SetCardBranchesAsync(kind, cardId, branchIds, ct);

    /// <summary>يعطي الفرع الافتراضي لكل ما هو بلا فرع أو بفرع محذوف. يعيد عدد ما أصلحه.</summary>
    [HttpPost("repair")]
    public Task<int> Repair(CancellationToken ct) =>
        service.RepairAsync(ct);
}
