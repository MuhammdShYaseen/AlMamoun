using AlMamoun.Contracts.DTOs.Maintenance;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Domain.Security;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Maintenance;

/// <summary>عرض سجل الصيانة وحذفه. المصدر: repMaintenanceLog و repMaintenanceDelete.</summary>
public sealed class MaintenanceLogService(
    IRepository<MaintenanceLog> logs,
    IRepository<User> users,
    IRepository<Bill> bills,
    IRepository<BillType> billTypes,
    IRepository<Account> accounts,
    IRepository<CostCenter> costCenters,
    IRepository<Material> materials,
    IRepository<Store> stores,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IMaintenanceLogService
{
    private sealed record Row(
        Guid Id, int Operation, DateTime Start, DateTime End, Guid UserId, string Computer, string Parameters, int ItemCount, int Problems);

    public async Task<PagedResult<MaintenanceLogSummary>> GetListAsync(MaintenanceLogFilter? filter = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
    {
        var f = filter ?? new MaintenanceLogFilter();
        var (operation, from, next) = ((int?)f.Operation, f.From?.Date, f.To?.Date.AddDays(1));
        var computer = string.IsNullOrWhiteSpace(f.Computer) ? null : f.Computer.Trim();
        var query = logs.Query().Where(l => (operation == null || l.SequenceNumber == operation) && (from == null || l.StartLogTime >= from)
            && (next == null || l.StartLogTime < next) && (f.UserId == null || l.UserId == f.UserId) && (computer == null || l.Computer == computer));
        var found = await Rows(query.OrderByDescending(l => l.StartLogTime)).ToPagedAsync(page, pageSize, ct);
        var names = await UserNamesAsync(ct);
        return new PagedResult<MaintenanceLogSummary>([.. found.Items.Select(r => ToSummary(r, names))], found.TotalCount, found.Page, found.PageSize);
    }

    public async Task<MaintenanceLogDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var row = await Rows(logs.Query().Where(l => l.Id == id)).FirstOrDefaultAsync(ct) ?? throw RepositoryExtensions.NotFound<MaintenanceLog>();
        var items = await logs.Query().AsNoTracking().Where(l => l.Id == id).SelectMany(l => l.Items).ToListAsync(ct);
        var sources = await SourceNamesAsync(items, ct);
        return new MaintenanceLogDetails(ToSummary(row, await UserNamesAsync(ct)), [.. items.OrderBy(i => i.LogTime).ThenBy(i => i.Notes, StringComparer.CurrentCulture).Select(i =>
            new MaintenanceLogItemResponse((MaintenanceSeverity)i.Severity, Enum.IsDefined((MaintenanceSeverity)i.Severity) ? ((MaintenanceSeverity)i.Severity).ToText() : "", i.LogTime,
                i.ErrorSourceId1, sources.GetValueOrDefault(i.ErrorSourceId1, ""), i.ErrorSourceId2, sources.GetValueOrDefault(i.ErrorSourceId2, ""), i.Notes))]);
    }

    public Task<int> DeleteAsync(DateTime before, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var (started, day) = (DateTime.Now, before.Date);
            var old = await logs.Query().Where(l => l.StartLogTime < day).ToListAsync(ct);
            if (old.Count == 0)
                return 0;
            logs.RemoveRange(old);
            await logs.AddAsync(MaintenanceLogs.Create(MaintenanceOperation.DeleteLogs, started, currentUser.UserId, $"Before:{day:yyyy-MM-dd} Count:{old.Count}"), ct);
            return old.Count;
        }, ct);

    private static IQueryable<Row> Rows(IQueryable<MaintenanceLog> query) => query.AsNoTracking().IgnoreAutoIncludes().Select(l => new Row(l.Id, l.SequenceNumber,
        l.StartLogTime, l.EndLogTime, l.UserId, l.Computer, l.Parameters, l.Items.Count, l.Items.Count(i => i.Severity == (byte)MaintenanceSeverity.Problem)));

    private static MaintenanceLogSummary ToSummary(Row r, Dictionary<Guid, string> users)
    {
        var operation = (MaintenanceOperation)r.Operation;
        return new MaintenanceLogSummary(r.Id, operation, Enum.IsDefined(operation) ? operation.ToText() : string.Format(Messages.MaintenanceOperationUnknown, r.Operation),
            r.Start, r.End < r.Start.AddSeconds(-1) ? null : r.End, r.UserId, users.GetValueOrDefault(r.UserId, ""), r.Computer, r.Parameters, r.ItemCount, r.Problems);
    }

    private Task<Dictionary<Guid, string>> UserNamesAsync(CancellationToken ct) =>
        users.Query().Select(u => new { u.Id, u.LoginName }).ToDictionaryAsync(u => u.Id, u => u.LoginName, ct);

    private async Task<Dictionary<Guid, string>> SourceNamesAsync(List<MaintenanceLogItem> items, CancellationToken ct)
    {
        var names = new Dictionary<Guid, string>();
        var idsOf = items.SelectMany(i => new[] { (Type: i.ErrorSourceType1, Id: i.ErrorSourceId1), (Type: i.ErrorSourceType2, Id: i.ErrorSourceId2) })
            .Where(s => s.Id != Guid.Empty).Distinct().ToLookup(s => s.Type, s => s.Id);

        if (IdsOf(MaintenanceLogs.BillSource) is { Count: > 0 } billIds)
        {
            var types = await billTypes.Query().Select(t => new { t.Id, t.Name, t.LatinName }).ToDictionaryAsync(t => t.Id, t => LocalName.Of(t.Name, t.LatinName), ct);
            foreach (var bill in await bills.Query().Where(b => billIds.Contains(b.Id)).Select(b => new { b.Id, b.BillTypeId, b.Number }).ToListAsync(ct))
                names[bill.Id] = $"{types.GetValueOrDefault(bill.BillTypeId)}: {bill.Number}";
        }
        await AddCardsAsync(accounts, MaintenanceLogs.AccountSource);
        await AddCardsAsync(costCenters, MaintenanceLogs.CostCenterSource);
        await AddCardsAsync(materials, MaintenanceLogs.MaterialSource);
        await AddCardsAsync(stores, MaintenanceLogs.StoreSource);
        return names;

        List<Guid> IdsOf(int type) => [.. idsOf[type]];

        async Task AddCardsAsync<TCard>(IRepository<TCard> cards, int type) where TCard : CardEntity
        {
            if (IdsOf(type) is not { Count: > 0 } ids)
                return;
            foreach (var card in await cards.Query().Where(c => ids.Contains(c.Id)).Select(c => new { c.Id, c.Code, c.Name, c.LatinName }).ToListAsync(ct))
                names[card.Id] = $"{card.Code} - {LocalName.Of(card.Name, card.LatinName)}";
        }
    }
}
