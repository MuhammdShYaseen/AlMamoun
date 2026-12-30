using System.Data.Common;
using AlMamoun.Application.Common;
using AlMamoun.Contracts.DTOs.Maintenance;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Domain.Common;
using AlMamoun.Domain.Interfaces.Repositories;
using AlMamoun.Domain.Settings;
using AlMamoun.Infrastructure.DataAccess.ContextDb;
using AlMamoun.Infrastructure.DatabaseBackup;
using AlMamoun.Kernel.Enums;
using AlMamoun.Kernel.Resources;
using static AlMamoun.Infrastructure.DatabaseBackup.DatabasePreparation;

namespace AlMamoun.Infrastructure.DataChecks;

/// <summary>ينفّذ شروط DataCheckRules. المصدر: prcCheckDBProc_exec و prcCheckDB_Finalize.</summary>
public sealed class DataCheckService(
    AlMamounContext context,
    SqlServerBackupService databases,
    IMaintenanceService maintenance,
    IRepository<MaintenanceLog> logs,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IDataCheckService
{
    /// <summary>رقم العملية في سجل الصيانة. خاص بالمأمون، لأن رقمها في الأصل ليس في القاعدة.</summary>
    private const int LogNumber = 1000;
    private const byte Corrected = 2;
    private const string Completed = "3";
    /// <summary>أكثر ما يُسجّل من كل فحص في سجل الصيانة.</summary>
    private const int LoggedRows = 200;
    private const int MaxTop = 1000;

    /// <summary>سجل فيه مشكلة قبل تسميته.</summary>
    private sealed record Found(int Count, List<DataProblem> Problems);

    public Task<IReadOnlyList<DataCheckResponse>> GetListAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<DataCheckResponse>>(
            [.. DataCheckRules.All.OrderBy(r => r.Check).Select(r => new DataCheckResponse(r.Check, r.Check.ToText(), GroupOf(r.Check), GroupOf(r.Check).ToText(), r.CanFix))]);

    private static DataCheckGroup GroupOf(DataCheck check) => (DataCheckGroup)((int)check / 100);

    public async Task<IReadOnlyList<DataCheckResult>> RunAsync(IReadOnlyCollection<DataCheck>? checks = null, int top = 100, CancellationToken ct = default)
    {
        await using var connection = await databases.OpenAsync(databases.Database, ct);
        var result = new List<DataCheckResult>();
        foreach (var rule in DataCheckRules.All.Where(r => checks is not { Count: > 0 } || checks.Contains(r.Check)).OrderBy(r => r.Check))
            if (await FindAsync(connection, rule, Math.Clamp(top, 1, MaxTop), ct) is { Count: > 0 } found)
                result.Add(new DataCheckResult(rule.Check, rule.Check.ToText(), GroupOf(rule.Check), rule.CanFix, found.Count, found.Problems));
        return result;
    }

    public async Task<IReadOnlyList<DataFixResult>> FixAsync(DataFixRequest request, CancellationToken ct = default)
    {
        var rules = DataCheckRules.All.Where(r => request.Checks.Contains(r.Check)).ToList();
        if (rules.Count == 0)
            throw new DomainException("DataChecks", Messages.DataChecksRequired);
        if (rules.Find(r => !r.CanFix) is { } manual)
            throw new DomainException("DataCheckNotFixable", Messages.DataCheckNotFixable, manual.Check.ToText());

        var started = DateTime.Now;
        var result = new List<DataFixResult>();
        var log = new MaintenanceLog();
        await using (var connection = await databases.OpenAsync(databases.Database, ct))
        {
            // القفل نفسه الذي تأخذه عمليات الحفظ
            await connection.LockAsync(ct);
            try
            {
                if (await connection.ScalarAsync<int>("SELECT COUNT(*) FROM sys.triggers WHERE is_disabled = 0 AND is_ms_shipped = 0 AND parent_class = 1", ct) > 0)
                    throw new DomainException("DatabaseNotPrepared", Messages.DatabaseNotPrepared);
                await connection.ExecuteAsync("SET XACT_ABORT ON; BEGIN TRANSACTION;", ct);
                foreach (var rule in rules)
                {
                    var before = await FindAsync(connection, rule, LoggedRows, ct);
                    if (before.Count > 0)
                    {
                        await FixAsync(connection, rule, ct);
                        AddItems(log, rule, before.Problems);
                    }
                    result.Add(new DataFixResult(rule.Check, rule.Check.ToText(), before.Count, before.Count == 0 ? 0 : (await FindAsync(connection, rule, 1, ct)).Count));
                }
                await connection.ExecuteAsync("COMMIT TRANSACTION;", ct);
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

        if (result.Exists(r => r.Found > 0))
            await unitOfWork.ExecuteAsync(async () =>
            {
                log.Update(startLogTime: started, endLogTime: DateTime.Now, sequenceNumber: LogNumber, parameters: string.Join(", ", rules.Select(r => r.Check)),
                    userId: currentUser.UserId, computer: Environment.MachineName, closeReason: Completed);
                await logs.AddAsync(log, ct);
                return true;
            }, ct);
        if (rules.Exists(rule => rule.ChangesBalances && result.Exists(r => r.Check == rule.Check && r.Found > 0)))
            await maintenance.RebuildBalancesAsync(ct);
        return result;
    }

    private static void AddItems(MaintenanceLog log, DataCheckRule rule, List<DataProblem> problems)
    {
        // رقما الحسابات والفواتير كما يكتبهما الأصل
        var type = rule.Subject switch { Subject.Account => 0x10017000, Subject.Bill => 0x10010000, _ => 0 };
        foreach (var problem in problems)
        {
            var item = new MaintenanceLogItem();
            item.Update(severity: Corrected, logTime: DateTime.Now, errorSourceId1: problem.Id, errorSourceType1: type, notes: $"{rule.Check}: {problem.Name}");
            log.AddItem(item);
        }
    }

    // ── البحث ────────────────────────────────────────────────────────────────

    private async Task<Found> FindAsync(DbConnection connection, DataCheckRule rule, int top, CancellationToken ct)
    {
        if (rule.Tree is { } table)
        {
            var broken = await FindBrokenAsync(connection, table, ct);
            return new Found(broken.Count, broken.Take(top).ToList());
        }
        if (rule.Check == DataCheck.EmptyValues)
            return await FindEmptyAsync(connection, top, ct);

        var (from, code, name, latinName, number) = DataCheckRules.SourceOf(rule);
        var source = $"FROM {from} {rule.Join} WHERE {rule.Where}";
        var count = await connection.ScalarAsync<int>($"{rule.With} SELECT COUNT(*) {source}", ct);
        if (count == 0)
            return new Found(0, []);
        var rows = await connection.RowsAsync($"""
            {rule.With} SELECT TOP ({top}) x.[GUID] AS id, {code} AS code, {name} AS name, {latinName} AS latin, CAST({number} AS int) AS number,
                CAST({rule.Stored ?? "NULL"} AS float) AS stored, CAST({rule.Expected ?? "NULL"} AS float) AS expected
            {source} ORDER BY code, number
            """, ct);
        return new Found(count, rows.ConvertAll(r => new DataProblem(r["id"] is Guid id ? id : Guid.Empty, NameOf(rule.Subject, r), ToDecimal(r["stored"]), ToDecimal(r["expected"]))));
    }

    private static decimal? ToDecimal(object? value) => value is double number ? (decimal)Math.Round(number, 6) : null;

    private static string NameOf(Subject subject, Dictionary<string, object?> row)
    {
        var name = subject == Subject.Entry ? Messages.ResourceManager.GetString("Entity_JournalEntry", Messages.Culture) ?? ""
            : LocalName.Of(row["name"] as string ?? "", row["latin"] as string ?? "");
        return row["number"] is int number ? $"{name}: {number}" : row["code"] is string { Length: > 0 } code ? $"{code} - {name}" : name;
    }

    /// <summary>البطاقات التي أبوها مفقود، ومن كل حلقة بطاقة واحدة يكفي قطعها. المصدر: prcCheckDB_ac_Links و prcCheckDB_gr_Links و prcCheckDB_st_Links.</summary>
    private static async Task<List<DataProblem>> FindBrokenAsync(DbConnection connection, string table, CancellationToken ct)
    {
        var cards = (await connection.RowsAsync($"SELECT [GUID] AS id, [Code] AS code, [Name] AS name, [LatinName] AS latin, CAST(NULL AS int) AS number, [ParentGUID] AS parent FROM {Quote(table)} ORDER BY [Code]", ct))
            .ToDictionary(r => (Guid)r["id"]!);
        Guid ParentOf(Guid id) => cards[id]["parent"] is Guid parent ? parent : Guid.Empty;

        var result = new List<DataProblem>();
        var checkedCards = new HashSet<Guid>();
        foreach (var start in cards.Keys)
        {
            var path = new HashSet<Guid>();
            var id = start;
            while (id != Guid.Empty && cards.ContainsKey(id) && !checkedCards.Contains(id) && path.Add(id))
                id = ParentOf(id);
            // توقف المرور عند بطاقة مفقودة، أو عند بطاقة مرّ بها في الطريق نفسه
            if (id != Guid.Empty && !cards.ContainsKey(id))
                Add(path.Last());
            else if (path.Contains(id))
                Add(id);
            checkedCards.UnionWith(path);
        }
        return result;

        void Add(Guid id) => result.Add(new DataProblem(id, NameOf(Subject.Account, cards[id]), null, null));
    }

    private async Task<Found> FindEmptyAsync(DbConnection connection, int top, CancellationToken ct)
    {
        var problems = new List<DataProblem>();
        foreach (var (table, where) in NullableTables(context))
            if (await connection.ScalarAsync<int>($"SELECT COUNT(*) FROM {Quote(table)} WHERE {where}", ct) is > 0 and var count)
                problems.Add(new DataProblem(Guid.Empty, table, count, 0));
        return new Found(problems.Sum(p => (int)p.Stored!), problems.Take(top).ToList());
    }

    // ── التصحيح ──────────────────────────────────────────────────────────────

    private async Task FixAsync(DbConnection connection, DataCheckRule rule, CancellationToken ct)
    {
        if (rule.Tree is { } table)
            foreach (var card in await FindBrokenAsync(connection, table, ct))
                await connection.ExecuteAsync($"UPDATE {Quote(table)} SET [ParentGUID] = 0x0 WHERE [GUID] = @id", ct, ("@id", card.Id));
        else if (rule.Check == DataCheck.EmptyValues)
            await FillNullsAsync(connection, context, ct);
        else if (rule.Check == DataCheck.EntryAccount)
            await AddCardsAsync(connection, "ac000", "AccountGUID", Messages.MissingAccountName, ct);
        else if (rule.Check == DataCheck.EntryCostCenter)
            await AddCardsAsync(connection, "co000", "CostGUID", Messages.MissingCostCenterName, ct);
        else
            await connection.ExecuteAsync(rule.Fix!, ct);
    }

    /// <summary>
    /// بطاقة بمعرّف كل بطاقة مفقودة تشير إليها أسطر القيود، فتظهر مبالغها ويبقى القيد متوازناً، ثم يدمجها المستخدم أو يسميها.
    /// المصدر: prcCheckDB_en_Accounts و prcCheckDB_en_CostCenter.
    /// </summary>
    private static async Task AddCardsAsync(DbConnection connection, string table, string column, string nameFormat, CancellationToken ct)
    {
        const string prefix = "#_";
        var missing = await connection.RowsAsync($"""
            SELECT DISTINCT n.[{column}] AS id FROM en000 n WHERE n.[{column}] <> 0x0 AND NOT EXISTS (SELECT 1 FROM {Quote(table)} f WHERE f.[GUID] = n.[{column}])
            """, ct);
        var last = (await connection.RowsAsync($"SELECT [Code] AS code FROM {Quote(table)} WHERE [Code] LIKE '#[_]%'", ct))
            .Select(r => int.TryParse(((string)r["code"]!)[prefix.Length..], out var number) ? number : 0).DefaultIfEmpty().Max();
        // الحساب يأخذ العملة الأساسية، والباقي قيم الأعمدة الافتراضية
        var (columns, values) = table == "ac000" ? (", [CurrencyGUID], [CurrencyVal]", ", (SELECT TOP 1 [GUID] FROM my000 ORDER BY [Number]), 1") : ("", "");
        var type = table == "ac000" ? 1 : 0;
        foreach (var row in missing)
        {
            last++;
            await connection.ExecuteAsync($"""
                INSERT INTO {Quote(table)} ([GUID], [Number], [Code], [Name], [Type], [Security], [branchMask]{columns})
                VALUES (@id, (SELECT ISNULL(MAX([Number]), 0) + 1 FROM {Quote(table)}), @code, @name, {type}, 1, (SELECT ISNULL(MAX([branchMask]), 0) FROM {Quote(table)}){values})
                """, ct, ("@id", row["id"]!), ("@code", $"{prefix}{last:000000}"), ("@name", string.Format(nameFormat, last)));
        }
    }
}
