using AlMamoun.Application.Security;
using System.Data;
using System.Data.Common;
using AlMamoun.Application.Files;
using AlMamoun.Application.Maintenance;
using AlMamoun.Contracts.DTOs.Files;
using AlMamoun.Contracts.DTOs.Settings;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Domain.Common;
using AlMamoun.Infrastructure.DataAccess.ContextDb;
using AlMamoun.Infrastructure.DatabaseBackup;
using AlMamoun.Kernel.Enums;
using AlMamoun.Kernel.Resources;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using static AlMamoun.Infrastructure.DatabaseBackup.DatabasePreparation;

namespace AlMamoun.Infrastructure.Files;

/// <summary>قواعد الملفات على السيرفر نفسه. الملف الآخر يُقرأ فقط في كل ما هنا.</summary>
public sealed class FileDatabases(AlMamounContext context, SqlServerBackupService databases, IServiceScopeFactory scopes) : IFileDatabases
{
    /// <summary>علامة على قاعدة الدمج، وقيمتها القاعدة التي أُنشئ منها.</summary>
    private const string MergedMarker = "AlMamoun.MergedFrom";

    public string Current => databases.Database;

    public void Switch(string database) => context.Database.SetConnectionString(databases.ConnectionStringOf(database));

    // ── القائمة ──────────────────────────────────────────────────────────────

    public Task<IReadOnlyList<FileDatabase>> GetListAsync(CancellationToken ct) => LoadAsync("", ct);

    public async Task<FileDatabase?> FindAsync(string database, CancellationToken ct) =>
        (await LoadAsync(" AND name = @name", ct, ("@name", database))).FirstOrDefault();

    private async Task<IReadOnlyList<FileDatabase>> LoadAsync(string where, CancellationToken ct, params (string Name, object Value)[] parameters)
    {
        await using var connection = await databases.OpenAsync(Current, ct);
        var all = await connection.RowsAsync(
            $"SELECT database_id AS id, name FROM sys.databases WHERE database_id > 4 AND state = 0 AND user_access = 0 AND HAS_DBACCESS(name) = 1{where} ORDER BY name",
            ct, parameters);
        var result = new List<FileDatabase>();
        foreach (var row in all)
        {
            // قاعدة توقفت أو حُذفت أثناء قراءتها تغلق الاتصال معها
            if (connection.State != ConnectionState.Open)
            {
                await connection.CloseAsync();
                await connection.OpenAsync(ct);
            }
            if (await ReadAsync(connection, (int)row["id"]!, (string)row["name"]!, ct) is { } database)
                result.Add(database);
        }
        return result;
    }

    /// <summary>أو null إذا لم تكن قاعدة ملف. وكذلك القاعدة التي توقفت أثناء القراءة.</summary>
    private async Task<FileDatabase?> ReadAsync(DbConnection connection, int id, string name, CancellationToken ct)
    {
        var db = Quote(name);
        try
        {
            if (await connection.ScalarAsync<int>("SELECT CASE WHEN OBJECT_ID(@options) IS NULL OR OBJECT_ID(@bills) IS NULL THEN 0 ELSE 1 END", ct,
                ("@options", $"{db}.dbo.op000"), ("@bills", $"{db}.dbo.bu000")) == 0)
                return null;
            var marks = (await connection.RowsAsync($"SELECT name, CAST(value AS nvarchar(300)) AS value FROM {db}.sys.extended_properties WHERE class = 0", ct))
                .ToDictionary(r => (string)r["name"]!, r => r["value"] as string ?? "", StringComparer.OrdinalIgnoreCase);
            var period = (await connection.RowsAsync(
                    $"SELECT [Name] AS name, [Value] AS value FROM {db}.dbo.[op000] WHERE [Type] = {(int)OptionScope.File} AND [Name] IN (N'AmnCfg_FPDate', N'AmnCfg_EPDate')", ct))
                .ToLookup(r => (string)r["name"]!, r => r["value"] as string, StringComparer.OrdinalIgnoreCase);
            return new FileDatabase(id, name, marks.GetValueOrDefault("AmnDBName", ""), marks.GetValueOrDefault("AmnDBVersion", ""),
                period["AmnCfg_FPDate"].FirstOrDefault(), period["AmnCfg_EPDate"].FirstOrDefault(), await StateAsync(name, ct), marks.GetValueOrDefault(MergedMarker, ""));
        }
        catch (DbException)
        {
            return null;
        }
    }

    private async Task<LinkedFileState> StateAsync(string name, CancellationToken ct)
    {
        await using var connection = await databases.OpenAsync(name, ct);
        if ((await FindMissingColumnsAsync(connection, context, ct)).Count > 0)
            return LinkedFileState.Incompatible;
        // الـ triggers الفعّالة علامة قاعدة البرنامج الأصلي. انظر UnitOfWork
        return await connection.ScalarAsync<int>("SELECT COUNT(*) FROM sys.triggers WHERE is_disabled = 0 AND is_ms_shipped = 0 AND parent_class = 1", ct) == 0
            ? LinkedFileState.Ready : LinkedFileState.NotPrepared;
    }

    // ── البطاقات والأنماط ────────────────────────────────────────────────────

    public async Task<IReadOnlyList<LinkedCardResponse>> GetMissingCardsAsync(string database, LinkedCardKind kind, CancellationToken ct)
    {
        await using var connection = await databases.OpenAsync(Current, ct);
        return await CardTransfer.GetMissingAsync(connection, database, kind, ct);
    }

