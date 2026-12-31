using System.Text.Json;
using AlMamoun.Application.DatabaseBackup;
using AlMamoun.Contracts.DTOs.DatabaseBackup;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Domain.Common;
using AlMamoun.Domain.Settings;
using AlMamoun.Kernel.Enums;
using AlMamoun.Kernel.Resources;
using Microsoft.Extensions.Logging;

namespace AlMamoun.Infrastructure.DatabaseBackup;

/// <summary>مواعيد النسخ في ملف JSON داخل مجلد النسخ. المصدر: RepAddBackupJob و RepDeleteBackupJob و RepDoBackupJob و repDeleteExtraJobBackup. singleton.</summary>
/// <param name="folder">مجلد نسخ القاعدة الحالية.</param>
public sealed class BackupScheduleService(IBackupService backups, string folder, ILogger<BackupScheduleService> logger) : IBackupScheduleService, IBackupScheduler
{
    private const string FileName = "schedules.json";
    private static readonly TimeSpan RetryAfter = TimeSpan.FromHours(1);
    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true };

    /// <param name="HandledUntil">ما قبل هذه اللحظة من المواعيد نُفّذ أو سبق إنشاء الموعد.</param>
    /// <param name="FailedAt">آخر محاولة فاشلة، أو null إذا نجحت آخر محاولة.</param>
    /// <param name="Files">نسخ هذا الموعد، الأقدم أولاً. لا يُحذف آلياً إلا ما فيها.</param>
    private sealed record Schedule(
        Guid Id, string Name, BackupTimetable Timetable, int KeepCount, bool IsActive, DateTime HandledUntil, DateTime? LastRun, DateTime? FailedAt, string? LastError,
        IReadOnlyList<string> Files);

    private readonly SemaphoreSlim _file = new(1, 1);

    private string StorePath => Path.Combine(folder, FileName);

    // ── المواعيد ─────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<BackupScheduleResponse>> GetListAsync(CancellationToken ct = default) =>
        [.. (await UseAsync(all => all.ToList(), save: false, ct)).OrderBy(s => s.Name, StringComparer.CurrentCulture).Select(s => new BackupScheduleResponse(
            s.Id, s.Name, s.Timetable.Period, s.Timetable.Time, s.Timetable.WeekDays, s.Timetable.Period == BackupPeriod.Monthly ? s.Timetable.MonthDay : null,
            s.Timetable.EveryHours, s.Timetable.Start, s.KeepCount, s.IsActive, s.IsActive ? DueAt(s) : null, s.LastRun, s.LastError,
            [.. s.Files.Where(f => File.Exists(Path.Combine(folder, f))).Reverse()]))];

    public Task<Guid> CreateAsync(BackupScheduleRequest request, CancellationToken ct = default)
    {
        var (name, timetable) = Read(request);
        return UseAsync(all =>
        {
            var schedule = new Schedule(Guid.NewGuid(), name, timetable, request.KeepCount, request.IsActive, DateTime.Now, null, null, null, []);
            all.Add(schedule);
            return schedule.Id;
        }, save: true, ct);
    }

    public Task UpdateAsync(Guid id, BackupScheduleRequest request, CancellationToken ct = default)
    {
        var (name, timetable) = Read(request);
        // المواعيد التي سبقت التعديل لا تُنفّذ بأثر رجعي
        return ChangeAsync(id, s => s with
        {
            Name = name, Timetable = timetable, KeepCount = request.KeepCount, IsActive = request.IsActive, HandledUntil = DateTime.Now, FailedAt = null, LastError = null
        }, ct, required: true);
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        UseAsync(all => all.RemoveAll(s => s.Id == id) > 0 ? true : throw NotFound(), save: true, ct);

    private static (string Name, BackupTimetable Timetable) Read(BackupScheduleRequest r)
    {
        if (string.IsNullOrWhiteSpace(r.Name))
            throw new DomainException("Required", Messages.BackupScheduleNameRequired);
        if (r.KeepCount < 0)
            throw new DomainException("BackupSchedule", Messages.BackupScheduleKeep);
        var timetable = new BackupTimetable(r.Period, r.Time, [.. (r.WeekDays ?? []).Distinct().Order()], r.MonthDay ?? (r.Period == BackupPeriod.Monthly ? 0 : 1),
            r.EveryHours, (r.StartDate ?? DateTime.Today).Date);
        timetable.EnsureValid();
        return (r.Name.Trim(), timetable);
    }

    // ── التنفيذ ──────────────────────────────────────────────────────────────

    public async Task<BackupInfo> RunAsync(Guid id, CancellationToken ct = default)
    {
        var schedule = (await UseAsync(all => all.ToList(), save: false, ct)).Find(s => s.Id == id) ?? throw NotFound();
        return await BackupAsync(schedule, schedule.HandledUntil, ct);
    }

    public async Task RunDueAsync(DateTime now, CancellationToken ct = default)
    {
        foreach (var schedule in (await UseAsync(all => all.ToList(), save: false, ct)).Where(s => s.IsActive && DueAt(s) <= now))
            try
            {
                await BackupAsync(schedule, now, ct);
            }
            catch (DomainException e) when (e.Code == "Busy")
            {
                // نسخ أو استعادة تعمل الآن: يبقى الموعد مستحقاً للمرة القادمة
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                logger.LogError(e, "Scheduled backup {Name} failed", schedule.Name);
                await ChangeAsync(schedule.Id, s => s with { FailedAt = now, LastError = e.Message }, ct);
            }
    }

    /// <summary>الموعد القادم، أو وقت إعادة المحاولة بعد الفشل.</summary>
    private static DateTime DueAt(Schedule s) => s.FailedAt is { } failed ? failed + RetryAfter : s.Timetable.NextAfter(s.HandledUntil);

    private async Task<BackupInfo> BackupAsync(Schedule schedule, DateTime handledUntil, CancellationToken ct)
    {
        var backup = await backups.CreateAsync(new BackupRequest { Notes = schedule.Name }, ct);
        logger.LogInformation("Scheduled backup {Name} created {File}", schedule.Name, backup.FileName);
        // النسخة أُخذت: تُسجّل ولو أُلغي الطلب
        await ChangeAsync(schedule.Id, s =>
        {
            var files = s.Files.Where(f => File.Exists(Path.Combine(folder, f))).Append(backup.FileName).ToList();
            var extra = s.KeepCount > 0 && backup.CanRestore ? files.SkipLast(s.KeepCount).ToList() : [];
            return s with { HandledUntil = handledUntil, LastRun = backup.Date, FailedAt = null, LastError = null, Files = [.. files.Where(f => !extra.Contains(f) || !TryDelete(f))] };
        }, CancellationToken.None);
        return backup;
    }

    /// <summary>الملف الذي يُنزّل الآن لا يُحذف، ويُجرّب مع النسخة القادمة.</summary>
    private bool TryDelete(string fileName)
    {
        try
        {
            File.Delete(Path.Combine(folder, Path.GetFileName(fileName)));
            logger.LogInformation("Deleted old scheduled backup {File}", fileName);
            return true;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            logger.LogWarning(e, "Could not delete old scheduled backup {File}", fileName);
            return false;
        }
    }

    // ── الملف ────────────────────────────────────────────────────────────────

    private static DomainException NotFound() => new("NotFound", Messages.BackupScheduleNotFound);

    /// <summary>الموعد الذي حُذف أثناء تنفيذه يبقى محذوفاً.</summary>
    private Task ChangeAsync(Guid id, Func<Schedule, Schedule> change, CancellationToken ct, bool required = false) =>
        UseAsync(all =>
        {
            var index = all.FindIndex(s => s.Id == id);
            if (index >= 0)
                all[index] = change(all[index]);
            else if (required)
                throw NotFound();
            return true;
        }, save: true, ct);

    private async Task<T> UseAsync<T>(Func<List<Schedule>, T> use, bool save, CancellationToken ct)
    {
        await _file.WaitAsync(ct);
        try
        {
            var all = File.Exists(StorePath) ? JsonSerializer.Deserialize<List<Schedule>>(await File.ReadAllTextAsync(StorePath, ct), Json) ?? [] : [];
            var result = use(all);
            if (save)
            {
                Directory.CreateDirectory(folder);
                // إلى ملف جانبي ثم يحل محل القديم، فلا يبقى ملف ناقص إذا انقطعت الكتابة
                await File.WriteAllTextAsync(StorePath + ".tmp", JsonSerializer.Serialize(all, Json), ct);
                File.Move(StorePath + ".tmp", StorePath, overwrite: true);
            }
            return result;
        }
        catch (JsonException)
        {
            throw new DomainException("BackupSchedules", Messages.BackupSchedulesUnreadable, StorePath);
        }
        finally
        {
            _file.Release();
        }
    }
}
