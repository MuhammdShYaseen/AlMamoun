using AlMamoun.Contracts.DTOs.Years;
using AlMamoun.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>تدوير السنة.</summary>
[ApiController]
[Route("api/new-year")]
public sealed class NewYearController(INewYearService service) : ControllerBase
{
    /// <summary>ما سيُنقل إلى السنة الجديدة وما يمنع التدوير، دون إنشاء شيء.</summary>
    [HttpPost("preview")]
    public Task<NewYearPreview> Preview(NewYearRequest request, CancellationToken ct) =>
        service.PreviewAsync(request, ct);

    /// <summary>
    /// ينشئ قاعدة السنة الجديدة على السيرفر نفسه، والقاعدة الحالية لا تتغير. لفتح السنة الجديدة غيّر اسم القاعدة في ConnectionStrings.
    /// </summary>
    [HttpPost]
    public Task<NewYearResult> Create(NewYearRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);
}
