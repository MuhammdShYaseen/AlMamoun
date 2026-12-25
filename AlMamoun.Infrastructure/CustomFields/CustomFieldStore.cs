using System.Data.Common;
using AlMamoun.Application.Common;
using AlMamoun.Domain.Settings.CustomFields;
using AlMamoun.Infrastructure.DataAccess.ContextDb;
using AlMamoun.Infrastructure.DataAccess.Schema;
using AlMamoun.Infrastructure.DatabaseBackup;
using AlMamoun.Kernel.Enums;
using AlMamoun.Kernel.Rules;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using static AlMamoun.Infrastructure.CustomFields.CustomFieldSql;

namespace AlMamoun.Infrastructure.CustomFields;

/// <summary>جداول قيم الحقول الإضافية في SQL Server. الأسماء لا تدخل الاستعلام إلا بين أقواس، والقيم لا تدخله إلا كـ parameters.</summary>
public sealed class CustomFieldStore(AlMamounContext context) : ICustomFieldStore
{
    private const int TimeoutSeconds = 60;

    // ── الجداول والأعمدة ─────────────────────────────────────────────────────

    public Task CreateTableAsync(string table, CancellationToken ct) =>
        ExecuteAsync($"""
            CREATE TABLE {ValueTable(table)} (
                {Quote(Id)} uniqueidentifier NOT NULL {IdDefault(table)},
                {Quote(OwnerId)} uniqueidentifier NOT NULL,
                {Quote(OwnerTable)} nvarchar(255) NOT NULL,
                {TableConstraints(table)});
            """, ct);

    public Task DropTableAsync(string table, CancellationToken ct) =>
        ExecuteAsync($"IF OBJECT_ID(@table) IS NOT NULL DROP TABLE {ValueTable(table)};", ct, ("@table", ValueTable(table)));

    public async Task AddColumnAsync(string table, CustomField field, object? initial, CancellationToken ct)
    {
        await ExecuteAsync($"ALTER TABLE {ValueTable(table)} ADD {Quote(field.ColumnName)} {ColumnType(field.FieldType)} NULL;", ct);
        // في أمر مستقل، لأن SQL Server لا يعرف العمود الجديد داخل الدفعة نفسها
        if (initial is not null)
            await ExecuteAsync($"UPDATE {ValueTable(table)} SET {Quote(field.ColumnName)} = @value;", ct, ("@value", ToStored(initial)));
    }

    public Task DropColumnAsync(string table, CustomField field, CancellationToken ct) =>
        ExecuteAsync($"""
            DECLARE @sql nvarchar(max);
            SET @sql = N'';
            SELECT @sql = @sql + N'ALTER TABLE {ValueTable(table).Replace("'", "''")} DROP CONSTRAINT ' + QUOTENAME(d.name) + N';'
            FROM sys.default_constraints d
            JOIN sys.columns c ON c.object_id = d.parent_object_id AND c.column_id = d.parent_column_id
            WHERE d.parent_object_id = OBJECT_ID(@table) AND c.name = @column;
            EXEC sp_executesql @sql;
            ALTER TABLE {ValueTable(table)} DROP COLUMN {Quote(field.ColumnName)};
            """, ct, ("@table", ValueTable(table)), ("@column", field.ColumnName));

    public async Task LinkAsync(string table, string ownerTable, CancellationToken ct)
    {
        await UnlinkAsync(ownerTable, ct);
        await ExecuteAsync(CreateTrigger(table, ownerTable), ct);
        // معطل ما دامت القاعدة تعمل مع المأمون. يُفعَّل مع غيره داخل كل نسخة احتياطية
        await ExecuteAsync($"ALTER TABLE {Table(ownerTable)} DISABLE TRIGGER {Quote(TriggerName(ownerTable))};", ct);
    }

    public Task UnlinkAsync(string ownerTable, CancellationToken ct) =>
        ExecuteAsync($"IF OBJECT_ID(@name) IS NOT NULL DROP TRIGGER {Table(TriggerName(ownerTable))};", ct,
            ("@name", Table(TriggerName(ownerTable))));

