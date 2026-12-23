using System.Security.Claims;
using System.Text.Encodings.Web;
using AlMamoun.Domain.Resources;
using AlMamoun.Presentation.Hosting;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace AlMamoun.Presentation.Security;

/// <summary>يتعرف على صاحب الطلب من الترويسة X-Api-Key.</summary>
public sealed class ApiKeyHandler(
    ApiKeyStore keys, IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "ApiKey";
    public const string HeaderName = "X-Api-Key";
    public const string ReadOnlyClaim = "read-only";

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(HeaderName, out var value))
            return Task.FromResult(AuthenticateResult.NoResult());
        if (keys.Find(value.ToString()) is not { } key)
            return Task.FromResult(AuthenticateResult.Fail("Unknown key"));

        var identity = new ClaimsIdentity(SchemeName);
        identity.AddClaim(new Claim(ClaimTypes.Name, key.Name));
        identity.AddClaim(new Claim(ClaimTypes.NameIdentifier, key.UserId.ToString()));
        if (key.ReadOnly)
            identity.AddClaim(new Claim(ReadOnlyClaim, "true"));
        return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName)));
    }

    protected override Task HandleChallengeAsync(AuthenticationProperties properties) =>
        Context.WriteErrorAsync(StatusCodes.Status401Unauthorized, new ApiError("ApiKey", Messages.ApiKeyInvalid));

    protected override Task HandleForbiddenAsync(AuthenticationProperties properties) =>
        Context.WriteErrorAsync(StatusCodes.Status403Forbidden, new ApiError("ReadOnly", Messages.ApiKeyReadOnly));
}
