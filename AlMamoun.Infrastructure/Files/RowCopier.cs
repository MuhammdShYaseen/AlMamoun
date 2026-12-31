using System.Data.Common;
using AlMamoun.Infrastructure.DatabaseBackup;
using static AlMamoun.Infrastructure.DatabaseBackup.DatabasePreparation;

namespace AlMamoun.Infrastructure.Files;

/// <summary>
/// ينسخ صفوفاً من قاعدة أخرى على السيرفر إلى القاعدة المفتوحة. البطاقة الموجودة هنا بمعرّف آخر ورمزها نفسه تحل محلها في كل عمود
/// يشير إليها: معرّفات GUID لا تتكرر، فلا حاجة إلى معرفة ما يشير إليه كل عمود. المصدر: prcMultiFilesUniGuid و prcUniFilesByCode،
/// لكنهما يعدّلان الملفات نفسها، وهنا تُقرأ فقط.
/// </summary>
internal sealed class RowCopier(DbConnection connection, string source)
{
    /// <summary>البطاقات، وما تُعرف به إذا اختلف معرّفها. المصدر: prcInsertUniFileCardsMoves.</summary>
    public static readonly (string Table, string Key)[] Cards =
    [
        ("br000", "Code"), ("my000", "Code"), ("co000", "Code"), ("ac000", "Code"), ("cu000", "CustomerName"),
        ("gr000", "Code"), ("mt000", "Code"), ("st000", "Code"), ("us000", "LoginName")
    ];

    private readonly string _source = $"{Quote(source)}.dbo.";
    private Dictionary<string, List<Column>> _here = [];
    private Dictionary<string, List<Column>> _there = [];
    private bool _hasMap;

    private sealed record Column(string Name, bool IsGuid, bool IsWritable, bool IsKey);

    /// <summary>الاسم الكامل لجدول في القاعدة الأخرى.</summary>
    public string Table(string name) => _source + Quote(name);

    public bool Exists(string table) => _here.ContainsKey(table) && _there.ContainsKey(table);

