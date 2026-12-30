using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Reports;

/// <summary>أعمار البضاعة. المصدر: repGetAges_bi. التوزيع نفسه الذي في أعمار الديون: ما خرج يغطي الأقدم.</summary>
public sealed class MaterialAgeService(IRepository<DebtAge> ages, StockLines stockLines, StockNames names) : IMaterialAgeService
{
    /// <summary>بضاعة لها عمر: قلم شراء، أو جزء من قلم أول المدة بتاريخه في الملف السابق.</summary>
    /// <param name="Quantity">بالوحدة الأولى.</param>
    private sealed record Part(StockLine Line, DateTime Date, decimal Quantity, bool IsTransferred);

    public async Task<IReadOnlyList<MaterialAgeRow>> GetAsync(MaterialAgesFilter f, CancellationToken ct = default)
    {
        var (_, until) = StockLines.PeriodOf(f with { From = null });
        var data = await stockLines.LoadAsync(f, null, until, ct, withServices: false);
        var carried = (await ages.Query().AsNoTracking().Where(a => a.Type == DebtAgeType.BillItem).ToListAsync(ct)).ToLookup(a => a.ReferenceId);
        var stores = f.PerStore ? await names.LoadAsync(StockDimension.Store, ct) : null;
        var types = await names.LoadAsync(StockDimension.BillType, ct);

        var result = data.Lines.GroupBy(l => (l.Card, StoreId: f.PerStore ? l.StoreId : (Guid?)null)).Select(g => ToRow(g.Key.Card, g.Key.StoreId, [.. g])).ToList();
        if (f.IncludeEmpty)
            result.AddRange(data.Cards.Values.ExceptBy(data.Lines.Select(l => l.Card.Id), m => m.Id).Select(m => ToRow(m, null, [])));
        else
            result.RemoveAll(r => Math.Abs(r.Quantity) <= Tolerance.Quantity);
        return [.. result.OrderBy(r => r.Code, StringComparer.Ordinal).ThenBy(r => r.StoreName, StringComparer.CurrentCulture)];

        MaterialAgeRow ToRow(Material card, Guid? storeId, List<StockLine> lines)
        {
            var (bought, others) = (lines.FindAll(HasAge), lines.FindAll(l => !HasAge(l)));
            var issued = -others.Sum(l => l.IsInput ? QuantityOf(l) : -QuantityOf(l));
            var parts = bought.SelectMany(PartsOf).OrderBy(p => p.Date).ThenBy(p => p.Line.SortFlag).ThenBy(p => p.Line.BillNumber).ThenBy(p => p.Line.Item!.Number).ToList();
            var open = DebtAging.Open(parts, p => p.Quantity, Math.Max(issued, 0));

            var unit = StockLines.UnitOf(f.Unit, card);
            var factor = card.UnitFactor(unit);
            var quantity = parts.Sum(p => p.Quantity) - issued;
            var amounts = open.ConvertAll(p => (Age: DebtAging.AgeOf(p.Debt.Date, until), p.Remaining, Value: p.Remaining * PriceOf(p.Debt.Line)));
            var quantities = DebtAging.ByPeriod(amounts.Select(a => (a.Age, a.Remaining / factor)), f.PeriodCount, f.PeriodDays);
            var values = DebtAging.ByPeriod(amounts.Select(a => (a.Age, a.Value)), f.PeriodCount, f.PeriodDays);
            return new MaterialAgeRow(card.Id, card.Code, StockKeys.NameOf(card), card.GroupId, card.UnitName(unit), storeId,
                stores is null || storeId is null ? null : StockReportService.NameOf(stores, storeId.Value), quantity / factor, (quantity - open.Sum(p => p.Remaining)) / factor,
                amounts.Sum(a => a.Value), [.. quantities.Zip(values, (q, v) => new MaterialAgeCell(q, v))],
                !f.WithBills ? [] : open.ConvertAll(p =>
                {
                    var l = p.Debt.Line;
                    return new MaterialAgeBill(l.BillId, l.Item!.Id, l.BillNumber, l.TypeId, StockReportService.NameOf(types, l.TypeId), p.Debt.Date, DebtAging.AgeOf(p.Debt.Date, until),
                        l.ExpireDate == Entity.NoDate ? null : l.ExpireDate, p.Debt.Quantity / factor, p.Remaining / factor, PriceOf(l) * factor, p.Debt.IsTransferred,
                        l.Item.Notes.Length > 0 ? l.Item.Notes : l.BillNotes);
                }));
        }

        bool HasAge(StockLine l) => l.IsInput && (l.IsOpening || l.Kind == BillKind.Purchase || (f.InputsHaveAge && l.Kind == BillKind.Input));

        decimal QuantityOf(StockLine l) => f.WithoutBonus ? l.Quantity : l.Moved;

        IEnumerable<Part> PartsOf(StockLine l) => carried.Contains(l.Item!.Id)
            ? carried[l.Item.Id].Select(a => new Part(l, a.Date, a.Value, true))
            : [new Part(l, l.Date, QuantityOf(l), false)];

        static decimal PriceOf(StockLine l) => l.Quantity == 0 ? 0 : (l.Value - l.Discount + l.Extra) / l.Quantity;
    }
}
