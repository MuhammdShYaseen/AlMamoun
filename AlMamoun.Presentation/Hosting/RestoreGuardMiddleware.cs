using AlMamoun.Application.DatabaseBackup;
using AlMamoun.Domain.Resources;

namespace AlMamoun.Presentation.Hosting;

/// <summary>يرفض كل الطلبات أثناء استعادة نسخة احتياطية، لأن القاعدة تُستبدل.</summary>
public sealed class RestoreGuardMiddleware(RequestDelegate next, IBackupService backups)
{
    public Task InvokeAsync(HttpContext context) => backups.IsRestoring
        ? context.WriteErrorAsync(StatusCodes.Status503ServiceUnavailable, new ApiError("Restoring", Messages.RestoreInProgress))
        : next(context);
}
