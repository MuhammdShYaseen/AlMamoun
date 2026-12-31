using AlMamoun.Contracts.DTOs.DatabaseBackup;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>
/// النسخ الاحتياطي في مواعيد محددة. البرنامج ينفّذها بنفسه ما دام يعمل، ولا يحتاج إلى SQL Server Agent.
/// المواعيد محفوظة في مجلد النسخ لا في القاعدة، فلا تتغير عند استعادة نسخة.
/// </summary>
public interface IBackupScheduleService
{
    Task<IReadOnlyList<BackupScheduleResponse>> GetListAsync(CancellationToken ct = default);
    Task<Guid> CreateAsync(BackupScheduleRequest request, CancellationToken ct = default);
    Task UpdateAsync(Guid id, BackupScheduleRequest request, CancellationToken ct = default);

    /// <summary>النسخ التي أُخذت تبقى.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);

    /// <summary>ينفّذ الموعد الآن، ولو كان متوقفاً. موعده القادم لا يتغير.</summary>
    Task<BackupInfo> RunAsync(Guid id, CancellationToken ct = default);
}
