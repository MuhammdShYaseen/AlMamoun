using AlMamoun.Application.Costing;
using AlMamoun.Application.Materials;
using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Domain.Inventory.Costing;
using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Application.Reports;

/// <summary>مطابقة حسابات المخزون مع قيمة البضاعة. المصدر: repStockAccountsCheck و repStockAccountsCheckByCost و repStockAccountsCheckByOap.</summary>
public sealed class StockAccountCheckService(
    IRepository<MaterialOutBalanceAveragePrice> periodPrices, MaterialSelector materials, StockMovements stockMovements, EntryLines lines, AccountTrees trees,
    CardAccess access, StockAccess stock) : IStockAccountCheckService
{
    /// <summary>حال مادة بعد حركة.</summary>
    private readonly record struct State(DateTime Date, decimal Quantity, decimal Value);

    public async Task<StockAccountCheck> CheckAsync(StockAccountCheckFilter f, CancellationToken ct = default)
    {
        var to = (f.To ?? DateTime.Today).Date;
        var cards = await (await materials.SelectAsync(new MaterialFilter { MaterialIds = f.MaterialId is { } id ? [id] : null, GroupId = f.GroupId }, ct))
            .Where(m => m.Type != MaterialType.Service).AsNoTracking().ToDictionaryAsync(m => m.Id, ct);
        // المجاميع من كل القيود والمواد، وإلا ظهر فرق لا وجود له. الأسطر وحدها حسب الصلاحيات
        await stock.EnsureBalanceAsync(ct);
        var rights = await stock.LoadAsync(ct);
        var shownCards = (await (await access.MaterialsAsync(await materials.SelectAsync(null, ct), PermissionOperation.Browse, ct)).Select(m => m.Id).ToListAsync(ct)).ToHashSet();
        var visible = (await trees.LoadAsync(ct)).Walk(f.AccountId).Select(p => p.Card.Id).ToHashSet();
        var places = (await trees.LoadAsync(ct, everything: true)).Walk(f.AccountId);
        var accountIds = places.ConvertAll(p => p.Card.Id);
        var filter = new EntryReportFilter { To = to };
        var sums = (await EntryLines.SumAsync(EntryLines.Within(await lines.SelectAsync(filter, ct, reading: EntryReading.Everything), filter).Where(r => accountIds.Contains(r.Line.AccountId)), ct))
            .ConvertAll(s => (s.AccountId, Date: s.Date.Date, Net: s.Debit - s.Credit));
        var movements = await stockMovements.LoadAsync(cards, null, to, ct);
        var states = f.UsesPeriodAverage ? await PeriodStatesAsync(movements, to, ct) : movements.ToDictionary(g => g.Key, StatesOf);

        // كل يوم تحرك فيه شيء، أو نهاية كل شهر
        var days = states.Values.SelectMany(s => s.Select(x => x.Date)).Concat(f.UsesPeriodAverage ? sums.Select(s => MonthEnd(s.Date, to)) : sums.Select(s => s.Date)).Append(to).Distinct().Order().ToList();
        var change = new Dictionary<DateTime, decimal>();
        foreach (var own in states.Values)
        {
            var before = 0m;
            foreach (var day in own.GroupBy(s => s.Date))
            {
                change[day.Key] = change.GetValueOrDefault(day.Key) + day.Last().Value - before;
                before = day.Last().Value;
            }
        }
        var booked = sums.GroupBy(s => f.UsesPeriodAverage ? MonthEnd(s.Date, to) : s.Date).ToDictionary(g => g.Key, g => g.Sum(s => s.Net));

        var (goods, accounts) = (0m, 0m);
        StockAccountPoint? problem = null;
        foreach (var day in days)
        {
            goods += change.GetValueOrDefault(day);
            accounts += booked.GetValueOrDefault(day);
            if (problem is null && Math.Abs(goods - accounts) > f.Tolerance)
                problem = new StockAccountPoint(day, goods, accounts);
        }

        var shown = problem?.Date ?? to;
        var previous = days.LastOrDefault(d => d < shown);
        return new StockAccountCheck(problem, new StockAccountPoint(to, goods, accounts), [.. states.Where(s => shownCards.Contains(s.Key) && rights.QuantityOf(cards[s.Key], 1) != 0).Select(s =>
            {
                var (card, now, before) = (cards[s.Key], At(s.Value, shown), At(s.Value, previous));
                return new StockAccountMaterial(card.Id, card.Code, LocalName.Of(card.Name, card.LatinName), card.Unit1, now.Quantity, rights.AverageOf(card, now.Value),
                    rights.AverageOf(card, now.Value - before.Value));
            }).Where(m => m.Value != 0 || m.Quantity != 0 || m.Movement != 0).OrderBy(m => m.Code, StringComparer.Ordinal)],
            [.. places.Where(p => p.IsLeaf && visible.Contains(p.Card.Id)).Select(p => new StockAccountBalance(p.Card.Id, p.Card.Code, p.Card.Name, NetOf(p.Card.Id, null), NetOf(p.Card.Id, previous)))
                .Where(a => a.Balance != 0 || a.Movement != 0)]);

        static State At(List<State> own, DateTime day) => own.LastOrDefault(s => s.Date <= day);

        // بعد يوم، أو من أول الملف
        decimal NetOf(Guid accountId, DateTime? after) => sums.Where(s => s.AccountId == accountId && s.Date <= shown && (after is null || s.Date > after)).Sum(s => s.Net);
    }

    /// <summary>كمية المادة وقيمتها بالوسطي المتحرك بعد كل حركة.</summary>
    private static List<State> StatesOf(IEnumerable<StockMovement> movements)
    {
        var (stock, average) = (0m, 0m);
        var result = new List<State>();
        foreach (var m in movements)
        {
            if (m.AffectsCost)
                average = AverageCost.After(stock, average, m.Direction, m.Quantity, m.Bonus, m.UnitCost);
            stock += m.Direction * m.Moved;
            result.Add(new State(m.Date.Date, stock, stock * average));
        }
        return result;
    }

    /// <summary>كمية كل مادة في نهاية كل شهر بسعر ذلك الشهر، أو بآخر سعر قبله.</summary>
    private async Task<Dictionary<Guid, List<State>>> PeriodStatesAsync(ILookup<Guid, StockMovement> movements, DateTime to, CancellationToken ct)
    {
        var ids = movements.Select(g => g.Key).ToList();
        var prices = (await periodPrices.Query().AsNoTracking().Where(p => ids.Contains(p.MaterialId)).OrderBy(p => p.StartDate).ToListAsync(ct)).ToLookup(p => p.MaterialId);
        return movements.ToDictionary(g => g.Key, g =>
        {
            var result = new List<State>();
            var own = g.ToList();
            for (var day = MonthEnd(own[0].Date, to); ; day = MonthEnd(day.AddDays(1), to))
            {
                var stock = own.Where(m => m.Date.Date <= day).Sum(m => m.Direction * m.Moved);
                result.Add(new State(day, stock, stock * (prices[g.Key].LastOrDefault(p => p.StartDate <= day)?.Price ?? 0)));
                if (day >= to)
                    return result;
            }
        });
    }

    private static DateTime MonthEnd(DateTime date, DateTime to)
    {
        var end = new DateTime(date.Year, date.Month, 1).AddMonths(1).AddDays(-1);
        return end < to ? end : to;
    }
}
