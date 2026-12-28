using System.Data.Common;
using AlMamoun.Application.Files;
using AlMamoun.Contracts.DTOs.Files;
using AlMamoun.Domain.Common;
using AlMamoun.Infrastructure.DatabaseBackup;
using AlMamoun.Infrastructure.Years;
using AlMamoun.Kernel.Resources;
using static AlMamoun.Infrastructure.DatabaseBackup.DatabasePreparation;

namespace AlMamoun.Infrastructure.Files;

/// <summary>
/// يضيف حركات ملفات أخرى إلى نسخة من الملف الحالي، ويستبعد المستندات الافتتاحية لكل سنة تكمل سنة قبلها.
/// المصدر: prcMultiFiles و prcMultiFileGetCards و prcMultiFileGetMoves و prcInsertIntoFpVaulue و prcMultipt و prcMultiFilesGetChentryrepeated.
/// </summary>
/// <param name="connection">مفتوح على النسخة.</param>
internal sealed class FileMerger(DbConnection connection, MergePlan plan)
{
    /// <summary>أنماط وتعاريف تشير إليها المستندات. يُضاف منها ما ليس في الملف الحالي.</summary>
    private static readonly string[] Definitions =
    [
        "bt000", "nt000", "et000", "tt000", "oit000", "AssemBillType000", "Bank000", "DiscountTypes000", "DiscountTypesCard000", "DiscountCardStatus000",
        "DiscountCard000", "ChequesPortfolio000", "lbt000", "lbtf000", "SpecialOffers000", "SOItems000", "SOOfferedItems000"
    ];

    private readonly List<string> _withoutOpenings = [];

    /// <summary>
    /// قبل النسخ: لا حركات من قطاع لا يُدمج، والعملة الأساسية واحدة، لأن المبالغ كلها بها ولا تُجمع مع مبالغ أساسها عملة أخرى.
    /// </summary>
    /// <param name="connection">مفتوح على الملف الحالي.</param>
    public static async Task EnsureMergeableAsync(DbConnection connection, MergePlan plan, CancellationToken ct)
    {
        var here = await BaseCurrencyAsync("");
        foreach (var file in plan.Others.Prepend(plan.Base))
        {
            if (await UnsupportedSectors.FindAsync(connection, file.Name, ct) is { Count: > 0 } sectors)
                throw new DomainException("MergeUnsupported", Messages.MergeUnsupported, file.Name, string.Join(", ", sectors));
            var there = await BaseCurrencyAsync($"{Quote(file.Name)}.dbo.");
            if (!here.Equals(there, StringComparison.OrdinalIgnoreCase))
                throw new DomainException("MergeCurrency", Messages.MergeCurrency, file.Name, there, here);
        }

        async Task<string> BaseCurrencyAsync(string database) =>
            await connection.ScalarAsync<string>($"SELECT TOP 1 [Code] FROM {database}[my000] WHERE [CurrencyVal] = 1 ORDER BY [Number]", ct) ?? "";
    }

    public async Task<MergeReport> RunAsync(CancellationToken ct)
    {
        await connection.ExecuteAsync("""
            CREATE TABLE #gone (id uniqueidentifier PRIMARY KEY);
            CREATE TABLE #kept (id uniqueidentifier PRIMARY KEY);
            CREATE TABLE #openings (id uniqueidentifier NOT NULL, item int NOT NULL, source uniqueidentifier NULL);
            CREATE TABLE #origin (entry uniqueidentifier NOT NULL, position int NOT NULL);
            """, ct);
        await RelaxNumbersAsync(ct);

        var rows = new List<MergedFileRow>
        {
            new(plan.Base.Name, await CountAsync("ce000"), await CountAsync("bu000"), 0)
        };
        await ExcludeAsync(plan.Base, 0, ct);
        for (var i = 0; i < plan.Others.Count; i++)
        {
            rows.Add(await AddFileAsync(plan.Others[i], ct));
            await ExcludeAsync(plan.Others[i], i + 1, ct);
        }

        await ExcludeRepeatedIssuesAsync(ct);
        await RelinkSettlementsAsync(ct);
        var excluded = await connection.ScalarAsync<int>("SELECT COUNT(*) FROM #gone", ct);
        var lost = await DocumentRows.RemoveAsync(connection, ct);
        await DocumentRows.RebuildStockAsync(connection, ct);
        return new MergeReport(rows, excluded, _withoutOpenings, lost);

        Task<int> CountAsync(string table) => connection.ScalarAsync<int>($"SELECT COUNT(*) FROM [{table}]", ct);
    }

