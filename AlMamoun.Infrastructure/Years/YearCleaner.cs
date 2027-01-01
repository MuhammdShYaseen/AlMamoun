using System.Data.Common;
using AlMamoun.Application.Years;
using AlMamoun.Infrastructure.DatabaseBackup;

namespace AlMamoun.Infrastructure.Years;

/// <summary>
/// يفرّغ نسخة الملف من حركات السنة المنتهية، ويبقي البطاقات والأنماط والإعدادات. المصدر: prcReTrance و prcCopyOrder و allotmentRecycle،
/// لكنها تنسخ المطلوب إلى ملف فارغ، وهنا يُحذف غير المطلوب من نسخة كاملة، فلا تضيع بطاقة أُضيف جدولها بعدها.
/// </summary>
internal static class YearCleaner
{
    /// <summary>جداول حركات وتوابعها، تُفرّغ كلها.</summary>
    private static readonly string[] Movements =
    [
        // القيود والسندات
        "ce000", "en000", "er000", "py000", "CheckAcc000", "Ages000", "AllocationEntries000",
        // توابع الفواتير
        "bmd000", "AssemBill000", "BillColected000", "BillCopied000", "BillOperationState000", "BillRelations000", "BillRel000", "lbRel000", "lbf000",
        "ContractBillItems000", "SOContractPeriodEntries000",
        // المستودعات
        "ms000", "snc000", "snt000", "sn000", "ts000", "RecostMaterials000", "InvReconcileHeader000", "InvReconcileItem000", "km000", "ki000",
        // دفعات الأوراق المقبوضة جزئياً
        "ColCh000",
        // سجل العمليات يخص مستندات السنة المنتهية
        "lg000",
        // مراسلات المستخدمين، الحالية والقديمة، تبقى في ملف سنتها
        "SentUserMessage000", "ReceivedUserMessage000", "UserMessagesLog000", "MsgHeader000", "MsgDetail000"
    ];

    public static async Task CleanAsync(DbConnection connection, YearKeep keep, CancellationToken ct)
    {
        await connection.ExecuteAsync("CREATE TABLE #orders (id uniqueidentifier PRIMARY KEY); CREATE TABLE #cheques (id uniqueidentifier PRIMARY KEY);", ct);
        await FillAsync("#orders", keep.Orders);
        await FillAsync("#cheques", keep.Cheques);

        await connection.ExecuteAsync(string.Join("\n", Movements.Select(t => $"TRUNCATE TABLE [{t}];")), ct);
        await connection.ExecuteAsync("""
            DELETE FROM [bu000] WHERE [GUID] NOT IN (SELECT id FROM #orders);
            DELETE FROM [bi000] WHERE [ParentGUID] NOT IN (SELECT [GUID] FROM [bu000]);
            DELETE FROM [di000] WHERE [ParentGUID] NOT IN (SELECT [GUID] FROM [bu000]);
            DELETE FROM [pt000] WHERE [Type] = 3 AND [RefGUID] NOT IN (SELECT [GUID] FROM [bu000]);
            DELETE FROM [ti000] WHERE [ParentGUID] NOT IN (SELECT [GUID] FROM [pt000]);

            DELETE FROM [ORADDINFO000] WHERE [ParentGuid] NOT IN (SELECT id FROM #orders);
            DELETE FROM [ori000] WHERE [POGUID] NOT IN (SELECT id FROM #orders);
            DELETE FROM [ORREL000] WHERE [ORGuid] NOT IN (SELECT id FROM #orders) OR [ParentGuid] NOT IN (SELECT id FROM #orders);
            DELETE FROM [DOCACH000] WHERE [OrderGuid] NOT IN (SELECT id FROM #orders);
            DELETE FROM [OrderApprovals000] WHERE [OrderGuid] NOT IN (SELECT id FROM #orders);
            DELETE FROM [OrderApprovalStates000] WHERE [ParentGUID] NOT IN (SELECT [GUID] FROM [OrderApprovals000]);
            DELETE FROM [MGRAPP000] WHERE [OrderGUID] NOT IN (SELECT id FROM #orders);
            DELETE FROM [OrderPayments000] WHERE [BillGuid] NOT IN (SELECT id FROM #orders);
            DELETE FROM [OrderTimeSchedule000] WHERE [OrderGUID] NOT IN (SELECT id FROM #orders);
            DELETE FROM [OrderTimeScheduleItems000] WHERE [OTSParent] NOT IN (SELECT [GUID] FROM [OrderTimeSchedule000]);
            DELETE FROM [OrdersStatesDelays000] WHERE [OrderGUID] NOT IN (SELECT id FROM #orders);
            DELETE FROM [bp000] WHERE [DebitType] <> 1
                OR ([DebtGUID] NOT IN (SELECT [GUID] FROM [OrderPayments000]) AND [DebtGUID] NOT IN (SELECT [GUID] FROM [ORADDINFO000]));
            DELETE FROM [ppo000] WHERE [POGuid] <> 0x0 AND [POGuid] NOT IN (SELECT id FROM #orders);
            DELETE FROM [ppi000] WHERE [PPOGuid] NOT IN (SELECT [GUID] FROM [ppo000]) OR [SOGuid] NOT IN (SELECT id FROM #orders);
            DELETE FROM [ppo000] WHERE [GUID] NOT IN (SELECT [PPOGuid] FROM [ppi000]);
            UPDATE [ori000] SET [bIsRecycled] = 1;
            UPDATE [ORADDINFO000] SET [Add2] = N'1';

            DELETE FROM [ch000] WHERE [GUID] NOT IN (SELECT id FROM #cheques);
            DELETE FROM [ChequeHistory000] WHERE [ChequeGUID] NOT IN (SELECT id FROM #cheques);
            DELETE FROM [AccCostNewRatio000] WHERE [ParentGUID] NOT IN (SELECT [GUID] FROM [bu000])
                AND [ParentGUID] NOT IN (SELECT [GUID] FROM [ch000]) AND [ParentGUID] NOT IN (SELECT [GUID] FROM [bt000]);

            DELETE FROM [Allocations000] WHERE [ToMonth] <= @end;
            DELETE FROM [Allotment000] WHERE [GUID] NOT IN (SELECT [AllotmentGuid] FROM [Allocations000]);
            UPDATE [Allocations000] SET [EntryGenrated] = 0;

            UPDATE [ac000] SET [Debit] = 0, [Credit] = 0;
            UPDATE [co000] SET [Debit] = 0, [Credit] = 0;
            UPDATE [mt000] SET [Qty] = 0;
            DELETE FROM [mc000] WHERE [Type] = 36;
            DROP TABLE #orders; DROP TABLE #cheques;
            """, ct, ("@end", keep.PeriodEnd));

        await RemoveOrphanValuesAsync(connection, ct);

        async Task FillAsync(string table, IReadOnlyCollection<Guid> ids)
        {
            foreach (var chunk in ids.Distinct().Chunk(500))
                await connection.ExecuteAsync($"INSERT INTO {table} (id) VALUES {string.Join(", ", chunk.Select(id => $"('{id}')"))};", ct);
        }
    }

