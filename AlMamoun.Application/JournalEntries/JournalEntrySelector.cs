using AlMamoun.Application.Settings;
using AlMamoun.Contracts.DTOs.JournalEntries;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Accounting.Payments;

namespace AlMamoun.Application.JournalEntries;

/// <summary>يختار القيود حسب شروط قائمة القيود وقائمة السندات. المصدر: prcGetEntriesList و fnGetEntryConditionStr.</summary>
public sealed class JournalEntrySelector(
    IRepository<JournalEntry> entries,
    IRepository<JournalEntrySource> sources,
    IRepository<PaymentVoucher> vouchers,
    ConditionFilter conditions,
    CardScope scope)
{
    internal async Task<IQueryable<JournalEntry>> SelectAsync(JournalEntryFilter? filter, CancellationToken ct)
    {
        var query = entries.Query().AsNoTracking().IgnoreAutoIncludes();
        if (filter is not { } f)
            return query;

        if (f.Numbers is { Count: > 0 } numbers)
            query = query.Where(e => numbers.Contains(e.Number));
        if (f.From is { } from)
            query = query.Where(e => e.Date >= from);
        if (f.To is { } to)
            query = query.Where(e => e.Date <= to);
        if (f.IsPosted is { } isPosted)
            query = query.Where(e => e.IsPosted == isPosted);
        if (f.TypeId is { } typeId)
            query = query.Where(e => e.JournalEntryTypeId == typeId);
        if (f.BranchId is { } branchId)
            query = query.Where(e => e.BranchId == branchId);
        if (f.CurrencyId is { } currencyId)
            query = query.Where(e => e.CurrencyId == currencyId);
        if (f.AmountFrom is { } amountFrom)
            query = query.Where(e => e.Debit >= amountFrom);
        if (f.AmountTo is { } amountTo)
            query = query.Where(e => e.Debit <= amountTo);
        if (f.Search is { Length: > 0 } search)
            query = query.Where(e => e.Notes.Contains(search) || e.Lines.Any(l => l.Notes.Contains(search)));
        if (f.SourceType is { } sourceType)
            query = sourceType == JournalEntrySourceType.None
                ? query.Where(e => !sources.Query().Any(s => s.JournalEntryId == e.Id))
                : query.Where(e => sources.Query().Any(s => s.JournalEntryId == e.Id && s.SourceType == sourceType));
        if (f.ConditionId is { } conditionId && conditionId != Guid.Empty)
        {
            var matched = (await conditions.ApplyAsync(vouchers.Query(), conditionId, ct)).Select(v => v.Id);
            query = query.Where(e => sources.Query().Any(s => s.JournalEntryId == e.Id
                && s.SourceType == JournalEntrySourceType.PaymentVoucher && matched.Contains(s.SourceId)));
        }

        return await SelectByLineAsync(query, f, ct);
    }

    /// <summary>شروط الحساب ومركز الكلفة والفئة يجب أن تجتمع في سطر واحد.</summary>
    private async Task<IQueryable<JournalEntry>> SelectByLineAsync(IQueryable<JournalEntry> query, JournalEntryFilter f, CancellationToken ct)
    {
        if (f is { AccountId: null, CostCenterId: null, Class: null or "" })
            return query;

        var lines = entries.Query().SelectMany(e => e.Lines);
        if (f.AccountId is { } accountId)
        {
            var accountIds = (await scope.OfAccountAsync(accountId, ct)).ConvertAll(a => a.Id);
            lines = lines.Where(l => accountIds.Contains(l.AccountId));
        }
        if (f.CostCenterId is { } costCenterId)
        {
            var centerIds = await scope.OfCostCenterAsync(costCenterId, ct);
            lines = lines.Where(l => centerIds.Contains(l.CostCenterId));
        }
        if (f.Class is { Length: > 0 } lineClass)
            lines = lines.Where(l => l.Class == lineClass);
        return query.Where(e => lines.Any(l => l.JournalEntryId == e.Id));
    }
}
