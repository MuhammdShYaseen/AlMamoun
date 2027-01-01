using System.Globalization;
using AlMamoun.Application.Costing;
using AlMamoun.Application.Materials;
using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Contracts.DTOs.Stores;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Inventory.Costing;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.SerialNumbers;
using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Domain.Settings;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Stores;

/// <summary>تواريخ الصلاحية: الاقتراح عند الإخراج، والموجود، والتنبيه، وتكملة التواريخ الناقصة.</summary>
public sealed class ExpiryDateService(
    IRepository<Material> materials,
    IRepository<Store> stores,
    IRepository<Bill> bills,
    IRepository<BillType> types,
    IRepository<SerialNumber> serialNumbers,
    IRepository<Option> options,
    StockMovements stockMovements,
    MaterialSelector selector,
    CardAccess access,
    StockAccess stock,
    CardScope scope,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IExpiryDateService
{
    private const int DefaultNoticeDays = 15;

    // المصدر: prcGetStoreQntByExpireDate
    public async Task<IReadOnlyList<ExpirySuggestion>> SuggestAsync(
        Guid materialId, Guid storeId, decimal? quantity = null, DateTime? date = null, bool includeExpired = false, CancellationToken ct = default)
    {
        var card = await materials.GetRequiredAsync(materialId, ct);
        (await stores.GetRequiredAsync(storeId, ct)).EnsureHoldsMaterials();
        var day = (date ?? DateTime.Today).Date;
        // ما خرج بلا تاريخ يُخصم من الأقرب انتهاءً، حتى لا يُقترح ما نفد
        var rows = (await stockMovements.LoadAsync(new Dictionary<Guid, Material> { [materialId] = card }, null, day, ct))[materialId]
            .Where(m => m.StoreId == storeId).GroupBy(m => m.StoreId).SelectMany(g => ExpiryStock.Allocate(g).Batches)
            .GroupBy(b => b.ExpireDate).Select(g => (ExpireDate: g.Key, Quantity: g.Sum(b => b.Remaining)))
            .Where(r => r.Quantity > Tolerance.Quantity && (includeExpired || r.ExpireDate == Entity.NoDate || r.ExpireDate >= day))
            .OrderBy(r => r.ExpireDate == Entity.NoDate).ThenBy(r => r.ExpireDate).ToList();
        var left = quantity ?? 0;
        return rows.ConvertAll(r =>
        {
            var taken = Math.Min(left, r.Quantity);
            left -= taken;
            return new ExpirySuggestion(DateOrNull(r.ExpireDate), r.Quantity, taken);
        });
    }

    /// <summary>المصدر: repMatExpireDate.</summary>
    public async Task<IReadOnlyList<ExpiryRow>> GetListAsync(ExpiryFilter filter, CancellationToken ct = default)
    {
        var day = (filter.Date ?? DateTime.Today).Date;
        var cards = await CardsAsync(filter.MaterialId, filter.GroupId, filter.ConditionId, ct, visibleOnly: true);
        var rights = await stock.LoadAsync(ct);
        var seesStore = await access.TreeAsync(PermissionSubject.Store, PermissionOperation.Browse, ct);
        var names = await stores.Query().Select(s => new { s.Id, s.Name, s.LatinName }).ToDictionaryAsync(s => s.Id, s => LocalName.Of(s.Name, s.LatinName), ct);
        var batches = (await AllocateAsync(cards, filter.StoreId, day, ct)).SelectMany(a => a.Batches)
            .Where(b => seesStore(b.Source.StoreId) && rights.SeesBranch(b.Source) && (!filter.ByBill || rights.CanBrowse(b.Source))).Where(b => DaysLeft(b) is var days && (filter.MinDays is null || days >= filter.MinDays) && (filter.MaxDays is null || days <= filter.MaxDays)).ToList();

        var billIds = filter.ByBill ? batches.Select(b => b.Source.BillId).Distinct().ToList() : [];
        var info = (await (
            from b in bills.Query().IgnoreAutoIncludes()
            join t in types.Query() on b.BillTypeId equals t.Id
            where billIds.Contains(b.Id)
            select new { b.Id, b.CustomerName, t.Name, t.LatinName }).ToListAsync(ct)).ToDictionary(b => b.Id);
        var rows = filter.ByBill
            ? batches.Select(b => Row(b, b.Source.IsInput ? b.Source.Moved : 0, b.Remaining) with
            {
                BillId = b.Source.BillId, BillTypeName = LocalName.Of(info[b.Source.BillId].Name, info[b.Source.BillId].LatinName),
                BillNumber = b.Source.BillNumber, BillDate = b.Source.Date, CustomerName = info[b.Source.BillId].CustomerName, Price = rights.Bills.SeesPrices(b.Source.BillTypeId, b.Source.Security) ? b.Source.NetPrice : 0
            })
            : batches.GroupBy(b => (b.Source.MaterialId, b.Source.StoreId, b.ExpireDate))
                .Select(g => Row(g.First(), g.Where(b => b.Source.IsInput).Sum(b => b.Source.Moved), g.Sum(b => b.Remaining)))
                .Where(r => Math.Abs(r.Remaining) > Tolerance.Quantity);
        return [.. rows.OrderBy(r => r.ExpireDate is null).ThenBy(r => r.ExpireDate).ThenBy(r => r.Code).ThenBy(r => r.StoreName).ThenBy(r => r.BillDate)];

        int? DaysLeft(ExpiryBatch b) => b.ExpireDate == Entity.NoDate ? null : (b.ExpireDate.Date - day).Days;

        ExpiryRow Row(ExpiryBatch b, decimal received, decimal remaining)
        {
            var card = cards[b.Source.MaterialId];
            return new ExpiryRow(card.Id, card.Code, LocalName.Of(card.Name, card.LatinName), card.Unit1, b.Source.StoreId,
                names.GetValueOrDefault(b.Source.StoreId, ""), DateOrNull(b.ExpireDate), DaysLeft(b), received, remaining, null, null, null, null, null, null);
        }
    }

    /// <summary>المصدر: prcMatExpireNotification.</summary>
    public async Task<IReadOnlyList<ExpiryRow>> GetAlertsAsync(int? days = null, CancellationToken ct = default)
    {
        var userId = currentUser.UserId;
        var saved = days is null
            ? await options.Query().Where(o => o.Name == OptionNames.ExpiryNoticeDays && o.UserId == userId).Select(o => o.Value).FirstOrDefaultAsync(ct)
            : null;
        var limit = days ?? (int.TryParse(saved, NumberStyles.Integer, CultureInfo.InvariantCulture, out var own) && own != 0 ? own : DefaultNoticeDays);
        return [.. (await GetListAsync(new ExpiryFilter { MaxDays = limit }, ct)).Where(r => r.Remaining > 0)];
    }

    /// <summary>المصدر: PrcMaterialMoveByExpireDateReport.</summary>
    public async Task<IReadOnlyList<ExpiryPeriodRow>> GetByPeriodAsync(
        ExpiryFilter filter, ExpiryPeriod period = ExpiryPeriod.Month, CancellationToken ct = default) =>
    [
        .. from r in await GetListAsync(filter with { ByBill = false }, ct)
           where r.ExpireDate is not null
           group r by r.MaterialId into g
           let first = g.First()
           orderby first.Code
           select new ExpiryPeriodRow(first.MaterialId, first.Code, first.Name, first.Unit,
           [
               .. from r in g
                  group r by StartOf(r.ExpireDate!.Value, period) into p
                  orderby p.Key
                  select new ExpiryPeriodQuantity(p.Key, p.Sum(r => r.Remaining))
           ])
    ];

    /// <summary>
    /// يكتب التاريخ في أقلام الإخراج التي بلا تاريخ، من الأقرب انتهاءً بين ما دخل قبلها. المصدر: prcCheckExpireDate.
    /// المناقلات لا تُعدّل، لأن تاريخ الإدخال في المستودع الآخر يتبعها.
    /// </summary>
    public Task<AssignExpiryResult> AssignMissingAsync(AssignExpiryRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var cards = await CardsAsync(request.MaterialId, request.GroupId, request.ConditionId, ct);
            var allocated = await AllocateAsync(cards, request.StoreId, DateTime.MaxValue.Date.AddDays(-1), ct);
            var undated = allocated.SelectMany(a => a.Issues).Where(i => i.Movement.ExpireDate == Entity.NoDate && !i.Movement.IsTransfer).ToList();
            var itemIds = undated.Select(i => i.Movement.ItemId).Distinct().ToList();
            // القلم الذي له أرقام تسلسلية لا يُقسم: لا يُعرف أي رقم من أي تاريخ
            var withSerials = await serialNumbers.Query().SelectMany(s => s.Movements).Where(m => itemIds.Contains(m.BillItemId))
                .Select(m => m.BillItemId).Distinct().ToListAsync(ct);
            var parts = undated.Where(i => i.ExpireDate != Entity.NoDate).GroupBy(i => i.Movement.ItemId)
                .Select(g => (Item: g.First().Movement, Dates: g.GroupBy(i => i.ExpireDate).Select(d => (ExpireDate: d.Key, Quantity: d.Sum(i => i.Quantity))).ToList()))
                .Where(p => !withSerials.Contains(p.Item.ItemId) || (p.Dates.Count == 1 && p.Dates[0].Quantity >= p.Item.Moved - Tolerance.Quantity))
                .ToList();

            var loaded = await bills.LoadRequiredAsync(parts.Select(p => p.Item.BillId), ct);
            var before = loaded.Values.Sum(b => b.Items.Count);
            foreach (var (item, dates) in parts)
                loaded[item.BillId].AssignExpireDates(item.ItemId, dates);
            var needed = allocated.SelectMany(a => a.Issues).Where(i => i.Movement.ExpireDate == Entity.NoDate && !i.Movement.IsTransfer).Sum(i => i.Quantity)
                - allocated.SelectMany(a => a.Batches).Where(b => b.Remaining < 0 && b.ExpireDate == Entity.NoDate && !b.Source.IsTransfer).Sum(b => b.Remaining);
            return new AssignExpiryResult(loaded.Count, parts.Count, loaded.Values.Sum(b => b.Items.Count) - before,
                needed - parts.Sum(p => p.Dates.Sum(d => d.Quantity)));
        }, ct);

    // ── أدوات ────────────────────────────────────────────────────────────────

    private async Task<List<(List<ExpiryBatch> Batches, List<ExpiryIssue> Issues)>> AllocateAsync(
        Dictionary<Guid, Material> cards, Guid? storeId, DateTime to, CancellationToken ct)
    {
        var storeIds = storeId is { } id ? await scope.OfStoreAsync(id, ct) : null;
        return
        [
            .. (await stockMovements.LoadAsync(cards, null, to, ct)).SelectMany(g => g.GroupBy(m => m.StoreId))
                .Where(g => storeIds is null || storeIds.Contains(g.Key)).Select(g => ExpiryStock.Allocate(g))
        ];
    }

    private async Task<Dictionary<Guid, Material>> CardsAsync(Guid? materialId, Guid? groupId, Guid? conditionId, CancellationToken ct, bool visibleOnly = false)
    {
        var selected = await selector.SelectAsync(new MaterialFilter
        {
            GroupId = groupId, ConditionId = conditionId, MaterialIds = materialId is { } id ? [id] : null
        }, ct);
        if (visibleOnly)
        {
            var limit = (await stock.LoadAsync(ct)).Quantity;
            selected = (await access.MaterialsAsync(selected, PermissionOperation.Browse, ct)).Where(m => m.Security <= limit);
        }
        return await selected.Where(m => m.HasExpireDate).AsNoTracking().ToDictionaryAsync(m => m.Id, ct);
    }

    private static DateTime StartOf(DateTime date, ExpiryPeriod period) => period switch
    {
        ExpiryPeriod.Year => new DateTime(date.Year, 1, 1),
        ExpiryPeriod.Month => new DateTime(date.Year, date.Month, 1),
        _ => date.Date
    };

    private static DateTime? DateOrNull(DateTime date) => date == Entity.NoDate ? null : date;
}
