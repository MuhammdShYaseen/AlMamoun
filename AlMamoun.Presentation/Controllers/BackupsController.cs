using AlMamoun.Contracts.DTOs.DatabaseBackup;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Domain.Common;
using AlMamoun.Kernel.Enums;
using AlMamoun.Kernel.Resources;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>النسخ الاحتياطي والاستعادة.</summary>
[ApiController, Screen(PermissionSubject.Backups)]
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
        service.CreateAsync(request, ct);

    /// <summary>تنزيل ملف نسخة.</summary>
    [HttpGet("{fileName}/download")]
    public async Task<IActionResult> Download(string fileName, CancellationToken ct) =>
        File(await service.DownloadAsync(fileName, ct), "application/octet-stream", fileName, enableRangeProcessing: true);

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
    [HttpPost("{fileName}/restore"), Screen(PermissionSubject.Backups, PermissionOperation.Modify)]
    public Task<RestoreResult> Restore(string fileName, RestoreRequest request, CancellationToken ct) =>
        service.RestoreAsync(fileName, request, ct);

    /// <summary>حذف ملف نسخة. لا يُحذف آلياً إلا ما زاد من نسخ موعد مجدول حُدد له عدد.</summary>
    [HttpDelete("{fileName}")]
    public Task Delete(string fileName, CancellationToken ct) =>
        service.DeleteAsync(fileName, ct);

    /// <summary>
    /// ملف SQL ينقل البيانات إلى قاعدة البرنامج الأصلي على SQL Server أقدم من هذا السيرفر.
    /// يُنفَّذ هناك على نسخة من القاعدة، ويستبدل بياناتها كلها.
    /// </summary>
    [HttpGet("data-script")]
    public async Task<IActionResult> GetDataScript(CancellationToken ct) =>
        File(await service.GetDataScriptAsync(ct), "application/sql", $"AlMamoun_{DateTime.Now:yyyy_MM_dd_HH_mm}.sql");
}
