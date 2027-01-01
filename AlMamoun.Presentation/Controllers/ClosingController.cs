using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Closing;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>إغلاق الفترات وقيود الإقفال. الإغلاق نفسه بـ stopDate في options/settings.</summary>
[ApiController, Screen(PermissionSubject.Closing)]
[Route("api/closing")]
public sealed class ClosingController(IClosingService service) : ControllerBase
{
    /// <summary>ما لم يُرحّل أو لم يولَّد قيده قبل تاريخ الإيقاف المقترح. لا يغلق شيئاً.</summary>
    [HttpGet("check")]
    public Task<ClosingCheck> Check([FromQuery] DateTime stopDate, CancellationToken ct) =>
        service.CheckAsync(stopDate, ct);

    /// <summary>ترحيل كل القيود غير المرحّلة في مدة. إذا رُفض واحد منها لا يُرحّل شيء.</summary>
    [HttpPost("post-entries")]
    public Task<PostEntriesResult> PostEntries(PostEntriesRequest request, CancellationToken ct) =>
        service.PostEntriesAsync(request, ct);

    /// <summary>أسطر قيد الإقفال والربح أو الخسارة، دون حفظ.</summary>
    [HttpPost("entries/preview"), Screen(PermissionSubject.Closing, PermissionOperation.Browse)]
    public Task<ClosingPreview> PreviewEntry(ClosingEntryRequest request, CancellationToken ct) =>
        service.PreviewEntryAsync(request, ct);

    /// <summary>يسجّل قيد الإقفال: يصفّر الحسابات التي تصب في حساب ختامي، وينقل ناتجها إلى حساب واحد.</summary>
    [HttpPost("entries")]
    public Task<SaveResult> CreateEntry(ClosingEntryRequest request, CancellationToken ct) =>
        service.CreateEntryAsync(request, ct);
}
