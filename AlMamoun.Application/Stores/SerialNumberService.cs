using AlMamoun.Application.Costing;
using AlMamoun.Application.Materials;
using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Contracts.DTOs.Stores;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.FixedAssets.Assets;
using AlMamoun.Domain.Inventory.Costing;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.SerialNumbers;
using AlMamoun.Domain.Inventory.Stores;

namespace AlMamoun.Application.Stores;

/// <summary>
/// الأرقام التسلسلية: الموجود، والحركة، والنواقص، والأرباح، وتعديل الرقم. إدخالها وإخراجها من الفواتير نفسها.
/// المصدر: repMatSN و SNMove و prcGetContraSN و repSnProfits و prcModifySN و prcCheckSN.
/// </summary>
public sealed class SerialNumberService(
    IRepository<SerialNumber> serialNumbers,
    IRepository<Material> materials,
    IRepository<Bill> bills,
    IRepository<BillType> types,
    IRepository<Store> stores,
    IRepository<Asset> assets,
    IRepository<AssetItem> assetItems,
    StockMovements stockMovements,
    MaterialSelector selector,
    CardAccess cardAccess,
    DocumentAccess access,
    StockAccess stock,
    CardScope scope,
    IUnitOfWork unitOfWork) : ISerialNumberService
{
    /// <summary>حركة رقم مع قلم فاتورتها.</summary>
    /// <param name="IsVisible">هل يستعرض المستخدم فاتورتها؟ الحركة المحجوبة تبقى في التسلسل ولا تُعرض.</param>
    private sealed record Move(Guid SerialId, string Value, StockMovement Item, Guid CustomerId, SerialMovementRow Row, bool IsVisible);

    // ── القراءة ──────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<SerialNumberRow>> GetInStockAsync(SerialNumberFilter filter, CancellationToken ct = default) =>
    [
        .. from g in (await LoadAsync(filter with { From = null }, ct)).GroupBy(m => (m.SerialId, m.Item.StoreId))
           let count = g.Sum(m => m.Item.Direction)
           where count > 0
           let source = g.Last(m => m.Item.IsInput)
           where source.IsVisible
           let last = source.Row
           orderby last.Code, last.Value.Length, last.Value
           select new SerialNumberRow(last.SerialNumberId, last.Value, last.MaterialId, last.Code, last.Name, last.StoreId, last.StoreName, count,
               last.Date, last.BillId, last.BillTypeName, last.BillNumber, last.CustomerName, last.Price)
    ];

    public async Task<IReadOnlyList<SerialMovementRow>> GetMovementsAsync(
        SerialNumberFilter filter, bool includeUnposted = false, CancellationToken ct = default) =>
        [.. (await LoadAsync(filter, ct, !includeUnposted)).Where(m => Matches(m, filter)).Select(m => m.Row)
            .OrderBy(r => r.Code).ThenBy(r => r.Value.Length).ThenBy(r => r.Value)];

    public async Task<IReadOnlyList<SerialCounterpart>> GetCounterpartsAsync(Guid billId, CancellationToken ct = default)
    {
        var bill = await bills.GetRequiredAsync(billId, ct);
        await access.EnsureAsync(await types.GetRequiredAsync(bill.BillTypeId, ct), DocumentAccess.BrowseOf(bill), bill.Security, ct);
        var ids = bill.Items.Select(i => i.MaterialId).Distinct().ToList();
        var moves = await LoadAsync(await CardsAsync(new SerialNumberFilter(), ids, ct), new SerialNumberFilter { To = DateTime.MaxValue.Date.AddDays(-1) }, true, ct);
        return
        [
            .. from own in moves.Where(m => m.Item.BillId == billId)
               let others = moves.Where(m => m.SerialId == own.SerialId && m.Item.StoreId == own.Item.StoreId && m.Item.IsInput != own.Item.IsInput)
               let found = own.Item.IsInput
                   ? others.FirstOrDefault(m => m.Item.Date >= own.Item.Date)
                   : others.LastOrDefault(m => m.Item.Date <= own.Item.Date)
               orderby own.Item.ItemNumber
               select new SerialCounterpart(own.Row, found is { IsVisible: true } ? found.Row : null)
        ];
    }

    public async Task<IReadOnlyList<SerialNumberStatus>> GetStatusAsync(Guid materialId, IReadOnlyList<string> values, CancellationToken ct = default)
    {
        await materials.GetRequiredAsync(materialId, ct);
        var wanted = values.Select(v => v.Trim()).Where(v => v.Length > 0).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var known = await serialNumbers.Query().IgnoreAutoIncludes().Where(s => s.MaterialId == materialId && wanted.Contains(s.Value))
            .Select(s => new { s.Id, s.Value, s.Quantity }).ToListAsync(ct);
        var found = (await GetInStockAsync(new SerialNumberFilter { MaterialId = materialId, To = DateTime.MaxValue.Date.AddDays(-1) }, ct)).ToLookup(r => r.Id);
        return wanted.ConvertAll(value =>
        {
            var serial = known.Find(s => string.Equals(s.Value, value, StringComparison.OrdinalIgnoreCase));
            var place = serial is null ? null : found[serial.Id].FirstOrDefault();
            return new SerialNumberStatus(serial?.Value ?? value, serial?.Id, serial is { Quantity: > 0 }, place?.StoreId, place?.StoreName);
        });
    }

    /// <summary>المصدر: repBillNoSn و repInputBillSn.</summary>
    public async Task<IReadOnlyList<MissingSerialsRow>> GetMissingAsync(
        SerialNumberFilter filter, bool includeUnposted = false, CancellationToken ct = default)
    {
        var cards = await CardsAsync(filter, null, ct);
        var items = (await stockMovements.LoadAsync(cards, filter.From, filter.To ?? DateTime.Today, ct, !includeUnposted)).SelectMany(g => g)
            .Where(m => m.IsInput ? cards[m.MaterialId].ForceSerialOnInput : cards[m.MaterialId].ForceSerialOnOutput).ToList();
        var rights = await stock.LoadAsync(ct);
        var storeIds = await StoreIdsAsync(filter, ct);
        var itemIds = items.ConvertAll(m => m.ItemId);
        var entered = (await (
            from s in serialNumbers.Query().IgnoreAutoIncludes()
            from m in s.Movements
            where itemIds.Contains(m.BillItemId)
            select new { m.BillItemId, m.Item, s.Value }).ToListAsync(ct)).ToLookup(m => m.BillItemId);
        var info = await BillsAsync(items, ct);
        return
        [
            .. from m in items
               let bill = info[m.BillId]
               let own = entered[m.ItemId].OrderBy(e => e.Item).Select(e => e.Value).ToList()
               where rights.CanBrowse(m) && own.Count != m.Moved && (storeIds is null || storeIds.Contains(m.StoreId))
                   && (filter.CustomerId is null || bill.CustomerId == filter.CustomerId)
                   && (filter.BillTypeIds is not { Count: > 0 } || filter.BillTypeIds.Contains(m.BillTypeId))
               orderby m.Date, m.BillNumber, m.ItemNumber
               let card = cards[m.MaterialId]
               select new MissingSerialsRow(m.BillId, m.BillTypeId, bill.TypeName, m.BillNumber, m.Date, m.IsInput, m.IsPosted, bill.CustomerName,
                   card.Id, card.Code, LocalName.Of(card.Name, card.LatinName), m.Moved, own)
        ];
    }

    /// <summary>المصدر: repNegSn.</summary>
    public async Task<IReadOnlyList<SerialMovementRow>> GetNegativeAsync(SerialNumberFilter filter, CancellationToken ct = default)
    {
        var rows = new List<SerialMovementRow>();
        foreach (var g in (await LoadAsync(filter with { From = null }, ct)).GroupBy(m => (m.SerialId, m.Item.StoreId)))
        {
            var count = 0;
            foreach (var move in g)
            {
                count += move.Item.Direction;
                if (count < 0 && Matches(move, filter))
                    rows.Add(move.Row);
            }
        }
        return [.. rows.OrderBy(r => r.Code).ThenBy(r => r.Date).ThenBy(r => r.Value)];
    }

    /// <summary>كل رقم بيع مع سعر دخوله إلى المستودع الذي خرج منه. المصدر: repSnProfits.</summary>
    public async Task<IReadOnlyList<SerialProfitRow>> GetProfitsAsync(SerialNumberFilter filter, CancellationToken ct = default)
    {
        var rows = new List<SerialProfitRow>();
        foreach (var g in (await LoadAsync(filter with { From = null }, ct)).GroupBy(m => (m.SerialId, m.Item.StoreId)))
        {
            Move? previous = null;
            foreach (var move in g)
            {
                var source = previous is { Item.IsInput: true, IsVisible: true } ? previous.Row : null;
                if (move.Item is { IsInput: false, IsTransfer: false } && Matches(move, filter))
                    rows.Add(new SerialProfitRow(move.Value, move.Row.MaterialId, move.Row.Code, move.Row.Name, move.Row.StoreId, source?.BillId,
                        source?.Date, source?.Price ?? 0, move.Row.BillId, move.Row.BillTypeName, move.Row.BillNumber, move.Row.Date, move.Row.Price,
                        move.Row.CustomerName));
                previous = move;
            }
        }
        return [.. rows.OrderBy(r => r.OutDate).ThenBy(r => r.OutBillNumber)];
    }

    // ── التعديل ──────────────────────────────────────────────────────────────

    /// <summary>المصدر: prcModifySN. الأصل يهمل الرقم الموجود من قبل للمادة نفسها، وهنا يُرفض.</summary>
    public Task RenameAsync(Guid id, RenameSerialRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var serial = await serialNumbers.GetRequiredAsync(id, ct);
            var (old, value, materialId) = (serial.Value, request.Value.Trim(), serial.MaterialId);
            if (await serialNumbers.Query().AnyAsync(s => s.MaterialId == materialId && s.Value == value && s.Id != id, ct))
                throw new DomainException("SerialUsed", Messages.SerialAlreadyUsed, value);
            serial.Update(value);

            // بطاقة الأصل الثابت تحمل رقمها أيضاً
            var cards = assets.Query().Where(a => a.ParentId == materialId);
            foreach (var item in await assetItems.Query().Where(i => i.SerialNumber == old && cards.Any(a => a.Id == i.ParentId)).ToListAsync(ct))
                item.Update(serialNumber: value);
            return true;
        }, ct);

    public async Task<SerialCheckResult> CheckAsync(CancellationToken ct = default) =>
        Correct(await serialNumbers.Query().AsNoTracking().ToListAsync(ct), await ItemsAsync(ct));

    public Task<SerialCheckResult> RepairAsync(CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () => Correct(await serialNumbers.Query().ToListAsync(ct), await ItemsAsync(ct)), ct);

    private static SerialCheckResult Correct(List<SerialNumber> all, Dictionary<Guid, (Guid, Guid, int)> items)
    {
        var results = all.ConvertAll(s => (s.Value, Result: s.Correct(items)));
        return new SerialCheckResult(results.Sum(r => r.Result.Movements), [.. results.Where(r => r.Result.Quantity).Select(r => r.Value).Order()]);
    }

    private async Task<Dictionary<Guid, (Guid BillId, Guid StoreId, int Effect)>> ItemsAsync(CancellationToken ct)
    {
        var used = serialNumbers.Query().SelectMany(s => s.Movements).Select(m => m.BillItemId);
        return (await (
            from b in bills.Query()
            from i in b.Items
            join t in types.Query() on b.BillTypeId equals t.Id
            where used.Contains(i.Id)
            select new { i.Id, BillId = b.Id, ItemStore = i.StoreId, b.StoreId, b.IsPosted, t.IsInput }).ToListAsync(ct))
            .ToDictionary(x => x.Id, x => (x.BillId, x.ItemStore == Guid.Empty ? x.StoreId : x.ItemStore, !x.IsPosted ? 0 : x.IsInput ? 1 : -1));
    }

    // ── أدوات ────────────────────────────────────────────────────────────────

    private async Task<List<Move>> LoadAsync(SerialNumberFilter filter, CancellationToken ct, bool onlyPosted = true) =>
        await LoadAsync(await CardsAsync(filter, null, ct), filter, onlyPosted, ct);

    /// <summary>حركات الأرقام مرتبة ترتيب الفواتير. تُطبّق هنا شروط الرقم والمستودع فقط، لأن البقية تقطع تسلسل الحركة.</summary>
    private async Task<List<Move>> LoadAsync(Dictionary<Guid, Material> cards, SerialNumberFilter filter, bool onlyPosted, CancellationToken ct)
    {
        var ids = cards.Keys.ToList();
        var value = filter.Value?.Trim();
        var links = await (
            from s in serialNumbers.Query().IgnoreAutoIncludes()
            from m in s.Movements
            where ids.Contains(s.MaterialId) && (string.IsNullOrEmpty(value) || s.Value == value)
            select new { s.Id, s.Value, m.BillItemId, m.Item, m.Notes }).ToListAsync(ct);
        var byItem = links.ToLookup(l => l.BillItemId);
        var usedCards = string.IsNullOrEmpty(value) ? cards : await OnlyWithAsync(value);
        var storeIds = await StoreIdsAsync(filter, ct);
        var items = StockMovement.InOrder((await stockMovements.LoadAsync(usedCards, null, filter.To ?? DateTime.Today, ct, onlyPosted)).SelectMany(g => g)
            .Where(m => byItem.Contains(m.ItemId) && (storeIds is null || storeIds.Contains(m.StoreId)))).ToList();
        var info = await BillsAsync(items, ct);
        var rights = await stock.LoadAsync(ct);
        var names = await stores.Query().Select(s => new { s.Id, s.Name, s.LatinName }).ToDictionaryAsync(s => s.Id, s => LocalName.Of(s.Name, s.LatinName), ct);
        return
        [
            .. from m in items
               from link in byItem[m.ItemId].OrderBy(l => l.Item)
               let bill = info[m.BillId]
               let card = cards[m.MaterialId]
               select new Move(link.Id, link.Value, m, bill.CustomerId, new SerialMovementRow(link.Id, link.Value, card.Id, card.Code,
                   LocalName.Of(card.Name, card.LatinName), m.StoreId, names.GetValueOrDefault(m.StoreId, ""), m.Date, m.IsInput, m.IsPosted, m.BillId,
                   m.BillTypeId, bill.TypeName, m.BillNumber, bill.CustomerId, bill.CustomerName, rights.Bills.SeesPrices(m.BillTypeId, m.Security) ? m.NetPrice : 0, link.Notes), rights.CanBrowse(m))
        ];

        async Task<Dictionary<Guid, Material>> OnlyWithAsync(string serial)
        {
            var withValue = await serialNumbers.Query().Where(s => s.Value == serial).Select(s => s.MaterialId).Distinct().ToListAsync(ct);
            return cards.Where(c => withValue.Contains(c.Key)).ToDictionary();
        }
    }

    private static bool Matches(Move m, SerialNumberFilter f) =>
        m.IsVisible && (f.From is null || m.Item.Date >= f.From) && (f.CustomerId is null || m.CustomerId == f.CustomerId)
        && (f.BillTypeIds is not { Count: > 0 } || f.BillTypeIds.Contains(m.Item.BillTypeId));

    private async Task<Dictionary<Guid, (Guid CustomerId, string CustomerName, string TypeName)>> BillsAsync(List<StockMovement> items, CancellationToken ct)
    {
        var ids = items.Select(m => m.BillId).Distinct().ToList();
        return (await (
            from b in bills.Query().IgnoreAutoIncludes()
            join t in types.Query() on b.BillTypeId equals t.Id
            where ids.Contains(b.Id)
            select new { b.Id, b.CustomerId, b.CustomerName, t.Name, t.LatinName }).ToListAsync(ct))
            .ToDictionary(b => b.Id, b => (b.CustomerId, b.CustomerName, LocalName.Of(b.Name, b.LatinName)));
    }

    private async Task<List<Guid>?> StoreIdsAsync(SerialNumberFilter filter, CancellationToken ct) =>
        filter.StoreId is { } storeId ? await scope.OfStoreAsync(storeId, ct) : null;

    private async Task<Dictionary<Guid, Material>> CardsAsync(SerialNumberFilter filter, IReadOnlyList<Guid>? materialIds, CancellationToken ct) =>
        await (await cardAccess.MaterialsAsync(await selector.SelectAsync(new MaterialFilter
        {
            GroupId = filter.GroupId, ConditionId = filter.ConditionId, MaterialIds = materialIds ?? (filter.MaterialId is { } id ? [id] : null)
        }, ct), PermissionOperation.Browse, ct)).Where(m => m.HasSerialNumbers).AsNoTracking().ToDictionaryAsync(m => m.Id, ct);
}
