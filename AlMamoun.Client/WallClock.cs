using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AlMamoun.Client;

/// <summary>
/// التاريخ يُرسل ويُقرأ كما هو دون منطقة زمنية: تاريخ الفاتورة هو ما كتبه المستخدم. ‏DateTime.Today تحمل منطقة الجهاز، فلو أُرسلت معه لتغيّر اليوم على سيرفر في منطقة أخرى.
/// </summary>
internal sealed class WallClock : JsonConverter<DateTime>
{
    private const string Format = "yyyy-MM-ddTHH:mm:ss.FFFFFFF";

    public static string ToText(DateTime value) => value.ToString(Format, CultureInfo.InvariantCulture);

    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        reader.TryGetDateTimeOffset(out var value) ? value.DateTime : reader.GetDateTime();

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options) => writer.WriteStringValue(ToText(value));
}
