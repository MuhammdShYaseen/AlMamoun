using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Security;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>حجب بطاقات بعينها عن مستخدم بعينه. يُفعّل من إعدادات الملف، وبعد التفعيل يصل المدراء وحدهم إلى أن تُعيَّن البطاقات لغيرهم.</summary>
[ApiController, AdminOnly]
[Route("api/card-permissions")]
public sealed class CardPermissionsController(ICardPermissionService service) : ControllerBase
{
    /// <summary>بطاقات نوع واحد، وهل تظهر كل منها للمستخدم.</summary>
    /// <param name="allowed">true لما يظهر له، وfalse لما حُجب عنه. دونه كل البطاقات.</param>
    [HttpGet("{userId:guid}")]
    public Task<PagedResult<CardPermissionResponse>> Get(
        Guid userId, BranchCardKind kind, bool? allowed = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        service.GetAsync(userId, kind, allowed, page, pageSize, ct);

    /// <summary>يُظهر بطاقات للمستخدم ويحجب غيرها. ما لم يُرسل يبقى كما هو.</summary>
    [HttpPut("{userId:guid}")]
    public Task Set(Guid userId, CardPermissionsRequest request, CancellationToken ct) => service.SetAsync(userId, request, ct);
}