    public Task MoveBillColumnsAsync(IReadOnlyDictionary<int, int?> moves, CancellationToken ct)
    {
        // رقم الحقل الإضافي في تصميم الفاتورة هو هذا الرقم زائد ترتيبه. المصدر: trg_CFFlds000_Delete
        const int first = 16000;
        var removed = moves.Where(m => m.Value is null).Select(m => first + m.Key).ToList();
        var moved = moves.Where(m => m.Value is not null).ToDictionary(m => first + m.Key, m => first + m.Value!.Value);
        var sql = "";
        if (removed.Count > 0)
            sql += $"DELETE FROM [dbo].[BLHeader000] WHERE [Id] IN ({string.Join(", ", removed)});\r\n";
        if (moved.Count > 0)
            sql += $"UPDATE [dbo].[BLHeader000] SET [Id] = CASE [Id] {string.Join(" ", moved.Select(m => $"WHEN {m.Key} THEN {m.Value}"))} ELSE [Id] END"
                + $" WHERE [Id] IN ({string.Join(", ", moved.Keys)});";
        return sql.Length == 0 ? Task.CompletedTask : ExecuteAsync(sql, ct);
    }

    public async Task<IReadOnlyDictionary<string, int>> GetConditionNumbersAsync(string table, CancellationToken ct) =>
        (await RowsAsync("SELECT name, column_id FROM sys.columns WHERE object_id = OBJECT_ID(@table)", ct, ("@table", ValueTable(table))))
            .Select(r => (Name: (string)r["name"]!, Number: CustomFieldTables.ConditionNumberOf((int)r["column_id"]!)))
            .Where(c => c.Number >= CustomFieldTables.FirstConditionNumber)
            .ToDictionary(c => c.Name, c => c.Number, StringComparer.OrdinalIgnoreCase);

    // ── القيم ────────────────────────────────────────────────────────────────

    public async Task<IReadOnlyDictionary<string, object?>> GetAsync(string table, Guid ownerId, CancellationToken ct)
    {
        var rows = await RowsAsync($"SELECT TOP 1 * FROM {ValueTable(table)} WHERE {Quote(OwnerId)} = @owner", ct, ("@owner", ownerId));
        return rows.Count == 0
            ? new Dictionary<string, object?>()
            : rows[0].ToDictionary(c => c.Key, c => c.Value is double number ? SchemaMapping.ToDecimal(number) : c.Value, StringComparer.OrdinalIgnoreCase);
    }

    public Task SaveAsync(string table, string ownerTable, Guid ownerId, IReadOnlyDictionary<string, object?> values, CancellationToken ct)
    {
        var columns = values.Select((v, i) => (Name: Quote(v.Key), Parameter: $"@v{i}", Value: ToStored(v.Value))).ToList();
        return ExecuteAsync($"""
            IF EXISTS (SELECT 1 FROM {ValueTable(table)} WHERE {Quote(OwnerId)} = @owner)
                UPDATE {ValueTable(table)} SET {string.Join(", ", columns.Select(c => $"{c.Name} = {c.Parameter}"))} WHERE {Quote(OwnerId)} = @owner;
            ELSE
                INSERT INTO {ValueTable(table)} ({string.Join(", ", columns.Select(c => c.Name).Prepend(Quote(OwnerTable)).Prepend(Quote(OwnerId)).Prepend(Quote(Id)))})
                VALUES ({string.Join(", ", columns.Select(c => c.Parameter).Prepend("@ownerTable").Prepend("@owner").Prepend("NEWID()"))});
            """, ct, [("@owner", ownerId), ("@ownerTable", ownerTable), .. columns.Select(c => (c.Parameter, c.Value))]);
    }

    public Task DeleteAsync(string table, Guid ownerId, CancellationToken ct) =>
        ExecuteAsync($"DELETE FROM {ValueTable(table)} WHERE {Quote(OwnerId)} = @owner;", ct, ("@owner", ownerId));

    public async Task<bool> HasValuesAsync(string table, CustomField field, CancellationToken ct) =>
        (await RowsAsync($"SELECT TOP 1 1 AS found FROM {ValueTable(table)} WHERE {IsFilled(field)}", ct)).Count > 0;

    public async Task<bool> IsValueUsedAsync(
        string table, string ownerTable, CustomField field, object value, Guid exceptOwnerId, CancellationToken ct) =>
        (await RowsAsync(
            $"SELECT TOP 1 1 AS found FROM {ValueTable(table)} WHERE {Quote(field.ColumnName)} = @value AND {Quote(OwnerTable)} = @ownerTable AND {Quote(OwnerId)} <> @owner",
            ct, ("@value", ToStored(value)), ("@ownerTable", ownerTable), ("@owner", exceptOwnerId))).Count > 0;

