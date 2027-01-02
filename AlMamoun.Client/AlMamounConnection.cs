using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.Security;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AlMamoun.Client;

/// <summary>
/// اتصال مستخدم واحد بالسيرفر. الجلسة cookie يبقى في الذاكرة، فلكل مستخدم اتصال خاص به.
/// الواجهات كلها تعمل عليه. انظر AddAlMamounClient.
/// </summary>
public sealed class AlMamounConnection : IDisposable
{
    private const string SessionCookie = "AlMamoun.Auth";
    private const string DatabaseHeader = "X-Database";

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter(), new WallClock() } };

    private readonly CookieContainer _cookies = new();
    private readonly AsyncLocal<string?> _database = new();
    private readonly HttpClient _http;
    private readonly string? _fingerprint;

    public AlMamounConnection(ClientOptions options)
    {
        // السيرفر يرفض http من الشبكة، لكن كلمة المرور تكون قد مرّت مكشوفة
        if (options.Address.Scheme != Uri.UriSchemeHttps && !(options.Address.Scheme == Uri.UriSchemeHttp && options.Address.IsLoopback))
            throw new ApiException("HttpsRequired", Messages.HttpsRequired);
        _fingerprint = options.CertificateFingerprint is { Length: > 0 } text ? string.Concat(text.Where(char.IsAsciiHexDigit)) : null;
        _http = new HttpClient(new SocketsHttpHandler
        {
            CookieContainer = _cookies, AllowAutoRedirect = false, ConnectTimeout = TimeSpan.FromSeconds(15),
            SslOptions = new SslClientAuthenticationOptions { RemoteCertificateValidationCallback = (_, certificate, _, errors) => IsTrusted(certificate, errors) }
        }) { BaseAddress = new Uri(options.Address.GetLeftPart(UriPartial.Path).TrimEnd('/') + "/"), Timeout = options.Timeout };
    }

    /// <summary>انتهت الجلسة أو لم تبدأ. يُستدعى قبل رمي الخطأ، لتعود الواجهة إلى شاشة الدخول.</summary>
    public event Action? LoginRequired;

    /// <summary>كل ما يُقرأ حتى التخلص من الناتج يأتي من ملف مرتبط أو قاعدة دمج، وما يكتب يُرفض. في الطريقة نفسها وما تستدعيه وحدهما.</summary>
    public IDisposable ReadFrom(string databaseName)
    {
        var previous = _database.Value;
        _database.Value = databaseName;
        return new Undo(() => _database.Value = previous);
    }

    /// <summary>الجلسة إذا اختار المستخدم البقاء مسجّلاً، وnull إذا لم يختر. من يملكها يدخل باسمه، فلا تُحفظ إلا مشفّرة.</summary>
    public string? SaveSession() => _cookies.GetCookies(_http.BaseAddress!)[SessionCookie] is { } cookie && cookie.Expires > DateTime.Now ? cookie.Value : null;

    /// <summary>جلسة حُفظت في تشغيل سابق. يُعرف هل ما زالت صالحة من IAuthService.GetSessionAsync.</summary>
    public void RestoreSession(string session) =>
        _cookies.Add(_http.BaseAddress!, new Cookie(SessionCookie, session, "/") { HttpOnly = true, Secure = _http.BaseAddress!.Scheme == Uri.UriSchemeHttps });

    public void Dispose() => _http.Dispose();

    // ── الطلبات ──────────────────────────────────────────────────────────────

    internal Task<T> GetAsync<T>(string url, CancellationToken ct) => SendAsync<T>(HttpMethod.Get, url, null, ct);

    internal Task<T> PostAsync<T>(string url, CancellationToken ct, object? body = null) => SendAsync<T>(HttpMethod.Post, url, ToContent(body), ct);

    internal Task<T> PutAsync<T>(string url, CancellationToken ct, object? body = null) => SendAsync<T>(HttpMethod.Put, url, ToContent(body), ct);

    internal Task<T> DeleteAsync<T>(string url, CancellationToken ct, object? body = null) => SendAsync<T>(HttpMethod.Delete, url, ToContent(body), ct);

    internal Task GetAsync(string url, CancellationToken ct) => SendAsync(HttpMethod.Get, url, null, ct);

    internal Task PostAsync(string url, CancellationToken ct, object? body = null) => SendAsync(HttpMethod.Post, url, ToContent(body), ct);

    internal Task PutAsync(string url, CancellationToken ct, object? body = null) => SendAsync(HttpMethod.Put, url, ToContent(body), ct);

    internal Task DeleteAsync(string url, CancellationToken ct, object? body = null) => SendAsync(HttpMethod.Delete, url, ToContent(body), ct);

    /// <summary>ملف، ومعه حقول الطلب في النموذج نفسه. الـ stream يبقى لمن فتحه.</summary>
    internal Task<T> UploadAsync<T>(HttpMethod method, string url, CancellationToken ct, Stream file, string fileName = "file", object? request = null)
    {
        var form = new MultipartFormDataContent();
        foreach (var (name, text) in Query.Values("", request))
            form.Add(new StringContent(text), name);
        var content = new StreamContent(file);
        content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        form.Add(content, "file", fileName);
        return SendAsync<T>(method, url, form, ct);
    }

    /// <summary>ملف من السيرفر، يُقرأ وهو يصل. على من طلبه أن يتخلص من الـ stream.</summary>
    internal async Task<(string FileName, Stream Content)> DownloadAsync(HttpMethod method, string url, CancellationToken ct, object? body = null)
    {
        var response = await AnswerAsync(method, url, ToContent(body), ct).ConfigureAwait(false);
        var name = response.Content.Headers.ContentDisposition is { } file ? file.FileNameStar ?? file.FileName?.Trim('"') : null;
        return (name ?? "", await response.Content.ReadAsStreamAsync(ct).ConfigureAwait(false));
    }

    private static JsonContent? ToContent(object? body) => body is null ? null : JsonContent.Create(body, body.GetType(), options: Json);

    private async Task SendAsync(HttpMethod method, string url, HttpContent? content, CancellationToken ct)
    {
        using var response = await AnswerAsync(method, url, content, ct).ConfigureAwait(false);
    }

    private async Task<T> SendAsync<T>(HttpMethod method, string url, HttpContent? content, CancellationToken ct)
    {
        using var response = await AnswerAsync(method, url, content, ct).ConfigureAwait(false);
        // الناتج الفارغ يصل دون محتوى
        if (response.StatusCode == HttpStatusCode.NoContent)
            return default!;
        try
        {
            return (await response.Content.ReadFromJsonAsync<T>(Json, ct).ConfigureAwait(false))!;
        }
        catch (Exception exception) when (exception is JsonException or NotSupportedException)
        {
            throw Unexpected(response, exception);
        }
        catch (Exception exception) when (exception is HttpRequestException or IOException)
        {
            throw new ApiException("ConnectionLost", Messages.ServerConnectionLost, inner: exception);
        }
    }

    /// <summary>رد ناجح، أو ApiException.</summary>
    private async Task<HttpResponseMessage> AnswerAsync(HttpMethod method, string url, HttpContent? content, CancellationToken ct)
    {
        // لا يُتخلص من الطلب، لأن ذلك يغلق الملف المرفوع وهو لمن فتحه
        var request = new HttpRequestMessage(method, url) { Content = content };
        request.Headers.AcceptLanguage.TryParseAdd(CultureInfo.CurrentUICulture.Name);
        if (_database.Value is { Length: > 0 } database)
            request.Headers.Add(DatabaseHeader, Uri.EscapeDataString(database));

        HttpResponseMessage response;
        try
        {
            response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);
        }
        catch (OperationCanceledException exception) when (!ct.IsCancellationRequested)
        {
            // مهلة الاتصال تأتي وحدها، ومهلة الرد تحمل سببها
            throw exception.InnerException is TimeoutException { InnerException: null } ? Unreachable(exception) : new ApiException("Timeout", Messages.ServerTimeout, inner: exception);
        }
        catch (HttpRequestException exception)
        {
            throw exception.HttpRequestError switch
            {
                HttpRequestError.SecureConnectionError => new ApiException("ServerNotTrusted", string.Format(Messages.ServerNotTrusted, _http.BaseAddress!.Authority), inner: exception),
                HttpRequestError.ConnectionError or HttpRequestError.NameResolutionError => Unreachable(exception),
                _ => new ApiException("ConnectionLost", Messages.ServerConnectionLost, inner: exception)
            };
        }
        if (response.IsSuccessStatusCode)
            return response;
        using (response)
            throw await ErrorOfAsync(response, ct).ConfigureAwait(false);
    }

    private async Task<ApiException> ErrorOfAsync(HttpResponseMessage response, CancellationToken ct)
    {
        ApiError? error = null;
        try
        {
            error = await response.Content.ReadFromJsonAsync<ApiError>(Json, ct).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is JsonException or NotSupportedException or HttpRequestException or IOException)
        {
            // ليس من الـ API: عنوان خاطئ، أو برنامج آخر على المنفذ نفسه
        }
        if (error?.Code is null)
            return Unexpected(response);
        if (error.Code == "LoginRequired")
            LoginRequired?.Invoke();
        return new ApiException(error.Code, error.Message, response.StatusCode, error.Errors);
    }

    private static ApiException Unexpected(HttpResponseMessage response, Exception? inner = null) =>
        new("UnexpectedAnswer", string.Format(Messages.ServerAnswerInvalid, (int)response.StatusCode), response.StatusCode, inner: inner);

    private ApiException Unreachable(Exception inner) => new("ServerUnreachable", string.Format(Messages.ServerUnreachable, _http.BaseAddress!.Authority), inner: inner);

    private bool IsTrusted(X509Certificate? certificate, SslPolicyErrors errors) =>
        errors == SslPolicyErrors.None
        || (_fingerprint is not null && certificate is not null && string.Equals(certificate.GetCertHashString(HashAlgorithmName.SHA256), _fingerprint, StringComparison.OrdinalIgnoreCase));

    private sealed class Undo(Action action) : IDisposable
    {
        public void Dispose() => action();
    }
}
