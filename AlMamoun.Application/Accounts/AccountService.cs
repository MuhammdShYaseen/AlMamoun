using System.Linq.Expressions;
using AlMamoun.Application.Currencies;
using AlMamoun.Application.JournalEntries;
using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Accounts;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Settings;
using AlMamoun.Domain.Accounting.CostCenters;

namespace AlMamoun.Application.Accounts;

/// <summary>شجرة الحسابات.</summary>
public sealed class AccountService(
    IRepository<Account> accounts,
    IRepository<CompositeAccountItem> accountItems,
    IRepository<FavoriteAccount> favorites,
    IRepository<JournalEntry> entries,
    IRepository<BalanceSheetSection> sections,
    IRepository<CostCenter> costCenters,
    IRepository<Option> options,
    CurrencyService currencies,
    Ledger ledger,
    CardScope scope,
    CardAccess access,
    IUsageChecker usage,
    OperationLog log,
    IUnitOfWork unitOfWork) : IAccountService
{
    // ── القراءة ──────────────────────────────────────────────────────────────

    public async Task<AccountDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var a = await accounts.GetRequiredAsync(id, ct);
        await access.EnsureAsync(PermissionSubject.Account, PermissionOperation.Browse, a, ct);
        var seesBalance = a.Security <= await BalanceLimitAsync(ct);
        var items = await (
            from i in accountItems.Query().AsNoTracking()
            join c in accounts.Query() on i.ItemAccountId equals c.Id
            where i.ParentId == id
            orderby i.Item
            select new { c.Id, c.Code, c.Name, c.LatinName, i.Number2 }).ToListAsync(ct);

        return new AccountDetails
        {
            Id = a.Id, Number = a.Number, Code = a.Code, Name = a.Name, LatinName = a.LatinName, Notes = a.Notes, Security = a.Security,
            CreatedDate = a.CreatedDate, ParentId = a.ParentId, Type = a.Type, FinalAccountId = a.FinalAccountId,
            CurrencyId = a.CurrencyId, CurrencyRate = a.CurrencyRate, IsChangeableRatio = a.IsChangeableRatio,
            Items = [.. items.Select(i => new CompositeItemResponse(i.Id, i.Code, LocalName.Of(i.Name, i.LatinName), i.Number2))],
            BalanceLimitSide = a.BalanceLimitSide, BalanceLimit = a.BalanceLimit, ConsiderChecksInBudget = a.ConsiderChecksInBudget,
            ForceCostCenter = a.ForceCostCenter, CostCenterId = a.CostCenterId,
            IsUsingAddedValue = a.IsUsingAddedValue, AddedValueAccountId = a.AddedValueAccountId,
            DefaultAddedValue = a.DefaultAddedValue, IsDefaultAddedValueFixed = a.IsDefaultAddedValueFixed,
            IncomeType = a.IncomeType, CashFlowActivity = a.CashFlowActivity, BalanceSheetSectionId = a.BalanceSheetSectionId, IsSync = a.IsSync,
            ChildrenCount = a.ChildrenCount, Debit = seesBalance ? a.Debit : 0, Credit = seesBalance ? a.Credit : 0
        };
    }

    public async Task<PagedResult<AccountResponse>> GetListAsync(
        string? search = null, Guid? parentId = null, AccountType? type = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
    {
        return await (await access.AccountsAsync(accounts.Query(), ct)).AsNoTracking()
            .Where(a => search == null || a.Code.Contains(search) || a.Name.Contains(search) || a.LatinName.Contains(search))
            .Where(a => parentId == null || a.ParentId == parentId)
            .Where(a => type == null || a.Type == type)
            .OrderBy(a => a.Code)
            .Select(ToResponse(await BalanceLimitAsync(ct)))
            .ToPagedAsync(page, pageSize, ct);
    }

    public async Task<IReadOnlyList<AccountNode>> GetDescendantsAsync(Guid id, CancellationToken ct = default)
    {
        var nodes = await scope.OfAccountAsync(id, ct);
        var cards = await (await access.AccountsAsync(accounts.Query(), ct)).AsNoTracking().Select(ToResponse(await BalanceLimitAsync(ct))).ToDictionaryAsync(a => a.Id, ct);
        return [.. nodes.Where(n => cards.ContainsKey(n.Id)).Select(n => new AccountNode(n.Level, cards[n.Id]))];
    }

    public async Task<string> GetNextCodeAsync(Guid? parentId = null, CancellationToken ct = default)
    {
        var parent = parentId is { } id && id != Guid.Empty ? await accounts.GetRequiredAsync(id, ct) : null;
        var parentKey = parent?.Id ?? Guid.Empty;
        var last = (await accounts.Query().Where(a => a.ParentId == parentKey).Select(a => a.Code).ToListAsync(ct))
            .Where(c => c.Length <= 18 && c.All(char.IsAsciiDigit) && c.Length > 0)
            .MaxBy(long.Parse);

        // المصدر: prcAccount_add. أول ابن يأخذ رمز أبيه متبوعاً بالرقم 1
        var code = last is null ? $"{parent?.Code}1" : Next(last);
        while (await accounts.Query().AnyAsync(a => a.Code == code, ct))
            code = Next(code);
        return code;

        static string Next(string code) =>
            code.Length <= 18 && code.All(char.IsAsciiDigit) ? (long.Parse(code) + 1).ToString($"D{code.Length}") : $"{code}1";
    }

    public async Task<IReadOnlyList<DomainWarning>> CheckLimitAsync(Guid id, decimal debit = 0, decimal credit = 0, CancellationToken ct = default)
    {
        var account = await accounts.GetRequiredAsync(id, ct);
        var pending = await entries.Query().Where(e => !e.IsPosted).SelectMany(e => e.Lines).Where(l => l.AccountId == id)
            .GroupBy(l => l.AccountId).Select(g => new { Debit = g.Sum(l => l.Debit), Credit = g.Sum(l => l.Credit) }).FirstOrDefaultAsync(ct);
        return account.CheckLimit(debit + (pending?.Debit ?? 0), credit + (pending?.Credit ?? 0)) is { } warning ? [warning] : [];
    }

    // ── التعديل ──────────────────────────────────────────────────────────────

    public Task<Guid> CreateAsync(AccountRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await access.EnsureAsync(PermissionSubject.Account, PermissionOperation.Enter, request.Security ?? 1, ct);
            return await AddAsync(request, ct);
        }, ct);

    public Task UpdateAsync(Guid id, AccountRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await ModifyAsync(id, request, ct);
            return true;
        }, ct);

    /// <summary>يعمل داخل IUnitOfWork.ExecuteAsync.</summary>
    internal async Task ModifyAsync(Guid id, AccountRequest request, CancellationToken ct)
    {
        await accounts.EnsureCodeIsFreeAsync(request.Code, id, ct);
        var account = await accounts.GetRequiredAsync(id, ct);
        await access.EnsureAsync(PermissionSubject.Account, PermissionOperation.Modify, account, ct, request.Security ?? 0);
        await log.RecordAsync(UserLogOperation.Account, account, UserLogEvent.Modify, ct);
        if (request.Type is { } type && type != account.Type)
            account.EnsureCanChangeType(type, await HasMovementsAsync(id, ct)
                || await accounts.Query().AnyAsync(a => a.ParentId == id || a.FinalAccountId == id, ct));

        var oldFinalId = account.FinalAccountId;
        Apply(account, request);
        await ClassifyAsync(account, request, ct);
        await SetItemsAsync(account, request.Items, ct);
        await RefreshChildrenCountAsync([id, oldFinalId, account.FinalAccountId], ct);
    }

    public Task MoveAsync(Guid id, Guid newParentId, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var all = await accounts.Query().ToDictionaryAsync(a => a.Id, ct);
            var account = all.GetValueOrDefault(id) ?? throw RepositoryExtensions.NotFound<Account>();
            await access.EnsureAsync(PermissionSubject.Account, PermissionOperation.Modify, account, ct);
            await log.RecordAsync(UserLogOperation.Account, account, UserLogEvent.Modify, ct);
            var oldParentId = account.ParentId;
            new AccountTree(all.GetValueOrDefault).Move(account, newParentId, await HasMovementsAsync(newParentId, ct));
            await RefreshChildrenCountAsync([oldParentId, newParentId], ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await EnsureCanDeleteAsync(id, ct);
            await RemoveAsync(id, ct);
            return true;
        }, ct);

    internal async Task EnsureCanDeleteAsync(Guid id, CancellationToken ct) =>
        await access.EnsureAsync(PermissionSubject.Account, PermissionOperation.Delete, await accounts.GetRequiredAsync(id, ct), ct);

    /// <summary>الأرصدة تظهر لحسابات سريتها لا تزيد عليه، وتظهر صفراً لغيرها. المصدر: fnGetUserAccountSec_readBalance.</summary>
    private Task<int> BalanceLimitAsync(CancellationToken ct) => access.LimitAsync(PermissionSubject.AccountBalance, PermissionOperation.Enter, ct);

    /// <summary>يحذف الحساب ضمن عملية قائمة. الصلاحية يفحصها من يستدعيه.</summary>
    internal async Task RemoveAsync(Guid id, CancellationToken ct)
    {
        var account = await accounts.GetRequiredAsync(id, ct);
        var items = await accountItems.Query().Where(i => i.ParentId == id).ToListAsync(ct);
        account.SetChildrenCount(account.ChildrenCount - items.Count);
        account.EnsureCanDelete(await usage.IsUsedAsync<Account>(id, ct, typeof(FavoriteAccount))
            || await options.Query().AnyAsync(o => (o.Name == OptionNames.PocketCustomersAccount || o.Name == OptionNames.CustomerParentAccount || o.Name == OptionNames.ProfitAccount)
                && o.Value.Contains(id.ToString()), ct));

        accountItems.RemoveRange(items);
        favorites.RemoveRange(await favorites.Query().Where(f => f.AccountId == id).ToListAsync(ct));
        await log.RecordAsync(UserLogOperation.Account, account, UserLogEvent.Delete, ct);
        accounts.Remove(account);
        await RefreshChildrenCountAsync([account.ParentId, account.FinalAccountId], ct);
    }

    /// <summary>يضيف الحساب ضمن عملية قائمة. الصلاحية يفحصها من يستدعيه.</summary>
    internal async Task<Guid> AddAsync(AccountRequest request, CancellationToken ct, Guid? id = null)
    {
        if (string.IsNullOrWhiteSpace(request.Code))
            request = request with { Code = await GetNextCodeAsync(request.ParentId, ct) };
        await accounts.EnsureCodeIsFreeAsync(request.Code, Guid.Empty, ct);
        var (currencyId, rate) = await currencies.ResolveAsync(request.CurrencyId, request.CurrencyRate, DateTime.Today, ct);

        var account = new Account(request.Code!, request.Name ?? "");
        account.KeepImportedId(id);
        account.Update(number: await accounts.Query().NextNumberAsync(a => a.Number, ct),
            createdDate: DateTime.Today, checkDate: await options.GetDateAsync(OptionNames.PeriodStart, ct), currencyId: currencyId, currencyRate: rate, security: 1);
        Apply(account, request);
        await access.PlaceAsync(account, ct);

        if (request.ParentId is { } parentId && parentId != Guid.Empty)
        {
            var parents = await ledger.LoadAsync([parentId], [], [], ct);
            new AccountTree(i => parents.Accounts.GetValueOrDefault(i)).Move(account, parentId, await HasMovementsAsync(parentId, ct));
            if (request.FinalAccountId is null && account.Type != AccountType.Final)
                account.Update(finalAccountId: parents.Accounts[parentId]!.FinalAccountId);
            // حساب زبون جديد مثلاً يظهر في القوائم حيث يظهر أبوه
            if (request.IncomeType is null && account.Type != AccountType.Final && account.FinalAccountId == parents.Accounts[parentId]!.FinalAccountId)
                account.ClassifyAs(parents.Accounts[parentId]!);
        }
        await ClassifyAsync(account, request, ct);
        await accounts.AddAsync(account, ct);
        await log.RecordAsync(UserLogOperation.Account, account, UserLogEvent.Add, ct);
        await SetItemsAsync(account, request.Items, ct);
        await RefreshChildrenCountAsync([account.Id, account.ParentId, account.FinalAccountId], ct);
        return account.Id;
    }

    // ── أدوات ────────────────────────────────────────────────────────────────

    private async Task<bool> HasMovementsAsync(Guid accountId, CancellationToken ct) =>
        accountId != Guid.Empty && await entries.Query().AnyAsync(e => e.Lines.Any(l => l.AccountId == accountId), ct);

    /// <param name="requested">null تُبقي الفروع الحالية.</param>
    private async Task SetItemsAsync(Account account, IReadOnlyList<CompositeItemRequest>? requested, CancellationToken ct)
    {
        var current = await accountItems.Query().Where(i => i.ParentId == account.Id).ToListAsync(ct);
        if (!account.HasItems)
        {
            if (requested is { Count: > 0 })
                throw new DomainException("CompositeItems", Messages.CompositeItemsNotAllowed, account);
            accountItems.RemoveRange(current);
            return;
        }
        if (requested is null && current.Count > 0)
            return;

        requested ??= [];
        foreach (var item in (await accounts.LoadRequiredAsync(requested.Select(i => i.Id), ct)).Values)
            account.EnsureCanContain(item);
        var others = (await accountItems.Query().AsNoTracking().Where(i => i.ParentId != account.Id)
            .Select(i => new CardParent(i.ItemAccountId, i.ParentId)).ToListAsync(ct)).ToLookup(i => i.ParentId, i => i.Id);
        CompositeItems.EnsureValid(account, [.. requested.Select(i => (i.Id, i.Ratio))],
            account.Type == AccountType.Distributive, id => others[id]);

        accountItems.RemoveRange(current);
        foreach (var (item, index) in requested.Select((i, n) => (i, n)))
        {
            var row = new CompositeAccountItem(account.Id);
            row.Update(item: index, number2: item.Ratio, itemAccountId: item.Id);
            await accountItems.AddAsync(row, ct);
        }
    }

    /// <summary>عدد الأبناء يشمل الفروع المباشرة والحسابات التي تصب في الختامي وفروع التجميعي. المصدر: fnGetAccountNSons.</summary>
    internal async Task RefreshChildrenCountAsync(IEnumerable<Guid> ids, CancellationToken ct)
    {
        // حفظ ضمن الـ transaction نفسها، لأن العدّ يُقرأ من القاعدة
        await unitOfWork.SaveChangesAsync(ct);
        foreach (var id in ids.Where(i => i != Guid.Empty).Distinct())
            if (await accounts.GetByIdAsync(id, ct) is { } account)
                account.SetChildrenCount(await accounts.Query().CountAsync(a => a.ParentId == id, ct)
                    + await accounts.Query().CountAsync(a => a.FinalAccountId == id, ct)
                    + await accountItems.Query().CountAsync(i => i.ParentId == id, ct));
    }

    private async Task ClassifyAsync(Account account, AccountRequest r, CancellationToken ct)
    {
        if (r.BalanceSheetSectionId is { } sectionId && sectionId != Guid.Empty)
            await sections.GetRequiredAsync(sectionId, ct);
        await accounts.EnsureExistAsync(ct, r.FinalAccountId, r.AddedValueAccountId);
        await costCenters.EnsureExistAsync(ct, r.CostCenterId);
        // تغيير الحساب الختامي وحده قد ينقل الحساب إلى قائمة أخرى، فيُفحص سطره أيضاً
        var line = r.IncomeType ?? (r.FinalAccountId is not null && account.Type != AccountType.Final ? account.IncomeType : null);
        var final = account.FinalAccountId == Guid.Empty ? null : await accounts.GetByIdAsync(account.FinalAccountId, ct);
        account.Classify(line, r.CashFlowActivity ?? (r.IncomeType is null && line is not null ? account.CashFlowActivity : null), r.BalanceSheetSectionId, final);
    }

    private static void Apply(Account account, AccountRequest r) =>
        account.Update(code: r.Code, name: r.Name, latinName: r.LatinName, notes: r.Notes, security: r.Security, type: r.Type,
            finalAccountId: r.FinalAccountId, currencyId: r.CurrencyId, currencyRate: r.CurrencyRate, isChangeableRatio: r.IsChangeableRatio,
            balanceLimit: r.BalanceLimit, balanceLimitSide: r.BalanceLimitSide, considerChecksInBudget: r.ConsiderChecksInBudget,
            forceCostCenter: r.ForceCostCenter, costCenterId: r.CostCenterId,
            isUsingAddedValue: r.IsUsingAddedValue, addedValueAccountId: r.AddedValueAccountId,
            defaultAddedValue: r.DefaultAddedValue, isDefaultAddedValueFixed: r.IsDefaultAddedValueFixed, isSync: r.IsSync);

    private static Expression<Func<Account, AccountResponse>> ToResponse(int balanceLimit) => a => new AccountResponse(
        a.Id, a.Code, a.Name, a.LatinName, a.ParentId, a.Type, a.FinalAccountId, a.ChildrenCount,
        a.Security <= balanceLimit ? a.Debit : 0, a.Security <= balanceLimit ? a.Credit : 0, a.Notes);
}