    public async Task<bool> HasRepeatedValuesAsync(string table, CustomField field, CancellationToken ct) =>
        (await RowsAsync($"""
            SELECT TOP 1 1 AS found FROM {ValueTable(table)} WHERE {IsFilled(field)}
            GROUP BY {Quote(OwnerTable)}, {Quote(field.ColumnName)} HAVING COUNT(*) > 1
            """, ct)).Count > 0;

    // المصدر: fnGetCustFld و fnGetCustFldCondStr
    public IQueryable<Guid> FindOwners(string table, CustomField field, ConditionOperator @operator, string value)
    {
        var column = Quote(field.ColumnName);
        // البحث بجزء من النص في الرقم يكون على نصه، وفي التاريخ على اليوم-الشهر-السنة دون أصفار
        var text = field.FieldType == CustomFieldType.Date
            ? $"CAST(DATEPART(dd, {column}) AS nvarchar(2)) + N'-' + CAST(DATEPART(mm, {column}) AS nvarchar(2)) + N'-' + CAST(DATEPART(yy, {column}) AS nvarchar(4))"
            : field.IsText ? column : $"CAST({column} AS nvarchar(256))";
        var (left, comparison, right) = @operator switch
        {
            ConditionOperator.Contains => (text, "LIKE", $"%{value}%"),
            ConditionOperator.NotContains => (text, "NOT LIKE", $"%{value}%"),
            ConditionOperator.StartsWith => (text, "LIKE", $"{value}%"),
            ConditionOperator.NotStartsWith => (text, "NOT LIKE", $"{value}%"),
            ConditionOperator.EndsWith => (text, "LIKE", $"%{value}"),
            ConditionOperator.NotEndsWith => (text, "NOT LIKE", $"%{value}"),
            ConditionOperator.Equal => (column, "=", Typed()),
            ConditionOperator.NotEqual => (column, "<>", Typed()),
            ConditionOperator.Greater => (column, ">", Typed()),
            ConditionOperator.GreaterOrEqual => (column, ">=", Typed()),
            ConditionOperator.Less => (column, "<", Typed()),
            _ => (column, "<=", Typed())
        };
        // EF يقرأ {0} كمكان للقيمة، فتُضاعف أي أقواس مثلها في الأسماء
        var sql = $"SELECT {Quote(OwnerId)} AS [Value] FROM {ValueTable(table)} WHERE {left} {comparison} ".Replace("{", "{{").Replace("}", "}}") + "{0}";
        return context.Database.SqlQueryRaw<Guid>(sql, right);

        object Typed() => ToStored(field.Parse(value) ?? "");
    }

    // ── أدوات ────────────────────────────────────────────────────────────────

    /// <summary>جدول قيم فقط: سجل تالف في القاعدة لا يوصل الأوامر إلى جدول آخر.</summary>
    private static string ValueTable(string name) =>
        CustomFieldTables.IsValueTable(name) ? Table(name) : throw new InvalidOperationException(name);

    private static string Table(string name) => $"[dbo].{Quote(name)}";

    private static string IsFilled(CustomField field) =>
        $"{Quote(field.ColumnName)} IS NOT NULL" + (field.IsText ? $" AND {Quote(field.ColumnName)} <> N''" : "");

    private static object ToStored(object? value) => value switch
    {
        null => DBNull.Value,
        bool flag => flag ? 1 : 0,
        decimal number => (double)number,
        _ => value
    };

    private Task ExecuteAsync(string sql, CancellationToken ct, params (string Name, object Value)[] parameters) =>
        RunAsync(sql, command => command.ExecuteNonQueryAsync(ct), ct, parameters);

    private Task<List<Dictionary<string, object?>>> RowsAsync(string sql, CancellationToken ct, params (string Name, object Value)[] parameters) =>
        RunAsync(sql, command => command.ReadRowsAsync(ct), ct, parameters);

    /// <summary>ينفذ الأمر على اتصال EF نفسه وداخل الـ transaction المفتوحة.</summary>
    private async Task<T> RunAsync<T>(string sql, Func<DbCommand, Task<T>> run, CancellationToken ct, (string Name, object Value)[] parameters)
    {
        await context.Database.OpenConnectionAsync(ct);
        try
        {
            await using var command = context.Database.GetDbConnection().Command(sql, parameters);
            command.CommandTimeout = TimeoutSeconds;
            command.Transaction = context.Database.CurrentTransaction?.GetDbTransaction();
            return await run(command);
        }
        finally
        {
            await context.Database.CloseConnectionAsync();
        }
    }
}