    /// <summary>#map: معرّف في القاعدة الأخرى، ومقابله هنا. #new: بطاقات القاعدة الأخرى التي ليست هنا.</summary>
    public async Task PrepareAsync(IReadOnlyDictionary<Guid, Guid> types, CancellationToken ct)
    {
        _here = await ColumnsAsync("");
        _there = await ColumnsAsync(Quote(source) + ".");
        await connection.ExecuteAsync("""
            IF OBJECT_ID('tempdb..#map') IS NOT NULL DROP TABLE #map;
            IF OBJECT_ID('tempdb..#new') IS NOT NULL DROP TABLE #new;
            CREATE TABLE #map (old uniqueidentifier PRIMARY KEY, new uniqueidentifier NOT NULL);
            CREATE TABLE #new (id uniqueidentifier PRIMARY KEY);
            """, ct);
        foreach (var (type, contra) in types)
            await connection.ExecuteAsync("INSERT INTO #map VALUES (@type, @contra);", ct, ("@type", type), ("@contra", contra));
        foreach (var (table, key) in Cards)
            await connection.ExecuteAsync($"""
                INSERT INTO #map SELECT s.[GUID], x.[GUID] FROM {Table(table)} s
                CROSS APPLY (SELECT TOP 1 t.[GUID] FROM [{table}] t WHERE t.[{key}] = s.[{key}] COLLATE DATABASE_DEFAULT ORDER BY t.[Number]) x
                WHERE s.[{key}] <> N'' AND NOT EXISTS (SELECT 1 FROM [{table}] t WHERE t.[GUID] = s.[GUID]);
                """, ct);
        // الرقم التسلسلي بطاقته مادته ورقمه
        await connection.ExecuteAsync($"""
            INSERT INTO #map SELECT s.[GUID], t.[GUID] FROM {Table("snc000")} s
            LEFT JOIN #map m ON m.old = s.[MatGUID]
            JOIN [snc000] t ON t.[MatGUID] = ISNULL(m.new, s.[MatGUID]) AND t.[SN] = s.[SN] COLLATE DATABASE_DEFAULT
            WHERE t.[GUID] <> s.[GUID] AND NOT EXISTS (SELECT 1 FROM [snc000] x WHERE x.[GUID] = s.[GUID]);
            """, ct);
        _hasMap = await connection.ScalarAsync<int>("SELECT COUNT(*) FROM #map", ct) > 0;

        async Task<Dictionary<string, List<Column>>> ColumnsAsync(string database) =>
            (await connection.RowsAsync($"""
                SELECT t.name AS [Table], c.name AS [Column], CAST(CASE WHEN c.system_type_id = 36 THEN 1 ELSE 0 END AS bit) AS IsGuid,
                    CAST(CASE WHEN c.is_identity = 1 OR c.is_computed = 1 OR c.system_type_id = 189 THEN 0 ELSE 1 END AS bit) AS IsWritable,
                    CAST(CASE WHEN x.column_id IS NULL THEN 0 ELSE 1 END AS bit) AS IsKey
                FROM {database}sys.tables t JOIN {database}sys.columns c ON c.object_id = t.object_id
                LEFT JOIN {database}sys.indexes i ON i.object_id = t.object_id AND i.is_primary_key = 1
                LEFT JOIN {database}sys.index_columns x ON x.object_id = t.object_id AND x.index_id = i.index_id AND x.column_id = c.column_id
                ORDER BY t.name, c.column_id
                """, ct)).GroupBy(r => (string)r["Table"]!, StringComparer.OrdinalIgnoreCase).ToDictionary(g => g.Key,
                g => g.Select(r => new Column((string)r["Column"]!, (bool)r["IsGuid"]!, (bool)r["IsWritable"]!, (bool)r["IsKey"]!)).ToList(), StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>كل بطاقات الجدول التي ليست هنا، لا بمعرّفها ولا برمزها، تدخل في #new.</summary>
    public string MissingCards(string table) =>
        $"{Table(table)} s WHERE NOT EXISTS (SELECT 1 FROM [{table}] t WHERE t.[GUID] = s.[GUID]) AND NOT EXISTS (SELECT 1 FROM #map m WHERE m.old = s.[GUID])";

    /// <summary>ينسخ صفوف جدول ليس مفتاحها هنا.</summary>
    /// <param name="where">شرط على الصف s في القاعدة الأخرى.</param>
    /// <param name="key">ما يميز الصف، إذا لم يكن المفتاح الأساسي.</param>
    /// <param name="skip">أعمدة تأخذ قيمتها الافتراضية.</param>
    /// <param name="replaced">أعمدة تأخذ هذه القيمة بدل قيمتها هناك.</param>
    public Task<int> CopyAsync(string table, CancellationToken ct, string? where = null, string[]? key = null, string[]? skip = null,
        IReadOnlyDictionary<string, string>? replaced = null)
    {
        var there = _there[table].Select(c => c.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var columns = _here[table].Where(c => c.IsWritable && there.Contains(c.Name) && skip?.Contains(c.Name, StringComparer.OrdinalIgnoreCase) != true).ToList();
        var joins = new List<string>();
        var values = columns.ToDictionary(c => c.Name, c =>
        {
            if (!c.IsGuid || !_hasMap)
                return "s." + Quote(c.Name);
            joins.Add($"LEFT JOIN #map m{joins.Count} ON m{joins.Count}.old = s.{Quote(c.Name)}");
            return $"ISNULL(m{joins.Count - 1}.new, s.{Quote(c.Name)})";
        }, StringComparer.OrdinalIgnoreCase);

        foreach (var (column, value) in replaced ?? new Dictionary<string, string>())
            values[column] = value;

        // بعض الجداول مفتاحها رقم متتالٍ لا معنى له، فيتكرر بين الملفات
        var isNumbered = _here[table].Where(c => c.IsKey).ToList() is [{ IsGuid: false } only] && key is null;
        if (isNumbered)
        {
            var id = Quote(_here[table].First(c => c.IsKey).Name);
            values[_here[table].First(c => c.IsKey).Name] = $"(SELECT ISNULL(MAX({id}), 0) FROM [{table}]) + ROW_NUMBER() OVER (ORDER BY s.{id})";
        }
        key ??= [.. _here[table].Where(c => isNumbered ? c.IsGuid : c.IsKey).Select(c => c.Name)];
        var same = string.Join(" AND ", key.Select(k => $"t.{Quote(k)} = {values[k]}"));
        return connection.ExecuteAsync($"""
            INSERT INTO [{table}] ({string.Join(", ", columns.Select(c => Quote(c.Name)))})
            SELECT {string.Join(", ", columns.Select(c => values[c.Name]))} FROM {Table(table)} s {string.Join(" ", joins)}
            WHERE NOT EXISTS (SELECT 1 FROM [{table}] t WHERE {same}){(where is null ? "" : $" AND ({where})")};
            """, ct);
    }

    /// <summary>أعمدة المعرّفات في جدول هنا.</summary>
    public IEnumerable<string> GuidColumns(string table) => _here[table].Where(c => c.IsGuid && !c.IsKey).Select(c => c.Name);
}
