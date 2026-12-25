using System.Data.Common;
using System.Globalization;
using System.Text;
using AlMamoun.Kernel.Resources;
using AlMamoun.Infrastructure.DataAccess.ContextDb;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DatabaseBackup;

/// <summary>
/// يكتب بيانات القاعدة كملف SQL يُنفَّذ على قاعدة البرنامج الأصلي في سيرفر أقدم.
/// الملف يستبدل بيانات كل جداول الدومين وجداول قيم الحقول الإضافية، ولا يلمس برمجة القاعدة. وهو transaction واحدة: ينجح كله أو لا يتغير شيء.
/// </summary>
internal static class DataScript
{
    private const int RowsPerInsert = 200;

    public static async Task WriteAsync(DbConnection connection, AlMamounContext context, Stream destination, CancellationToken ct)
    {
        // Unicode مع BOM: يتعرف عليه SSMS و sqlcmd القديمان دون إعدادات
        await using var writer = new StreamWriter(destination, Encoding.Unicode, 1 << 16, leaveOpen: true);
        var tables = DatabasePreparation.DomainTables(context).OrderBy(t => t.Name, StringComparer.Ordinal).ToList();

        await writer.WriteAsync($"""
            SET NOCOUNT ON;
            SET XACT_ABORT ON;
            SET QUOTED_IDENTIFIER ON;
            IF OBJECT_ID(N'dbo.{tables[0].Name}') IS NULL OR NOT EXISTS (SELECT 1 FROM sys.triggers WHERE parent_class = 1)
            BEGIN
                RAISERROR({Text(Messages.DataScriptWrongDatabase)}, 16, 1);
                SET NOEXEC ON;
            END
            GO
            BEGIN TRANSACTION;
            GO
            {CustomFieldScript.DropAll}
            GO
            IF @@TRANCOUNT = 0 SET NOEXEC ON;
            GO
            SELECT QUOTENAME(s.name) + N'.' + QUOTENAME(t.name) AS trigger_name, QUOTENAME(s.name) + N'.' + QUOTENAME(o.name) AS table_name
            INTO #active
            FROM sys.triggers t
            JOIN sys.objects o ON o.object_id = t.parent_id
            JOIN sys.schemas s ON s.schema_id = o.schema_id
            WHERE t.is_disabled = 0 AND t.is_ms_shipped = 0;
            DECLARE @sql nvarchar(max);
            SET @sql = N'';
            SELECT @sql = @sql + N'DISABLE TRIGGER ' + trigger_name + N' ON ' + table_name + N';' FROM #active;
            EXEC sp_executesql @sql;

            """);
        await EndBatchAsync();

        foreach (var (table, _) in tables)
            await writer.WriteLineAsync($"ALTER TABLE {DatabasePreparation.Quote(table)} NOCHECK CONSTRAINT ALL;");
        foreach (var (table, _) in tables)
            await writer.WriteLineAsync($"DELETE FROM {DatabasePreparation.Quote(table)};");
        await EndBatchAsync();

        foreach (var (table, columns) in tables)
            await WriteRowsAsync(table, columns.Select(c => c.GetColumnName()));

        var valueTables = await CustomFieldScript.LoadTablesAsync(connection, ct);
        foreach (var table in valueTables)
        {
            await writer.WriteAsync(table.CreateSql);
            await EndBatchAsync();
            await WriteRowsAsync(table.Name, table.Columns);
        }

        foreach (var (table, _) in tables)
            await writer.WriteLineAsync($"ALTER TABLE {DatabasePreparation.Quote(table)} CHECK CONSTRAINT ALL;");
        await writer.WriteAsync($"""
            DECLARE @sql nvarchar(max);
            SET @sql = N'';
            SELECT @sql = @sql + N'ENABLE TRIGGER ' + trigger_name + N' ON ' + table_name + N';' FROM #active;
            EXEC sp_executesql @sql;
            DROP TABLE #active;
            """);
        await EndBatchAsync();
        foreach (var trigger in await CustomFieldScript.LoadTriggersAsync(connection, valueTables, ct))
        {
            await writer.WriteAsync(trigger);
            await EndBatchAsync();
        }
        await writer.WriteAsync($"""
            {BranchViews.Synchronize}
            COMMIT TRANSACTION;
            GO
            SET NOEXEC OFF;
            GO

            """);

        async Task WriteRowsAsync(string table, IEnumerable<string> columnNames)
        {
            var columns = columnNames.Select(DatabasePreparation.Quote).ToList();
            var names = string.Join(", ", columns);
            await using var command = connection.Command($"SELECT {names} FROM {DatabasePreparation.Quote(table)}");
            await using var reader = await command.ExecuteReaderAsync(ct);
            var rows = 0;
            while (await reader.ReadAsync(ct))
            {
                if (rows % RowsPerInsert == 0)
                {
                    if (rows > 0)
                        await EndBatchAsync();
                    await writer.WriteLineAsync($"INSERT INTO {DatabasePreparation.Quote(table)} ({names}) VALUES");
                }
                else
                    await writer.WriteLineAsync(",");
                await writer.WriteAsync($"({string.Join(", ", Enumerable.Range(0, columns.Count).Select(i => Literal(reader.GetValue(i))))})");
                rows++;
            }
            if (rows > 0)
                await EndBatchAsync();
        }

        // إذا فشلت دفعة تُلغى الـ transaction، ثم يوقف هذا السطر كل ما بعدها حتى لا يُنفَّذ خارجها
        Task EndBatchAsync() => writer.WriteAsync("\r\nGO\r\nIF @@TRANCOUNT = 0 SET NOEXEC ON;\r\nGO\r\n");
    }

    internal static string Literal(object value) => value switch
    {
        DBNull => "NULL",
        string text => Text(text),
        Guid id => $"'{id}'",
        bool flag => flag ? "1" : "0",
        DateTime date => $"'{date.ToString("yyyyMMdd HH:mm:ss.fff", CultureInfo.InvariantCulture)}'",
        byte[] bytes => "0x" + Convert.ToHexString(bytes),
        // بالصيغة العلمية دائماً حتى يُقرأ float لا decimal، فلا تتغير القيمة
        double number => number.ToString("E16", CultureInfo.InvariantCulture),
        IFormattable number => number.ToString(null, CultureInfo.InvariantCulture),
        _ => throw new NotSupportedException(value.GetType().Name)
    };

    /// <summary>
    /// السطر الجديد يُكتب CHAR، لأن سطراً فيه GO وحدها داخل النص يقطع الدفعة. و "$(" يفسرها sqlcmd كمتغير.
    /// </summary>
    internal static string Text(string text)
    {
        var literal = "N'" + text.Replace("'", "''")
            .Replace("$(", "$'+N'(")
            .Replace("\r", "'+NCHAR(13)+N'")
            .Replace("\n", "'+NCHAR(10)+N'") + "'";
        // جمع نصوص قصيرة يُقطع عند 4000 حرف إذا لم يكن أولها nvarchar(max)
        return literal.Contains("'+N") && text.Length > 2000 ? "CAST(N'' AS nvarchar(max))+" + literal : literal;
    }
}
