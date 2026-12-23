using AlMamoun.Application.DatabaseBackup;
using AlMamoun.Domain.Common;
using AlMamoun.Domain.Resources;
using AlMamoun.Presentation.Hosting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>النسخ الاحتياطي والاستعادة.</summary>
[ApiController]
[Route("api/backups")]
public sealed class BackupsController(IBackupService service) : ControllerBase
{
    /// <summary>النسخ المحفوظة مع ملاحظاتها، الأحدث أولاً.</summary>
    [HttpGet]
    public Task<IReadOnlyList<BackupInfo>> GetList(CancellationToken ct) =>
        service.GetListAsync(ct);

    /// <summary>إنشاء نسخة احتياطية كاملة.</summary>
    [HttpPost]
    public Task<BackupInfo> Create(BackupRequest request, CancellationToken ct) =>
        service.CreateAsync(request.Notes, ct);

    /// <summary>تنزيل ملف نسخة.</summary>
    [HttpGet("{fileName}/download")]
    [Authorize(ApiSetup.FullAccess)]
    public IActionResult Download(string fileName) =>
        PhysicalFile(service.GetPath(fileName), "application/octet-stream", fileName, enableRangeProcessing: true);

    /// <summary>رفع ملف نسخة من جهاز آخر (.dat أو .bak) إلى مجلد النسخ. لا يستعيدها.</summary>
    [HttpPost("import")]
    [DisableRequestSizeLimit]
    [RequestFormLimits(MultipartBodyLengthLimit = long.MaxValue)]
    public async Task<BackupInfo> Import(IFormFile file, CancellationToken ct)
    {
        if (file.Length == 0)
            throw new DomainException("FileRequired", Messages.FileRequired);
        await using var content = file.OpenReadStream();
        return await service.ImportAsync(file.FileName, content, ct);
    }

    /// <summary>
    /// استعادة نسخة مكان القاعدة الحالية. يلزم confirm = true، ويُنشئ نسخة من البيانات الحالية أولاً إلا إذا أُرسل backupFirst = false.
    /// </summary>
    [HttpPost("{fileName}/restore")]
    public Task<RestoreResult> Restore(string fileName, RestoreRequest request, CancellationToken ct) =>
        request.Confirm
            ? service.RestoreAsync(fileName, request.BackupFirst, ct)
            : throw new DomainException("ConfirmationRequired", Messages.RestoreNotConfirmed);

    /// <summary>حذف ملف نسخة. النسخ لا تُحذف آلياً أبداً.</summary>
    [HttpDelete("{fileName}")]
    public IActionResult Delete(string fileName)
    {
        service.Delete(fileName);
        return Ok();
    }

    /// <summary>
    /// ملف SQL ينقل البيانات إلى قاعدة البرنامج الأصلي على SQL Server أقدم من هذا السيرفر.
    /// يُنفَّذ هناك على نسخة من القاعدة، ويستبدل بياناتها كلها.
    /// </summary>
    [HttpGet("data-script")]
    [Authorize(ApiSetup.FullAccess)]
    public async Task<IActionResult> GetDataScript(CancellationToken ct)
    {
        // إلى ملف مؤقت أولاً: إذا حدث خطأ يصل كخطأ، لا كملف ناقص
        var file = new FileStream(Path.GetTempFileName(), FileMode.Create, FileAccess.ReadWrite, FileShare.None, 81920,
            FileOptions.Asynchronous | FileOptions.DeleteOnClose);
        try
        {
            await service.WriteDataScriptAsync(file, ct);
            file.Position = 0;
            return File(file, "application/sql", $"AlMamoun_{DateTime.Now:yyyy_MM_dd_HH_mm}.sql");
        }
        catch
        {
            await file.DisposeAsync();
            throw;
        }
    }
}
