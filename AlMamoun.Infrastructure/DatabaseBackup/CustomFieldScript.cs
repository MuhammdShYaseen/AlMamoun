using System.Data.Common;
using AlMamoun.Kernel.Rules;
using static AlMamoun.Infrastructure.CustomFields.CustomFieldSql;

namespace AlMamoun.Infrastructure.DatabaseBackup;

/// <summary>
/// جداول قيم الحقول الإضافية في ملف نقل البيانات. ليست من جداول الدومين، وقد لا تكون في القاعدة الهدف أو تكون بأعمدة أخرى،
/// فيحذفها الملف ثم ينشئها كما هي هنا.
/// </summary>
internal static class CustomFieldScript
{
    /// <summary>يحذف من القاعدة الهدف جداول القيم والـ triggers التابعة لها. يعمل قبل حذف سجلات المجموعات.</summary>
    public const string DropAll = """
        DECLARE @sql nvarchar(max);
        SET @sql = N'';
        SELECT @sql = @sql + N'DROP TRIGGER [dbo].' + QUOTENAME(name) + N';'
        FROM (SELECT DISTINCT N'trg_CF' + [Orginal_Table] + N'_Delete' AS name FROM [CFMapping000]) t
        WHERE OBJECT_ID(N'[dbo].' + QUOTENAME(name)) IS NOT NULL;
        SELECT @sql = @sql + N'DROP TABLE [dbo].' + QUOTENAME(name) + N';'
        FROM (SELECT DISTINCT [TableName] AS name FROM [CFGroup000] WHERE [TableName] LIKE N'CF[_]Value[0-9]%') t
        WHERE OBJECT_ID(N'[dbo].' + QUOTENAME(name)) IS NOT NULL;
        EXEC sp_executesql @sql;
        """;

    public sealed record ValueTable(string Name, IReadOnlyList<string> Columns, string CreateSql);

    /// <summary>الجداول الموجودة فعلاً للمجموعات.</summary>
    public static async Task<List<ValueTable>> LoadTablesAsync(DbConnection connection, CancellationToken ct)
    {
        var rows = await connection.RowsAsync("""
            SELECT g.[TableName] AS table_name, c.name AS column_name, c.column_id, TYPE_NAME(c.user_type_id) AS type_name, c.max_length, c.is_nullable
            FROM (SELECT DISTINCT [TableName] FROM [CFGroup000]) g
            JOIN sys.columns c ON c.object_id = OBJECT_ID(N'[dbo].' + QUOTENAME(g.[TableName]))
            ORDER BY g.[TableName], c.column_id
            """, ct);
        return [.. rows.Where(r => CustomFieldTables.IsValueTable((string)r["table_name"]!)).GroupBy(r => (string)r["table_name"]!, (name, columns) => Describe(name, [.. columns]))];
    }

    /// <summary>الأوامر التي تنشئ trigger حذف القيم لكل ربط، وكل منها يلزم أن يكون وحده في دفعته.</summary>
    public static async Task<List<string>> LoadTriggersAsync(DbConnection connection, IEnumerable<ValueTable> tables, CancellationToken ct)
    {
        var existing = tables.Select(t => t.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var links = await connection.RowsAsync("SELECT [CFGroup_Table] AS value_table, [Orginal_Table] AS owner_table FROM [CFMapping000]", ct);
        return [.. links.Select(l => (Table: (string)l["value_table"]!, Owner: ((string)l["owner_table"]!).Trim()))
            .Where(l => existing.Contains(l.Table)).DistinctBy(l => l.Owner.ToUpperInvariant()).Select(l => CreateTrigger(l.Table, l.Owner))];
    }

    /// <summary>
    /// الشروط المحفوظة تعرف الحقل من رقم عموده، والأرقام التي حُذفت أعمدتها تبقى فارغة.
    /// فيُنشأ الجدول بأعمدة مؤقتة في أماكنها ثم تُحذف، حتى تبقى الأرقام نفسها.
    /// </summary>
    private static ValueTable Describe(string table, List<Dictionary<string, object?>> columns)
    {
        var byNumber = columns.ToDictionary(c => (int)c["column_id"]!);
        var definitions = new List<string>();
        var gaps = new List<string>();
        for (var number = 1; number <= byNumber.Keys.Max(); number++)
        {
            if (!byNumber.TryGetValue(number, out var column))
            {
                gaps.Add(Quote($"Gap{number}"));
                definitions.Add($"{gaps[^1]} int NULL");
                continue;
            }
            var name = (string)column["column_name"]!;
            definitions.Add($"{Quote(name)} {TypeOf(column)} {(column["is_nullable"] is true ? "NULL" : "NOT NULL")}"
                + (name.Equals(Id, StringComparison.OrdinalIgnoreCase) ? $" {IdDefault(table)}" : ""));
        }

        var sql = $"""
            IF OBJECT_ID({Text($"[dbo].{Quote(table)}")}) IS NOT NULL DROP TABLE [dbo].{Quote(table)};
            CREATE TABLE [dbo].{Quote(table)} ({string.Join(", ", definitions)}, {TableConstraints(table)});
            """;
        if (gaps.Count > 0)
            sql += $"\r\nALTER TABLE [dbo].{Quote(table)} DROP COLUMN {string.Join(", ", gaps)};";
        return new ValueTable(table, columns.ConvertAll(c => (string)c["column_name"]!), sql);
    }

    private static string TypeOf(Dictionary<string, object?> column) => (string)column["type_name"]! switch
    {
        "nvarchar" => $"nvarchar({((short)column["max_length"]! < 0 ? "max" : (short)column["max_length"]! / 2)})",
        "varchar" => $"varchar({((short)column["max_length"]! < 0 ? "max" : column["max_length"])})",
        var type => type
    };
}
