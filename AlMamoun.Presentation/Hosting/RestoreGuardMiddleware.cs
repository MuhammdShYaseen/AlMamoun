using AlMamoun.Application.DatabaseBackup;
using AlMamoun.Contracts.Common;
using AlMamoun.Kernel.Resources;

namespace AlMamoun.Presentation.Hosting;

/// <summary>يرفض كل الطلبات أثناء استعادة نسخة احتياطية، لأن القاعدة تُستبدل.</summary>
public sealed class RestoreGuardMiddleware(RequestDelegate next, IDatabaseMaintenance maintenance)
{
    public Task InvokeAsync(HttpContext context) => maintenance.IsRestoring
        ? context.WriteErrorAsync(StatusCodes.Status503ServiceUnavailable, new ApiError("Restoring", Messages.RestoreInProgress))
        : next(context);
}
