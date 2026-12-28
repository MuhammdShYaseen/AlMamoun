using System.Data.Common;
using AlMamoun.Infrastructure.DatabaseBackup;

namespace AlMamoun.Infrastructure.Files;

/// <summary>
/// يبقي في نسخة الملف فرعاً واحداً. المصدر: prcBranch_dedicateDB، لكنه يحذف كل بطاقة ليست للفرع، وهنا تبقى البطاقة التي ما زال شيء يشير إليها.
/// </summary>
internal static class BranchCleaner
{
    private static readonly (string Table, string Column)[] Documents =
        [("bu000", "Branch"), ("ce000", "Branch"), ("py000", "BranchGUID"), ("ch000", "BranchGUID"), ("km000", "BranchGUID")];

    private static readonly string[] Cards = ["ac000", "co000", "st000", "gr000", "mt000", "bt000", "nt000", "et000", "DiscountTypes000", "SpecialOffers000"];

    /// <returns>عدد المستندات التي حُذفت.</returns>
    public static async Task<int> RunAsync(DbConnection connection, Guid branchId, long mask, bool ownsUnassigned, CancellationToken ct)
    {
        await connection.ExecuteAsync("CREATE TABLE #gone (id uniqueidentifier PRIMARY KEY); CREATE TABLE #used (id uniqueidentifier PRIMARY KEY);", ct);
        var removed = 0;
        foreach (var (table, column) in Documents)
            removed += await connection.ExecuteAsync(
                $"INSERT INTO #gone SELECT [GUID] FROM [{table}] WHERE [{column}] <> @branch{(ownsUnassigned ? $" AND [{column}] <> 0x0" : "")};", ct, ("@branch", branchId));
        await DocumentRows.RemoveAsync(connection, ct);

        // حذف بطاقة قد يترك أباها أو مجموعتها بلا استعمال، فتُعاد الجولة حتى لا يبقى شيء
        var references = await ReferencesAsync(connection, ct);
        while (await RemoveCardsAsync() > 0) { }
        await connection.ExecuteAsync("""
            DELETE FROM [md000] WHERE [ParentGUID] NOT IN (SELECT [GUID] FROM [mt000]);
            DELETE FROM [ci000] WHERE [ParentGUID] NOT IN (SELECT [GUID] FROM [ac000]);
            UPDATE [br000] SET [ParentGUID] = 0x0 WHERE [GUID] = @branch;
            DELETE FROM [br000] WHERE [GUID] <> @branch;
            """, ct, ("@branch", branchId));
        await DocumentRows.RebuildStockAsync(connection, ct);
        return removed;

        async Task<int> RemoveCardsAsync()
        {
            await connection.ExecuteAsync("TRUNCATE TABLE #used;", ct);
            foreach (var reference in references)
                await connection.ExecuteAsync(reference, ct);
            // الزبون يظهر حيث يظهر حسابه
            var count = await connection.ExecuteAsync("""
                DELETE FROM [cu000] WHERE [GUID] NOT IN (SELECT id FROM #used)
                    AND [AccountGUID] IN (SELECT [GUID] FROM [ac000] WHERE [branchMask] <> 0 AND [branchMask] & @mask = 0);
                """, ct, ("@mask", mask));
            foreach (var table in Cards)
                count += await connection.ExecuteAsync(
                    $"DELETE FROM [{table}] WHERE {(ownsUnassigned ? "[branchMask] <> 0 AND " : "")}[branchMask] & @mask = 0 AND [GUID] NOT IN (SELECT id FROM #used);",
                    ct, ("@mask", mask));
            return count;
        }
    }

    /// <summary>أمر لكل جدول يجمع في #used كل معرّف يشير إليه صف فيه.</summary>
    private static async Task<List<string>> ReferencesAsync(DbConnection connection, CancellationToken ct)
    {
        var rows = await connection.RowsAsync("""
            SELECT t.name AS [Table], c.name AS [Column] FROM sys.tables t JOIN sys.columns c ON c.object_id = t.object_id
            WHERE c.system_type_id = 36 AND c.name <> 'GUID' AND EXISTS (SELECT 1 FROM sys.partitions p WHERE p.object_id = t.object_id AND p.index_id IN (0, 1) AND p.rows > 0)
            """, ct);
        var result = rows.ConvertAll(r => $"""
            INSERT INTO #used SELECT DISTINCT c.[{r["Column"]}] FROM [{r["Table"]}] c
            WHERE c.[{r["Column"]}] <> 0x0 AND NOT EXISTS (SELECT 1 FROM #used u WHERE u.id = c.[{r["Column"]}]);
            """);
        // حسابات محفوظة في الخيارات، كحساب ناتج السنة
        result.Add("""
            INSERT INTO #used SELECT DISTINCT CAST(o.[Value] AS uniqueidentifier) FROM [op000] o
            WHERE LEN(o.[Value]) = 36 AND o.[Value] LIKE N'________-____-____-____-____________' AND o.[Value] NOT LIKE N'%[^0-9A-Fa-f-]%'
              AND NOT EXISTS (SELECT 1 FROM #used u WHERE u.id = CASE WHEN o.[Value] LIKE N'________-____-____-____-____________' AND o.[Value] NOT LIKE N'%[^0-9A-Fa-f-]%' THEN CAST(o.[Value] AS uniqueidentifier) END);
            """);
        return result;
    }
}
