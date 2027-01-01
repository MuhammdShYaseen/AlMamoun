using System.Text;

namespace AlMamoun.Application.Import;

/// <param name="Number">رقم السطر في الملف، من 1.</param>
public sealed record ImportLine(int Number, string[] Cells);

/// <summary>قراءة ملف نصي أعمدته بينها فاصل.</summary>
internal static class ImportText
{
    private const int Arabic = 1256;

    /// <summary>أسطر الملف غير الفارغة.</summary>
    public static async Task<List<ImportLine>> ReadAsync(Stream file, char separator, CancellationToken ct)
    {
        using var memory = new MemoryStream();
        await file.CopyToAsync(memory, ct);
        var lines = Decode(memory.ToArray()).Split('\n');
        return [.. lines.Select((text, i) => (Text: text.TrimEnd('\r'), Number: i + 1)).Where(l => !string.IsNullOrWhiteSpace(l.Text))
            .Select(l => new ImportLine(l.Number, Split(l.Text, separator)))];
    }

    /// <summary>الترميز من علامة أول الملف. ودونها UTF-8 إذا كان النص صالحاً فيه، وإلا فالعربي القديم.</summary>
    private static string Decode(byte[] bytes)
    {
        foreach (Encoding encoding in new Encoding[] { new UTF32Encoding(false, true), new UTF32Encoding(true, true), Encoding.UTF8, Encoding.Unicode, Encoding.BigEndianUnicode })
            if (bytes.AsSpan().StartsWith(encoding.GetPreamble()))
                return encoding.GetString(bytes, encoding.GetPreamble().Length, bytes.Length - encoding.GetPreamble().Length);
        try
        {
            return new UTF8Encoding(false, throwOnInvalidBytes: true).GetString(bytes);
        }
        catch (DecoderFallbackException)
        {
            return CodePagesEncodingProvider.Instance.GetEncoding(Arabic)!.GetString(bytes);
        }
    }

    /// <summary>القيمة التي بين علامتي اقتباس قد تحتوي الفاصل، كما يكتبها Excel. والعلامة داخل الاسم تبقى كما هي.</summary>
    internal static string[] Split(string line, char separator)
    {
        var cells = new List<string>();
        for (var start = 0; start <= line.Length;)
        {
            if (start < line.Length && line[start] == '"' && ClosingQuote(line, start, separator) is var end && end > 0)
            {
                cells.Add(Clean(line[(start + 1)..end].Replace("\"\"", "\"")));
                start = end + 2;
                continue;
            }
            var next = line.IndexOf(separator, start);
            if (next < 0)
                next = line.Length;
            cells.Add(Clean(line[start..next]));
            start = next + 1;
        }
        return [.. cells];
    }

    private static int ClosingQuote(string line, int start, char separator)
    {
        for (var i = start + 1; i < line.Length; i++)
            if (line[i] == '"')
                if (i + 1 < line.Length && line[i + 1] == '"')
                    i++;
                else
                    return i + 1 == line.Length || line[i + 1] == separator ? i : -1;
        return -1;
    }

    /// <summary>دون فراغات في الطرفين ولا فراغات متكررة.</summary>
    private static string Clean(string text) => string.Join(' ', text.Split([' ', '\t', '\u00A0'], StringSplitOptions.RemoveEmptyEntries));
}
