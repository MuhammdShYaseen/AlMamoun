using AlMamoun.Contracts.DTOs.Settings;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>الشروط المحفوظة على المواد والزبائن والسندات.</summary>
[ApiController, Screen(PermissionSubject.SavedConditions)]
[Route("api/saved-conditions")]
public sealed class SavedConditionsController(ISavedConditionService service) : ControllerBase
{
    /// <summary>كل الشروط، أو شروط نوع واحد.</summary>
    [HttpGet]
    public Task<IReadOnlyList<SavedConditionResponse>> GetAll(SavedConditionKind? kind = null, CancellationToken ct = default) =>
        service.GetAllAsync(kind, ct);

    /// <summary>شرط واحد مع بنوده.</summary>
    [HttpGet("{id:guid}")]
    public Task<SavedConditionDetails> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(SavedConditionRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, SavedConditionRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذف. يُرفض إذا كان الشرط مستعملاً في عرض.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
