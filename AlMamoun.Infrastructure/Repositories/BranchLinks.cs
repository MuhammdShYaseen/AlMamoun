using System.Reflection;
using AlMamoun.Application.Common;
using AlMamoun.Domain.Common;
using AlMamoun.Infrastructure.DataAccess.ContextDb;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.Repositories;

/// <summary>يمر على كل جدول كيانه IBranchCard أو IBranchDocument. المصدر: الجدول brt و prcBranch_AddBRTs.</summary>
public class BranchLinks(AlMamounContext context) : IBranchLinks
{
    public async Task<bool> HasCardsAsync(long mask, CancellationToken ct = default) =>
        await SumAsync(typeof(IBranchCard), nameof(CountCardsAsync), mask, ct) > 0;

    public Task UnlinkCardsAsync(long mask, CancellationToken ct = default) =>
        SumAsync(typeof(IBranchCard), nameof(UnlinkAsync), mask, ct);

    public async Task<int> FillMissingAsync(Guid branchId, long mask, IReadOnlyCollection<Guid> existing, CancellationToken ct = default) =>
        await SumAsync(typeof(IBranchCard), nameof(FillCardsAsync), mask, ct)
        + await SumAsync(typeof(IBranchDocument), nameof(FillDocumentsAsync), branchId, existing.ToList(), ct);

    /// <summary>ينفذ الدالة على كل كيان يحقق الواجهة، ويجمع نتائجها.</summary>
    private async Task<int> SumAsync(Type contract, string method, params object[] args)
    {
        var generic = typeof(BranchLinks).GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic)!;
        var total = 0;
        foreach (var entity in context.Model.GetEntityTypes().Select(e => e.ClrType).Where(contract.IsAssignableFrom).ToList())
            total += await (Task<int>)generic.MakeGenericMethod(entity).Invoke(this, args)!;
        return total;
    }

    private Task<int> CountCardsAsync<T>(long mask, CancellationToken ct) where T : class, IBranchCard =>
        context.Set<T>().CountAsync(c => (c.BranchMask & mask) != 0, ct);

    private async Task<int> UnlinkAsync<T>(long mask, CancellationToken ct) where T : class, IBranchCard
    {
        var cards = await context.Set<T>().IgnoreAutoIncludes().Where(c => (c.BranchMask & mask) != 0).ToListAsync(ct);
        cards.ForEach(c => c.SetBranches(c.BranchMask & ~mask));
        return cards.Count;
    }

    private async Task<int> FillCardsAsync<T>(long mask, CancellationToken ct) where T : class, IBranchCard
    {
        var cards = await context.Set<T>().IgnoreAutoIncludes().Where(c => c.BranchMask == 0).ToListAsync(ct);
        cards.ForEach(c => c.SetBranches(mask));
        return cards.Count;
    }

    private async Task<int> FillDocumentsAsync<T>(Guid branchId, List<Guid> existing, CancellationToken ct) where T : class, IBranchDocument
    {
        var documents = await context.Set<T>().IgnoreAutoIncludes().Where(d => !existing.Contains(d.BranchId)).ToListAsync(ct);
        documents.ForEach(d => d.SetBranch(branchId));
        return documents.Count;
    }
}
