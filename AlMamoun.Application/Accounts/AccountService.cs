using System.Linq.Expressions;
using AlMamoun.Application.Currencies;
using AlMamoun.Application.JournalEntries;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.JournalEntries;

namespace AlMamoun.Application.Accounts;

/// <summary>شجرة الحسابات.</summary>
public sealed class AccountService(
    IRepository<Account> accounts,
    IRepository<JournalEntry> entries,
    CurrencyService currencies,
    Ledger ledger,
    IUsageChecker usage,
    IUnitOfWork unitOfWork)
{
    // ── القراءة ──────────────────────────────────────────────────────────────

    public async Task<AccountResponse> GetAsync(Guid id, CancellationToken ct = default) =>
        await accounts.Query().AsNoTracking().Where(a => a.Id == id).Select(ToResponse).FirstOrDefaultAsync(ct)
            ?? throw RepositoryExtensions.NotFound<Account>();

    /// <summary>الحسابات مرتبة حسب الرمز.</summary>
    /// <param name="search">جزء من الرمز أو الاسم.</param>
    /// <param name="parentId">أبناء هذا الحساب المباشرون فقط. Guid.Empty للجذور.</param>
    public Task<PagedResult<AccountResponse>> GetListAsync(
        string? search = null, Guid? parentId = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        accounts.Query().AsNoTracking()
            .Where(a => search == null || a.Code.Contains(search) || a.Name.Contains(search) || a.LatinName.Contains(search))
            .Where(a => parentId == null || a.ParentId == parentId)
            .OrderBy(a => a.Code)
            .Select(ToResponse)
            .ToPagedAsync(page, pageSize, ct);

    // ── التعديل ──────────────────────────────────────────────────────────────

    public Task<Guid> CreateAsync(AccountRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(() => AddAsync(request, ct), ct);

    public Task UpdateAsync(Guid id, AccountRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await accounts.EnsureCodeIsFreeAsync(request.Code, id, ct);
            Apply(await accounts.GetRequiredAsync(id, ct), request);
            return true;
        }, ct);

    /// <summary>ينقل الحساب مع أبنائه وأرصدته تحت أب آخر. Guid.Empty تجعله جذراً.</summary>
    public Task MoveAsync(Guid id, Guid newParentId, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var all = await accounts.Query().ToDictionaryAsync(a => a.Id, ct);
            var account = all.GetValueOrDefault(id) ?? throw RepositoryExtensions.NotFound<Account>();
            new AccountTree(all.GetValueOrDefault).Move(account, newParentId, await HasMovementsAsync(newParentId, ct));
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var account = await accounts.GetRequiredAsync(id, ct);
            account.EnsureCanDelete(await usage.IsUsedAsync<Account>(id, ct));
            if (account.ParentId != Guid.Empty && await accounts.GetByIdAsync(account.ParentId, ct) is { } parent)
                parent.SetChildrenCount(parent.ChildrenCount - 1);
            accounts.Remove(account);
            return true;
        }, ct);

    /// <summary>يضيف الحساب ضمن عملية قائمة، دون حفظ.</summary>
    internal async Task<Guid> AddAsync(AccountRequest request, CancellationToken ct)
    {
        await accounts.EnsureCodeIsFreeAsync(request.Code, Guid.Empty, ct);
        var (currencyId, rate) = await currencies.ResolveAsync(request.CurrencyId, null, DateTime.Today, ct);

        var account = new Account(request.Code ?? "", request.Name ?? "");
        account.Update(number: await accounts.Query().NextNumberAsync(a => a.Number, ct),
            createdDate: DateTime.Today, currencyId: currencyId, currencyRate: rate, security: 1);
        Apply(account, request);

        if (request.ParentId is { } parentId && parentId != Guid.Empty)
        {
            var parents = await ledger.LoadAsync([parentId], [], [], ct);
            new AccountTree(i => parents.Accounts.GetValueOrDefault(i)).Move(account, parentId, await HasMovementsAsync(parentId, ct));
        }
        await accounts.AddAsync(account, ct);
        return account.Id;
    }

    // ── أدوات ────────────────────────────────────────────────────────────────

    private async Task<bool> HasMovementsAsync(Guid accountId, CancellationToken ct) =>
        accountId != Guid.Empty && await entries.Query().AnyAsync(e => e.Lines.Any(l => l.AccountId == accountId), ct);

    private static void Apply(Account account, AccountRequest request) =>
        account.Update(code: request.Code, name: request.Name, latinName: request.LatinName, type: request.Type,
            finalAccountId: request.FinalAccountId, currencyId: request.CurrencyId, balanceLimit: request.BalanceLimit,
            balanceLimitSide: request.BalanceLimitSide, forceCostCenter: request.ForceCostCenter,
            costCenterId: request.CostCenterId, notes: request.Notes);

    private static readonly Expression<Func<Account, AccountResponse>> ToResponse = a => new AccountResponse(
        a.Id, a.Code, a.Name, a.LatinName, a.ParentId, a.Type, a.FinalAccountId, a.ChildrenCount, a.Debit, a.Credit, a.Notes);
}