    public async Task<TransferCardsResult> TransferCardsAsync(string database, TransferCardsRequest request, CancellationToken ct)
    {
        await using var connection = await databases.OpenAsync(Current, ct);
        // القفل نفسه الذي تأخذه عمليات الحفظ
        await connection.LockAsync(ct);
        try
        {
            if (await connection.ScalarAsync<int>("SELECT COUNT(*) FROM sys.triggers WHERE is_disabled = 0 AND is_ms_shipped = 0 AND parent_class = 1", ct) > 0)
                throw new DomainException("DatabaseNotPrepared", Messages.DatabaseNotPrepared);
            await connection.ExecuteAsync("SET XACT_ABORT ON; BEGIN TRANSACTION;", ct);
            var result = await CardTransfer.RunAsync(connection, database, request, ct);
            await connection.ExecuteAsync("COMMIT TRANSACTION;", ct);
            return result;
        }
        catch
        {
            await connection.ExecuteAsync("IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;", CancellationToken.None);
            throw;
        }
        finally
        {
            await connection.UnlockAsync();
        }
    }

    public async Task<IReadOnlyList<LinkedTypeResponse>> GetTypesAsync(string database, CancellationToken ct)
    {
        await using var connection = await databases.OpenAsync(Current, ct);
        var result = new List<LinkedTypeResponse>();
        foreach (var (kind, table) in new[] { (LinkedTypeKind.Bill, "bt000"), (LinkedTypeKind.Voucher, "et000"), (LinkedTypeKind.Cheque, "nt000") })
            result.AddRange((await connection.RowsAsync($"""
                SELECT s.[GUID] AS id, s.[Name] AS name, s.[LatinName] AS latin, CAST(CASE WHEN t.[GUID] IS NULL THEN 0 ELSE 1 END AS bit) AS here
                FROM {Quote(database)}.dbo.[{table}] s LEFT JOIN [{table}] t ON t.[GUID] = s.[GUID] ORDER BY s.[SortNum], s.[Name]
                """, ct)).Select(r => new LinkedTypeResponse(kind, (Guid)r["id"]!, LocalName.Of(r["name"] as string ?? "", r["latin"] as string ?? ""), (bool)r["here"]!)));
        return result;
    }

    // ── القواعد الجديدة ──────────────────────────────────────────────────────

    public async Task<MergeReport> MergeAsync(MergePlan plan, CancellationToken ct)
    {
        await using (var current = await databases.OpenAsync(Current, ct))
            await FileMerger.EnsureMergeableAsync(current, plan, ct);
        return await databases.CopyAsync(plan.Target, async (connectionString, connection) =>
        {
            var report = await new FileMerger(connection, plan).RunAsync(ct);
            if (plan.Others.Any(o => !o.IsPrepared))
                await FillNullsAsync(connection, context, ct);
            await RebuildAsync(connectionString, new FileSettingsRequest
                { PeriodStart = plan.Start, PeriodEnd = plan.End, StopDate = plan.End.AddDays(1), BillStopDate = plan.End.AddDays(1) }, ct);
            await connection.ExecuteAsync($"EXEC sp_addextendedproperty N'{MergedMarker}', @current;", ct, ("@current", Current));
            await connection.ExecuteAsync($"ALTER DATABASE {Quote(plan.Target)} SET READ_ONLY WITH ROLLBACK IMMEDIATE;", ct);
            return report;
        }, ct, plan.Replace ? IsMergedFromHereAsync : null);
    }

    /// <summary>لا يُستبدل إلا دمج سابق من هذا الملف نفسه.</summary>
    private async Task<bool> IsMergedFromHereAsync(DbConnection old) =>
        string.Equals(Current, await old.ScalarAsync<string>(
            $"SELECT CAST(value AS nvarchar(300)) FROM sys.extended_properties WHERE class = 0 AND name = N'{MergedMarker}'", CancellationToken.None), StringComparison.OrdinalIgnoreCase);

    public Task<BranchFileResult> CreateForBranchAsync(string target, Guid branchId, long mask, bool ownsUnassigned, CancellationToken ct) =>
        databases.CopyAsync(target, async (connectionString, connection) =>
        {
            var removed = await BranchCleaner.RunAsync(connection, branchId, mask, ownsUnassigned, ct);
            await RebuildAsync(connectionString, null, ct);
            return new BranchFileResult(target, await connection.ScalarAsync<int>("SELECT COUNT(*) FROM [ce000]", ct),
                await connection.ScalarAsync<int>("SELECT COUNT(*) FROM [bu000]", ct), removed);
        }, ct);

    /// <summary>أرصدة الحسابات ومراكز الكلفة من القيود التي في القاعدة الجديدة، بخدمة الصيانة نفسها.</summary>
    public async Task<IReadOnlyCollection<Guid>> FindUsedCardsAsync(string database, UnusedCardKind kind, IReadOnlyCollection<Guid> ids, CancellationToken ct)
    {
        await using var scope = scopes.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<AlMamounContext>().Database.SetConnectionString(databases.ConnectionStringOf(database));
        scope.ServiceProvider.GetRequiredService<UserAccess>().Trust();
        return await scope.ServiceProvider.GetRequiredService<CardUsage>().FindUsedAsync(kind, ids, ct);
    }

    private async Task RebuildAsync(string connectionString, FileSettingsRequest? settings, CancellationToken ct)
    {
        await using var scope = scopes.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<AlMamounContext>().Database.SetConnectionString(connectionString);
        scope.ServiceProvider.GetRequiredService<UserAccess>().Trust();
        await scope.ServiceProvider.GetRequiredService<IMaintenanceService>().RebuildBalancesAsync(ct);
        if (settings is not null)
            await scope.ServiceProvider.GetRequiredService<IOptionService>().UpdateSettingsAsync(settings, ct);
    }
}
