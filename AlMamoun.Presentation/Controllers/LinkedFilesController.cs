using AlMamoun.Contracts.DTOs.Files;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>
/// ملفات السنوات الأخرى. لقراءة أي تقرير أو قائمة من ملف مرتبط أرسل اسم قاعدته في الترويسة X-Database مع طلب GET نفسه.
/// </summary>
[ApiController, Screen(PermissionSubject.LinkedFiles)]
[Route("api/linked-files")]
public sealed class LinkedFilesController(ILinkedFileService service) : ControllerBase
{
    /// <summary>كل قواعد البرنامج على السيرفر، المرتبط منها وغير المرتبط.</summary>
    [HttpGet("databases")]
    public Task<IReadOnlyList<FileDatabaseResponse>> GetDatabases(CancellationToken ct) => service.GetDatabasesAsync(ct);

    [HttpGet]
    public Task<IReadOnlyList<LinkedFileResponse>> GetList(CancellationToken ct) => service.GetListAsync(ct);

    /// <summary>ربط ملف. لا يغيّر في قاعدته شيئاً.</summary>
    [HttpPost]
    public Task<LinkedFileResponse> Link(LinkedFileRequest request, CancellationToken ct) => service.LinkAsync(request, ct);

    /// <summary>تعديل اسمه أو ترتيبه.</summary>
    [HttpPut("{id:int}")]
    public Task Update(int id, LinkedFileRequest request, CancellationToken ct) => service.UpdateAsync(id, request, ct);

    /// <summary>إلغاء الربط. قاعدة الملف تبقى كما هي.</summary>
    [HttpDelete("{id:int}")]
    public Task Unlink(int id, CancellationToken ct) => service.UnlinkAsync(id, ct);

    /// <summary>البطاقات التي في الملف المرتبط وليست هنا.</summary>
    [HttpGet("{id:int}/missing-cards")]
    public Task<IReadOnlyList<LinkedCardResponse>> GetMissingCards(int id, [FromQuery] LinkedCardKind kind, CancellationToken ct) =>
        service.GetMissingCardsAsync(id, kind, ct);

    /// <summary>ينقل البطاقات الناقصة إلى هذا الملف، دون أرصدة ولا كميات، ومعها ما تحتاجه.</summary>
    [HttpPost("{id:int}/transfer-cards")]
    public Task<TransferCardsResult> TransferCards(int id, TransferCardsRequest request, CancellationToken ct) => service.TransferCardsAsync(id, request, ct);

    /// <summary>أنماط الملف المرتبط، لتحديد الأنماط المقابلة.</summary>
    [HttpGet("{id:int}/types")]
    public Task<IReadOnlyList<LinkedTypeResponse>> GetTypes(int id, CancellationToken ct) => service.GetTypesAsync(id, ct);

    /// <summary>ينشئ قاعدة مستقلة لفرع واحد. القاعدة الحالية لا تتغير.</summary>
    [HttpPost("branch-file")]
    public Task<BranchFileResult> CreateBranchFile(BranchFileRequest request, CancellationToken ct) => service.CreateBranchFileAsync(request, ct);
}
