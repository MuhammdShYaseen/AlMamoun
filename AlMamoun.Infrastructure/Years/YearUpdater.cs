using System.Data.Common;
using AlMamoun.Application.Years;
using AlMamoun.Contracts.DTOs.Files;
using AlMamoun.Domain.Common;
using AlMamoun.Infrastructure.DatabaseBackup;
using AlMamoun.Infrastructure.Files;
using AlMamoun.Kernel.Enums;
using AlMamoun.Kernel.Resources;

namespace AlMamoun.Infrastructure.Years;

/// <summary>ما يُنسخ من الملف القديم إلى ملف سنة جديدة سبق إنشاؤه، قبل استبدال مستنداته الافتتاحية. المصدر: prcReTrance.</summary>
/// <param name="connection">نسخة من ملف السنة الجديدة.</param>
/// <param name="source">قاعدة الملف القديم.</param>
internal sealed class YearUpdater(DbConnection connection, string source)
{
    /// <summary>أنماط أُضيفت بعد التدوير، وقد يكون عليها استحقاق أو ورقة.</summary>
    private static readonly string[] Types = ["bt000", "et000", "nt000"];
    private const string StopOptions = "[Type] = 0 AND [Name] IN (N'AmnCfg_StopDate', N'AmnCfg_IsBillStoped', N'AmnCfg_BillStopDate', N'AmnCfg_StopDays')";

    /// <summary>أُنشئ من الملف القديم بهذا البرنامج: فيه سجل مستنداته الافتتاحية ورابط إلى سابقه.</summary>
    public static async Task EnsureCreatedFromAsync(DbConnection connection, string source, string database, CancellationToken ct)
    {
        if (await connection.ScalarAsync<int>("""
            SELECT CASE WHEN EXISTS (SELECT 1 FROM [mc000] WHERE [Type] = 36 AND [Asc2] <> N'') AND EXISTS (SELECT 1 FROM [MultiFiles000] WHERE [DBName] = @source) THEN 1 ELSE 0 END
            """, ct, ("@source", source)) == 0)
            throw new DomainException("YearNotNext", Messages.YearNotNext, database);
    }

    public Task<TransferCardsResult> CopyCardsAsync(CancellationToken ct) =>
        CardTransfer.RunAsync(connection, source, new TransferCardsRequest { Kinds = Enum.GetValues<LinkedCardKind>() }, ct);

    /// <returns>الأوراق المنسوخة، وعدد ما تغيّر في السنتين معاً فتُرك.</returns>
    public async Task<(Dictionary<Guid, Guid> Map, List<Guid> Cheques, int Changed)> CopyDocumentsAsync(IReadOnlyCollection<Guid> open, CancellationToken ct)
    {
        var copier = new RowCopier(connection, source);
        await copier.PrepareAsync(new Dictionary<Guid, Guid>(), ct);
        foreach (var table in Types)
            await copier.CopyAsync(table, ct);
        var map = (await connection.RowsAsync("SELECT old, new FROM #map", ct)).ToDictionary(r => (Guid)r["old"]!, r => (Guid)r["new"]!);

        await connection.ExecuteAsync("CREATE TABLE #open (id uniqueidentifier PRIMARY KEY); CREATE TABLE #changed (id uniqueidentifier PRIMARY KEY, used bit NOT NULL);", ct);
        foreach (var chunk in open.Distinct().Chunk(500))
            await connection.ExecuteAsync($"INSERT INTO #open VALUES {string.Join(", ", chunk.Select(id => $"('{id}')"))};", ct);
        // ورقة نُقلت ثم تغيّرت في السنة القديمة: انتهت أو عُدّلت أو قُبض منها. تُستبدل ما لم تجر عليها عملية في السنة الجديدة
        await connection.ExecuteAsync($"""
            INSERT INTO #changed SELECT t.[GUID], CASE WHEN t.[State] <> t.[TransferState] OR t.[CollectedVal] <> 0 OR EXISTS (SELECT 1 FROM [er000] r WHERE r.[ParentGUID] = t.[GUID]) THEN 1 ELSE 0 END
            FROM [ch000] t LEFT JOIN {copier.Table("ch000")} s ON s.[GUID] = t.[GUID]
            WHERE t.[TransferCheck] = 1 AND (s.[GUID] IS NULL OR t.[GUID] NOT IN (SELECT id FROM #open)
                OR t.[TransferState] <> CASE s.[State] WHEN {(int)ChequeState.PartiallySettled} THEN 0 ELSE s.[State] END
                OR ABS(t.[Val] - s.[Val] + CASE s.[State] WHEN {(int)ChequeState.PartiallySettled} THEN s.[CollectedVal] ELSE 0 END) > 0.0009);
            DELETE FROM [ch000] WHERE [GUID] IN (SELECT id FROM #changed WHERE used = 0);
            DELETE FROM [ChequeHistory000] WHERE [ChequeGUID] IN (SELECT id FROM #changed WHERE used = 0);
            DELETE FROM [AccCostNewRatio000] WHERE [ParentGUID] IN (SELECT id FROM #changed WHERE used = 0);
            """, ct);
        var copied = (await connection.RowsAsync("SELECT id FROM #open WHERE id NOT IN (SELECT [GUID] FROM [ch000])", ct)).ConvertAll(r => (Guid)r["id"]!);
        if (copied.Count > 0)
        {
            const string wanted = "IN (SELECT id FROM #open WHERE id NOT IN (SELECT [GUID] FROM [ch000]))";
            await copier.CopyAsync("ChequeHistory000", ct, $"s.[ChequeGUID] {wanted}");
            await copier.CopyAsync("AccCostNewRatio000", ct, $"s.[ParentGUID] {wanted}");
            // الورقة تأخذ رقمها هناك، إلا إذا أخذته ورقة جديدة هنا
            await copier.CopyAsync("ch000", ct, $"s.[GUID] {wanted}", replaced: new Dictionary<string, string>
            {
                ["Number"] = $"""
                    CASE WHEN EXISTS (SELECT 1 FROM [ch000] n WHERE n.[TypeGUID] = s.[TypeGUID] AND n.[Number] = s.[Number])
                        THEN (SELECT MAX(x.[Number]) FROM (SELECT [Number] FROM [ch000] WHERE [TypeGUID] = s.[TypeGUID] UNION ALL SELECT [Number] FROM {copier.Table("ch000")} WHERE [TypeGUID] = s.[TypeGUID]) x)
                            + ROW_NUMBER() OVER (ORDER BY s.[Number]) ELSE s.[Number] END
                    """
            });
        }
        return (map, copied, await connection.ScalarAsync<int>("SELECT COUNT(*) FROM #changed WHERE used = 1", ct));
    }

