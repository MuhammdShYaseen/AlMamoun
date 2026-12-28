using System.Data.Common;
using AlMamoun.Infrastructure.DatabaseBackup;
using AlMamoun.Infrastructure.Years;

namespace AlMamoun.Infrastructure.Files;

/// <summary>جداول المستندات وتوابعها، وما يلزم بعد إضافة مستندات أو حذفها دفعة واحدة. كل جدول حركات جديد يُضاف هنا وإلى YearCleaner.</summary>
internal static class DocumentRows
{
    /// <summary>
    /// كل جداول المستندات. Parent: صاحب الصف، إذا كان مما يبقى في السنة الجديدة (طلبية أو ورقة أو بطاقة تخصيص)،
    /// فتوابعه تؤخذ من الملف الأحدث كاملة، ولا يعود إليها ما حُذف فيه.
    /// </summary>
    public static readonly (string Table, string? Parent)[] Tables =
    [
        ("ce000", null), ("en000", null), ("er000", null), ("py000", null), ("CheckAcc000", null), ("Ages000", null),
        ("bu000", null), ("bi000", "ParentGUID"), ("di000", "ParentGUID"), ("pt000", "RefGUID"), ("ti000", "ParentGUID"), ("bp000", null),
        ("bmd000", null), ("AssemBill000", null), ("BillColected000", null), ("BillCopied000", null), ("BillOperationState000", null), ("BillRelations000", null),
        ("BillRel000", null), ("lbRel000", null), ("lbf000", null), ("ContractBillItems000", null), ("SOContractPeriodEntries000", null),
        ("snc000", null), ("snt000", null), ("sn000", null), ("ts000", null), ("RecostMaterials000", null), ("InvReconcileHeader000", null),
        ("InvReconcileItem000", null), ("km000", null), ("ki000", null),
        ("ch000", null), ("ChequeHistory000", "ChequeGUID"), ("ColCh000", null), ("AccCostNewRatio000", "ParentGUID"),
        ("ORADDINFO000", "ParentGuid"), ("ori000", "POGUID"), ("ORREL000", "ORGuid"), ("DOCACH000", "OrderGuid"), ("OrderApprovals000", "OrderGuid"),
        ("OrderApprovalStates000", "ParentGUID"), ("MGRAPP000", "OrderGUID"), ("OrderPayments000", "BillGuid"), ("OrderTimeSchedule000", "OrderGUID"),
        ("OrderTimeScheduleItems000", "OTSParent"), ("OrdersStatesDelays000", "OrderGUID"), ("ppo000", null), ("ppi000", "PPOGuid"),
        ("Allotment000", null), ("Allocations000", "AllotmentGuid"), ("AllocationEntries000", null)
    ];

    /// <summary>أصحاب التوابع أعلاه.</summary>
    public static readonly string[] Parents = ["bu000", "ch000", "Allotment000", "OrderApprovals000", "OrderTimeSchedule000", "pt000", "ppo000"];

    /// <summary>كل عمود يجعل الصف تابعاً لمستند حُذف.</summary>
    private static readonly (string Table, string Column)[] Links =
    [
        ("en000", "ParentGUID"), ("er000", "EntryGUID"), ("er000", "ParentGUID"), ("bi000", "ParentGUID"), ("di000", "ParentGUID"), ("pt000", "RefGUID"),
        ("ti000", "ParentGUID"), ("bp000", "DebtGUID"), ("bp000", "PayGUID"), ("Ages000", "RefGUID"), ("snt000", "biGUID"), ("bmd000", "BiGUID"),
        ("AssemBill000", "FinalBillGuid"), ("BillRelations000", "BillGuid"), ("BillRelations000", "RelatedBillGuid"), ("BillRel000", "BillGUID"),
        ("lbRel000", "BillGUID"), ("lbf000", "BillGUID"), ("ContractBillItems000", "BillItemGuid"), ("SOContractPeriodEntries000", "EntryGUID"),
        ("ts000", "OutBillGUID"), ("ts000", "InBillGUID"), ("RecostMaterials000", "InBillGuid"), ("RecostMaterials000", "OutBillGuid"),
        ("ki000", "ParentGUID"), ("ChequeHistory000", "ChequeGUID"), ("ColCh000", "ChGUID"), ("AccCostNewRatio000", "ParentGUID"), ("AllocationEntries000", "BondGuid"),
        ("ORADDINFO000", "ParentGuid"), ("ori000", "POGUID"), ("ori000", "BuGuid"), ("ORREL000", "ORGuid"), ("ORREL000", "ParentGuid"), ("DOCACH000", "OrderGuid"),
        ("OrderApprovals000", "OrderGuid"), ("OrderApprovalStates000", "ParentGUID"), ("MGRAPP000", "OrderGUID"), ("OrderPayments000", "BillGuid"),
        ("OrderTimeSchedule000", "OrderGUID"), ("OrderTimeScheduleItems000", "OTSParent"), ("OrdersStatesDelays000", "OrderGUID"),
        ("ppi000", "SOGuid")
    ];

