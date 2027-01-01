using System.Globalization;
using System.IO.Compression;
using System.Xml;
using System.Xml.Linq;

namespace AlMamoun.Application.Exchange;

/// <summary>قراءة الملف وكتابته: القيم كما يكتبها البرنامج الأصلي.</summary>
internal static class XmlText
{
    public const string Version = "3.1";
    private const long MaxSize = 1L << 30;
    private static readonly string[] DateFormats = ["d-M-yyyy", "yyyy-M-d"];

    public static async Task<XElement> LoadAsync(Stream file, CancellationToken ct)
    {
        using var memory = new MemoryStream();
        await file.CopyToAsync(memory, ct);
        memory.Position = 0;
        try
        {
            if (memory.Length > 3 && memory.GetBuffer() is [(byte)'P', (byte)'K', ..])
            {
                using var zip = new ZipArchive(memory, ZipArchiveMode.Read);
                var entry = zip.Entries.FirstOrDefault(e => e.Name.EndsWith(".xml", StringComparison.OrdinalIgnoreCase));
                if (entry is null || entry.Length > MaxSize)
                    throw new DomainException("XmlFile", Messages.XmlFileInvalid);
                await using var content = entry.Open();
                return await ReadAsync(content, ct);
            }
            return await ReadAsync(memory, ct);
        }
        catch (Exception e) when (e is XmlException or InvalidDataException)
        {
            throw new DomainException("XmlFile", Messages.XmlFileInvalid);
        }
    }

    private static async Task<XElement> ReadAsync(Stream content, CancellationToken ct)
    {
        // لا كيانات خارجية: الملف يأتي من المستخدم
        using var reader = XmlReader.Create(content, new XmlReaderSettings { Async = true, DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, CheckCharacters = false });
        var root = (await XDocument.LoadAsync(reader, LoadOptions.None, ct)).Root!;
        var export = root.Name.LocalName == "MainExp" ? root.Element("Export") : null;
        if (export?.Element("ExportVersion")?.Element("V") is null)
            throw new DomainException("XmlFile", Messages.XmlFileInvalid);
        return export;
    }

    public static async Task<Stream> SaveAsync(XElement export, string xmlName, bool zip, CancellationToken ct)
    {
        var result = new MemoryStream();
        if (!zip)
            await WriteAsync(result);
        else
            using (var archive = new ZipArchive(result, ZipArchiveMode.Create, leaveOpen: true))
            {
                await using var entry = archive.CreateEntry(xmlName).Open();
                await WriteAsync(entry);
            }
        result.Position = 0;
        return result;

        async Task WriteAsync(Stream target)
        {
            // بلا إعلان ولا BOM، كالأصل. والأحرف التي لا يقبلها XML داخل البيان تُحذف
            await using var writer = XmlWriter.Create(target, new XmlWriterSettings
            {
                Async = true, OmitXmlDeclaration = true, Encoding = new System.Text.UTF8Encoding(false), Indent = true, IndentChars = "", NewLineChars = "\r\n"
            });
            await new XElement("MainExp", export).WriteToAsync(writer, ct);
        }
    }

    // ── الكتابة ──────────────────────────────────────────────────────────────

    public static XElement Of(string name, object? value) => new(name, value switch
    {
        null => "",
        Guid id => id.ToString(),
        DateTime date => date.ToString("d-M-yyyy", CultureInfo.InvariantCulture),
        // في الأصل صح تُكتب -1
        bool flag => flag ? "-1" : "0",
        decimal number => Number(number),
        Enum e => Convert.ToInt32(e).ToString(CultureInfo.InvariantCulture),
        string text => string.Concat(text.Where(XmlConvert.IsXmlChar)),
        _ => Convert.ToString(value, CultureInfo.InvariantCulture)
    });

    public static XElement Of(string name, params decimal[] numbers) => new(name, string.Join(',', numbers.Select(Number)));

    private static string Number(decimal number) => number.ToString("0.####################", CultureInfo.InvariantCulture);

    // ── القراءة ──────────────────────────────────────────────────────────────

    public static string Text(this XElement e, string name) => e.Element(name)?.Value.Trim() ?? "";

    /// <summary>null إذا لم يكن العنصر في الملف، فلا يُعدَّل به الموجود.</summary>
    public static string? TextOrNull(this XElement e, string name) => e.Element(name)?.Value.Trim();

    public static Guid Id(this XElement e, string name) => Guid.TryParse(e.Text(name), out var id) ? id : Guid.Empty;

    public static decimal Number(this XElement e, string name) => ToNumber(e.Text(name));

    public static decimal? NumberOrNull(this XElement e, string name) => e.Element(name) is null ? null : e.Number(name);

    public static int Int(this XElement e, string name) => (int)Math.Clamp(e.Number(name), int.MinValue, int.MaxValue);

    public static bool Flag(this XElement e, string name) => e.Number(name) != 0;

    public static decimal[] Numbers(this XElement e, string name) => [.. e.Text(name).Split(',').Select(ToNumber)];

    public static DateTime Date(this XElement e, string name) => ToDate(e.Text(name)) ?? Entity.NoDate;

    public static DateTime? ToDate(string text) =>
        DateTime.TryParseExact(text.Trim(), DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) && date > Entity.NoDate ? date : null;

    // الأصل يكتب الرقم العشري بعشرات الخانات، وقد يكتبه بصيغة علمية لا يتسع لها decimal
    private static decimal ToNumber(string text) =>
        decimal.TryParse(text, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var exact) && Math.Abs(exact) <= 1e15m ? exact :
        !double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) || Math.Abs(number) is < 1e-12 or > 1e15 || double.IsNaN(number) ? 0 : (decimal)number;
}