    /// <summary>لكل سنة ترقيمها، فأرقام المستندات تتكرر في الدمج. الفهرس يبقى باسمه وأعمدته، دون منع التكرار.</summary>
    private async Task RelaxNumbersAsync(CancellationToken ct)
    {
        var tables = string.Join(", ", DocumentRows.Tables.Select(t => $"N'{t.Table}'"));
        var indexes = await connection.RowsAsync($"""
            SELECT t.name AS [Table], i.name AS [Index], c.name AS [Column] FROM sys.indexes i JOIN sys.tables t ON t.object_id = i.object_id
            JOIN sys.index_columns x ON x.object_id = i.object_id AND x.index_id = i.index_id AND x.key_ordinal > 0
            JOIN sys.columns c ON c.object_id = x.object_id AND c.column_id = x.column_id
            WHERE i.is_unique = 1 AND i.is_primary_key = 0 AND i.is_unique_constraint = 0 AND i.type = 2 AND t.name IN ({tables}) ORDER BY t.name, i.name, x.key_ordinal
            """, ct);
        foreach (var index in indexes.GroupBy(r => (Table: Quote((string)r["Table"]!), Name: Quote((string)r["Index"]!))))
            await connection.ExecuteAsync($"""
                DROP INDEX {index.Key.Name} ON {index.Key.Table};
                CREATE INDEX {index.Key.Name} ON {index.Key.Table} ({string.Join(", ", index.Select(r => Quote((string)r["Column"]!)))});
                """, ct);
    }

    private async Task<MergedFileRow> AddFileAsync(MergeSource file, CancellationToken ct)
    {
        var copier = new RowCopier(connection, file.Name);
        await copier.PrepareAsync(plan.Types, ct);

        var cards = 0;
        foreach (var (table, _) in RowCopier.Cards)
            await connection.ExecuteAsync($"INSERT INTO #new SELECT s.[GUID] FROM {copier.MissingCards(table)};", ct);
        foreach (var (table, _) in RowCopier.Cards)
            // كلمات السر تبقى في ملفها
            cards += await copier.CopyAsync(table, ct, "s.[GUID] IN (SELECT id FROM #new)", skip: table == "us000" ? ["Password", "POSPassword"] : null);
        foreach (var (table, parent) in new[] { ("md000", "ParentGUID"), ("ci000", "ParentGUID"), ("ma000", "ObjGUID") })
            await copier.CopyAsync(table, ct, $"s.[{parent}] IN (SELECT id FROM #new)");
        foreach (var table in Definitions.Where(copier.Exists))
            await copier.CopyAsync(table, ct);
        await copier.CopyAsync("mh000", ct, key: ["CurrencyGUID", "Date"]);

        // ما نُقل من هذا الملف إلى سنة لاحقة: يُؤخذ منها هو وتوابعه
        await connection.ExecuteAsync("DELETE FROM #kept;" + string.Concat(DocumentRows.Parents.Select(t =>
            $" INSERT INTO #kept SELECT s.[GUID] FROM {copier.Table(t)} s JOIN [{t}] t ON t.[GUID] = s.[GUID];")), ct);
        var counts = new Dictionary<string, int>();
        foreach (var (table, parent) in DocumentRows.Tables.Where(t => copier.Exists(t.Table)))
            counts[table] = await copier.CopyAsync(table, ct, parent is null ? null : $"s.[{parent}] NOT IN (SELECT id FROM #kept)");
        await CopyValuesAsync(copier, ct);
        return new MergedFileRow(file.Name, counts["ce000"], counts["bu000"], cards);
    }

    /// <summary>قيم الحقول الإضافية، للمجموعات التي لها في الملفين الجدول نفسه.</summary>
    private async Task CopyValuesAsync(RowCopier copier, CancellationToken ct)
    {
        var tables = await connection.RowsAsync($"""
            SELECT DISTINCT t.[CFGroup_Table] AS name FROM [CFMapping000] t JOIN {copier.Table("CFMapping000")} s
                ON s.[CFGroup_Guid] = t.[CFGroup_Guid] AND s.[CFGroup_Table] = t.[CFGroup_Table] COLLATE DATABASE_DEFAULT
            WHERE t.[CFGroup_Table] LIKE N'CF[_]Value[0-9]%'
            """, ct);
        foreach (var table in tables.Select(r => (string)r["name"]!).Where(copier.Exists))
            await copier.CopyAsync(table, ct, key: ["Orginal_Guid"]);
    }

