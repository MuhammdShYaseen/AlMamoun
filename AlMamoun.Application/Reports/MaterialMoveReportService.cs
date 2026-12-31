using AlMamoun.Application.Costing;
using AlMamoun.Application.Currencies;
using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Inventory.Costing;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Reports;

/// <summary>
/// حركة المواد قلماً قلماً. المصدر: repMatMove و repGetPrevBal و prcMatMoveReport و GetAllMatMoveInBills و repMatMoveByPrice و repTranceMovement
/// و repMinPurchasePriceMats، و prcGetAvgPriceByBranch و prcGetLastPriceByBranch و prcGetMaxPriceByBranch.
/// </summary>
public sealed class MaterialMoveReportService(
    IRepository<Material> materials,
    IRepository<Bill> bills,
    IRepository<StoreTransfer> transfers,
    IRepository<Account> accounts,
    StockLines stockLines,
    StockNames names,
    StockPrices stockPrices,
    StockMovements stockMovements,
    CardAccess access,
    StockAccess stock,
    CardScope scope,
    ReportChecks checks,
    CurrencyService currencies) : IMaterialMoveReportService
{
    private const int Chunk = 1000;

    /// <summary>أسماء البطاقات التي ترد في الأقلام.</summary>
    internal sealed record Names(
        IReadOnlyDictionary<Guid, StockNames.Card> Types, IReadOnlyDictionary<Guid, StockNames.Card> Stores, IReadOnlyDictionary<Guid, StockNames.Card> Centers,
        IReadOnlyDictionary<Guid, StockNames.Card> Branches);

    public async Task<MaterialLedger> GetLedgerAsync(Guid materialId, MaterialLedgerFilter filter, CancellationToken ct = default)
    {
        var card = await materials.GetRequiredAsync(materialId, ct);
        await access.EnsureMaterialAsync(card, PermissionOperation.Browse, ct);
        var f = filter with { MaterialId = materialId, GroupId = null, ConditionId = null, MaterialType = null };
        var (from, to) = StockLines.PeriodOf(f);
        var data = await stockLines.LoadAsync(f, null, to, ct, withRecost: true);
        var before = data.Lines.FindAll(l => l.Date < from);
        // الكمية بعد كل قلم لا معنى لها إذا تغيّرت الوحدة من قلم إلى آخر
        var unit = StockLines.UnitOf(f.Unit, card);
        var (factor, balance) = (card.UnitFactor(unit), before.Sum(l => l.Signed));
        var opening = balance / factor;
        var loaded = await NamesAsync(ct);
        var marks = await checks.LoadAsync(CheckedReport.MaterialMoves, filter.IsChecked, filter.AllUsersChecks, ct);
        var rows = InOrder(data.Lines.Where(l => from is null || l.Date >= from))
            .Select(l => (Line: l, Row: ToRow(l, f.Unit, loaded) with { Balance = (balance += l.Signed) / factor, Check = MarkOf(marks, l) })).ToList()
            .FindAll(x => marks.IsWanted(x.Line.Item?.Id ?? Guid.Empty)).ConvertAll(x => x.Row);
        var openingPrice = from is { } start ? (await stockPrices.LoadAsync(f, InventoryPriceMethod.Average, start.AddDays(-1), ct))(materialId, Guid.Empty) : 0;
        var closingPrice = (await stockPrices.LoadAsync(f, InventoryPriceMethod.Average, to, ct))(materialId, Guid.Empty);
        return new MaterialLedger(card.Id, card.Code, StockKeys.NameOf(card), card.UnitName(unit), opening, openingPrice * factor, rows, balance / factor, closingPrice * factor);
    }

    public async Task<MaterialMovesReport> GetMovesAsync(MaterialMovesFilter f, CancellationToken ct = default)
    {
        var (from, to) = StockLines.PeriodOf(f);
        var lines = (await stockLines.LoadAsync(f, from, to, ct)).Lines;
        var price = f.CompareWith == PriceReference.MaterialPrice ? await stockPrices.LoadAsync(f, f.Method, to, ct) : (_, _) => 0;
        var loaded = await NamesAsync(ct);
        var rows = new List<MaterialMoveRow>();
        var marks = await checks.LoadAsync(CheckedReport.MaterialMoves, f.IsChecked, f.AllUsersChecks, ct);
        foreach (var l in InOrder(lines).Where(l => marks.IsWanted(l.Item?.Id ?? Guid.Empty)))
        {
            var row = ToRow(l, f.Unit, loaded) with { Check = MarkOf(marks, l) };
            if (f.CompareWith is { } reference)
            {
                // قلم الهدايا وحدها لا سعر له
                if (l.Quantity == 0)
                    continue;
                var factor = StockLines.FactorOf(f.Unit, l);
                var compared = reference switch
                {
                    PriceReference.CostAtBill => l.Moved == 0 ? 0 : l.Cost / l.Moved * factor,
                    PriceReference.MaterialPrice => price(l.Card.Id, l.StoreId) * factor,
                    _ => f.Price
                };
                var own = f.UseNetPrice ? (l.Value - l.Discount + l.Extra) / l.Quantity * factor : row.Price;
                if (!IsWanted(f.Comparison, own - compared))
                    continue;
                row = row with { Price = own, ComparedPrice = compared };
            }
            rows.Add(row);
        }
        return new MaterialMovesReport(rows, [.. rows.GroupBy(r => (r.MaterialId, r.Unit, Price: decimal.Round(r.Price, 4))).OrderBy(g => g.First().Code, StringComparer.Ordinal)
            .ThenBy(g => g.Key.Price).Select(g => new MaterialPriceRow(g.Key.MaterialId, g.First().Code, g.First().Name, g.Key.Unit, g.Key.Price, g.Sum(r => r.Quantity),
                g.Sum(r => r.Bonus), g.Count()))]);
    }

    /// <summary>سطر إعادة التكليف ليس قلم فاتورة، فلا علامة له.</summary>
    private static CheckMark? MarkOf(ReportMarks marks, StockLine line) => line.Item is { } item ? marks.Of(item.Id) : null;

    private static bool IsWanted(PriceComparison comparison, decimal difference) => comparison switch
    {
        PriceComparison.Below => difference < -Tolerance.Price,
        PriceComparison.Above => difference > Tolerance.Price,
        _ => Math.Abs(difference) <= Tolerance.Price
    };

    // ── المناقلات ────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<TransferMovementRow>> GetTransfersAsync(StockReportFilter f, InventoryPriceMethod? method = null, CancellationToken ct = default)
    {
        var (from, to) = StockLines.PeriodOf(f);
        // النمط يُفحص على الطرفين معاً، والحساب حساب المناقلة لا حساب زبون
        var lines = (await stockLines.LoadAsync(f with { BillTypeIds = null, AccountId = null, CustomerId = null }, from, to, ct)).Lines.Where(l => l.IsTransfer).ToLookup(l => l.BillId);
        var accountIds = f.AccountId is { } accountId && accountId != Guid.Empty ? (await scope.OfAccountAsync(accountId, ct)).ConvertAll(a => a.Id) : null;
        var pairs = (await transfers.Query().AsNoTracking().ToListAsync(ct)).FindAll(t => lines.Contains(t.InBillId) || lines.Contains(t.OutBillId));
        var heads = new Dictionary<Guid, Bill>();
        foreach (var ids in pairs.SelectMany(t => new[] { t.InBillId, t.OutBillId }).Chunk(Chunk))
            foreach (var bill in await bills.Query().IgnoreAutoIncludes().AsNoTracking().Where(b => ids.Contains(b.Id)).ToListAsync(ct))
                heads[bill.Id] = bill;
        var accountNames = await accounts.Query().Select(a => new { a.Id, a.Name, a.LatinName }).ToDictionaryAsync(a => a.Id, a => LocalName.Of(a.Name, a.LatinName), ct);
        var price = method is { } wanted ? await stockPrices.LoadAsync(f, wanted, to, ct) : null;
        var loaded = await NamesAsync(ct);

        var result = new List<TransferMovementRow>();
        foreach (var pair in pairs)
        {
            var (goodsIn, goodsOut) = (heads.GetValueOrDefault(pair.InBillId), heads.GetValueOrDefault(pair.OutBillId));
            var main = goodsIn ?? goodsOut!;
            Guid[] sides = [goodsIn?.BillTypeId ?? Guid.Empty, goodsOut?.BillTypeId ?? Guid.Empty];
            if (f.BillTypeIds is { Count: > 0 } typeIds && !sides.Any(typeIds.Contains))
                continue;
            var (fromAccount, toAccount) = (goodsOut?.MaterialAccountId ?? Guid.Empty, goodsIn?.MaterialAccountId ?? Guid.Empty);
            if (accountIds is not null && !accountIds.Contains(fromAccount) && !accountIds.Contains(toAccount))
                continue;
            var items = lines.Contains(pair.InBillId) ? lines[pair.InBillId] : lines[pair.OutBillId];
            var rows = items.OrderBy(l => l.Item!.Number).Select(l => ToRow(price is null ? l : l with
            {
                UnitPrice = price(l.Card.Id, l.StoreId), Value = l.Quantity * price(l.Card.Id, l.StoreId)
            }, f.Unit, loaded)).ToList();
            var (fromStore, toStore) = (goodsOut?.StoreId ?? Guid.Empty, goodsIn?.StoreId ?? Guid.Empty);
            result.Add(new TransferMovementRow(pair.Id, main.Date, pair.InBillId, goodsIn?.Number ?? 0, main.BillTypeId, StockReportService.NameOf(loaded.Types, main.BillTypeId), pair.OutBillId,
                goodsOut?.Number ?? 0, fromStore, StockReportService.NameOf(loaded.Stores, fromStore), toStore, StockReportService.NameOf(loaded.Stores, toStore),
                goodsOut?.CostCenterId ?? Guid.Empty, goodsIn?.CostCenterId ?? Guid.Empty, fromAccount, accountNames.GetValueOrDefault(fromAccount, ""), toAccount,
                accountNames.GetValueOrDefault(toAccount, ""), main.BranchId, main.IsPosted, main.Notes, rows.Sum(r => r.Value), rows.Sum(r => r.Discount), rows.Sum(r => r.Extra), rows));
        }
        return [.. result.OrderBy(r => r.Date).ThenBy(r => r.InTypeName, StringComparer.Ordinal).ThenBy(r => r.InNumber)];
    }

    // ── الأسعار ──────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<LowestPurchasePriceRow>> GetLowestPurchasePricesAsync(StockReportFilter f, CancellationToken ct = default)
    {
        var (from, to) = StockLines.PeriodOf(f);
        var isAny = f.BillTypeIds is { Count: > 0 };
        var lines = (await stockLines.LoadAsync(f, from, to, ct, by: [StockDimension.Customer, StockDimension.Store, StockDimension.CostCenter])).Lines
            .Where(l => l.SeesPrices && l.IsInput && l.Quantity != 0 && (isAny || l.IsPurchase));
        var loaded = await NamesAsync(ct);
        var customers = await names.LoadAsync(StockDimension.Customer, ct);
        return [.. lines.GroupBy(l => (l.Card, l.CustomerId, l.StoreId, l.CostCenterId)).Select(g =>
        {
            var best = g.OrderBy(l => decimal.Round(l.UnitPrice, 6)).ThenByDescending(l => l.Date).ThenByDescending(l => l.BillNumber).First();
            var factor = StockLines.FactorOf(f.Unit, best);
            return new LowestPurchasePriceRow(best.Card.Id, best.Card.Code, StockKeys.NameOf(best.Card), StockReportService.LineUnit(f.Unit, best), g.Key.CustomerId,
                g.Key.CustomerId == Guid.Empty ? best.CustomerName : StockReportService.NameOf(customers, g.Key.CustomerId), g.Key.StoreId, StockReportService.NameOf(loaded.Stores, g.Key.StoreId),
                g.Key.CostCenterId, StockReportService.NameOf(loaded.Centers, g.Key.CostCenterId), best.UnitPrice * factor, best.BillId, best.BillNumber, best.Date);
        }).OrderBy(r => r.Code, StringComparer.Ordinal).ThenBy(r => r.Price).ThenBy(r => r.CustomerName, StringComparer.Ordinal)];
    }

    public async Task<IReadOnlyList<BranchPriceRow>> GetBranchPricesAsync(StockReportFilter f, bool byStore = false, CancellationToken ct = default)
    {
        var (_, to) = StockLines.PeriodOf(f);
        // المواد وحدها تلزم هنا: الأسعار من كل حركاتها حتى آخر المدة
        var data = await stockLines.LoadAsync(f, to.AddDays(1), to, ct, withServices: false);
        var movements = await stockMovements.LoadAsync(data.Cards, null, to, ct);
        var rights = await stock.LoadAsync(ct);
        var seesStore = await access.TreeAsync(PermissionSubject.Store, PermissionOperation.Browse, ct);
        var (_, rate) = await currencies.ResolveAsync(f.CurrencyId, null, to, ct);
        var loaded = await NamesAsync(ct);
        var result = new List<BranchPriceRow>();
        foreach (var card in data.Cards.Values.OrderBy(m => m.Code, StringComparer.Ordinal))
        {
            var unit = StockLines.UnitOf(f.Unit, card);
            var factor = card.UnitFactor(unit);
            var groups = movements[card.Id].Where(m => (f.BranchId is null || m.BranchId == f.BranchId) && seesStore(m.StoreId)).GroupBy(m => (m.BranchId, StoreId: byStore ? m.StoreId : (Guid?)null));
            foreach (var g in groups.OrderBy(g => StockReportService.NameOf(loaded.Branches, g.Key.BranchId), StringComparer.Ordinal))
            {
                List<StockMovement> own = [.. g.Select(m => m.AsReceived())];
                var seen = rights.Priced(own);
                var priced = seen.Where(m => m.AffectsLastPrice && m.UnitPrice != 0).ToList();
                var last = priced.OrderBy(m => m.Date).ThenBy(m => m.SortFlag).ThenBy(m => m.BillNumber).ThenBy(m => m.ItemNumber).LastOrDefault();
                result.Add(new BranchPriceRow(card.Id, card.Code, StockKeys.NameOf(card), card.UnitName(unit), g.Key.BranchId, StockReportService.NameOf(loaded.Branches, g.Key.BranchId),
                    g.Key.StoreId, g.Key.StoreId is { } storeId ? StockReportService.NameOf(loaded.Stores, storeId) : null, rights.QuantityOf(card, own.Sum(m => m.Direction * m.Moved)) / factor,
                    rights.AverageOf(card, AverageCost.Of(seen)) * factor / rate, rights.LastPriceOf(card, last?.UnitPrice ?? 0) * factor / rate, last?.Date,
                    priced.Where(m => m.IsInput).Select(m => m.UnitPrice).DefaultIfEmpty().Max() * factor / rate));
            }
        }
        return result;
    }

    // ── المشترك ──────────────────────────────────────────────────────────────

    private Task<Names> NamesAsync(CancellationToken ct) => NamesAsync(names, ct);

    internal static async Task<Names> NamesAsync(StockNames names, CancellationToken ct) => new(
        await names.LoadAsync(StockDimension.BillType, ct), await names.LoadAsync(StockDimension.Store, ct), await names.LoadAsync(StockDimension.CostCenter, ct),
        await names.LoadAsync(StockDimension.Branch, ct));

    internal static IEnumerable<StockLine> InOrder(IEnumerable<StockLine> lines) =>
        lines.OrderBy(l => l.Date).ThenBy(l => l.SortFlag).ThenBy(l => l.BillNumber).ThenByDescending(l => !l.IsInput && l.IsTransfer).ThenBy(l => l.Item!.Number);

    internal static MaterialMoveRow ToRow(StockLine l, ReportUnit unit, Names names)
    {
        var (i, factor) = (l.Item!, StockLines.FactorOf(unit, l));
        return new MaterialMoveRow
        {
            BillId = l.BillId, ItemId = i.Id, BillNumber = l.BillNumber, BillTypeId = l.TypeId, BillTypeName = StockReportService.NameOf(names.Types, l.TypeId), Kind = l.Kind,
            Date = l.Date, IsPosted = l.IsPosted, IsInput = l.IsInput, MaterialId = l.Card.Id, Code = l.Card.Code, Name = StockKeys.NameOf(l.Card),
            Unit = StockReportService.LineUnit(unit, l), Quantity = l.Quantity / factor, Bonus = l.Bonus / factor, Quantity2 = l.Quantity2, Quantity3 = l.Quantity3,
            Price = l.UnitPrice * factor, Value = l.Value, Discount = l.Discount, Extra = l.Extra, Vat = l.Vat, Profits = l.Profits, StoreId = l.StoreId,
            StoreName = StockReportService.NameOf(names.Stores, l.StoreId), CostCenterId = l.CostCenterId, CostCenterName = StockReportService.NameOf(names.Centers, l.CostCenterId),
            BranchId = l.BranchId, BranchName = StockReportService.NameOf(names.Branches, l.BranchId), CustomerId = l.CustomerId, CustomerName = l.CustomerName,
            PaymentMethod = l.PaymentMethod, SalesmanNumber = l.SalesmanNumber, VendorNumber = l.VendorNumber, Class = i.ClassName, ExpireDate = OrNull(l.ExpireDate),
            ProductionDate = OrNull(i.ProductionDate), Length = i.Length, Width = i.Width, Height = i.Height, Count = i.Count, BillNotes = l.BillNotes, Notes = i.Notes
        };

        static DateTime? OrNull(DateTime date) => date == Entity.NoDate ? null : date;
    }
}
