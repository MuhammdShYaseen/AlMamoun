using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;

namespace AlMamoun.Application.Reports;

/// <summary>التقارير الأساسية. تُحسب من القيود المرحّلة، وبالعملة الأساسية.</summary>
public sealed class ReportService(
    IRepository<Account> accounts,
    IRepository<JournalEntry> entries,
    IRepository<StoreBalance> balances,
    IRepository<Material> materials,
    IRepository<Store> stores)
{
    /// <summary>ميزان المراجعة: كل حساب له رصيد سابق أو حركة في الفترة.</summary>
    public async Task<TrialBalance> GetTrialBalanceAsync(DateTime? from = null, DateTime? to = null, CancellationToken ct = default)
    {
        var cards = await accounts.Query().AsNoTracking()
            .Select(a => new { a.Id, a.Code, a.Name, a.LatinName, a.ParentId }).ToDictionaryAsync(a => a.Id, ct);
        var before = from is null ? [] : await SumAsync(entries.Query().Where(e => e.IsPosted && e.Date < from), ct);
        var during = await SumAsync(entries.Query().Where(e => e.IsPosted
            && (from == null || e.Date >= from) && (to == null || e.Date <= to)), ct);

        // كل مبلغ يُجمع على حسابه وعلى كل آبائه
        var totals = new Dictionary<Guid, (decimal Previous, decimal Debit, decimal Credit)>();
        foreach (var (id, debit, credit) in before)
            AddUp(id, debit - credit, 0, 0);
        foreach (var (id, debit, credit) in during)
            AddUp(id, 0, debit, credit);

        var parents = cards.Values.Select(a => a.ParentId).ToHashSet();
        var rows = totals.Where(t => cards.ContainsKey(t.Key)).Select(t =>
        {
            var card = cards[t.Key];
            return new TrialBalanceRow(card.Id, card.Code, LocalName.Of(card.Name, card.LatinName), card.ParentId,
                !parents.Contains(card.Id), t.Value.Previous, t.Value.Debit, t.Value.Credit);
        }).OrderBy(r => r.Code, StringComparer.Ordinal).ToList();
        return new TrialBalance(rows, during.Sum(d => d.Debit), during.Sum(d => d.Credit));

        void AddUp(Guid id, decimal previous, decimal debit, decimal credit)
        {
            for (var depth = 0; id != Guid.Empty && depth < cards.Count + 1; depth++)
            {
                var sum = totals.GetValueOrDefault(id);
                totals[id] = (sum.Previous + previous, sum.Debit + debit, sum.Credit + credit);
                id = cards.TryGetValue(id, out var card) ? card.ParentId : Guid.Empty;
            }
        }
    }

    /// <summary>كشف حساب. إذا كان للحساب أبناء يشملهم الكشف كلهم.</summary>
    public async Task<AccountStatement> GetAccountStatementAsync(
        Guid accountId, DateTime? from = null, DateTime? to = null, CancellationToken ct = default)
    {
        var cards = await accounts.Query().AsNoTracking()
            .Select(a => new { a.Id, a.Code, a.Name, a.LatinName, a.ParentId }).ToDictionaryAsync(a => a.Id, ct);
        var root = cards.GetValueOrDefault(accountId) ?? throw RepositoryExtensions.NotFound<Account>();
        var children = cards.Values.ToLookup(a => a.ParentId, a => a.Id);
        var ids = new List<Guid> { accountId };
        for (var i = 0; i < ids.Count; i++)
            ids.AddRange(children[ids[i]]);

        var previous = from is null
            ? 0
            : (await SumAsync(entries.Query().Where(e => e.IsPosted && e.Date < from), ct))
                .Where(s => ids.Contains(s.AccountId)).Sum(s => s.Debit - s.Credit);

        var period = entries.Query().AsNoTracking()
            .Where(e => e.IsPosted && (from == null || e.Date >= from) && (to == null || e.Date <= to));
        var lines = await (
            from e in period
            from l in e.Lines
            where ids.Contains(l.AccountId)
            orderby e.Date, e.Number, l.Number
            select new { e.Date, EntryId = e.Id, EntryNumber = e.Number, l.AccountId, l.Debit, l.Credit, l.Notes }).ToListAsync(ct);

        var balance = previous;
        var rows = lines.Select(l => new StatementRow(l.Date, l.EntryId, l.EntryNumber,
            LocalName.Of(cards[l.AccountId].Name, cards[l.AccountId].LatinName), l.Debit, l.Credit, l.Notes,
            balance += l.Debit - l.Credit)).ToList();
        return new AccountStatement(root.Id, root.Code, LocalName.Of(root.Name, root.LatinName), previous, rows, balance);
    }

    /// <summary>رصيد المواد في المستودعات. القيمة بالسعر الوسطي الحالي.</summary>
    public async Task<IReadOnlyList<StockRow>> GetStockAsync(Guid? storeId = null, Guid? materialId = null, CancellationToken ct = default) =>
        await (
            from b in balances.Query().AsNoTracking()
            join m in materials.Query() on b.MaterialId equals m.Id
            join s in stores.Query() on b.StoreId equals s.Id
            where b.Quantity != 0 && (storeId == null || b.StoreId == storeId) && (materialId == null || b.MaterialId == materialId)
            orderby m.Code, s.Code
            select new StockRow(m.Id, m.Code, m.Name, m.Unit1, s.Id, s.Name, b.Quantity, m.AveragePrice)).ToListAsync(ct);

    private static async Task<List<(Guid AccountId, decimal Debit, decimal Credit)>> SumAsync(
        IQueryable<JournalEntry> query, CancellationToken ct)
    {
        var sums = await query.SelectMany(e => e.Lines).GroupBy(l => l.AccountId)
            .Select(g => new { g.Key, Debit = g.Sum(l => l.Debit), Credit = g.Sum(l => l.Credit) }).ToListAsync(ct);
        return [.. sums.Select(s => (s.Key, s.Debit, s.Credit))];
    }
}
