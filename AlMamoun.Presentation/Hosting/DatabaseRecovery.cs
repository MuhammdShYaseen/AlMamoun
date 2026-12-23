using AlMamoun.Application.DatabaseBackup;

namespace AlMamoun.Presentation.Hosting;

/// <summary>
/// عند التشغيل يكمل تجهيز القاعدة إذا انقطع نسخ احتياطي سابق. إذا لم يتوفر السيرفر يعمل الـ API رغم ذلك ويسجل تحذيراً.
/// </summary>
public sealed class DatabaseRecovery(IDatabaseMaintenance maintenance, ILogger<DatabaseRecovery> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            await maintenance.RecoverAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Could not check the database at startup");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