    public Task<int> CountMissingOrdersAsync(IReadOnlyCollection<Guid> orders, CancellationToken ct) => orders.Count == 0
        ? Task.FromResult(0)
        : connection.ScalarAsync<int>($"SELECT COUNT(*) FROM (VALUES {string.Join(", ", orders.Select(id => $"('{id}')"))}) o(id) WHERE CAST(o.id AS uniqueidentifier) NOT IN (SELECT [GUID] FROM [bu000])", ct);

    public async Task<(List<Guid> Bills, List<Guid> Entries, List<(Guid Id, Guid SourceId)> Dues)> ReadOpeningsAsync(CancellationToken ct)
    {
        var rows = (await connection.RowsAsync("SELECT CAST([Item] AS int) AS item, [Asc2] AS id, [Asc3] AS source FROM [mc000] WHERE [Type] = 36 AND [Asc2] <> N''", ct))
            .Select(r => (Item: (int)r["item"]!, Id: ToGuid(r["id"]), Source: ToGuid(r["source"]))).Where(r => r.Id != Guid.Empty).DistinctBy(r => r.Id).ToList();
        return (rows.FindAll(r => r.Item == 1).ConvertAll(r => r.Id), rows.FindAll(r => r.Item == 2).ConvertAll(r => r.Id), rows.FindAll(r => r.Item == 3).ConvertAll(r => (r.Id, r.Source)));

        static Guid ToGuid(object? value) => Guid.TryParse((value as string)?.Trim(), out var id) ? id : Guid.Empty;
    }

    /// <summary>أشهر أُغلقت في السنة الجديدة تُفتح أثناء الاستبدال وحده.</summary>
    public async Task<T> WithoutStopDatesAsync<T>(Func<Task<T>> action, CancellationToken ct)
    {
        await connection.ExecuteAsync($"SELECT [GUID], [Value] INTO #stops FROM [op000] WHERE {StopOptions}; UPDATE [op000] SET [Value] = N'' WHERE {StopOptions};", ct);
        var result = await action();
        await connection.ExecuteAsync("UPDATE o SET [Value] = s.[Value] FROM [op000] o JOIN #stops s ON s.[GUID] = o.[GUID];", ct);
        return result;
    }

    public Task ForgetOpeningsAsync(CancellationToken ct) => connection.ExecuteAsync("DELETE FROM [mc000] WHERE [Type] = 36;", ct);
}
