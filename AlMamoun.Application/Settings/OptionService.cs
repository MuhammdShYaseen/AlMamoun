using System.Globalization;
using System.Linq.Expressions;
using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Settings;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Security;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Settings;

/// <summary>خيارات البرنامج. المصدر: prcOptionAdd و prcOptionDelete و prcOptionGetValue و prcGetOptionsValueLike.</summary>
public sealed class OptionService(
    IRepository<Option> options,
    IRepository<FileOption> fileOptions,
    IRepository<UserOption> userOptions,
    IRepository<ComputerOption> computerOptions,
    IRepository<User> users,
    IRepository<Account> accounts,
    IRepository<JournalEntryType> voucherTypes,
    CardPermissionService cardPermissions,
    OperationLog log,
    DocumentAccess access,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IOptionService
{
    // ── إعدادات الملف ────────────────────────────────────────────────────────

    public async Task<FileSettingsResponse> GetSettingsAsync(CancellationToken ct = default)
    {
        var values = (await options.OfFile().AsNoTracking().Where(o => OptionNames.InSettings.Contains(o.Name))
            .Select(o => new { o.Name, o.Value }).ToListAsync(ct)).ToLookup(o => o.Name, o => o.Value, StringComparer.OrdinalIgnoreCase);

        return new FileSettingsResponse(
            OptionReader.ToDate(Value(OptionNames.PeriodStart)), OptionReader.ToDate(Value(OptionNames.PeriodEnd)),
            OptionReader.ToDate(Value(OptionNames.StopDate)), IsOn(OptionNames.BillsAreStopped),
            OptionReader.ToDate(Value(OptionNames.BillStopDate)), OptionReader.ToInt(Value(OptionNames.StopDays)),
            OptionReader.ToGuid(Value(OptionNames.DefaultCurrency)),
            OptionReader.ToInt(Value(OptionNames.PriceDecimals)), OptionReader.ToInt(Value(OptionNames.QuantityDecimals)),
            OptionReader.ToInt(Value(OptionNames.CurrencyRateDecimals)),
            IsOn(OptionNames.MaterialBarcodeIsUnique), IsOn(OptionNames.MaterialNameCanRepeat),
            IsOn(OptionNames.CustomerAccountIsAutomatic), OptionReader.ToGuid(Value(OptionNames.CustomerParentAccount)),
            IsOn(OptionNames.ChequeNumberCanRepeat), IsOn(OptionNames.StockIsCheckedPerStore), IsOn(OptionNames.NegativeStockIsPrevented),
            IsOn(OptionNames.OverdueCustomersAreChecked),
            IsOn(OptionNames.MainStoreIsPrevented), IsOn(OptionNames.MainCostCenterIsPrevented), IsOn(OptionNames.MainGroupIsPrevented),
            IsOn(OptionNames.BranchesAreEnabled), IsOn(OptionNames.CardPermissionsAreEnabled), IsOn(OptionNames.OperationsAreLogged), OptionReader.ToGuid(Value(OptionNames.SalesManager)),
            OptionReader.ToGuid(Value(OptionNames.PurchaseManager)), IsOn(OptionNames.LaterApprovalsAreKept), IsOn(OptionNames.BudgetsAreChecked),
            OptionReader.ToGuid(Value(OptionNames.OpeningVoucherType)), OptionReader.ToGuid(Value(OptionNames.ProfitAccount)));

        string? Value(string name) => values[name].FirstOrDefault();
        bool IsOn(string name) => Value(name) == "1";
    }

    public Task UpdateSettingsAsync(FileSettingsRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var start = request.PeriodStart ?? await options.GetDateAsync(OptionNames.PeriodStart, ct);
            var end = request.PeriodEnd ?? await options.GetDateAsync(OptionNames.PeriodEnd, ct);
            if (start > end)
                throw new DomainException("Period", Messages.PeriodEndBeforeStart);
            if (request.CustomerParentAccountId is { } accountId && accountId != Guid.Empty
                && await accounts.GetRequiredAsync(accountId, ct) is { AcceptsEntries: false } account)
                throw new DomainException("MamE0045", Messages.AccountNotForEntries, account);
            if (request.OpeningVoucherTypeId is { } typeId && typeId != Guid.Empty)
                await voucherTypes.GetRequiredAsync(typeId, ct);
            if (request.ProfitAccountId is { } profitId && profitId != Guid.Empty)
                (await accounts.GetRequiredAsync(profitId, ct)).EnsureAcceptsEntries();
            await users.LoadRequiredAsync(new[] { request.SalesManagerId, request.PurchaseManagerId }.OfType<Guid>().Where(id => id != Guid.Empty), ct);

            if (request.CardPermissionsAreEnabled == true && !await options.IsOnAsync(OptionNames.CardPermissionsAreEnabled, ct))
                await cardPermissions.InstallAsync(ct);
            if (request.OperationsAreLogged is { } logged && logged != await options.IsOnAsync(OptionNames.OperationsAreLogged, ct))
                await log.RecordLogAsync(logged ? UserLogEvent.LogStart : UserLogEvent.LogStop, ct);

            foreach (var (name, value) in new (string, string?)[]
            {
                (OptionNames.PeriodStart, Text(request.PeriodStart)),
                (OptionNames.PeriodEnd, Text(request.PeriodEnd)),
                (OptionNames.StopDate, Text(request.StopDate)),
                (OptionNames.BillsAreStopped, Flag(request.BillsAreStopped)),
                (OptionNames.BillStopDate, Text(request.BillStopDate)),
                (OptionNames.StopDays, request.StopDays?.ToString(CultureInfo.InvariantCulture)),
                (OptionNames.PriceDecimals, request.PriceDecimals?.ToString(CultureInfo.InvariantCulture)),
                (OptionNames.QuantityDecimals, request.QuantityDecimals?.ToString(CultureInfo.InvariantCulture)),
                (OptionNames.CurrencyRateDecimals, request.CurrencyRateDecimals?.ToString(CultureInfo.InvariantCulture)),
                (OptionNames.MaterialBarcodeIsUnique, Flag(request.MaterialBarcodeIsUnique)),
                (OptionNames.MaterialNameCanRepeat, Flag(request.MaterialNameCanRepeat)),
                (OptionNames.CustomerAccountIsAutomatic, Flag(request.CustomerAccountIsAutomatic)),
                (OptionNames.CustomerParentAccount, request.CustomerParentAccountId?.ToString()),
                (OptionNames.ChequeNumberCanRepeat, Flag(request.ChequeNumberCanRepeat)),
                (OptionNames.StockIsCheckedPerStore, Flag(request.StockIsCheckedPerStore)),
                (OptionNames.NegativeStockIsPrevented, Flag(request.NegativeStockIsPrevented)),
                (OptionNames.OverdueCustomersAreChecked, Flag(request.OverdueCustomersAreChecked)),
                (OptionNames.MainStoreIsPrevented, Flag(request.MainStoreIsPrevented)),
                (OptionNames.MainCostCenterIsPrevented, Flag(request.MainCostCenterIsPrevented)),
                (OptionNames.MainGroupIsPrevented, Flag(request.MainGroupIsPrevented)),
                (OptionNames.BranchesAreEnabled, Flag(request.BranchesAreEnabled)),
                (OptionNames.CardPermissionsAreEnabled, Flag(request.CardPermissionsAreEnabled)),
                (OptionNames.OperationsAreLogged, Flag(request.OperationsAreLogged)),
                (OptionNames.SalesManager, request.SalesManagerId?.ToString()),
                (OptionNames.PurchaseManager, request.PurchaseManagerId?.ToString()),
                (OptionNames.LaterApprovalsAreKept, Flag(request.LaterApprovalsAreKept)),
                (OptionNames.BudgetsAreChecked, Flag(request.BudgetsAreChecked)),
                (OptionNames.OpeningVoucherType, request.OpeningVoucherTypeId?.ToString()),
                (OptionNames.ProfitAccount, request.ProfitAccountId?.ToString())
            })
                if (value is not null)
                    await SetGeneralAsync(new OptionOwner(), name, value, ct);
            return true;
        }, ct);

    private static string? Text(DateTime? date) => date?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static string? Flag(bool? value) => value is null ? null : value.Value ? "1" : "0";

    // ── الخيارات بأسمائها ────────────────────────────────────────────────────

    public async Task<IReadOnlyList<OptionResponse>> GetListAsync(OptionOwner owner, string? prefix = null, CancellationToken ct = default)
    {
        await EnsureOwnerAsync(owner, PermissionOperation.Browse, ct);
        return (await Rows(owner).Where(o => prefix == null || o.Name.StartsWith(prefix)).OrderBy(o => o.Name).ToListAsync(ct))
            .ConvertAll(ToResponse);
    }

    public async Task<OptionResponse> GetAsync(OptionOwner owner, string name, CancellationToken ct = default)
    {
        await EnsureOwnerAsync(owner, PermissionOperation.Browse, ct);
        var found = await Rows(owner).FirstOrDefaultAsync(o => o.Name == name, ct);
        // نقاط البيع لا ترجع إلى خيار الملف. المصدر: prcPOSGetOptions
        if (found is null && owner is { Area: OptionArea.General, Scope: not OptionScope.File })
            found = await Rows(new OptionOwner()).FirstOrDefaultAsync(o => o.Name == name, ct);
        return ToResponse(found ?? throw new DomainException("NotFound", Messages.OptionNotFound, name));
    }

    public Task SetAsync(OptionOwner owner, IReadOnlyList<OptionRequest> requested, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await EnsureOwnerAsync(owner, PermissionOperation.Modify, ct);
            var (userId, computer) = (owner.UserId, owner.Computer);
            foreach (var (name, value) in requested.DistinctBy(o => o.Name, StringComparer.OrdinalIgnoreCase))
            {
                EnsureEditable(owner, name);
                switch (owner)
                {
                    case { Area: OptionArea.General }:
                        await SetGeneralAsync(owner, name, value, ct);
                        break;
                    case { Scope: OptionScope.File }:
                        await SetAsync(fileOptions, o => o.Name == name, () => new FileOption(name), o => o.Update(value: value), ct);
                        break;
                    case { Scope: OptionScope.User }:
                        await SetAsync(userOptions, o => o.Name == name && o.UserId == userId,
                            () => new UserOption(name), o => o.Update(userId: userId, value: value), ct);
                        break;
                    default:
                        await SetAsync(computerOptions, o => o.Name == name && o.CompName == computer,
                            () => new ComputerOption(name), o => o.Update(compName: computer, value: value), ct);
                        break;
                }
            }
            return true;
        }, ct);

    public Task<int> DeleteAsync(OptionOwner owner, string name, bool isPrefix = false, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await EnsureOwnerAsync(owner, PermissionOperation.Delete, ct);
            var names = await Rows(owner).Where(o => isPrefix ? o.Name.StartsWith(name) : o.Name == name).Select(o => o.Name).ToListAsync(ct);
            names.ForEach(n => EnsureEditable(owner, n));
            var (userId, computer) = (owner.UserId, owner.Computer);
            switch (owner)
            {
                case { Area: OptionArea.General }:
                    options.RemoveRange(await General(owner).Where(o => names.Contains(o.Name)).ToListAsync(ct));
                    break;
                case { Scope: OptionScope.File }:
                    fileOptions.RemoveRange(await fileOptions.Query().Where(o => names.Contains(o.Name)).ToListAsync(ct));
                    break;
                case { Scope: OptionScope.User }:
                    userOptions.RemoveRange(await userOptions.Query().Where(o => o.UserId == userId && names.Contains(o.Name)).ToListAsync(ct));
                    break;
                default:
                    computerOptions.RemoveRange(await computerOptions.Query().Where(o => o.CompName == computer && names.Contains(o.Name)).ToListAsync(ct));
                    break;
            }
            return names.Count;
        }, ct);

    // ── أدوات ────────────────────────────────────────────────────────────────

    /// <summary>خيارات المستخدم نفسه وخيارات الجهاز مفتوحة، وخيارات الملف للقراءة. ما عداها يلزمه صلاحية الإعدادات.</summary>
    private async Task EnsureOwnerAsync(OptionOwner owner, PermissionOperation operation, CancellationToken ct)
    {
        var isOpen = owner.Scope switch
        {
            OptionScope.User => owner.UserId == currentUser.UserId,
            OptionScope.Computer => true,
            _ => operation == PermissionOperation.Browse
        };
        if (!isOpen)
            await access.EnsureAsync(PermissionSubject.Settings, operation, 1, ct);
        if (owner.Scope == OptionScope.User)
            await users.GetRequiredAsync(owner.UserId ?? Guid.Empty, ct);
        if (owner.Scope == OptionScope.Computer && string.IsNullOrWhiteSpace(owner.Computer))
            throw new DomainException("OptionComputer", Messages.OptionComputerRequired);
    }

    private static void EnsureEditable(OptionOwner owner, string name)
    {
        if (owner is { Area: OptionArea.General, Scope: OptionScope.File }
            && OptionNames.InSettings.Concat(OptionNames.Structural).Contains(name, StringComparer.OrdinalIgnoreCase))
            throw new DomainException("OptionNotEditable", Messages.OptionNotEditable, name);
    }

    private sealed class Row
    {
        public required string Name { get; init; }
        public required string Value { get; init; }
        public DateTime? ChangedAt { get; init; }
    }

    private IQueryable<Row> Rows(OptionOwner owner)
    {
        var (userId, computer) = (owner.UserId, owner.Computer);
        return owner switch
        {
            { Area: OptionArea.General } => General(owner).Select(o => new Row { Name = o.Name, Value = o.Value, ChangedAt = o.Time }),
            { Scope: OptionScope.File } => fileOptions.Query().Select(o => new Row { Name = o.Name, Value = o.Value }),
            { Scope: OptionScope.User } => userOptions.Query().Where(o => o.UserId == userId).Select(o => new Row { Name = o.Name, Value = o.Value }),
            _ => computerOptions.Query().Where(o => o.CompName == computer).Select(o => new Row { Name = o.Name, Value = o.Value })
        };
    }

    private IQueryable<Option> General(OptionOwner owner)
    {
        var (type, userId, computer) = ((int)owner.Scope, owner.UserId, owner.Computer);
        return owner.Scope switch
        {
            OptionScope.File => options.OfFile(),
            OptionScope.User => options.Query().Where(o => o.Type == type && o.UserId == userId),
            _ => options.Query().Where(o => o.Type == type && o.Computer == computer)
        };
    }

    private async Task SetGeneralAsync(OptionOwner owner, string name, string value, CancellationToken ct)
    {
        var computer = owner.Computer ?? Environment.MachineName;
        var option = await General(owner).FirstOrDefaultAsync(o => o.Name == name, ct);
        if (option is not null)
            option.SetValue(value, computer, DateTime.Now);
        else
            await options.AddAsync(Option.Create(
                name, value, owner.Scope, owner.UserId ?? Guid.Empty, computer, currentUser.UserId, DateTime.Now), ct);
    }

    private static async Task SetAsync<T>(
        IRepository<T> repository, Expression<Func<T, bool>> match, Func<T> create, Action<T> apply, CancellationToken ct) where T : AggregateRoot
    {
        var option = await repository.Query().FirstOrDefaultAsync(match, ct);
        if (option is null)
        {
            option = create();
            await repository.AddAsync(option, ct);
        }
        apply(option);
    }

    /// <summary>كلمات المرور المخزّنة بين الخيارات لا تخرج من البرنامج.</summary>
    private static OptionResponse ToResponse(Row option) =>
        new(option.Name, option.Name.Contains("Password", StringComparison.OrdinalIgnoreCase) ? null : option.Value, option.ChangedAt);
}
