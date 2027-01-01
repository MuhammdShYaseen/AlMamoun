using AlMamoun.Contracts.DTOs.Settings;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>اختصارات لوحة المفاتيح، وهي مشتركة بين كل المستخدمين.</summary>
[ApiController, Screen]
[Route("api/shortcuts")]
public sealed class ShortcutsController(IShortcutService service) : ControllerBase
{
    /// <summary>كل الاختصارات، أو اختصارات شاشة واحدة.</summary>
    [HttpGet]
    public Task<IReadOnlyList<ShortcutResponse>> GetAll(int? type, CancellationToken ct) =>
        service.GetAllAsync(type, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(ShortcutRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, ShortcutRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذف.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