    /// <summary>يحذف المستندات التي في #gone، وقيودها، وكل ما يتبعها.</summary>
    /// <returns>عدد ما أُلغي من ربط الدفعات.</returns>
    public static async Task<int> RemoveAsync(DbConnection connection, CancellationToken ct)
    {
        await connection.ExecuteAsync("""
            INSERT INTO #gone SELECT DISTINCT [EntryGUID] FROM [er000] WHERE [ParentGUID] IN (SELECT id FROM #gone) AND [EntryGUID] NOT IN (SELECT id FROM #gone);
            INSERT INTO #gone SELECT DISTINCT [ParentGUID] FROM [er000] WHERE [EntryGUID] IN (SELECT id FROM #gone)
                AND [ParentGUID] IN (SELECT [GUID] FROM [py000]) AND [ParentGUID] NOT IN (SELECT id FROM #gone);
            """, ct);
        // الصف التابع قد تتبعه صفوف أخرى، فيدخل معرّفه في القائمة قبل حذفها
        foreach (var (table, column) in new[]
        {
            ("en000", "ParentGUID"), ("bi000", "ParentGUID"), ("pt000", "RefGUID"), ("OrderPayments000", "BillGuid"), ("ORADDINFO000", "ParentGuid"),
            ("OrderApprovals000", "OrderGuid"), ("OrderTimeSchedule000", "OrderGUID")
        })
            await connection.ExecuteAsync(
                $"INSERT INTO #gone SELECT [GUID] FROM [{table}] WHERE [{column}] IN (SELECT id FROM #gone) AND [GUID] NOT IN (SELECT id FROM #gone);", ct);

        var settlements = 0;
        foreach (var (table, column) in Links)
        {
            var count = await connection.ExecuteAsync($"DELETE FROM [{table}] WHERE [{column}] IN (SELECT id FROM #gone);", ct);
            settlements += table == "bp000" ? count : 0;
        }
        foreach (var table in new[] { "ce000", "bu000", "py000", "ch000", "km000" })
            await connection.ExecuteAsync($"DELETE FROM [{table}] WHERE [GUID] IN (SELECT id FROM #gone);", ct);
        await connection.ExecuteAsync("""
            DELETE FROM [ppo000] WHERE [POGuid] IN (SELECT id FROM #gone);
            DELETE FROM [ppi000] WHERE [PPOGuid] NOT IN (SELECT [GUID] FROM [ppo000]);
            DELETE FROM [snc000] WHERE [GUID] NOT IN (SELECT [ParentGUID] FROM [snt000]);
            """, ct);
        await YearCleaner.RemoveOrphanValuesAsync(connection, ct);
        return settlements;
    }

    /// <summary>الكميات في المستودعات وبطاقات المواد والأرقام التسلسلية، من الفواتير المرحّلة. الطلبيات والخدمات لا تدخل.</summary>
    public static Task RebuildStockAsync(DbConnection connection, CancellationToken ct) =>
        connection.ExecuteAsync("""
            SELECT bi.[GUID] AS id, bi.[MatGUID] AS mat, CASE WHEN bi.[StoreGUID] = 0x0 THEN bu.[StoreGUID] ELSE bi.[StoreGUID] END AS store,
                CASE WHEN bt.[bIsInput] = 1 THEN 1 ELSE -1 END AS side, (bi.[Qty] + bi.[BonusQnt]) * CASE WHEN bt.[bIsInput] = 1 THEN 1 ELSE -1 END AS qty
            INTO #stock
            FROM [bi000] bi JOIN [bu000] bu ON bu.[GUID] = bi.[ParentGUID] JOIN [bt000] bt ON bt.[GUID] = bu.[TypeGUID] JOIN [mt000] mt ON mt.[GUID] = bi.[MatGUID]
            WHERE bu.[IsPosted] = 1 AND bt.[Type] NOT IN (5, 6) AND mt.[Type] <> 1;

            TRUNCATE TABLE [ms000];
            INSERT INTO [ms000] ([GUID], [MatGUID], [StoreGUID], [Qty], [Book]) SELECT NEWID(), mat, store, SUM(qty), 0 FROM #stock GROUP BY mat, store;
            UPDATE mt SET [Qty] = ISNULL(s.qty, 0) FROM [mt000] mt LEFT JOIN (SELECT mat, SUM(qty) AS qty FROM #stock GROUP BY mat) s ON s.mat = mt.[GUID];
            UPDATE c SET [Qty] = ISNULL(s.qty, 0) FROM [snc000] c
            LEFT JOIN (SELECT t.[ParentGUID] AS id, SUM(k.side) AS qty FROM [snt000] t JOIN #stock k ON k.id = t.[biGUID] GROUP BY t.[ParentGUID]) s ON s.id = c.[GUID];
            DROP TABLE #stock;
            """, ct);
}
