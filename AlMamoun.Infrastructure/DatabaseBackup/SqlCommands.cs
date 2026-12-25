using System.Data.Common;
using AlMamoun.Domain.Common;
using AlMamoun.Kernel.Resources;

namespace AlMamoun.Infrastructure.DatabaseBackup;

/// <summary>أوامر SQL المباشرة التي يحتاجها النسخ الاحتياطي والحقول الإضافية ولا يوفرها EF.</summary>
internal static class SqlCommands
{
    /// <summary>بلا مهلة زمنية: نسخ قاعدة كبيرة أو استعادتها قد يستغرق دقائق.</summary>
    public static DbCommand Command(this DbConnection connection, string sql, params (string Name, object Value)[] parameters)
    {
        var command = connection.CreateCommand();
        command.CommandText = sql;
        command.CommandTimeout = 0;
        foreach (var (name, value) in parameters)
        {
            var parameter = command.CreateParameter();
            parameter.ParameterName = name;
            parameter.Value = value;
            command.Parameters.Add(parameter);
        }
        return command;
    }

    public static async Task<int> ExecuteAsync(
        this DbConnection connection, string sql, CancellationToken ct, params (string Name, object Value)[] parameters)
    {
        await using var command = connection.Command(sql, parameters);
        return await command.ExecuteNonQueryAsync(ct);
    }

    /// <summary>أول قيمة، أو القيمة الافتراضية للنوع إذا كانت النتيجة فارغة أو NULL.</summary>
    public static async Task<T?> ScalarAsync<T>(
        this DbConnection connection, string sql, CancellationToken ct, params (string Name, object Value)[] parameters)
    {
        await using var command = connection.Command(sql, parameters);
        return await command.ExecuteScalarAsync(ct) is T value ? value : default;
    }

    /// <summary>يأخذ القفل الذي تأخذه عمليات الحفظ، وينتظرها دقيقة. يتحرر بـ UnlockAsync أو بإغلاق الاتصال.</summary>
    public static async Task LockAsync(this DbConnection connection, CancellationToken ct)
    {
        var result = await connection.ScalarAsync<int>("""
            DECLARE @result int;
            EXEC @result = sp_getapplock @Resource = 'AlMamoun', @LockMode = 'Exclusive', @LockOwner = 'Session', @LockTimeout = 60000;
            SELECT @result;
            """, ct);
        if (result < 0)
            throw new DomainException("Busy", Messages.SystemBusy);
    }

    public static Task UnlockAsync(this DbConnection connection) =>
        connection.ExecuteAsync("EXEC sp_releaseapplock @Resource = 'AlMamoun', @LockOwner = 'Session'", CancellationToken.None);

    /// <summary>كل السجلات، وكل سجل قاموس باسم العمود.</summary>
    public static async Task<List<Dictionary<string, object?>>> RowsAsync(
        this DbConnection connection, string sql, CancellationToken ct, params (string Name, object Value)[] parameters)
    {
        await using var command = connection.Command(sql, parameters);
        return await command.ReadRowsAsync(ct);
    }

    public static async Task<List<Dictionary<string, object?>>> ReadRowsAsync(this DbCommand command, CancellationToken ct)
    {
        await using var reader = await command.ExecuteReaderAsync(ct);
        var rows = new List<Dictionary<string, object?>>();
        while (await reader.ReadAsync(ct))
            rows.Add(Enumerable.Range(0, reader.FieldCount).ToDictionary(
                reader.GetName, i => reader.IsDBNull(i) ? null : reader.GetValue(i), StringComparer.OrdinalIgnoreCase));
        return rows;
    }
}
