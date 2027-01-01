using AlMamoun.Contracts.DTOs.Security;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>صلاحيات المستخدمين والأدوار، بدرجاتها من 0 إلى 3.</summary>
[ApiController, Screen]
[Route("api/permissions")]
public sealed class PermissionsController(IPermissionService service) : ControllerBase
{
    /// <summary>صلاحيات المستخدم الحالي.</summary>
    [HttpGet]
    public Task<MyPermissions> GetMine(CancellationToken ct) => service.GetMineAsync(ct);

    /// <summary>كل صلاحيات مستخدم أو دور: المعيّن له، وما يعمل به فعلاً بعد أدواره.</summary>
    [HttpGet("{id:guid}"), AdminOnly]
    public Task<UserPermissions> Get(Guid id, CancellationToken ct) => service.GetAsync(id, ct);

    /// <summary>تعيين الصلاحيات المرسلة. ما لم يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}"), AdminOnly]
    public Task Set(Guid id, IReadOnlyList<PermissionItem> items, CancellationToken ct) => service.SetAsync(id, items, ct);
}
