using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Domain.Inventory.Costing;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Settings;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Reports;

/// <summary>
/// جرد المواد وحركتها الإجمالية. المصدر: prcCallPricesProcs2 و prcCalcQnt_mt2 و prcCallQnt و prcCallVrtInvPricesProcs و repStockAnalyzer و repStockCompare،
/// و prcCallCalcInOutMtMove و rep_GroupMoveByBType و repMtMonthlyMove و repTotalMatMoveMonthly و repAnnualProuductsTrialBalance و repStoreMoveAndCostCenter
/// و repMatMaxMove و repMatMoveByUnits، و repCustMaxMove و repCustMoveByBill و repCustomerMonthlyMove و repMatMoveByCust، و repMatOverflow و repInOutMatTerms و repMatNoMove و repNegativeOut و repCheckStock و GetMatDetails.
/// </summary>
public sealed class StockReportService(
    IRepository<Option> options,
    IRepository<MaterialPriceHistory> history,
    StockLines stockLines,
    StockNames names,
    StockPrices stockPrices,
    IReportService reports) : IStockReportService
{
    private static readonly Func<Guid, Guid, decimal> NoPrice = (_, _) => 0;

    // ── الجرد ────────────────────────────────────────────────────────────────

    public async Task<StockInventory> GetInventoryAsync(StockInventoryFilter f, CancellationToken ct = default)
    {
        var (from, to) = StockLines.PeriodOf(f);
        var data = await stockLines.LoadAsync(f, null, to, ct, withServices: false, reading: StockReading.Balance, by: f.By);
        IEnumerable<StockLine> lines = data.Lines;
        if (f.ExpireFrom is not null || f.ExpireTo is not null)
            lines = lines.Where(l => l.ExpireDate != Entity.NoDate && (f.ExpireFrom is null || l.ExpireDate >= f.ExpireFrom) && (f.ExpireTo is null || l.ExpireDate <= f.ExpireTo));
        if (f.IncludeUnmoved)
            lines = WithUnmoved(lines, data.Cards);
        var selected = lines.ToList();
        var (openingPrice, price) = from is { } start
            ? await stockPrices.LoadAsync(f, f.Method, start.AddDays(-1), to, ct, f.CostPerStore)
            : (NoPrice, await stockPrices.LoadAsync(f, f.Method, to, ct, f.CostPerStore));

        var rows = Rows(await names.KeysAsync(f.By, false, ct));
        var groups = f.WithGroups ? Rows(await names.KeysAsync([StockDimension.MaterialGroup], true, ct)) : [];
        return new StockInventory(from, to, rows, groups, rows.Sum(r => r.OpeningValue), rows.Sum(r => r.Value));

        List<StockInventoryRow> Rows(StockKeys keys)
        {
            var buckets = Collect(selected, keys, f.Unit, 1, l => from is { } first && l.Date < first ? -1 : 0, price, openingPrice);
            return [.. buckets.Where(b => !f.HideBalanced || Math.Abs(b.Quantity) > Tolerance.Quantity).Select(b =>
            {
                var card = keys.HasMaterial ? b.First.Card : null;
                var average = Math.Abs(b.Quantity) > Tolerance.Quantity ? b.Value / b.Quantity
                    : card is null ? 0 : price(card.Id, b.First.StoreId) * StockLines.FactorOf(f.Unit, b.First);
                return new StockInventoryRow(b.Keys, UnitName(f.Unit, keys, b), b.Opening, b.OpeningValue, b.AllIn.ToTotals(), b.AllOut.ToTotals(), b.Quantity, b.Quantity2,
                    b.Quantity3, average, b.Value, f.WithParts && card is not null ? card.Split(b.FirstUnitQuantity).ConvertAll(p => new StockPart(card.UnitName(p.Unit), p.Quantity)) : []);
            })];
        }
    }

    // ── الحركة ───────────────────────────────────────────────────────────────

    public async Task<StockMovementReport> GetMovementAsync(StockMovementFilter f, CancellationToken ct = default)
    {
        var (from, to) = StockLines.PeriodOf(f);
        var periods = await PeriodsAsync(f, from, to, ct);
        // الفترات التي يحددها المستخدم قد تبدأ بعد أول المدة
        var start = periods.Count > 0 ? periods[0].Start : from;
        var data = await stockLines.LoadAsync(f, f.WithOpening ? null : start, to, ct, by: f.By);
        var lines = f.IncludeUnmoved ? [.. WithUnmoved(data.Lines, data.Cards)] : data.Lines;
        var keys = await names.KeysAsync(f.By, f.RollUp, ct);
        var price = f.Method is { } method ? await stockPrices.LoadAsync(f, method, to, ct) : NoPrice;

        var buckets = Collect(lines, keys, f.Unit, Math.Max(periods.Count, 1), l => l.Date < start ? -1 : PeriodOf(periods, l.Date), price, price);
        var total = new { In = new StockSum(), Out = new StockSum() };
        foreach (var l in data.Lines.Where(l => start is null || l.Date >= start))
            (l.IsInput ? total.In : total.Out).Add(l, StockLines.FactorOf(f.Unit, l));

        var (allIn, allOut) = (total.In.ToTotals(), total.Out.ToTotals());
        var whole = Weight(f, allIn, allOut);
        var rows = buckets.ConvertAll(b =>
        {
            var (goodsIn, goodsOut) = (b.AllIn.ToTotals(), b.AllOut.ToTotals());
            var balance = b.Opening;
            var cells = b.In.Zip(b.Out, (i, o) => new StockCell(i.ToTotals(), o.ToTotals(), balance += i.Moved - o.Moved)).ToList();
            return new StockMovementRow(b.Keys, UnitName(f.Unit, keys, b), b.Opening, cells, goodsIn, goodsOut, balance, f.Method is null ? null : b.Value - b.OpeningValue,
                f.Order == StockOrder.Code ? null : whole == 0 ? 0 : Weight(f, goodsIn, goodsOut) / whole * 100, b.FirstPurchase, b.LastSale, b.LastMove);
        });
        if (f.Order != StockOrder.Code)
            rows = [.. rows.OrderByDescending(r => Weight(f, r.In, r.Out))];
        return new StockMovementReport([.. periods.Select((p, i) => new MovementPeriod(i + 1, p.Start, p.End))], f.Top > 0 ? [.. rows.Take(f.Top)] : rows, allIn, allOut);
    }

    private static decimal Weight(StockMovementFilter f, StockTotals goodsIn, StockTotals goodsOut)
    {
        var (into, outOf) = (Of(goodsIn), Of(goodsOut));
        return f.Flow switch { StockFlow.In => into - outOf, StockFlow.Out => outOf - into, _ => into + outOf };

        decimal Of(StockTotals t) => f.Order switch
        {
            StockOrder.Quantity => t.Moved,
            StockOrder.Moves => t.Moves,
            StockOrder.Value => t.Net,
            StockOrder.Bills => t.Bills,
            _ => 0
        };
    }

    private async Task<List<DatePeriod>> PeriodsAsync(StockMovementFilter f, DateTime? from, DateTime to, CancellationToken ct)
    {
        if (f.PeriodStarts is { Count: > 0 } starts)
            return ReportPeriods.Split(starts, to);
        if (f.Period is not { } period)
            return [];
        return ReportPeriods.Split(period, from ?? throw new DomainException("Period", Messages.ReportPeriodRequired), to, await options.GetFirstDayOfWeekAsync(ct));
    }

    private static int PeriodOf(List<DatePeriod> periods, DateTime date) => periods.Count == 0 ? 0 : periods.FindLastIndex(p => p.Start <= date.Date);

    // ── الحدود ───────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<StockLimitsRow>> GetLimitsAsync(StockLimitsFilter f, CancellationToken ct = default)
    {
        var (from, to) = StockLines.PeriodOf(f);
        if (f.AveragePer is not null && from is null)
            throw new DomainException("Period", Messages.ReportPeriodRequired);
        var data = await stockLines.LoadAsync(f, null, to, ct, withServices: false, reading: StockReading.Balance, by: f.By);
        var keys = await names.KeysAsync(f.By, false, ct);
        var lines = f.IncludeUnmoved ? [.. WithUnmoved(data.Lines, data.Cards)] : data.Lines;
        var result = new List<StockLimitsRow>();
        foreach (var b in Collect(lines, keys, f.Unit, 1, l => from is { } start && l.Date < start ? -1 : 0, NoPrice, NoPrice))
        {
            if (f.HideBalanced && Math.Abs(b.Quantity) <= Tolerance.Quantity)
                continue;
            var limits = b.MaterialIds.Select(id => data.Cards[id]).Aggregate(new StockLimits(), (sum, m) =>
            {
                var factor = m.UnitFactor(StockLines.UnitOf(f.Unit, m));
                return sum + new StockLimits(m.LowLimit / factor, m.HighLimit / factor, m.OrderLimit / factor);
            });
            if (limits.Excess(f.Check, b.Quantity, f.MinQuantity, f.MaxQuantity) is { } difference)
                result.Add(new StockLimitsRow(b.Keys, UnitName(f.Unit, keys, b), limits.Low, limits.High, limits.Order, b.Opening, b.AllIn.Moved, b.AllOut.Moved, b.Quantity, difference,
                    f.AveragePer is { } period ? StockLimits.AveragePerPeriod(b.SoldQuantity, from!.Value, to, period) : null));
        }
        return result;
    }

    // ── الراكد ───────────────────────────────────────────────────────────────

    /// <summary>الأصل يعدّ في الكمية الفواتير غير المرحّلة ويهمل الهدايا. هنا الكمية نفسها التي في الجرد.</summary>
    public async Task<IReadOnlyList<IdleMaterialRow>> GetIdleAsync(IdleMaterialsFilter f, CancellationToken ct = default)
    {
        var (from, to) = StockLines.PeriodOf(f);
        var moves = (await stockLines.LoadAsync(f, from, to, ct, withServices: false)).Lines.ToLookup(l => l.Card.Id);
        var stock = await stockLines.LoadAsync(new StockReportFilter
        {
            To = to, MaterialId = f.MaterialId, GroupId = f.GroupId, ConditionId = f.ConditionId, MaterialType = f.MaterialType, StoreId = f.StoreId
        }, null, to, ct, withServices: false, reading: StockReading.Balance);
        var owned = stock.Lines.ToLookup(l => l.Card.Id);
        var price = await stockPrices.LoadAsync(f, f.Method, to, ct);

        var result = new List<IdleMaterialRow>();
        foreach (var card in stock.Cards.Values.OrderBy(m => m.Code, StringComparer.Ordinal))
        {
            var count = moves[card.Id].Select(l => l.BillId).Distinct().Count();
            var quantity = owned[card.Id].Sum(l => l.Signed);
            if (count >= f.LessThanMoves || (f.MovedOnly && count == 0) || (!f.IncludeEmpty && quantity <= Tolerance.Quantity))
                continue;
            var unit = StockLines.UnitOf(f.Unit, card);
            var (factor, unitPrice) = (card.UnitFactor(unit), price(card.Id, Guid.Empty));
            result.Add(new IdleMaterialRow(card.Id, card.Code, StockKeys.NameOf(card), card.GroupId, card.UnitName(unit), quantity / factor, unitPrice * factor, quantity * unitPrice, count,
                moves[card.Id].Sum(l => l.Signed) / factor, Last(owned[card.Id]), First(owned[card.Id].Where(l => l.IsPurchase)), Last(owned[card.Id].Where(l => l.IsSale))));
        }
        return result;

        static DateTime? Last(IEnumerable<StockLine> lines) => lines.Max(l => (DateTime?)l.Date);
        static DateTime? First(IEnumerable<StockLine> lines) => lines.Min(l => (DateTime?)l.Date);
    }

    // ── السالب ───────────────────────────────────────────────────────────────

    public async Task<NegativeStockReport> GetNegativeAsync(StockReportFilter f, CancellationToken ct = default)
    {
        var (from, to) = StockLines.PeriodOf(f);
        var data = await stockLines.LoadAsync(new StockReportFilter
        {
            To = to, MaterialId = f.MaterialId, GroupId = f.GroupId, ConditionId = f.ConditionId, MaterialType = f.MaterialType, StoreId = f.StoreId, CostCenterId = f.CostCenterId,
            BranchId = f.BranchId
        }, null, to, ct, withRecost: true, withServices: false, reading: StockReading.Everything, by: [StockDimension.Store]);
        var storeNames = await names.LoadAsync(StockDimension.Store, ct);
        var centerNames = await names.LoadAsync(StockDimension.CostCenter, ct);
        var typeNames = await names.LoadAsync(StockDimension.BillType, ct);

        var rows = new List<NegativeIssueRow>();
        foreach (var group in data.Lines.GroupBy(l => (l.Card, l.StoreId)).OrderBy(g => g.Key.Card.Code, StringComparer.Ordinal).ThenBy(g => NameOf(storeNames, g.Key.StoreId), StringComparer.Ordinal))
        {
            var (card, balance) = (group.Key.Card, 0m);
            // ما دخل في اليوم نفسه يسبق ما خرج، حتى لا يُعد البيع سالباً لأن الشراء سُجّل بعده
            foreach (var l in group.OrderBy(l => l.Date.Date).ThenByDescending(l => l.IsInput).ThenBy(l => l.SortFlag).ThenBy(l => l.BillNumber).ThenBy(l => l.Item!.Number))
            {
                balance += l.Signed;
                if (balance >= -Tolerance.Quantity || l.IsInput || l.Date < from || !l.IsVisible
                    || (f.BillTypeIds is { Count: > 0 } typeIds && !typeIds.Contains(l.TypeId)) || (f.CustomerId is { } customerId && l.CustomerId != customerId))
                    continue;
                var factor = StockLines.FactorOf(f.Unit, l);
                rows.Add(new NegativeIssueRow(card.Id, card.Code, StockKeys.NameOf(card), LineUnit(f.Unit, l), l.StoreId, NameOf(storeNames, l.StoreId), l.BillId, l.BillNumber, l.TypeId,
                    NameOf(typeNames, l.TypeId), l.Date, l.CostCenterId, NameOf(centerNames, l.CostCenterId), l.Item!.Notes.Length > 0 ? l.Item.Notes : l.BillNotes, l.Moved / factor,
                    balance / factor));
            }
        }
        return new NegativeStockReport(rows, [.. rows.GroupBy(r => (r.MaterialId, r.StoreId, r.Unit)).Select(g => new LowestStockRow(
            g.Key.MaterialId, g.First().Code, g.First().Name, g.Key.Unit, g.Key.StoreId, g.First().StoreName, g.Min(r => r.Balance)))]);
    }

    // ── قيمة المخزون ─────────────────────────────────────────────────────────

    public async Task<StockValueReport> GetValueAsync(StockValueFilter f, CancellationToken ct = default)
    {
        var date = (f.Date ?? DateTime.Today).Date;
        var end = EntryLines.NextDay(date);
        var data = await stockLines.LoadAsync(
            new StockReportFilter { MaterialId = f.MaterialId, GroupId = f.GroupId, ConditionId = f.ConditionId, StoreId = f.StoreId }, null, date, ct, withServices: false, reading: StockReading.Balance);
        var priceDate = await history.Query().Where(h => h.Date < end).MaxAsync(h => (DateTime?)h.Date, ct);
        var recorded = priceDate is null ? [] : (await history.Query().AsNoTracking().Where(h => h.Date == priceDate).ToListAsync(ct))
            .DistinctBy(h => h.MaterialId).ToDictionary(h => h.MaterialId, h => h.PriceOf(f.PriceType));
        var rows = data.Lines.GroupBy(l => l.Card).OrderBy(g => g.Key.Code, StringComparer.Ordinal).Select(g =>
        {
            // السجل يحفظ ما في البطاقة، فهو نسبة ربح للمادة المسعّرة بالنسبة
            var price = g.Key.IsPercent(f.PriceType) ? null : recorded.GetValueOrDefault(g.Key.Id);
            return new StockValueRow(g.Key.Id, g.Key.Code, StockKeys.NameOf(g.Key), g.Key.Unit1, g.Sum(l => l.Signed), price ?? g.Key.SellingPrice(f.PriceType, MaterialUnit.First));
        }).Where(r => Math.Abs(r.Quantity) > Tolerance.Quantity).ToList();
        var value = rows.Sum(r => r.Value);
        decimal? balance = f.AccountId is { } accountId && accountId != Guid.Empty ? (await reports.GetAccountBalanceAsync(accountId, null, date, ct: ct)).Balance : null;
        return new StockValueReport(date, priceDate, rows, value, balance, value - balance);
    }

    // ── المشترك ──────────────────────────────────────────────────────────────

    /// <param name="periodOf">رقم فترة القلم، أو -1 لما قبل المدة.</param>
    private static List<StockBucket> Collect(
        IEnumerable<StockLine> lines, StockKeys keys, ReportUnit unit, int periods, Func<StockLine, int> periodOf, Func<Guid, Guid, decimal> price,
        Func<Guid, Guid, decimal> openingPrice)
    {
        var buckets = new Dictionary<StockKey[], StockBucket>(StockKeys.Comparer.Instance);
        foreach (var line in lines)
        {
            var (factor, period) = (StockLines.FactorOf(unit, line), periodOf(line));
            var (own, before) = (price(line.Card.Id, line.StoreId), period < 0 ? openingPrice(line.Card.Id, line.StoreId) : 0);
            foreach (var key in keys.Of(line))
            {
                if (!buckets.TryGetValue(key, out var bucket))
                    buckets[key] = bucket = new StockBucket(key, line, periods);
                bucket.Add(line, factor, period, own, before);
            }
        }
        return [.. keys.InOrder(buckets.Values, b => b.Keys)];
    }

    /// <summary>سطر فارغ لكل مادة لم تتحرك.</summary>
    private static IEnumerable<StockLine> WithUnmoved(IEnumerable<StockLine> lines, IReadOnlyDictionary<Guid, Material> cards)
    {
        var moved = new HashSet<Guid>();
        foreach (var line in lines)
        {
            moved.Add(line.Card.Id);
            yield return line;
        }
        foreach (var card in cards.Values.Where(c => !moved.Contains(c.Id)))
            yield return new StockLine { Card = card };
    }

    private static string UnitName(ReportUnit unit, StockKeys keys, StockBucket bucket) => keys.UnitName(unit, bucket.First);

    internal static string LineUnit(ReportUnit unit, StockLine l) =>
        l.Card.UnitName(unit == ReportUnit.Billed ? l.Item?.Unit ?? MaterialUnit.First : StockLines.UnitOf(unit, l.Card));

    internal static string NameOf(IReadOnlyDictionary<Guid, StockNames.Card> cards, Guid id) => cards.TryGetValue(id, out var card) ? card.Name : "";
}
