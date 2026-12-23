using AlMamoun.Contracts.Common;

namespace AlMamoun.Presentation.Hosting;

internal static class ApiErrorExtensions
{
    public static Task WriteErrorAsync(this HttpContext context, int status, ApiError error)
    {
        context.Response.StatusCode = status;
        return context.Response.WriteAsJsonAsync(error);
    }
}
