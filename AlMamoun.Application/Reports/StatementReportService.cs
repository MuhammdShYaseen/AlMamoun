using AlMamoun.Application.Currencies;
using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Settings;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Reports;

/// <summary>القوائم المالية. المصدر: repGetIncomeMenue و repBalanceSheetMenue و repOwnersEquityMenue و repCashFlow و repBalSheet.</summary>
public sealed class StatementReportService(
    IRepository<BalanceSheetSection> sections,
    IRepository<CashFlowCorrectiveAccount> correctives,
    IRepository<Option> options,
    EntryLines lines,
    AccountTrees trees,
    GoodsValue goods,
    CurrencyService currencies) : IStatementReportService
{
    /// <summary>أرصدة الحسابات (مدين ناقص دائن) بعملة التقرير.</summary>
    private sealed class Balances(AccountTree tree, IReadOnlyDictionary<Guid, decimal> amounts)
    {
        private readonly ILookup<int, (AccountCard Card, decimal Amount)> _lines = amounts.Where(a => tree.Cards.ContainsKey(a.Key))
            .Select(a => (Card: tree.Cards[a.Key], Amount: a.Value)).ToLookup(a => LineOf(tree, a.Card), a => a);

        /// <summary>قيمة البضاعة، وتدخل في سطر دون حساب.</summary>
        public Dictionary<int, decimal> Goods { get; } = [];

        public decimal Of(int line) => _lines[line].Sum(a => a.Amount) + Goods.GetValueOrDefault(line);

        public IEnumerable<(AccountCard Card, decimal Amount)> AccountsOf(int line) => _lines[line];

        /// <summary>ما تحرك ولم يُصنّف.</summary>
        public IEnumerable<(AccountCard Card, decimal Amount)> Unplaced => _lines[0].Where(a => Math.Abs(a.Amount) > Tolerance.Price);

        /// <summary>سطر الحساب، أو 0 إذا لم يكن مصنفاً تصنيفاً صحيحاً.</summary>
        private static int LineOf(AccountTree tree, AccountCard card) =>
            StatementLine.FindUnclassifiedReason(tree.StatementOf(card), card.IncomeType) is null ? card.IncomeType : 0;
    }

    /// <summary>ما تشترك فيه القوائم كلها.</summary>
    private sealed record Context(StatementFilter Filter, DateTime? From, DateTime To, Guid CurrencyId, decimal Rate, AccountTree Tree, IQueryable<EntryRow> Rows,
        IReadOnlyDictionary<Guid, string> Sections)
    {
        public List<DomainWarning> Warnings { get; } = [];
    }

    private const int Cost = (int)StatementRowKind.CostOfGoodsSold;
    private const int Stock = (int)StatementRowKind.NonCashCurrentAssets;
    private const int Cash = (int)StatementRowKind.Cash;

    public async Task<StatementReport> GetIncomeAsync(StatementFilter filter, CancellationToken ct = default)
    {
        var c = await LoadAsync(filter, ct);
        var balances = await BalancesAsync(c, After(c.Rows, c.From), ct);
        if (filter.WithGoods)
            // بضاعة أول المدة نفسها قيد في الملف، أو قيمة ما بقي قبل بداية المدة
            balances.Goods[Cost] = await GoodsBeforeAsync(c, ct) - await goods.TotalAsync(c.To, filter, ct) / c.Rate;
        var rows = FinancialStatements.Income(balances.Of);
        return ToReport(c, rows, balances, -1, rows[0].Amount, 0, Missing(c, balances, FinancialStatement.Income));
    }

    public async Task<StatementReport> GetPositionAsync(StatementFilter filter, bool withEquity = false, CancellationToken ct = default)
    {
        var (c, balances) = await LoadUntilAsync(filter, ct);
        var rows = FinancialStatements.Position(balances.Of, withEquity);
        var assets = AmountOf(rows, StatementRowKind.TotalAssets);
        return ToReport(c, rows, balances, 1, assets, assets - AmountOf(rows, StatementRowKind.LiabilitiesAndEquity), Missing(c, balances, null));
    }

    public async Task<StatementReport> GetEquityAsync(StatementFilter filter, CancellationToken ct = default)
    {
        var (c, balances) = await LoadUntilAsync(filter, ct);
        return ToReport(c, FinancialStatements.Equity(balances.Of), balances, -1, null, 0, Missing(c, balances, FinancialStatement.Equity));
    }

    /// <summary>الأرصدة من أول الملف حتى آخر المدة، ومعها قيمة البضاعة: موجودات من جهة، وربح من الأخرى.</summary>
    private async Task<(Context, Balances)> LoadUntilAsync(StatementFilter filter, CancellationToken ct)
    {
        var c = await LoadAsync(filter with { From = null }, ct);
        var balances = await BalancesAsync(c, c.Rows, ct);
        if (filter.WithGoods)
        {
            var value = await goods.TotalAsync(c.To, filter, ct) / c.Rate;
            (balances.Goods[Cost], balances.Goods[Stock]) = (-value, value);
        }
        return (c, balances);
    }

    // ── التدفقات النقدية ─────────────────────────────────────────────────────

    public async Task<StatementReport> GetCashFlowAsync(StatementFilter filter, CancellationToken ct = default)
    {
        var c = await LoadAsync(filter, ct);
        if (c.From is not { } from)
            throw new DomainException("Period", Messages.ReportPeriodRequired);
        var openingType = await options.GetGuidAsync(OptionNames.OpeningVoucherType, ct);
        if (openingType == Guid.Empty)
            c.Warnings.Add(new DomainWarning("OpeningTypeUnknown", Guid.Empty, Messages.StatementOpeningTypeUnknown));

        // القيد الافتتاحي رصيد في أول المدة ولو كان تاريخه داخلها
        var before = c.Rows.Where(r => r.Line.Date < from || (openingType != Guid.Empty && r.TypeId == openingType));
        var during = c.Rows.Where(r => r.Line.Date >= from && (openingType == Guid.Empty || r.TypeId != openingType));
        var start = await BalancesAsync(c, before, ct);
        var movement = await BalancesAsync(c, during, ct);
        var end = await BalancesAsync(c, c.Rows, ct);
        if (filter.WithGoods)
        {
            // بضاعة أول المدة في القيد الافتتاحي على حسابها في قائمة الدخل
            var openingInPeriod = c.Rows.Where(r => r.Line.Date >= from && openingType != Guid.Empty && r.TypeId == openingType);
            var opened = -FinancialStatements.NetProfit((await BalancesAsync(c, openingInPeriod, ct)).Of);
            var first = await GoodsBeforeAsync(c, ct) + opened;
            var last = await goods.TotalAsync(c.To, filter, ct) / c.Rate;
            (start.Goods[Stock], end.Goods[Stock], movement.Goods[Cost]) = (first, last, first - last);
        }

        var rows = FinancialStatements.CashFlow(FinancialStatements.NetProfit(movement.Of), start.Of, end.Of, await CorrectionsAsync(c, during, ct));
        var difference = end.Of(Cash) - start.Of(Cash) - AmountOf(rows, StatementRowKind.NetCashChange);
        // تفصيل السطر هو أثره في النقد: رصيده في أول المدة ناقص رصيده في آخرها
        return new StatementReport(c.From, c.To, c.CurrencyId, c.Rate, [.. rows.Select(r => ToRow(c, r, null, r.Kind switch
        {
            StatementRowKind.CashAtStart => DetailsOf(c, Cash, start, 1),
            StatementRowKind.CashAtEnd => DetailsOf(c, Cash, end, 1),
            _ => (int)r.Kind <= 17 ? Subtract(DetailsOf(c, (int)r.Kind, start, 1), DetailsOf(c, (int)r.Kind, end, 1)) : []
        }))], Clean(difference), Missing(c, end, null), c.Warnings);
    }

    /// <summary>مبلغ الحساب التصحيحي مجموع حركاته دون إشارتها، ومعها حركات ما تحته.</summary>
    private async Task<List<CashCorrection>> CorrectionsAsync(Context c, IQueryable<EntryRow> during, CancellationToken ct)
    {
        var result = new List<CashCorrection>();
        foreach (var corrective in await correctives.Query().AsNoTracking().ToListAsync(ct))
        {
            if (!c.Tree.Cards.ContainsKey(corrective.AccountId))
                continue;
            var ids = c.Tree.Walk(corrective.AccountId).ConvertAll(p => p.Card.Id);
            foreach (var sum in await during.Where(r => ids.Contains(r.Line.AccountId)).GroupBy(r => r.Line.AccountId)
                .Select(g => new { g.Key, Amount = g.Sum(r => r.Line.Debit + r.Line.Credit) }).ToListAsync(ct))
                result.Add(new CashCorrection(sum.Key, (corrective.OperatingEffect == CorrectiveEffect.Increase ? sum.Amount : -sum.Amount) / c.Rate, corrective.Destination));
        }
        return [.. result.OrderBy(r => c.Tree.Cards[r.AccountId].Code, StringComparer.Ordinal)];
    }

    private static List<StatementDetailRow> Subtract(List<StatementDetailRow> start, List<StatementDetailRow> end) =>
        [.. start.Concat(end.Select(d => d with { Amount = -d.Amount })).GroupBy(d => (d.Id, d.Code, d.Name))
            .Select(g => new StatementDetailRow(g.Key.Id, g.Key.Code, g.Key.Name, g.Sum(d => d.Amount))).Where(d => Math.Abs(d.Amount) > Tolerance.Price)];

    // ── البنود ───────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<SectionBalanceRow>> GetSectionsAsync(StatementFilter filter, Guid? finalAccountId = null, CancellationToken ct = default)
    {
        var c = await LoadAsync(filter, ct);
        var sums = (await EntryLines.SumAsync(After(c.Rows, c.From), ct))
            .Where(s => c.Tree.Cards.TryGetValue(s.AccountId, out var card) && (finalAccountId is null || card.FinalAccountId == finalAccountId))
            .ToLookup(s => c.Tree.Cards[s.AccountId].SectionId);
        return [.. (await sections.Query().AsNoTracking().OrderBy(s => s.Group).ThenBy(s => s.Number).ToListAsync(ct)).Where(s => sums.Contains(s.Id))
            .Select(s => new SectionBalanceRow(s.Id, s.Number, s.Group, LocalName.Of(s.Name, s.LatinName), s.IsCash,
                sums[s.Id].Sum(x => x.Debit) / c.Rate, sums[s.Id].Sum(x => x.Credit) / c.Rate))];
    }

    // ── المشترك ──────────────────────────────────────────────────────────────

    private async Task<Context> LoadAsync(StatementFilter f, CancellationToken ct)
    {
        var to = (f.To ?? DateTime.Today).Date;
        var from = f.From?.Date;
        if (from > to)
            throw new DomainException("Period", Messages.PeriodEndBeforeStart);
        var end = EntryLines.NextDay(to);
        var (currencyId, rate) = await currencies.ResolveAsync(f.CurrencyId, f.Rate, to, ct);
        var rows = (await lines.SelectAsync(f, ct, reading: EntryReading.Balances)).Where(r => r.Line.Date < end);
        if (f.PostedFrom is { } postedFrom)
            rows = rows.Where(r => !r.IsPosted || r.PostedDate >= postedFrom);
        var names = await sections.Query().Select(s => new { s.Id, s.Name, s.LatinName }).ToDictionaryAsync(s => s.Id, s => LocalName.Of(s.Name, s.LatinName), ct);
        return new Context(f, from, to, currencyId, rate, await trees.LoadAsync(ct), rows, names);
    }

    private static IQueryable<EntryRow> After(IQueryable<EntryRow> rows, DateTime? from) => from is { } start ? rows.Where(r => r.Line.Date >= start) : rows;

    private static async Task<Balances> BalancesAsync(Context c, IQueryable<EntryRow> rows, CancellationToken ct) =>
        new(c.Tree, (await rows.GroupBy(r => r.Line.AccountId).Select(g => new { g.Key, Net = g.Sum(r => r.Line.Debit) - g.Sum(r => r.Line.Credit) }).ToListAsync(ct))
            .ToDictionary(s => s.Key, s => s.Net / c.Rate));

    private async Task<decimal> GoodsBeforeAsync(Context c, CancellationToken ct) =>
        c.From is { } from ? await goods.TotalAsync(from.AddDays(-1), c.Filter, ct) / c.Rate : 0;

    /// <param name="statement">حسابات هذه القائمة، ومعها ما لا يُعرف لأي قائمة هو. null لكل الحسابات.</param>
    private static List<MissingStatementAccount> Missing(Context c, Balances balances, FinancialStatement? statement) =>
        [.. balances.Unplaced.Select(a => (a.Card, a.Amount, Statement: c.Tree.StatementOf(a.Card)))
            .Where(a => statement is null || a.Statement is null or FinancialStatement.None || a.Statement == statement
                // صافي الربح جزء من حقوق الملكية
                || (statement == FinancialStatement.Equity && a.Statement == FinancialStatement.Income))
            .OrderBy(a => a.Card.Code, StringComparer.Ordinal)
            .Select(a => new MissingStatementAccount(a.Card.Id, a.Card.Code, a.Card.Name, a.Amount, StatementLine.FindUnclassifiedReason(a.Statement, a.Card.IncomeType)!.Value))];

    /// <param name="sign">إشارة التفصيل: 1 للأرصدة المدينة. المطاليب وحقوق الملكية دائنة دائماً.</param>
    /// <param name="whole">ما تُنسب إليه الصفوف، أو null إذا لم تكن للقائمة نسب.</param>
    private static StatementReport ToReport(
        Context c, List<StatementFigure> rows, Balances balances, int sign, decimal? whole, decimal difference, List<MissingStatementAccount> missing) =>
        new(c.From, c.To, c.CurrencyId, c.Rate, [.. rows.Select(r =>
        {
            var line = (int)r.Kind;
            var isCredit = line is >= 8 and <= 11 or 16 or 17;
            return ToRow(c, r, whole, line <= 17 ? DetailsOf(c, line, balances, isCredit ? -1 : sign) : []);
        })], Clean(difference), missing, c.Warnings);

    private static StatementRowResponse ToRow(Context c, StatementFigure row, decimal? whole, List<StatementDetailRow> details)
    {
        var name = row.Kind == StatementRowKind.Corrective ? c.Tree.NameOf(row.AccountId) : row.Kind.ToText();
        return new StatementRowResponse(row.Kind, (int)row.Kind <= 17 ? (int)row.Kind : null, name, row.Amount,
            whole is null ? null : whole == 0 ? 0 : row.Amount / Math.Abs(whole.Value) * 100, row.Kind == StatementRowKind.Corrective ? row.AccountId : null, details);
    }

    private static List<StatementDetailRow> DetailsOf(Context c, int line, Balances balances, int sign)
    {
        if (c.Filter.Detail == StatementDetail.None)
            return [];
        var accounts = balances.AccountsOf(line);
        var rows = c.Filter.Detail == StatementDetail.Accounts
            ? accounts.OrderBy(a => a.Card.Code, StringComparer.Ordinal).Select(a => new StatementDetailRow(a.Card.Id, a.Card.Code, a.Card.Name, sign * a.Amount))
            : accounts.GroupBy(a => c.Sections.ContainsKey(a.Card.SectionId) ? a.Card.SectionId : Guid.Empty)
                .Select(g => new StatementDetailRow(g.Key, "", c.Sections.GetValueOrDefault(g.Key, Messages.StatementNoSection), sign * g.Sum(a => a.Amount)))
                .OrderBy(d => d.Id == Guid.Empty).ThenBy(d => d.Name, StringComparer.Ordinal);
        var result = rows.Where(d => Math.Abs(d.Amount) > Tolerance.Price).ToList();
        if (balances.Goods.GetValueOrDefault(line) is var value && value != 0)
            result.Add(new StatementDetailRow(Guid.Empty, "", Messages.StatementGoods, sign * value));
        return result;
    }

    private static decimal AmountOf(List<StatementFigure> rows, StatementRowKind kind) => rows.Find(r => r.Kind == kind).Amount;

    private static decimal Clean(decimal difference) => Math.Abs(difference) <= Tolerance.Price ? 0 : difference;
}
