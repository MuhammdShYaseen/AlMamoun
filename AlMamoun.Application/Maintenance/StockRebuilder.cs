using AlMamoun.Application.Bills;
using AlMamoun.Application.Costing;
using AlMamoun.Application.Reports;
using AlMamoun.Contracts.DTOs.Maintenance;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Inventory.Costing;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Maintenance;

/// <summary>
/// يعيد حساب كل ما تكتبه الفواتير المرحّلة في المواد والمستودعات. المصدر: prcBill_rePost و prcBill_reCalcCP و prcMaterial_SetLastPrice.
/// يقرأ من القاعدة، فيجب حفظ التغييرات قبله. لا يحفظ بنفسه.
/// </summary>
public sealed class StockRebuilder(
    IRepository<Material> materials,
    IRepository<StoreBalance> balances,
    IRepository<Bill> bills,
    IRepository<BillType> types,
    IRepository<CustomerMaterialPrice> customerPrices,
    StockMovements stockMovements,
    StockNames names,
    ReportLines reportLines)
{
    private static readonly DateTime LastDay = new(9999, 12, 30);

    private sealed record Plan(
        Dictionary<Guid, StockReplay> Replays, HashSet<Guid> Materials, Dictionary<(Guid Store, Guid Material), decimal> Stock, List<Guid> Bills, Dictionary<Guid, decimal> Profits,
        List<CustomerMaterialPrice> NewPrices, HashSet<Guid> OldPrices, StockRebuildResult Result);

    internal async Task<StockRebuildResult> CheckAsync(bool resets, CancellationToken ct) => (await PlanAsync(resets, ct)).Result;

    /// <summary>الوسطي بعد كل قلم من هذه المواد.</summary>
    internal async Task<Dictionary<Guid, decimal>> LoadCostsAsync(IReadOnlyDictionary<Guid, Material> cards, CancellationToken ct) =>
        Replay(cards, await stockMovements.LoadAsync(cards, null, LastDay, ct), resets: false).Values.SelectMany(r => r.Costs).ToDictionary(c => c.Key, c => c.Value);

    private static Dictionary<Guid, StockReplay> Replay(IReadOnlyDictionary<Guid, Material> cards, ILookup<Guid, StockMovement> movements, bool resets) =>
        cards.Values.ToDictionary(c => c.Id, c =>
        {
            var own = movements[c.Id].ToList();
            return StockReplay.Of(own, resets || own.Exists(m => m.AffectsCost) ? 0 : c.AveragePrice);
        });

    internal async Task<StockRebuildResult> ApplyAsync(bool resets, CancellationToken ct)
    {
        var plan = await PlanAsync(resets, ct);
        foreach (var ids in plan.Materials.Chunk(1000))
            foreach (var material in await materials.Query().Where(m => ids.Contains(m.Id)).ToListAsync(ct))
            {
                var replay = plan.Replays[material.Id];
                if (replay.LastPriced is { } last)
                    material.RestoreLastPrice(last.UnitPrice, last.Date, last.CurrencyId == material.CurrencyId ? last.CurrencyRate : material.CurrencyRate);
                else if (resets)
                    material.ClearLastPrice();
                else
                    material.RestoreLastPrice(null, Entity.NoDate, 0);
                material.CorrectStock(replay.Quantity, replay.AveragePrice, MaxPriceOf(material, replay, resets));
            }

        var wrong = plan.Result.Stores.Select(d => (d.StoreId, d.MaterialId)).ToHashSet();
        if (wrong.Count > 0)
        {
            var stored = (await balances.Query().ToListAsync(ct)).ToLookup(b => (b.StoreId, b.MaterialId));
            foreach (var key in wrong)
            {
                var own = stored[key].FirstOrDefault();
                if (own is null)
                    await balances.AddAsync(own = new StoreBalance(key.StoreId, key.MaterialId), ct);
                own.Correct(plan.Stock.GetValueOrDefault(key));
                balances.RemoveRange(stored[key].Skip(1));
            }
        }
        foreach (var ids in plan.Bills.Chunk(1000))
            foreach (var bill in await bills.Query().Where(b => ids.Contains(b.Id)).ToListAsync(ct))
                bill.CorrectProfits(plan.Profits);

        customerPrices.RemoveRange(await customerPrices.Query().Where(p => plan.OldPrices.Contains(p.Id)).ToListAsync(ct));
        await customerPrices.AddRangeAsync(plan.NewPrices, ct);
        return plan.Result;
    }

    private async Task<Plan> PlanAsync(bool resets, CancellationToken ct)
    {
        var cards = await materials.Query().AsNoTracking().ToDictionaryAsync(m => m.Id, ct);
        var movements = await stockMovements.LoadAsync(cards, null, LastDay, ct);
        var replays = Replay(cards, movements, resets);

        var differences = new List<StockDifference>();
        var changed = new HashSet<Guid>();
        foreach (var card in cards.Values.OrderBy(c => c.Code, StringComparer.Ordinal))
        {
            var replay = replays[card.Id];
            var last = replay.LastPriced?.UnitPrice ?? (resets ? 0 : card.LastPrice);
            var max = MaxPriceOf(card, replay, resets);
            if (Differs(card.Quantity, replay.Quantity) || Differs(card.AveragePrice, replay.AveragePrice) || Differs(card.LastPrice, last) || Differs(card.MaxPrice, max))
                differences.Add(new StockDifference(card.Id, card.Code, LocalName.Of(card.Name, card.LatinName), card.Quantity, replay.Quantity,
                    card.AveragePrice, replay.AveragePrice, card.LastPrice, last, card.MaxPrice, max));
            else if (card.DisableLastPrice == replay.LastPriced is not null && (replay.LastPriced is null || card.LastPriceDate == replay.LastPriced.Date))
                continue;
            changed.Add(card.Id);
        }

        var stock = movements.SelectMany(g => g).Where(m => m.StoreId != Guid.Empty).GroupBy(m => (Store: m.StoreId, Material: m.MaterialId))
            .ToDictionary(g => g.Key, g => g.Sum(m => m.Direction * m.Moved));
        var stores = await names.LoadAsync(StockDimension.Store, ct);
        var stored = (await balances.Query().AsNoTracking().Select(b => new { b.StoreId, b.MaterialId, b.Quantity }).ToListAsync(ct))
            .GroupBy(b => (Store: b.StoreId, Material: b.MaterialId)).ToDictionary(g => g.Key, g => (Quantity: g.Sum(b => b.Quantity), Rows: g.Count()));
        // رصيد مادة أو مستودع محذوف يبقى كما هو: يظهر في فحص القاعدة
        var storeDifferences = stock.Keys.Union(stored.Keys).Where(k => cards.ContainsKey(k.Material))
            .Select(k => (Key: k, Stored: stored.GetValueOrDefault(k), New: stock.GetValueOrDefault(k)))
            .Where(d => Differs(d.Stored.Quantity, d.New) || d.Stored.Rows > 1)
            .Select(d => new StoreStockDifference(d.Key.Store, StockReportService.NameOf(stores, d.Key.Store), d.Key.Material,
                LocalName.Of(cards[d.Key.Material].Name, cards[d.Key.Material].LatinName), d.Stored.Quantity, d.New))
            .OrderBy(d => d.StoreName, StringComparer.CurrentCulture).ThenBy(d => d.MaterialName, StringComparer.CurrentCulture).ToList();

        var profits = replays.Values.SelectMany(r => r.Profits).ToDictionary(p => p.Key, p => p.Value);
        var wrongBills = (await bills.Query().AsNoTracking().IgnoreAutoIncludes().Where(b => b.IsPosted)
                .Select(b => new { b.Id, b.Profits, Items = b.Items.Select(i => new { i.Id, i.Profits }).ToList() }).ToListAsync(ct))
            .Where(b => b.Items.Exists(i => profits.ContainsKey(i.Id)))
            .Where(b => b.Items.Exists(i => Differs(i.Profits, profits.GetValueOrDefault(i.Id, i.Profits)))
                || Differs(b.Profits, b.Items.Sum(i => profits.GetValueOrDefault(i.Id, i.Profits))))
            .Select(b => b.Id).ToList();

        var (typeNames, _) = await reportLines.TypeNamesAsync(ct);
        var shortages = replays.Values.SelectMany(r => r.Shortages).Where(s => !cards[s.Movement.MaterialId].IsService)
            .OrderBy(s => s.Movement.Date).ThenBy(s => s.Movement.BillNumber).Select(s => new StockShortage(s.Movement.BillId, s.Movement.BillTypeId,
                typeNames.GetValueOrDefault(s.Movement.BillTypeId, ""), s.Movement.BillNumber, s.Movement.Date, s.Movement.MaterialId,
                LocalName.Of(cards[s.Movement.MaterialId].Name, cards[s.Movement.MaterialId].LatinName), s.Quantity)).ToList();
        var (newPrices, oldPrices) = await PlanPricesAsync(cards, ct);
        return new Plan(replays, changed, stock, wrongBills, profits, newPrices, oldPrices,
            new StockRebuildResult(differences, storeDifferences, wrongBills.Count, Math.Max(newPrices.Count, oldPrices.Count), shortages));
    }

    /// <summary>آخر سعر لكل مادة ووحدة عند كل زبون. ما لا فاتورة له يبقى: قد يكون من ملف سابق.</summary>
    private async Task<(List<CustomerMaterialPrice> New, HashSet<Guid> Old)> PlanPricesAsync(Dictionary<Guid, Material> cards, CancellationToken ct)
    {
        var rows = await (
            from b in bills.Query().Where(b => b.IsPosted && b.CustomerId != Guid.Empty)
            from i in b.Items
            join t in types.Query() on b.BillTypeId equals t.Id
            where t.AffectsCustomerPrice && i.Price != 0
            select new { b.CustomerId, b.Date, b.Number, b.CurrencyId, b.CurrencyRate, t.VatSystem, Item = i }).AsNoTracking().ToListAsync(ct);
        var wanted = new Dictionary<(Guid, Guid, int), CustomerMaterialPrice>();
        foreach (var r in rows.Where(r => cards.ContainsKey(r.Item.MaterialId)).OrderBy(r => r.Date).ThenBy(r => r.Number).ThenBy(r => r.Item.Number))
        {
            var price = new CustomerMaterialPrice(r.CustomerId, r.Item.MaterialId);
            BillStock.WritePrice(price, r.Item, r.Date, r.CurrencyId, r.CurrencyRate, r.VatSystem, cards[r.Item.MaterialId]);
            wanted[(r.CustomerId, r.Item.MaterialId, (int)r.Item.Unit)] = price;
        }

        var billed = wanted.Keys.Select(k => (k.Item1, k.Item2)).ToHashSet();
        var old = new HashSet<Guid>();
        foreach (var price in await customerPrices.Query().AsNoTracking().ToListAsync(ct))
        {
            if (!billed.Contains((price.CustomerId, price.MaterialId)))
                continue;
            var key = (price.CustomerId, price.MaterialId, price.Unit);
            if (wanted.TryGetValue(key, out var right) && right.CurrencyId == price.CurrencyId && right.Date == price.Date && !Differs(right.Price, price.Price)
                && !Differs(right.DiscountValue, price.DiscountValue) && !Differs(right.ExtraValue, price.ExtraValue) && !Differs(right.CurrencyRate, price.CurrencyRate))
                wanted.Remove(key);
            else
                old.Add(price.Id);
        }
        return ([.. wanted.Values], old);
    }

    private static decimal MaxPriceOf(Material card, StockReplay replay, bool resets) => replay.LastPriced is not null || resets ? replay.MaxPrice : card.MaxPrice;

    private static bool Differs(decimal stored, decimal correct) => Math.Abs(stored - correct) > Tolerance.Price;
}
