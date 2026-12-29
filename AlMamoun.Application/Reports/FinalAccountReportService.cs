using AlMamoun.Application.Currencies;
using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Reports;

/// <summary>
/// المتاجرة والأرباح والخسائر والميزانية. المصدر: prcGetFinalAcc و prc_getIncome و prc_EPGoods.
/// </summary>
public sealed class FinalAccountReportService(
    IRepository<Option> options,
    EntryLines lines,
    AccountTrees trees,
    GoodsValue goods,
    CurrencyService currencies) : IFinalAccountReportService
{
    private sealed class Totals
    {
        public decimal Debit, Credit, Goods;

        public void Add(Totals o) => (Debit, Credit, Goods) = (Debit + o.Debit, Credit + o.Credit, Goods + o.Goods);

        /// <param name="value">موجب للمدين.</param>
        public void AddGoods(decimal value)
        {
            Goods += value;
            (Debit, Credit) = value > 0 ? (Debit + value, Credit) : (Debit, Credit - value);
        }
    }

    public async Task<FinalAccountReport> GetAsync(Guid finalAccountId, FinalAccountFilter f, CancellationToken ct = default)
    {
        var to = (f.To ?? DateTime.Today).Date;
        var from = f.From?.Date;
        if (from > to)
            throw new DomainException("Period", Messages.PeriodEndBeforeStart);
        if (f.Rate is { } given)
            CurrencyService.EnsurePositive(given);
        var tree = await trees.LoadAsync(ct);
        var root = tree.Cards.GetValueOrDefault(finalAccountId) ?? throw RepositoryExtensions.NotFound<Account>();
        if (root.Type != AccountType.Final)
            throw new DomainException("FinalAccount", Messages.FinalAccountRequired, root);
        var finals = tree.WalkFinals(root);
        var finalIds = finals.Select(p => p.Card.Id).ToHashSet();
        var own = tree.Cards.Values.Where(c => c.Type != AccountType.Final && finalIds.Contains(c.FinalAccountId)).ToDictionary(c => c.Id, _ => new Totals());

        var convert = f.Rate is { } rate ? (amount, _, _, _) => amount / rate : await currencies.ConverterAsync(f.CurrencyId, ct);
        var end = EntryLines.NextDay(to);
        var rows = (await lines.SelectAsync(f, ct)).Where(r => r.Line.Date < end);
        if (from is { } start)
            rows = rows.Where(r => r.Line.Date >= start);
        if (f.PostedFrom is { } postedFrom)
            rows = rows.Where(r => !r.IsPosted || r.PostedDate >= postedFrom);
        var sums = await EntryLines.SumAsync(rows, ct);
        foreach (var s in sums)
            if (own.TryGetValue(s.AccountId, out var t))
                (t.Debit, t.Credit) = (t.Debit + convert(s.Debit, s.CurrencyId, s.Rate, s.Date), t.Credit + convert(s.Credit, s.CurrencyId, s.Rate, s.Date));

        var warnings = new List<DomainWarning>();
        if (!f.WithoutGoods)
            await AddGoodsAsync(f, from, to, own, warnings, ct);

        var results = finals.ToDictionary(p => p.Card.Id, p => 0m);
        foreach (var (id, t) in own)
            results[tree.Cards[id].FinalAccountId] += t.Credit - t.Debit;
        var direct = results.ToDictionary();
        foreach (var place in Enumerable.Reverse(finals).Where(p => p.ParentId != Guid.Empty))
            results[place.ParentId] += results[place.Card.Id];

        var balances = own.Values.Select(t => t.Debit - t.Credit).ToList();
        var shown = finals.Where(p => f.WithSubAccounts || p.Level == 0).SelectMany(p => RowsOf(p.Card.Id, tree, own))
            .Where(r => (r.Debit != 0 || r.Credit != 0) && (f.MaxLevel <= 0 || r.Level < f.MaxLevel)).ToList();
        return new FinalAccountReport(root.Id, root.Code, root.Name,
            finals.ConvertAll(p => new FinalResultRow(p.Card.Id, p.Card.Code, p.Card.Name, p.ParentId, p.Level, direct[p.Card.Id], results[p.Card.Id])), shown,
            balances.Where(b => b > 0).Sum(), -balances.Where(b => b < 0).Sum(), Ratio(f, tree, sums, convert, results[root.Id]), warnings);
    }

    /// <summary>حسابات ختامي واحد بشكل شجرتها. الحساب الذي يصب أبوه في ختامي آخر يظهر في أعلاها.</summary>
    private static List<FinalAccountRow> RowsOf(Guid finalId, AccountTree tree, Dictionary<Guid, Totals> own)
    {
        var places = new List<AccountPlace>();
        var levels = new Dictionary<Guid, int>();
        foreach (var place in tree.Walk(null).Where(p => p.Card.FinalAccountId == finalId))
        {
            var parentId = levels.ContainsKey(place.ParentId) ? place.ParentId : Guid.Empty;
            levels[place.Card.Id] = parentId == Guid.Empty ? 0 : levels[parentId] + 1;
            places.Add(place with { ParentId = parentId, Level = levels[place.Card.Id] });
        }
        var totals = places.ToDictionary(p => p.Card.Id, p =>
        {
            var copy = new Totals();
            copy.Add(own[p.Card.Id]);
            return copy;
        });
        foreach (var place in Enumerable.Reverse(places).Where(p => p.ParentId != Guid.Empty))
            totals[place.ParentId].Add(totals[place.Card.Id]);
        var parents = places.Select(p => p.ParentId).ToHashSet();
        return places.ConvertAll(p => new FinalAccountRow(p.Card.Id, p.Card.Code, p.Card.Name, p.ParentId, finalId, p.Level, !parents.Contains(p.Card.Id),
            totals[p.Card.Id].Debit, totals[p.Card.Id].Credit, totals[p.Card.Id].Goods));
    }

    // ── البضاعة ──────────────────────────────────────────────────────────────

    /// <summary>
    /// بضاعة آخر المدة مدينة في حساب المخزون ودائنة في مقابله. وإذا بدأ التقرير بعد أول السنة فما كان موجوداً قبله هو بضاعة أول المدة،
    /// إلا في الميزانية، لأن المخزون نفسه فيها.
    /// </summary>
    private async Task AddGoodsAsync(
        FinalAccountFilter f, DateTime? from, DateTime to, Dictionary<Guid, Totals> own, List<DomainWarning> warnings, CancellationToken ct)
    {
        var closing = await goods.AccountsAsync(GoodsValue.Closing, ct);
        var closingRows = await ValueAsync(to);
        var hasStock = false;
        foreach (var (materialId, value) in closingRows)
        {
            hasStock |= own.ContainsKey(closing.Stock(materialId));
            Put(closing.Stock(materialId), value);
            Put(closing.Contra(materialId), -value);
        }
        if (closingRows.Any(g => g.Value != 0 && (closing.Stock(g.MaterialId) == Guid.Empty || closing.Contra(g.MaterialId) == Guid.Empty)))
            warnings.Add(new DomainWarning("GoodsAccountMissing", closing.TypeId, Messages.StatementGoodsAccountMissing, closingRows.Sum(g => g.Value)));

        if (from is not { } start || hasStock || start <= (await options.GetDateAsync(OptionNames.PeriodStart, ct) ?? DateTime.MinValue))
            return;
        var opening = await goods.AccountsAsync(GoodsValue.Opening, ct);
        foreach (var (materialId, value) in await ValueAsync(start.AddDays(-1)))
            Put(opening.Stock(materialId), value);

        void Put(Guid accountId, decimal value)
        {
            if (own.TryGetValue(accountId, out var t))
                t.AddGoods(value);
        }

        async Task<IReadOnlyList<(Guid MaterialId, decimal Value)>> ValueAsync(DateTime date) => f.Rate is { } rate
            ? [.. (await goods.LoadAsync(date, f.GoodsPrice, f.StoreId, f.CostCenterId, null, ct)).Select(g => (g.MaterialId, g.Value / rate))]
            : await goods.LoadAsync(date, f.GoodsPrice, f.StoreId, f.CostCenterId, f.CurrencyId, ct);
    }

    private static decimal? Ratio(
        FinalAccountFilter f, AccountTree tree, List<LineSum> sums, Func<decimal, Guid, decimal, DateTime, decimal> convert, decimal result)
    {
        if (f.SalesAccountId is not { } salesId || salesId == Guid.Empty)
            return null;
        var ids = tree.Walk(salesId).Select(p => p.Card.Id).ToHashSet();
        var sales = Math.Abs(sums.Where(s => ids.Contains(s.AccountId)).Sum(s => convert(s.Debit - s.Credit, s.CurrencyId, s.Rate, s.Date)));
        return sales == 0 ? null : result / sales * 100;
    }
}
