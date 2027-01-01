using AlMamoun.Contracts.DTOs.DatabaseBackup;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>مواعيد النسخ الاحتياطي التلقائي. تُنفّذ ما دام البرنامج يعمل على السيرفر.</summary>
[ApiController, Screen(PermissionSubject.Backups)]
[Route("api/backup-schedules")]
public sealed class BackupSchedulesController(IBackupScheduleService service) : ControllerBase
{
    /// <summary>المواعيد، وآخر نسخة لكل منها وموعده القادم.</summary>
    [HttpGet]
    public Task<IReadOnlyList<BackupScheduleResponse>> GetList(CancellationToken ct) => service.GetListAsync(ct);

    /// <summary>إضافة موعد.</summary>
    [HttpPost]
    public Task<Guid> Create(BackupScheduleRequest request, CancellationToken ct) => service.CreateAsync(request, ct);

    /// <summary>استبدال موعد. نسخه السابقة تبقى تابعة له.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, BackupScheduleRequest request, CancellationToken ct) => service.UpdateAsync(id, request, ct);

    /// <summary>حذف موعد. نسخه تبقى.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) => service.DeleteAsync(id, ct);

    /// <summary>تنفيذ الموعد الآن.</summary>
    [HttpPost("{id:guid}/run")]
    public Task<BackupInfo> Run(Guid id, CancellationToken ct) => service.RunAsync(id, ct);
}
