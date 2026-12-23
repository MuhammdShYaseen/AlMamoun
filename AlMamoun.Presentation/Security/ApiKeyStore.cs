using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace AlMamoun.Presentation.Security;

/// <summary>مفتاح دخول.</summary>
/// <param name="UserId">المستخدم في us000 الذي تُسجّل العمليات باسمه، أو Guid.Empty.</param>
/// <param name="ReadOnly">true: يقرأ فقط ولا يغيّر شيئاً.</param>
public sealed record ApiKey(string Name, string Key, Guid UserId = default, bool ReadOnly = false);

/// <summary>
/// مفاتيح الدخول، في ملف خارج مجلد المشروع حتى لا تصل إلى Git. يُنشأ الملف وفيه مفتاح كامل الصلاحية عند أول تشغيل.
/// لإضافة مفتاح عدّل الملف ثم أعد تشغيل البرنامج.
/// </summary>
public sealed class ApiKeyStore
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true };
    private readonly List<ApiKey> _keys;

    public ApiKeyStore(IConfiguration configuration, ILogger<ApiKeyStore> logger)
    {
        var path = configuration["Api:KeysFile"] is { Length: > 0 } configured
            ? configured
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AlMamoun", "api-keys.json");

        if (!File.Exists(path))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            var key = new ApiKey("admin", Convert.ToHexStringLower(RandomNumberGenerator.GetBytes(32)));
            File.WriteAllText(path, JsonSerializer.Serialize(new[] { key }, Json));
        }
        logger.LogInformation("API keys file: {Path}", path);
        _keys = JsonSerializer.Deserialize<List<ApiKey>>(File.ReadAllText(path), Json) ?? [];
    }

    public ApiKey? Find(string value)
    {
        // مقارنة بزمن ثابت، حتى لا يُستنتج المفتاح من سرعة الرد
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(value));
        return _keys.Find(k => k.Key.Length > 0
            && CryptographicOperations.FixedTimeEquals(SHA256.HashData(Encoding.UTF8.GetBytes(k.Key)), hash));
    }
}
