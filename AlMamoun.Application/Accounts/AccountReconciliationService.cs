using AlMamoun.Application.Currencies;
using AlMamoun.Application.Security;
using AlMamoun.Application.Settings;
using AlMamoun.Contracts.DTOs.Accounts;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Security;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Accounts;

/// <summary>مطابقة الحسابات. المصدر: repGetCheckedBal و repGetCheckAccByDate و repMatchAcc. التنبيه عند الترحيل في Ledger.</summary>
public sealed class AccountReconciliationService(
    IRepository<AccountReconciliation> reconciliations,
    IRepository<Account> accounts,
    IRepository<CostCenter> costCenters,
    IRepository<JournalEntry> entries,
    IRepository<Customer> customers,
    IRepository<User> users,
    CurrencyService currencies,
    ConditionFilter conditions,
    CardAccess access,
    CardScope scope,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IAccountReconciliationService
{
    /// <summary>صافي ما سُجّل على حساب ومركز في يوم، بالعملة الأساسية.</summary>
    private sealed record Movement(Guid AccountId, Guid CostCenterId, Guid CurrencyId, decimal CurrencyRate, DateTime Date, decimal Net);

    // ── القراءة ──────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<ReconciliationResponse>> GetListAsync(ReconciliationFilter filter, CancellationToken ct = default)
    {
        var shown = await access.AccountsAsync(accounts.Query(), ct);
        var query = InPeriod(filter.From, filter.To).Where(r => shown.Any(a => a.Id == r.AccountId)).Where(r => filter.CostCenterId == null || r.CostCenterId == filter.CostCenterId);
        if (filter.AccountId is { } accountId)
        {
            var accountIds = (await scope.OfAccountAsync(accountId, ct)).ConvertAll(a => a.Id);
            query = query.Where(r => accountIds.Contains(r.AccountId));
        }
        return await ToResponsesAsync(await query.ToListAsync(ct), filter.CurrencyId, ct);
    }

    public async Task<ReconciliationResponse> GetAsync(Guid id, CancellationToken ct = default)
    {
        var found = await reconciliations.GetRequiredAsync(id, ct);
        await access.EnsureAsync(PermissionSubject.Account, PermissionOperation.Browse, await accounts.GetRequiredAsync(found.AccountId, ct), ct);
        return (await ToResponsesAsync([found], null, ct))[0];
    }

    // المصدر: repMatchAcc
    public async Task<IReadOnlyList<ReconciliationStatusRow>> GetStatusAsync(ReconciliationStatusFilter filter, CancellationToken ct = default)
    {
        var balanceLimit = await access.LimitAsync(PermissionSubject.AccountBalance, PermissionOperation.Enter, ct);
        var query = (await access.AccountsAsync(accounts.Query(), ct)).AsNoTracking().Where(a => a.Type == AccountType.Normal && !accounts.Query().Any(c => c.ParentId == a.Id));
        if (filter.AccountId is { } accountId)
        {
            var accountIds = (await scope.OfAccountAsync(accountId, ct)).ConvertAll(a => a.Id);
            query = query.Where(a => accountIds.Contains(a.Id));
        }
        var selected = await conditions.ApplyAsync(customers.Query(), filter.CustomerConditionId, ct);
        if (filter.CustomerConditionId is not null)
            query = query.Where(a => selected.Any(c => c.AccountId == a.Id));

        // مطابقة الحساب كله تسبق مطابقة أحد مراكزه في اليوم نفسه
        var last = (await InPeriod(filter.From, filter.To).Where(r => query.Any(a => a.Id == r.AccountId)).ToListAsync(ct))
            .GroupBy(r => r.AccountId)
            .Select(g => g.OrderByDescending(r => r.CheckedToDate).ThenBy(r => r.CostCenterId != Guid.Empty).ThenByDescending(r => r.Date).First()).ToList();
        var responses = (await ToResponsesAsync(last, filter.CurrencyId, ct)).ToDictionary(r => r.AccountId);
        var owners = (await selected.Where(c => query.Any(a => a.Id == c.AccountId)).OrderBy(c => c.Number)
            .Select(c => new { c.Id, c.AccountId, c.CustomerName }).ToListAsync(ct)).ToLookup(c => c.AccountId);
        var convert = await currencies.ConverterAsync(filter.CurrencyId, ct);
        var balances = (await MovementsAsync(l => query.Any(a => a.Id == l.AccountId && a.Security <= balanceLimit), ct)).GroupBy(m => m.AccountId)
            .ToDictionary(g => g.Key, g => g.Sum(m => convert(m.Net, m.CurrencyId, m.CurrencyRate, m.Date)));

        return [.. (await query.OrderBy(a => a.Code).Select(a => new { a.Id, a.Code, a.Name, a.LatinName }).ToListAsync(ct))
            .Select(a => new ReconciliationStatusRow(a.Id, a.Code, LocalName.Of(a.Name, a.LatinName), owners[a.Id].FirstOrDefault()?.Id ?? Guid.Empty,
                owners[a.Id].FirstOrDefault()?.CustomerName ?? "", balances.GetValueOrDefault(a.Id), responses.GetValueOrDefault(a.Id)))
            .Where(r => (filter.IsReconciled is null || filter.IsReconciled == r.Last is not null)
                && (!filter.WithoutZeroBalances || Math.Abs(r.Balance) > Tolerance.Price))];
    }

    // ── التعديل ──────────────────────────────────────────────────────────────

    public Task<Guid> CreateAsync(ReconciliationRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var account = await accounts.GetRequiredAsync(request.AccountId, ct);
            if (request.CostCenterId is { } centerId && centerId != Guid.Empty)
                await costCenters.GetRequiredAsync(centerId, ct);
            var item = new AccountReconciliation(account.Id, request.CostCenterId ?? Guid.Empty);
            await EnsureDateIsFreeAsync(item, request.CheckedToDate, ct);

            var (currencyId, rate) = await currencies.ResolveAsync(request.CurrencyId ?? account.CurrencyId, request.CurrencyRate, request.CheckedToDate, ct);
            item.Update(currentUser.UserId, currencyId: currencyId, currencyRate: rate, checkedToDate: request.CheckedToDate,
                date: request.Date ?? DateTime.Today, notes: request.Notes);
            var (debit, credit) = (request.Debit ?? 0, request.Credit ?? 0);
            if (request.Debit is null && request.Credit is null)
            {
                var actual = await ActualAsync([item], ct);
                (debit, credit) = (Math.Max(actual[item.Id], 0), Math.Max(-actual[item.Id], 0));
            }
            item.Update(debit: debit * rate, credit: credit * rate);
            await reconciliations.AddAsync(item, ct);
            return item.Id;
        }, ct);

    public Task UpdateAsync(Guid id, ReconciliationUpdateRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var item = await reconciliations.GetRequiredAsync(id, ct);
            var checkedTo = request.CheckedToDate ?? item.CheckedToDate;
            await EnsureDateIsFreeAsync(item, checkedTo, ct);

            var (currencyId, rate) = (item.CurrencyId, RateOf(item));
            if (request.CurrencyId is not null && request.CurrencyId != item.CurrencyId || request.CurrencyRate is not null)
                (currencyId, rate) = await currencies.ResolveAsync(request.CurrencyId ?? item.CurrencyId, request.CurrencyRate, checkedTo, ct);
            item.Update(currentUser.UserId, request.Debit * rate, request.Credit * rate, currencyId, rate, checkedTo, request.Date, request.Notes);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            reconciliations.Remove(await reconciliations.GetRequiredAsync(id, ct));
            return true;
        }, ct);

    // ── أدوات ────────────────────────────────────────────────────────────────

    private IQueryable<AccountReconciliation> InPeriod(DateTime? from, DateTime? to)
    {
        var (first, next) = (from?.Date, to?.Date.AddDays(1));
        return reconciliations.Query().AsNoTracking().Where(r => (first == null || r.CheckedToDate >= first) && (next == null || r.CheckedToDate < next));
    }

    // المصدر: repGetCheckAccByDate
    private async Task EnsureDateIsFreeAsync(AccountReconciliation item, DateTime checkedTo, CancellationToken ct)
    {
        var (id, accountId, centerId, day, next) = (item.Id, item.AccountId, item.CostCenterId, checkedTo.Date, checkedTo.Date.AddDays(1));
        if (await reconciliations.Query().AnyAsync(r => r.Id != id && r.AccountId == accountId && r.CostCenterId == centerId
                && r.CheckedToDate >= day && r.CheckedToDate < next, ct))
            throw new DomainException("ReconciliationExists", Messages.ReconciliationExists, await accounts.GetRequiredAsync(accountId, ct), day.ToString("yyyy-MM-dd"));
    }

    private static decimal RateOf(AccountReconciliation item) => item.CurrencyRate == 0 ? 1 : item.CurrencyRate;

    private async Task<List<Movement>> MovementsAsync(System.Linq.Expressions.Expression<Func<JournalEntryLine, bool>> where, CancellationToken ct) =>
        (await entries.Query().Where(e => e.IsPosted).SelectMany(e => e.Lines).Where(where)
            .GroupBy(l => new { l.AccountId, l.CostCenterId, l.CurrencyId, l.CurrencyRate, l.Date })
            .Select(g => new { g.Key, Debit = g.Sum(l => l.Debit), Credit = g.Sum(l => l.Credit) }).ToListAsync(ct))
            .ConvertAll(g => new Movement(g.Key.AccountId, g.Key.CostCenterId, g.Key.CurrencyId, g.Key.CurrencyRate, g.Key.Date, g.Debit - g.Credit));

    /// <summary>رصيد كل مطابقة من القيود المرحّلة حتى تاريخها، بعملتها. المصدر: fnAccount_getBalance و fnCost_getBalance.</summary>
    private async Task<Dictionary<Guid, decimal>> ActualAsync(IReadOnlyCollection<AccountReconciliation> items, CancellationToken ct)
    {
        if (items.Count == 0)
            return [];
        var ids = items.Select(r => r.AccountId).Distinct().ToList();
        var below = ids.ToDictionary(id => id, id => new HashSet<Guid> { id });
        // الحساب الذي ليس تحته شيء لا يلزم له قراءة الشجرة
        var parents = await accounts.Query().Where(a => ids.Contains(a.Id)
            && (a.Type != AccountType.Normal || accounts.Query().Any(c => c.ParentId == a.Id))).Select(a => a.Id).ToListAsync(ct);
        foreach (var id in parents)
            below[id] = [.. (await scope.OfAccountAsync(id, ct)).Select(a => a.Id)];

        var wanted = below.Values.SelectMany(b => b).Distinct().ToList();
        var next = items.Max(r => r.CheckedToDate).Date.AddDays(1);
        var movements = (await MovementsAsync(l => wanted.Contains(l.AccountId) && l.Date < next, ct)).ToLookup(m => m.AccountId);
        var convertTo = new Dictionary<Guid, Func<decimal, Guid, decimal, DateTime, decimal>>();
        foreach (var currencyId in items.Select(r => r.CurrencyId).Distinct())
            convertTo[currencyId] = await currencies.ConverterAsync(currencyId, ct);
        return items.ToDictionary(r => r.Id, r => below[r.AccountId].SelectMany(id => movements[id])
            .Where(m => m.Date < r.CheckedToDate.Date.AddDays(1) && (r.CostCenterId == Guid.Empty || m.CostCenterId == r.CostCenterId))
            .Sum(m => convertTo[r.CurrencyId](m.Net, m.CurrencyId, m.CurrencyRate, m.Date)));
    }

    /// <param name="currencyId">عملة المبالغ، أو null لعملة كل مطابقة.</param>
    private async Task<List<ReconciliationResponse>> ToResponsesAsync(List<AccountReconciliation> items, Guid? currencyId, CancellationToken ct)
    {
        var actual = await ActualAsync(items, ct);
        var target = currencyId is { } wanted && wanted != Guid.Empty ? wanted : (Guid?)null;
        var convert = await currencies.ConverterAsync(target, ct);
        var (accountIds, userIds) = (items.Select(r => r.AccountId).Distinct().ToList(), items.Select(r => r.UserId).Distinct().ToList());
        var cards = await accounts.Query().Where(a => accountIds.Contains(a.Id)).Select(a => new { a.Id, a.Code, a.Name, a.LatinName }).ToDictionaryAsync(a => a.Id, ct);
        var names = await users.Query().Where(u => userIds.Contains(u.Id)).Select(u => new { u.Id, u.LoginName }).ToDictionaryAsync(u => u.Id, u => u.LoginName, ct);
        return [.. items.OrderBy(r => r.CheckedToDate).ThenBy(r => cards.GetValueOrDefault(r.AccountId)?.Code, StringComparer.Ordinal).Select(r =>
        {
            var card = cards.GetValueOrDefault(r.AccountId);
            // سعر العملة المعروضة: ما يقابل وحدة منها بالعملة الأساسية
            var rate = target is null ? RateOf(r) : 1 / convert(1, r.CurrencyId, RateOf(r), r.CheckedToDate);
            return new ReconciliationResponse(r.Id, r.AccountId, card?.Code ?? "", card is null ? "" : LocalName.Of(card.Name, card.LatinName), r.CostCenterId,
                r.CheckedToDate, r.Date, r.UserId, names.GetValueOrDefault(r.UserId, ""), target ?? r.CurrencyId, rate, r.Debit / rate, r.Credit / rate,
                target is null || target == r.CurrencyId ? actual[r.Id] : actual[r.Id] * RateOf(r) / rate,
                Math.Abs(r.Balance / RateOf(r) - actual[r.Id]) <= Tolerance.Price, r.Notes);
        })];
    }
}
