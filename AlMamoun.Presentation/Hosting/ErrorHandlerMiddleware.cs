using AlMamoun.Contracts.Common;
using AlMamoun.Domain.Common;
using AlMamoun.Kernel.Resources;

namespace AlMamoun.Presentation.Hosting;

/// <summary>يحوّل الأخطاء إلى رد موحد. خطأ الدومين يصل نصه إلى المستخدم، وغيره يُسجّل ويصل رقمه المرجعي فقط.</summary>
public sealed class ErrorHandlerMiddleware(RequestDelegate next, ILogger<ErrorHandlerMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // أغلق المستخدم الاتصال، فلا أحد ينتظر الرد
        }
        catch (Exception exception) when (!context.Response.HasStarted)
        {
            if (exception is DomainException domain)
            {
                var status = domain.Code switch
                {
                    "NotFound" => StatusCodes.Status404NotFound,
                    "Busy" => StatusCodes.Status409Conflict,
                    "LoginFailed" or "LoginLocked" or "LoginRequired" => StatusCodes.Status401Unauthorized,
                    "SetupLocal" or "Forbidden" => StatusCodes.Status403Forbidden,
                    _ => StatusCodes.Status400BadRequest
                };
                await context.WriteErrorAsync(status, new ApiError(domain.Code, domain.Message));
                return;
            }

            var reference = Guid.NewGuid().ToString("N")[..8];
            logger.LogError(exception, "Unhandled error {Reference} at {Method} {Path}", reference, context.Request.Method, context.Request.Path);
            await context.WriteErrorAsync(StatusCodes.Status500InternalServerError,
                new ApiError("Unexpected", string.Format(Messages.UnexpectedError, reference)));
        }
    }
}
