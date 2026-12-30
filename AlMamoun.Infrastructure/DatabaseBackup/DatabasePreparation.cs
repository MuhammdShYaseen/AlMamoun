using System.Data.Common;
using AlMamoun.Infrastructure.DataAccess.ContextDb;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

namespace AlMamoun.Infrastructure.DatabaseBackup;

/// <summary>
/// تجهيز قاعدة مستعادة من البرنامج الأصلي. الـ triggers فيها ترحّل القيود والفواتير، وهذا ما يفعله الدومين هنا أيضاً،
/// فتُعطّل ما دامت القاعدة تعمل مع المأمون، وتُفعّل داخل كل نسخة احتياطية حتى تعمل في البرنامج الأصلي كما كانت.
/// </summary>
internal static class DatabasePreparation
{
    /// <summary>علامة على القاعدة تقول إننا جهزناها، وقيمتها "السيرفر.القاعدة" حتى لا تصح بعد نقلها إلى مكان آخر.</summary>
    private const string Marker = "AlMamoun.Prepared";
    /// <summary>علامة على كل trigger كان معطلاً أصلاً، حتى لا نفعّله.</summary>
    private const string KeepDisabled = "AlMamoun.KeepDisabled";

    /// <summary>الأعمدة التي يحتاجها الدومين وليست في القاعدة. قائمة فارغة تعني أن القاعدة متوافقة.</summary>
    public static async Task<List<string>> FindMissingColumnsAsync(DbConnection connection, AlMamounContext context, CancellationToken ct)
    {
        var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        await using (var command = connection.Command(
            "SELECT t.name, c.name FROM sys.tables t JOIN sys.columns c ON c.object_id = t.object_id"))
        await using (var reader = await command.ExecuteReaderAsync(ct))
            while (await reader.ReadAsync(ct))
                existing.Add($"{reader.GetString(0)}.{reader.GetString(1)}");

        return [.. DomainTables(context)
            .SelectMany(t => t.Columns.Select(c => $"{t.Name}.{c.GetColumnName()}"))
            .Where(c => !existing.Contains(c))];
    }

    /// <summary>
    /// الدومين لا يقبل NULL، والقاعدة تقبله في معظم الأعمدة. يُستبدل بالقيمة الافتراضية للعمود نفسه.
    /// </summary>
    /// <returns>عدد السجلات المعدّلة.</returns>
    public static async Task<int> FillNullsAsync(DbConnection connection, AlMamounContext context, CancellationToken ct)
    {
        var changed = 0;
        foreach (var (table, columns) in NullableColumns(context))
        {
            var set = string.Join(", ", columns.Select(c => $"{c.Name} = ISNULL({c.Name}, {c.Value})"));
            changed += await connection.ExecuteAsync($"UPDATE {Quote(table)} SET {set} WHERE {IsNull(columns)}", ct);
        }
        return changed;
    }

    /// <summary>الجداول التي قد يكون فيها NULL، وشرط كل منها.</summary>
    internal static IEnumerable<(string Table, string Where)> NullableTables(AlMamounContext context) => NullableColumns(context).Select(t => (t.Table, IsNull(t.Columns)));

    private static string IsNull(List<(string Name, string Value)> columns) => string.Join(" OR ", columns.Select(c => $"{c.Name} IS NULL"));

    private static IEnumerable<(string Table, List<(string Name, string Value)> Columns)> NullableColumns(AlMamounContext context) =>
        DomainTables(context).Select(t => (t.Name, t.Columns.Where(c => c.FindAnnotation(SchemaMapping.Nullable) is not null && ZeroValue(c) is not null)
            .Select(c => (Quote(c.GetColumnName()), c.GetDefaultValueSql() ?? ZeroValue(c)!)).ToList())).Where(t => t.Item2.Count > 0);

