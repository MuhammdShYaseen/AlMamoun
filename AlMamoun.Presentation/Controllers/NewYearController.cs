using AlMamoun.Contracts.DTOs.Years;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>تدوير السنة.</summary>
[ApiController, Screen(PermissionSubject.NewYear)]
[Route("api/new-year")]
public sealed class NewYearController(INewYearService service) : ControllerBase
{
    /// <summary>ما سيُنقل إلى السنة الجديدة وما يمنع التدوير، دون إنشاء شيء.</summary>
    [HttpPost("preview"), Screen(PermissionSubject.NewYear, PermissionOperation.Enter)]
    public Task<NewYearPreview> Preview(NewYearRequest request, CancellationToken ct) =>
        service.PreviewAsync(request, ct);

    /// <summary>
    /// ينشئ قاعدة السنة الجديدة على السيرفر نفسه، والقاعدة الحالية لا تتغير. لفتح السنة الجديدة غيّر اسم القاعدة في ConnectionStrings.
    /// </summary>
    [HttpPost]
    public Task<NewYearResult> Create(NewYearRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>
    /// يحدّث ملف سنة جديدة أُنشئ من قبل، بعد تصحيح السنة الحالية. يأخذ نسخة احتياطية منه أولاً. لا يعمل أحد على ملف السنة الجديدة أثناء ذلك.
    /// </summary>
    [HttpPost("update"), Screen(PermissionSubject.NewYear, PermissionOperation.Modify)]
    public Task<YearUpdateResult> Update(NewYearRequest request, CancellationToken ct) =>
        service.UpdateAsync(request, ct);
}
