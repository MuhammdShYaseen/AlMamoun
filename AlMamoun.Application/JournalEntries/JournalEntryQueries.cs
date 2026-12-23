using AlMamoun.Domain.Accounting.JournalEntries;

namespace AlMamoun.Application.JournalEntries;

internal static class JournalEntryQueries
{
    /// <summary>مجموع الأسطر على كل حساب مباشرة، دون آبائه.</summary>
    public static async Task<List<(Guid AccountId, decimal Debit, decimal Credit)>> SumByAccountAsync(
        this IQueryable<JournalEntry> query, CancellationToken ct)
    {
        var sums = await query.SelectMany(e => e.Lines).GroupBy(l => l.AccountId)
            .Select(g => new { g.Key, Debit = g.Sum(l => l.Debit), Credit = g.Sum(l => l.Credit) }).ToListAsync(ct);
        return [.. sums.Select(s => (s.Key, s.Debit, s.Credit))];
    }

    /// <summary>مجموع الأسطر على كل مركز كلفة مباشرة، دون آبائه.</summary>
    public static async Task<List<(Guid CostCenterId, decimal Debit, decimal Credit)>> SumByCostCenterAsync(
        this IQueryable<JournalEntry> query, CancellationToken ct)
    {
        var sums = await query.SelectMany(e => e.Lines).Where(l => l.CostCenterId != Guid.Empty).GroupBy(l => l.CostCenterId)
            .Select(g => new { g.Key, Debit = g.Sum(l => l.Debit), Credit = g.Sum(l => l.Credit) }).ToListAsync(ct);
        return [.. sums.Select(s => (s.Key, s.Debit, s.Credit))];
    }
}