    /// <summary>قيم الحقول الإضافية للمستندات التي حُذفت. المصدر: prcCopyCFsValueTablesItems.</summary>
    public static Task RemoveOrphanValuesAsync(DbConnection connection, CancellationToken ct) =>
        connection.ExecuteAsync("""
            DECLARE @sql nvarchar(max);
            SET @sql = N'';
            SELECT @sql = @sql + N'DELETE FROM ' + QUOTENAME(m.[CFGroup_Table]) + N' WHERE [Orginal_Table] = N''' + REPLACE(m.[Orginal_Table], N'''', N'''''')
                + N''' AND [Orginal_Guid] NOT IN (SELECT [GUID] FROM ' + QUOTENAME(LTRIM(RTRIM(m.[Orginal_Table]))) + N');'
            FROM [CFMapping000] m
            WHERE m.[CFGroup_Table] LIKE N'CF[_]Value[0-9]%' AND OBJECT_ID(QUOTENAME(m.[CFGroup_Table])) IS NOT NULL
                AND LTRIM(RTRIM(m.[Orginal_Table])) IN (N'bu000', N'py000');
            EXEC sp_executesql @sql;
            """, ct);

    /// <summary>
    /// يسجّل المستندات الافتتاحية، فيعرفها دمج السنوات ولا يحسب الرصيد مرتين. ومع كل استحقاق مستنده الأصلي في Asc3، وهذا إضافة هنا. المصدر: prcMultipt و prcGnerateMaturityBillEntris.
    /// </summary>
    public static async Task RegisterAsync(DbConnection connection, YearDocuments documents, CancellationToken ct)
    {
        var rows = documents.Bills.Select(id => (Id: id, Item: 1, Source: "")).Concat(documents.Entries.Select(id => (Id: id, Item: 2, Source: "")))
            .Concat(documents.Dues.Select(d => (d.Id, Item: 3, Source: d.SourceId.ToString().ToUpperInvariant())))
            .Select((d, i) => $"(36, {i + 1}, {d.Item}, N'{d.Id.ToString().ToUpperInvariant()}', N'{d.Source}')").ToList();
        foreach (var chunk in rows.Chunk(500))
            await connection.ExecuteAsync($"INSERT INTO [mc000] ([Type], [Number], [Item], [Asc2], [Asc3]) VALUES {string.Join(", ", chunk)};", ct);
    }
}
