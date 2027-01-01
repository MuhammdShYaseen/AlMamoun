using AlMamoun.Contracts.DTOs.Printing;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>تصاميم اللصاقات: الحقول ومواضعها وخطوطها.</summary>
[ApiController, Screen(PermissionSubject.LabelDesigns)]
[Route("api/label-designs")]
public sealed class LabelDesignsController(ILabelDesignService service) : ControllerBase
{
    /// <summary>القائمة.</summary>
    [HttpGet]
    public Task<IReadOnlyList<LabelDesignSummary>> GetList(int? type, CancellationToken ct) =>
        service.GetListAsync(type, ct);

    /// <summary>سجل واحد كاملاً.</summary>
    [HttpGet("{id:guid}")]
    public Task<LabelDesignDetails> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(LabelDesignRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, LabelDesignRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذف.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);

    /// <summary>نسخة من التصميم باسم آخر.</summary>
    [HttpPost("{id:guid}/copy")]
    public Task<Guid> Copy(Guid id, string name, CancellationToken ct) =>
        service.CopyAsync(id, name, ct);
}
