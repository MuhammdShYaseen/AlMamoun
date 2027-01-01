using AlMamoun.Contracts.DTOs.Security;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>سقف الحسم والسعر الأدنى وحسابات الفواتير لكل مستخدم.</summary>
[ApiController, Screen]
[Route("api/user-limits")]
public sealed class UserLimitsController(IUserLimitService service) : ControllerBase
{
    /// <summary>سقوف المستخدم الحالي في كل نمط مقيّد. الأنماط التي لا ترد بلا سقف.</summary>
    [HttpGet]
    public Task<IReadOnlyList<EffectiveLimit>> GetMine(CancellationToken ct) => service.GetMineAsync(ct);

    /// <summary>ما عُيّن لمستخدم أو دور.</summary>
    [HttpGet("{id:guid}"), AdminOnly]
    public Task<UserLimits> Get(Guid id, CancellationToken ct) => service.GetAsync(id, ct);

    /// <summary>تعيين: الحقل الذي لا يُرسل يبقى كما هو، والقائمة المرسلة تحل محل السابقة.</summary>
    [HttpPut("{id:guid}"), AdminOnly]
    public Task Set(Guid id, UserLimitsRequest request, CancellationToken ct) => service.SetAsync(id, request, ct);
}
