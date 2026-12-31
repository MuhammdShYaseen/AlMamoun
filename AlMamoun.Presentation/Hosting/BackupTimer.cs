using AlMamoun.Application.DatabaseBackup;

namespace AlMamoun.Presentation.Hosting;

/// <summary>ينفّذ مواعيد النسخ الاحتياطي ما دام الـ API يعمل. الموعد الذي فات وهو متوقف يُنفّذ عند تشغيله.</summary>
public sealed class BackupTimer(IBackupScheduler scheduler, ILogger<BackupTimer> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(30);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);
        try
        {
            do
                try
                {
                    await scheduler.RunDueAsync(DateTime.Now, stoppingToken);
                }
                catch (Exception exception) when (exception is not OperationCanceledException)
                {
                    logger.LogError(exception, "Could not run the backup schedules");
                }
            while (await timer.WaitForNextTickAsync(stoppingToken));
        }
        catch (OperationCanceledException)
        {
            // إيقاف البرنامج
        }
    }
}
