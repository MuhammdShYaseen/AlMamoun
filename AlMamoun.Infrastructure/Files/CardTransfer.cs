using System.Data.Common;
using AlMamoun.Contracts.DTOs.Files;
using AlMamoun.Domain.Common;
using AlMamoun.Infrastructure.DatabaseBackup;
using AlMamoun.Kernel.Enums;
using AlMamoun.Kernel.Resources;

namespace AlMamoun.Infrastructure.Files;

/// <summary>
/// نقل البطاقات الناقصة من ملف آخر. المصدر: prcWithDrawCardToMainFile، ويُضاف هنا ما تحتاجه البطاقة، فلا تبقى معلّقة بأب أو حساب غير موجود.
/// </summary>
internal static class CardTransfer
{
    public static string TableOf(LinkedCardKind kind) => kind switch
    {
        LinkedCardKind.Account => "ac000",
        LinkedCardKind.CostCenter => "co000",
        LinkedCardKind.Customer => "cu000",
        LinkedCardKind.MaterialGroup => "gr000",
        LinkedCardKind.Material => "mt000",
        LinkedCardKind.Store => "st000",
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };

    private static readonly string[] Tables = ["my000", "co000", "ac000", "cu000", "gr000", "mt000", "st000"];

    /// <summary>البطاقة لا تعمل دون هذه.</summary>
    private static readonly (string Table, string Column, string Needed)[] Needs =
    [
        ("ac000", "ParentGUID", "ac000"), ("ac000", "FinalGUID", "ac000"), ("ac000", "CurrencyGUID", "my000"), ("co000", "ParentGUID", "co000"),
        ("cu000", "AccountGUID", "ac000"), ("gr000", "ParentGUID", "gr000"), ("mt000", "GroupGUID", "gr000"), ("mt000", "CurrencyGUID", "my000"),
        ("st000", "ParentGUID", "st000"), ("st000", "AccountGUID", "ac000")
    ];

    public static async Task<List<LinkedCardResponse>> GetMissingAsync(DbConnection connection, string source, LinkedCardKind kind, CancellationToken ct)
    {
        var copier = new RowCopier(connection, source);
        await copier.PrepareAsync(new Dictionary<Guid, Guid>(), ct);
        var isCustomer = kind == LinkedCardKind.Customer;
        var rows = await connection.RowsAsync($"""
            SELECT s.[GUID] AS id, {(isCustomer ? "N''" : "s.[Code]")} AS code, s.[{(isCustomer ? "CustomerName" : "Name")}] AS name, s.[LatinName] AS latin
            FROM {copier.MissingCards(TableOf(kind))} ORDER BY code, name
            """, ct);
        return rows.ConvertAll(r => new LinkedCardResponse(kind, (Guid)r["id"]!, r["code"] as string ?? "", LocalName.Of(r["name"] as string ?? "", r["latin"] as string ?? "")));
    }

    /// <summary>كله أو لا شيء: يعمل داخل transaction واحدة.</summary>
    public static async Task<TransferCardsResult> RunAsync(DbConnection connection, string source, TransferCardsRequest request, CancellationToken ct)
    {
        var copier = new RowCopier(connection, source);
        await copier.PrepareAsync(new Dictionary<Guid, Guid>(), ct);
        var chosen = request.CardIds is null ? "" : $" AND s.[GUID] IN ({string.Join(", ", request.CardIds.Append(Guid.Empty).Select(id => $"'{id}'"))})";
        foreach (var kind in request.Kinds.Distinct())
            await connection.ExecuteAsync($"INSERT INTO #new SELECT s.[GUID] FROM {copier.MissingCards(TableOf(kind))}{chosen};", ct);
        while (await AddNeededAsync() > 0) { }

        var counts = new Dictionary<string, int>();
        foreach (var table in Tables)
        {
            var last = await connection.ScalarAsync<int>($"SELECT ISNULL(MAX([Number]), 0) FROM [{table}]", ct);
            counts[table] = await copier.CopyAsync(table, ct, "s.[GUID] IN (SELECT id FROM #new)");
            await connection.ExecuteAsync(
                $"WITH added AS (SELECT [Number], ROW_NUMBER() OVER (ORDER BY [Number]) AS position FROM [{table}] WHERE [GUID] IN (SELECT id FROM #new)) UPDATE added SET [Number] = @last + position;",
                ct, ("@last", last));
        }
        await copier.CopyAsync("ci000", ct, "s.[ParentGUID] IN (SELECT id FROM #new)");
        await copier.CopyAsync("md000", ct, "s.[ParentGUID] IN (SELECT id FROM #new)");
        await copier.CopyAsync("ma000", ct, "s.[ObjGUID] IN (SELECT id FROM #new) AND s.[BillTypeGUID] IN (SELECT [GUID] FROM [bt000])");

        await connection.ExecuteAsync("""
            UPDATE [ac000] SET [Debit] = 0, [Credit] = 0, [InitDebit] = 0, [InitCredit] = 0 WHERE [GUID] IN (SELECT id FROM #new);
            UPDATE [co000] SET [Debit] = 0, [Credit] = 0 WHERE [GUID] IN (SELECT id FROM #new);
            UPDATE [mt000] SET [Qty] = 0 WHERE [GUID] IN (SELECT id FROM #new);
            """, ct);
        await ClearDanglingAsync(connection, copier, ct);
        // عدد فروع كل حساب، ومنها الحسابات التي كانت هنا وصار تحتها حساب منقول
        await connection.ExecuteAsync("""
            WITH counted AS (SELECT a.[NSons], (SELECT COUNT(*) FROM [ac000] c WHERE c.[ParentGUID] = a.[GUID]) + (SELECT COUNT(*) FROM [ac000] c WHERE c.[FinalGUID] = a.[GUID])
                + (SELECT COUNT(*) FROM [ci000] c WHERE c.[ParentGUID] = a.[GUID]) AS children FROM [ac000] a)
            UPDATE counted SET [NSons] = children WHERE [NSons] <> children;
            """, ct);
        await SetBranchesAsync(connection, ct);
        await EnsureParentsAreFreeAsync(connection, ct);
        return new TransferCardsResult(counts["ac000"], counts["co000"], counts["cu000"], counts["gr000"], counts["mt000"], counts["st000"], counts["my000"]);

        async Task<int> AddNeededAsync()
        {
            var added = 0;
            foreach (var (table, column, needed) in Needs)
                added += await NeedAsync(needed, $"SELECT c.[{column}] FROM {copier.Table(table)} c JOIN #new n ON n.id = c.[GUID]");
            // حسابات الحساب التوزيعي أو التجميعي، ومواد المادة التجميعية
            added += await NeedAsync("ac000", $"SELECT c.[SonGUID] FROM {copier.Table("ci000")} c JOIN #new n ON n.id = c.[ParentGUID]");
            added += await NeedAsync("mt000", $"SELECT c.[MatGUID] FROM {copier.Table("md000")} c JOIN #new n ON n.id = c.[ParentGUID]");
            return added;
        }

        Task<int> NeedAsync(string table, string ids) => connection.ExecuteAsync(
            $"INSERT INTO #new SELECT s.[GUID] FROM {copier.MissingCards(table)} AND s.[GUID] IN ({ids}) AND s.[GUID] NOT IN (SELECT id FROM #new);", ct);
    }

