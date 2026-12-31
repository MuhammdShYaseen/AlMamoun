using AlMamoun.Application.Materials;
using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Costing;
using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Inventory.Costing;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Domain.Settings;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Costing;

/// <summary>الوسطي المرجح الثابت لكل شهر. المصدر: prcOutbalanceAveragePrice و repOutbalanceAvgPriceList و repOutbalanceAvgCheck.</summary>
public sealed class PeriodAverageService(
    IRepository<MaterialOutBalanceAveragePrice> prices,
    IRepository<Bill> bills,
    IRepository<BillType> types,
    IRepository<Option> options,
    StockMovements stockMovements,
    MaterialSelector selector,
    CardAccess access,
    StockAccess stock,
    IUnitOfWork unitOfWork) : IPeriodAverageService
{
    public async Task<IReadOnlyList<PeriodAverageRow>> GetListAsync(
        DateTime? from = null, DateTime? to = null, Guid? materialId = null, Guid? groupId = null, Guid? conditionId = null, CancellationToken ct = default)
    {
        var selected = await access.MaterialsAsync(await SelectAsync(materialId, groupId, conditionId, ct), PermissionOperation.Browse, ct);
        var rights = await stock.LoadAsync(ct);
        var (quantityLimit, averageLimit) = (rights.Quantity, rights.Average);
        var inPeriod = prices.Query().Where(p => (from == null || p.EndDate >= from) && (to == null || p.StartDate <= to));
        var rows = await (
            from p in inPeriod
            join m in selected on p.MaterialId equals m.Id
            orderby m.Code, p.StartDate
            select new { m.Id, m.Code, m.Name, m.LatinName, m.Unit1, Quantity = m.Security <= quantityLimit ? m.Quantity : 0, p.StartDate, p.EndDate,
                Price = m.Security <= averageLimit ? p.Price : 0 }).ToListAsync(ct);
        return
        [
            .. rows.GroupBy(r => r.Id).Select(g => (First: g.First(), All: g)).Select(g => new PeriodAverageRow(g.First.Id, g.First.Code,
                LocalName.Of(g.First.Name, g.First.LatinName), g.First.Unit1, g.First.Quantity,
                [.. g.All.Select(r => new PeriodAveragePrice(r.StartDate, r.EndDate, r.Price))]))
        ];
    }

    public Task<int> CalculateAsync(PeriodAverageRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var (start, to) = (request.From.Date, request.To.Date);
            if (start > to)
                throw new DomainException("Period", Messages.PeriodEndBeforeStart);
            var end = start;
            while (end <= to)
                end = end.AddMonths(1);
            end = end.AddDays(-1);

            var cards = await (await SelectAsync(request.MaterialId, request.GroupId, request.ConditionId, ct)).AsNoTracking().ToDictionaryAsync(m => m.Id, ct);
            var ids = cards.Keys.ToList();
            var movements = await stockMovements.LoadAsync(cards, null, end, ct);
            var fileStart = await options.GetDateAsync(OptionNames.PeriodStart, ct) ?? DateTime.MinValue;
            var recostTypes = await types.Query().Where(MaterialRecostService.IsRecostType).Select(t => t.Id).ToListAsync(ct);
            var purchaseDays = await PurchaseDaysAsync(start, end, recostTypes, ct);
            var stored = (await prices.Query().Where(p => ids.Contains(p.MaterialId)).ToListAsync(ct)).ToLookup(p => p.MaterialId);

            var count = 0;
            foreach (var id in ids)
            {
                var all = movements[id].Where(m => m.Date >= fileStart).ToList();
                // السعر الجديد يغيّر ما بعده، فالفترات اللاحقة التي لم يُطلب حسابها تُحذف
                var later = stored[id].Where(p => p.StartDate >= start).ToDictionary(p => p.StartDate);
                var previous = stored[id].Where(p => p.StartDate < start && p.EndDate >= start.AddDays(-1)).Select(p => (decimal?)p.Price).FirstOrDefault();
                for (var period = start; period <= end; period = period.AddMonths(1))
                {
                    var (first, next) = (period, period.AddMonths(1));
                    var row = later.GetValueOrDefault(first);
                    if (request.KeepEmptyInFirstPeriod && (first.Year, first.Month) == (fileStart.Year, fileStart.Month)
                        && Math.Abs(Sum(all.Where(m => m.Date >= first && m.Date < end.AddDays(1)))) <= Tolerance.Quantity)
                    {
                        previous = row?.Price;
                        later.Remove(first);
                        continue;
                    }

                    var price = PeriodAverage.Of(all.Where(m => m.Date >= first && m.Date < next), Sum(all.Where(m => m.Date < first)), previous,
                        recostTypes, purchaseDays.Exists(d => d >= first && d < next));
                    if (row is null)
                        await prices.AddAsync(new MaterialOutBalanceAveragePrice(id, first, next.AddDays(-1), price), ct);
                    else
                        row.SetPrice(next.AddDays(-1), price);
                    later.Remove(first);
                    previous = price;
                    count++;
                }
                prices.RemoveRange(later.Values);
            }
            return count;
        }, ct);

    public async Task<IReadOnlyList<PeriodAverageDifference>> CheckAsync(PeriodAverageRequest request, CancellationToken ct = default)
    {
        var (start, to) = (request.From.Date, request.To.Date);
        if (start > to)
            throw new DomainException("Period", Messages.PeriodEndBeforeStart);
        var periods = new List<(DateTime First, DateTime Next)>();
        for (var first = start; first <= to; first = first.AddMonths(1))
            periods.Add((first, first.AddMonths(1)));
        var end = periods[^1].Next.AddDays(-1);

        var cards = await (await SelectAsync(request.MaterialId, request.GroupId, request.ConditionId, ct)).AsNoTracking().ToDictionaryAsync(m => m.Id, ct);
        var ids = cards.Keys.ToList();
        var movements = await stockMovements.LoadAsync(cards, null, end, ct);
        var fileStart = await options.GetDateAsync(OptionNames.PeriodStart, ct) ?? DateTime.MinValue;
        var recostTypes = await types.Query().Where(MaterialRecostService.IsRecostType).Select(t => t.Id).ToListAsync(ct);
        var purchaseDays = await PurchaseDaysAsync(start, end, recostTypes, ct);
        var stored = (await prices.Query().AsNoTracking().Where(p => ids.Contains(p.MaterialId)).ToListAsync(ct)).ToLookup(p => p.MaterialId);
        return [.. cards.Values.OrderBy(c => c.Code, StringComparer.Ordinal).SelectMany(card =>
        {
            var all = movements[card.Id].Where(m => m.Date >= fileStart).ToList();
            return periods.Select(p =>
            {
                var inPeriod = all.FindAll(m => m.Date >= p.First && m.Date < p.Next);
                var opening = Sum(all.Where(m => m.Date < p.First));
                // كل فترة تُفحص بسعر التي قبلها كما خُزّن، حتى لا يظهر الخطأ الواحد في كل ما بعده
                var previous = stored[card.Id].Where(s => s.StartDate < p.First && s.EndDate >= p.First.AddDays(-1)).Select(s => (decimal?)s.Price).FirstOrDefault();
                var own = stored[card.Id].Where(s => s.StartDate == p.First).Select(s => (decimal?)s.Price).FirstOrDefault();
                return new PeriodAverageDifference(card.Id, card.Code, LocalName.Of(card.Name, card.LatinName), p.First, p.Next.AddDays(-1), own,
                    PeriodAverage.Of(inPeriod, opening, previous, recostTypes, purchaseDays.Exists(d => d >= p.First && d < p.Next)));
            }).Where(d => Math.Abs((d.Stored ?? 0) - d.Expected) > Tolerance.Price);
        })];
    }

    /// <summary>أيام فيها فواتير تؤثر على الكلفة، لأي مادة، غير بطاقات التكليف.</summary>
    private Task<List<DateTime>> PurchaseDaysAsync(DateTime start, DateTime end, List<Guid> recostTypes, CancellationToken ct)
    {
        var next = end.AddDays(1);
        return (
            from b in bills.Query().Where(b => b.IsPosted && b.Date >= start && b.Date < next)
            join t in types.Query() on b.BillTypeId equals t.Id
            where t.AffectsCostPrice && !recostTypes.Contains(t.Id)
            select b.Date).Distinct().ToListAsync(ct);
    }

    private static decimal Sum(IEnumerable<StockMovement> movements) => movements.Sum(m => m.Direction * m.Moved);

    private async Task<IQueryable<Material>> SelectAsync(Guid? materialId, Guid? groupId, Guid? conditionId, CancellationToken ct) =>
        (await selector.SelectAsync(new MaterialFilter
        {
            GroupId = groupId, ConditionId = conditionId, MaterialIds = materialId is { } id ? [id] : null
        }, ct)).Where(m => m.Type != MaterialType.Service);
}
