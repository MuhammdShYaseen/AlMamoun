using AlMamoun.Contracts.DTOs.Printing;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>إعدادات الصفحة لكل مستخدم: الهوامش والطابعة والخطوط ورأس الصفحة وذيلها.</summary>
[ApiController, Screen]
[Route("api/print-styles")]
public sealed class PrintStylesController(IPrintStyleService service) : ControllerBase
{
    /// <summary>إعدادات المستخدم الحالي مع المشتركة، أو إعدادات مستخدم آخر.</summary>
    [HttpGet]
    public Task<IReadOnlyList<PrintStyleSummary>> GetList(Guid? userId, CancellationToken ct) =>
        service.GetListAsync(userId, ct);

    /// <summary>من عنده إعدادات بهذا الاسم.</summary>
    [HttpGet("owners"), Screen(PermissionSubject.PrintStyles, PermissionOperation.Browse)]
    public Task<IReadOnlyList<PrintStyleOwner>> GetOwners(string name, CancellationToken ct) =>
        service.GetOwnersAsync(name, ct);

    /// <summary>سجل واحد كاملاً.</summary>
    [HttpGet("{id:guid}")]
    public Task<PrintStyleDetails> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(PrintStyleRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, PrintStyleRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذف.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);

    /// <summary>حذف إعدادات كل المستخدمين. تعيد عددها.</summary>
    [HttpDelete, Screen(PermissionSubject.PrintStyles, PermissionOperation.Delete)]
    public Task<int> DeleteAll(CancellationToken ct) =>
        service.DeleteAllAsync(ct);

    /// <summary>نسخ محتواها إلى إعدادات أخرى لصاحبها، أو إلى إعداداته كلها. الأسماء تبقى.</summary>
    [HttpPost("{id:guid}/copy-to-styles")]
    public Task<int> CopyToStyles(Guid id, Guid? targetId, CancellationToken ct) =>
        service.CopyToStylesAsync(id, targetId, ct);

    /// <summary>نسخها إلى مستخدم أو إلى الجميع أو إلى المشتركة. ما عندهم بالاسم نفسه يُستبدل.</summary>
    [HttpPost("{id:guid}/copy-to-users"), Screen(PermissionSubject.PrintStyles, PermissionOperation.Modify)]
    public Task<int> CopyToUsers(Guid id, PrintStyleCopyRequest request, CancellationToken ct) =>
        service.CopyToUsersAsync(id, request, ct);
}
