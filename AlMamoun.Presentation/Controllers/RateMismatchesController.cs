using AlMamoun.Contracts.DTOs.Currencies;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>مطابقة أسعار العملات في المستندات مع سجل الأسعار.</summary>
[ApiController, Screen(PermissionSubject.Maintenance)]
[Route("api/rate-mismatches")]
public sealed class RateMismatchesController(IRateMismatchService service) : ControllerBase
{
    /// <summary>المستندات التي يخالف سعرها سعر يومها.</summary>
    [HttpGet]
    public Task<IReadOnlyList<RateMismatch>> Get([FromQuery] RateMismatchFilter filter, CancellationToken ct) => service.GetAsync(filter, ct);

    /// <summary>يصححها بسعر السجل. ما لا يمكن تصحيحه يبقى كما هو مع السبب.</summary>
    [HttpPost("fix"), Screen(PermissionSubject.Maintenance, PermissionOperation.Modify)]
    public Task<IReadOnlyList<RateFixResult>> Fix(RateFixRequest request, CancellationToken ct) => service.FixAsync(request, ct);
}