    /// <summary>يعطّل الـ triggers أول مرة، ويضع العلامات.</summary>
    /// <param name="identity">السيرفر.القاعدة بالاسم النهائي للقاعدة.</param>
    public static async Task PrepareAsync(DbConnection connection, string identity, CancellationToken ct)
    {
        await connection.ExecuteAsync($"""
            DECLARE @sql nvarchar(max) = N'';
            SELECT @sql = @sql + N'EXEC sp_addextendedproperty N''{KeepDisabled}'', 1, N''SCHEMA'', N''' + REPLACE(s.name, '''', '''''')
                + N''', N''' + CASE o.type WHEN 'V' THEN N'VIEW' ELSE N'TABLE' END + N''', N''' + REPLACE(o.name, '''', '''''')
                + N''', N''TRIGGER'', N''' + REPLACE(t.name, '''', '''''') + N''';'
            FROM sys.triggers t
            JOIN sys.objects o ON o.object_id = t.parent_id
            JOIN sys.schemas s ON s.schema_id = o.schema_id
            WHERE t.is_disabled = 1 AND t.is_ms_shipped = 0
              AND NOT EXISTS (SELECT 1 FROM sys.extended_properties p WHERE p.class = 1 AND p.major_id = t.object_id AND p.name = N'{KeepDisabled}');
            EXEC sp_executesql @sql;

            IF EXISTS (SELECT 1 FROM sys.extended_properties WHERE class = 0 AND name = N'{Marker}')
                EXEC sp_dropextendedproperty N'{Marker}';
            EXEC sp_addextendedproperty N'{Marker}', @identity;
            """, ct, ("@identity", identity));
        await SetTriggersAsync(connection, enabled: false, ct);
    }

    /// <summary>للنسخة من قاعدة مجهّزة: الـ triggers فيها معطّلة وعلاماتها منسوخة، فيتغير الاسم المسجّل وحده.</summary>
    public static Task RenameAsync(DbConnection connection, string identity, CancellationToken ct) =>
        connection.ExecuteAsync($"EXEC sp_updateextendedproperty N'{Marker}', @identity;", ct, ("@identity", identity));

    public static async Task<bool> IsPreparedAsync(DbConnection connection, string identity, CancellationToken ct) =>
        await connection.ScalarAsync<int>(
            $"SELECT COUNT(*) FROM sys.extended_properties WHERE class = 0 AND name = N'{Marker}' AND CAST(value AS nvarchar(300)) = @identity",
            ct, ("@identity", identity)) > 0;

    /// <summary>يفعّل الـ triggers التي عطلناها، أو يعيد تعطيلها.</summary>
    public static Task SetTriggersAsync(DbConnection connection, bool enabled, CancellationToken ct) =>
        connection.ExecuteAsync($"""
            DECLARE @sql nvarchar(max) = N'';
            SELECT @sql = @sql + N'{(enabled ? "ENABLE" : "DISABLE")} TRIGGER ' + QUOTENAME(s.name) + N'.' + QUOTENAME(t.name)
                + N' ON ' + QUOTENAME(s.name) + N'.' + QUOTENAME(o.name) + N';'
            FROM sys.triggers t
            JOIN sys.objects o ON o.object_id = t.parent_id
            JOIN sys.schemas s ON s.schema_id = o.schema_id
            WHERE t.is_disabled = {(enabled ? 1 : 0)} AND t.is_ms_shipped = 0
              AND NOT EXISTS (SELECT 1 FROM sys.extended_properties p WHERE p.class = 1 AND p.major_id = t.object_id AND p.name = N'{KeepDisabled}');
            EXEC sp_executesql @sql;
            """, ct);

    /// <summary>جداول الدومين وأعمدتها، دون الجداول التقنية.</summary>
    internal static IEnumerable<(string Name, List<IProperty> Columns)> DomainTables(AlMamounContext context) =>
        // نموذج وقت التشغيل لا يحمل ترتيب الأعمدة وقيمها الافتراضية، فنقرأ النموذج الكامل
        context.GetService<IDesignTimeModel>().Model.GetEntityTypes()
            .Where(e => typeof(Domain.Common.Entity).IsAssignableFrom(e.ClrType) && e.GetTableName() is not null)
            .Select(e => (e.GetTableName()!, e.GetProperties().Where(p => p.GetColumnOrder() is not null).OrderBy(p => p.GetColumnOrder()).ToList()));

    internal static string Quote(string name) => $"[{name.Replace("]", "]]")}]";

    private static string? ZeroValue(IProperty column)
    {
        var type = column.GetColumnType();
        return type switch
        {
            "uniqueidentifier" => "0x0",
            "datetime" => "'19800101'",
            "float" or "int" or "bigint" or "bit" or "tinyint" or "smallint" or "real" or "money" => "0",
            _ when type.Contains("char") || type.Contains("text") => "''",
            _ => null
        };
    }
}
