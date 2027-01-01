using System.Globalization;
using AlMamoun.Contracts.DTOs.Import;

namespace AlMamoun.Application.Import;

/// <summary>أسطر الملف بأعمدتها المسماة. العمود الذي لم يُختر قيمته null، والخلية الفارغة نص فارغ أو صفر.</summary>
internal sealed class ImportTable
{
    private static readonly string[] Cultures = ["en", "ar", "tr"];
    private static readonly string[] DateFormats = ["d-M-yyyy", "yyyy-M-d"];
    private readonly Dictionary<ImportColumn, int> _index;

    private ImportTable(List<ImportLine> lines, Dictionary<ImportColumn, int> index) => (Lines, _index) = (lines, index);

    public List<ImportLine> Lines { get; }

    /// <summary>الأسطر التي تبدأ بعلامة في أول الملف، مثل حسابات الزبائن ومجموعات المواد. لا تُحسب في رقم أول سطر.</summary>
    public IReadOnlyList<string[]> Heads { get; private init; } = [];

    public static async Task<ImportTable> ReadAsync(Stream file, ImportRequest request, ImportKind kind, string? headMark, CancellationToken ct)
    {
        var separator = request.Separator is null or "" ? '\t'
            : request.Separator.Length == 1 ? request.Separator[0] : throw new DomainException("ImportSeparator", Messages.ImportSeparatorInvalid);
        if (request.StartLine < 1)
            throw new DomainException("ImportStartLine", Messages.ImportStartLineInvalid);
        var index = new Dictionary<ImportColumn, int>();
        var allowed = ImportColumns.Of(kind);
        var columns = request.Columns ?? [];
        for (var i = 0; i < columns.Count; i++)
        {
            var column = columns[i];
            if (column == ImportColumn.None)
                continue;
            if (allowed.All(c => c.Column != column))
                throw new DomainException("ImportColumn", Messages.ImportColumnNotAllowed, column.ToText());
            if (!index.TryAdd(column, i))
                throw new DomainException("ImportColumn", Messages.ImportColumnRepeated, column.ToText());
        }
        foreach (var column in allowed.Where(c => c is { IsRequired: true, Group: null } && !index.ContainsKey(c.Column)))
            throw new DomainException("ImportColumn", Messages.ImportColumnRequired, column.Name);
        foreach (var group in allowed.Where(c => c.Group is not null).GroupBy(c => c.Group))
        {
            var chosen = group.Count(c => index.ContainsKey(c.Column));
            if (chosen == 0 && group.First().IsRequired)
                throw new DomainException("ImportColumn", Messages.ImportColumnRequired, string.Join(" / ", group.Select(c => c.Name)));
            if (chosen > 1 && kind == ImportKind.Bills)
                throw new DomainException("ImportColumn", Messages.ImportColumnsConflict, string.Join(" / ", group.Select(c => c.Name)));
        }

        var all = await ImportText.ReadAsync(file, separator, ct);
        var heads = headMark is null ? [] : all.TakeWhile(l => l.Cells[0].StartsWith(headMark, StringComparison.OrdinalIgnoreCase)).ToList();
        var skipped = heads.Count == 0 ? 0 : heads[^1].Number;
        return new ImportTable([.. all.Skip(heads.Count).Where(l => l.Number >= skipped + request.StartLine)], index)
        {
            // العلامة قد تكون وحدها في عمود أو ملتصقة بالرمز
            Heads = [.. heads.Select(h => h.Cells[0].Length == headMark!.Length ? h.Cells[1..] : [h.Cells[0][headMark.Length..].Trim(), .. h.Cells[1..]])]
        };
    }

    public bool Has(ImportColumn column) => _index.ContainsKey(column);

    public string? Text(ImportLine line, ImportColumn column) => _index.TryGetValue(column, out var i) ? CellOf(line, i) : null;

    public static string CellOf(ImportLine line, int index) => index >= 0 && index < line.Cells.Length ? line.Cells[index] : "";

    public decimal? Number(ImportLine line, ImportColumn column)
    {
        if (Text(line, column) is not { } text)
            return null;
        var digits = Digits(text).TrimEnd('%', ' ');
        return digits.Length == 0 ? 0
            : decimal.TryParse(digits, NumberStyles.Number | NumberStyles.AllowExponent, CultureInfo.InvariantCulture, out var number) ? number : throw Invalid(column, text);
    }

    public DateTime? Date(ImportLine line, ImportColumn column)
    {
        if (Text(line, column) is not { Length: > 0 } text)
            return null;
        return DateTime.TryParseExact(Digits(text).Split(' ')[0].Replace('/', '-').Replace('\\', '-'), DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? date : throw Invalid(column, text);
    }

    /// <summary>1 أو نعم أو اسم العمود نفسه.</summary>
    public bool? Flag(ImportLine line, ImportColumn column) => Text(line, column) is not { } text ? null
        : Digits(text) == "1" || text.Equals("true", StringComparison.OrdinalIgnoreCase)
            || Cultures.Any(c => Same(text, TextOf("Yes", c)) || Same(text, TextOf($"{nameof(ImportColumn)}_{column}", c)));

    /// <summary>قيمة من قائمة: برقمها أو باسمها بأي من اللغات الثلاث. غير المعروف null.</summary>
    public static T? Choice<T>(string text) where T : struct, Enum
    {
        if (text.Length == 0)
            return null;
        if (int.TryParse(Digits(text), out var number))
            return Enum.IsDefined((T)(object)number) ? (T)(object)number : null;
        foreach (var value in Enum.GetValues<T>())
            if (Same(text, value.ToString()) || Cultures.Any(c => Same(text, TextOf($"{typeof(T).Name}_{value}", c))))
                return value;
        return null;
    }

    public static DomainException Invalid(ImportColumn column, string text) => new("ImportValue", Messages.ImportValueInvalid, column.ToText(), text);

    private static bool Same(string a, string? b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

    private static string? TextOf(string key, string culture) => Messages.ResourceManager.GetString(key, CultureInfo.GetCultureInfo(culture));

    /// <summary>الأرقام العربية إلى 0-9.</summary>
    private static string Digits(string text) => string.Concat(text.Trim().Select(c => c switch
    {
        >= '\u0660' and <= '\u0669' => (char)(c - '\u0660' + '0'),
        '\u066B' => '.',
        '\u066C' => ',',
        _ => c
    }));
}