    // ── ما لا يُحسب ──────────────────────────────────────────────────────────

    private async Task ExcludeAsync(MergeSource file, int position, CancellationToken ct)
    {
        var database = $"{Quote(file.Name)}.dbo.";
        await connection.ExecuteAsync($"INSERT INTO #origin SELECT [GUID], @position FROM {database}[ce000];", ct, ("@position", position));
        var count = 0;
        if (file.IsContinuation)
            count += await connection.ExecuteAsync($"""
                INSERT INTO #openings SELECT CAST([Asc2] AS uniqueidentifier), [Item],
                    CASE WHEN [Asc3] LIKE N'{GuidPattern}' THEN CAST([Asc3] AS uniqueidentifier) END
                FROM {database}[mc000] WHERE [Type] = 36 AND [Asc2] LIKE N'{GuidPattern}';
                """, ct);
        if (file.ExcludeFirstPeriodBills)
            count += await connection.ExecuteAsync($"""
                INSERT INTO #openings SELECT u.[GUID], 1, NULL FROM {database}[bu000] u JOIN {database}[bt000] t ON t.[GUID] = u.[TypeGUID]
                WHERE t.[Type] = 2 AND t.[SortNum] = 1;
                """, ct);
        foreach (var entry in file.ExcludedEntries)
            count += await connection.ExecuteAsync("INSERT INTO #openings VALUES (@entry, 2, NULL);", ct, ("@entry", entry));
        await connection.ExecuteAsync("INSERT INTO #gone SELECT DISTINCT id FROM #openings WHERE id NOT IN (SELECT id FROM #gone);", ct);
        if (file.IsContinuation && count == 0)
            _withoutOpenings.Add(file.Name);
    }

    private const string GuidPattern = "________-____-____-____-____________";

    /// <summary>قيد إصدار الورقة نفسها في ملفين: يبقى الأحدث.</summary>
    private Task ExcludeRepeatedIssuesAsync(CancellationToken ct) =>
        connection.ExecuteAsync("""
            INSERT INTO #gone SELECT DISTINCT r.[EntryGUID] FROM [er000] r JOIN #origin o ON o.entry = r.[EntryGUID]
            WHERE r.[ParentType] = 5 AND r.[EntryGUID] NOT IN (SELECT id FROM #gone) AND EXISTS (
                SELECT 1 FROM [er000] x JOIN #origin p ON p.entry = x.[EntryGUID]
                WHERE x.[ParentType] = 5 AND x.[ParentGUID] = r.[ParentGUID] AND x.[EntryGUID] <> r.[EntryGUID] AND p.position < o.position);
            """, ct);

    /// <summary>ما سدّد استحقاقاً افتتاحياً يعود إلى الفاتورة نفسها في سنتها. الاستحقاق قد يكون مرّ بعدة سنوات.</summary>
    private Task RelinkSettlementsAsync(CancellationToken ct) =>
        connection.ExecuteAsync("""
            SELECT n.[GUID] AS old, x.[GUID] AS new INTO #lines FROM #openings o JOIN [en000] n ON n.[ParentGUID] = o.id
            CROSS APPLY (SELECT TOP 1 l.[GUID] FROM [en000] l WHERE l.[AccountGUID] = n.[AccountGUID]
                AND ((l.[Debit] > 0 AND n.[Debit] > 0) OR (l.[Credit] > 0 AND n.[Credit] > 0))
                AND (l.[ParentGUID] = o.source OR l.[ParentGUID] IN (SELECT [EntryGUID] FROM [er000] WHERE [ParentGUID] = o.source))
                ORDER BY l.[Debit] + l.[Credit] DESC) x
            WHERE o.item = 3 AND o.source IS NOT NULL AND x.[GUID] <> n.[GUID];
            DECLARE @left int; SET @left = 50;
            WHILE @left > 0
            BEGIN
                UPDATE b SET [DebtGUID] = l.new FROM [bp000] b JOIN #lines l ON l.old = b.[DebtGUID];
                DECLARE @changed int; SET @changed = @@ROWCOUNT;
                UPDATE b SET [PayGUID] = l.new FROM [bp000] b JOIN #lines l ON l.old = b.[PayGUID];
                SET @left = CASE WHEN @changed + @@ROWCOUNT = 0 THEN 0 ELSE @left - 1 END;
            END;
            DROP TABLE #lines;
            """, ct);
}
