using AlMamoun.Contracts.DTOs.Printing;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>ورق اللصاقات: قياس الورقة وتوزيع اللصاقات عليها.</summary>
[ApiController, Screen(PermissionSubject.LabelDesigns)]
[Route("api/label-papers")]
public sealed class LabelPapersController(ILabelPaperService service) : ControllerBase
{
    /// <summary>القائمة.</summary>
    [HttpGet]
    public Task<IReadOnlyList<LabelPaperResponse>> GetList(CancellationToken ct) =>
        service.GetListAsync(ct);

    /// <summary>سجل واحد كاملاً.</summary>
    [HttpGet("{id:guid}")]
    public Task<LabelPaperResponse> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(LabelPaperRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, LabelPaperRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذف.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