    /// <summary>إشارة إلى شيء لم يُنقل، كصورة أو مركز كلفة افتراضي، تُفرّغ.</summary>
    private static async Task ClearDanglingAsync(DbConnection connection, RowCopier copier, CancellationToken ct)
    {
        var known = string.Concat(Tables.Append("br000").Append("us000").Select(t => $" AND NOT EXISTS (SELECT 1 FROM [{t}] k WHERE k.[GUID] = c.[0])"));
        foreach (var table in Tables)
            foreach (var column in copier.GuidColumns(table))
                await connection.ExecuteAsync(
                    $"UPDATE c SET [{column}] = 0x0 FROM [{table}] c WHERE c.[GUID] IN (SELECT id FROM #new) AND c.[{column}] <> 0x0{known.Replace("[0]", $"[{column}]")};", ct);
    }

    /// <summary>البطاقة تظهر في فروعها إذا كانت هنا، وإلا ففي الفرع الافتراضي. انظر Branch.DefaultOf.</summary>
    private static async Task SetBranchesAsync(DbConnection connection, CancellationToken ct)
    {
        foreach (var table in Tables.Where(t => t != "cu000"))
            await connection.ExecuteAsync($"""
                DECLARE @all bigint, @default bigint;
                SELECT @all = SUM(POWER(CAST(2 AS bigint), [Number] - 1)) FROM [br000] WHERE [Number] BETWEEN 1 AND 62;
                SELECT @default = POWER(CAST(2 AS bigint), MIN([Number]) - 1) FROM [br000] b WHERE NOT EXISTS (SELECT 1 FROM [br000] c WHERE c.[ParentGUID] = b.[GUID]);
                IF (SELECT COUNT(*) FROM [br000]) < 2 SELECT @all = 0, @default = 0;
                UPDATE [{table}] SET [branchMask] = CASE WHEN [branchMask] & @all = 0 THEN @default ELSE [branchMask] & @all END WHERE [GUID] IN (SELECT id FROM #new);
                """, ct);
    }

    /// <summary>حساب عليه قيود لا يصير رئيسياً بإضافة حساب تحته، وكذلك المستودع ومركز الكلفة.</summary>
    private static async Task EnsureParentsAreFreeAsync(DbConnection connection, CancellationToken ct)
    {
        foreach (var (table, used) in new[]
        {
            ("ac000", "SELECT 1 FROM [en000] u WHERE u.[AccountGUID] = p.[GUID]"), ("co000", "SELECT 1 FROM [en000] u WHERE u.[CostGUID] = p.[GUID]"),
            ("st000", "SELECT 1 FROM [bi000] u WHERE u.[StoreGUID] = p.[GUID]")
        })
            if (await connection.ScalarAsync<string>($"""
                SELECT TOP 1 p.[Code] + N' - ' + p.[Name] FROM [{table}] c JOIN [{table}] p ON p.[GUID] = c.[ParentGUID]
                WHERE c.[GUID] IN (SELECT id FROM #new) AND p.[GUID] NOT IN (SELECT id FROM #new) AND EXISTS ({used})
                  AND NOT EXISTS (SELECT 1 FROM [{table}] s WHERE s.[ParentGUID] = p.[GUID] AND s.[GUID] NOT IN (SELECT id FROM #new))
                """, ct) is { } parent)
                throw new DomainException("TransferParent", Messages.TransferParentUsed, parent);
    }
}
