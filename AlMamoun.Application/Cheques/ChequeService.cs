using System.Globalization;
using AlMamoun.Application.Currencies;
using AlMamoun.Application.JournalEntries;
using AlMamoun.Application.Payments;
using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Cheques;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Cheques;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Cheques;

/// <summary>
/// الشيكات والأوراق المالية: إصدارها وكل عملية عليها. كل عملية تُحفظ مع قيدها، وإلغاؤها يحذف قيدها.
/// </summary>
public sealed class ChequeService(
    IRepository<Cheque> cheques,
    IRepository<ChequeType> types,
    IRepository<Bank> banks,
    IRepository<Account> accounts,
    IRepository<ChequePortfolio> portfolios,
    IRepository<Bill> bills,
    IRepository<JournalEntry> entries,
    IRepository<JournalEntrySource> sources,
    Ledger ledger,
    DebtLinks debtLinks,
    DocumentDistributions distributions,
    CurrencyService currencies,
    MainCards mainCards,
    BranchAccess branches,
    OperationLog log,
    DocumentAccess access,
    IRepository<Option> options,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IChequeService
{
    private static readonly DistributionField[] DistributionFields =
    [
        DistributionField.ChequeAccount, DistributionField.ChequePortfolioAccount,
        DistributionField.ChequeCostCenter, DistributionField.ChequePortfolioCostCenter
    ];

    // ── القراءة ──────────────────────────────────────────────────────────────

    public async Task<ChequeResponse> GetAsync(Guid id, CancellationToken ct = default)
    {
        var c = await cheques.GetRequiredAsync(id, ct);
        var type = await types.GetRequiredAsync(c.ChequeTypeId, ct);
        await access.EnsureAsync(type, PermissionOperation.Browse, c, ct);
        return new ChequeResponse(c.Id, c.Number, c.ChequeNumber, type.Id, LocalName.Of(type.Name, type.LatinName), c.Direction,
            c.State, c.State.ToText(), c.IsClosed, c.Date, c.DueDate, c.Value, c.Remaining, c.AccountId, c.EndorseAccountId,
            c.CurrencyId, c.CurrencyRate, c.IssuerName, c.Notes,
            [.. c.History.OrderBy(h => h.Number).Select(h =>
                new ChequeHistoryResponse(h.Number, h.EventNumber, h.EventNumber.ToText(), h.Date, h.EventValue, h.EntryId, h.EntryNumber, h.DebitAccount,
                    h.CreditAccount, h.CurrencyRate, h.ExchangeRatesValue, h.EntryId == Guid.Empty && h.EventNumber is not (ChequeEvent.Issue or ChequeEvent.Edit)
                        && ChequeEntryGenerator.GeneratesEntry(type, h.EventNumber)))],
            [.. c.AvailableOperations(type).Select(o => new ChequeOperationOption(o.Event, o.Title))],
            await distributions.GetAsync(id, DistributionFields, ct), c.BankId, c.CostCenter1Id, c.CostCenter2Id, c.BranchId,
            ChequeEntryGenerator.PortfolioOf(c, type), c.ParentId, new ChequeFile
            {
                InternalNumber = c.InternalNumber, InternalFile = c.InternalFile, ExternalFile = c.ExternalFile,
                Date = c.FileDate == Entity.NoDate ? null : c.FileDate
            }, c.Security);
    }

    public async Task<PagedResult<ChequeSummary>> GetListAsync(
        ChequeDirection? direction = null, ChequeState? state = null, Guid? accountId = null, DateTime? dueFrom = null,
        DateTime? dueTo = null, Guid? branchId = null, Guid? typeId = null, Guid? billId = null, string? search = null, int page = 1, int pageSize = 100,
        CancellationToken ct = default) =>
        await (await access.VisibleAsync(cheques.Query().AsNoTracking().IgnoreAutoIncludes(), ct))
            .Where(c => direction == null || c.Direction == direction)
            .Where(c => state == null || c.State == state)
            .Where(c => accountId == null || c.AccountId == accountId)
            .Where(c => branchId == null || c.BranchId == branchId)
            .Where(c => (typeId == null || c.ChequeTypeId == typeId) && (billId == null || c.ParentId == billId))
            .Where(c => search == null || c.ChequeNumber == search || c.InternalNumber == search || c.IssuerName.Contains(search))
            .Where(c => (dueFrom == null || c.DueDate >= dueFrom) && (dueTo == null || c.DueDate <= dueTo))
            .OrderBy(c => c.DueDate).ThenBy(c => c.Number)
            .Select(c => new ChequeSummary(c.Id, c.Number, c.ChequeNumber, c.Direction, c.State, c.Date, c.DueDate, c.Value,
                c.State == ChequeState.Settled || c.State == ChequeState.Collected
                    || c.State == ChequeState.SettledByEndorsement || c.State == ChequeState.SettledByDiscounting
                    ? c.Value : c.CollectedValue,
                c.AccountId, c.BranchId))
            .ToPagedAsync(page, pageSize, ct);

    // ── العمليات ─────────────────────────────────────────────────────────────

    public Task<SaveResult> CreateAsync(ChequeRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(() => AddAsync(request, ct), ct);

    /// <summary>يعمل داخل IUnitOfWork.ExecuteAsync.</summary>
    /// <param name="id">معرّف السجل المستورد.</param>
    internal async Task<SaveResult> AddAsync(ChequeRequest request, CancellationToken ct, Guid? id = null)
    {
        var type = await types.GetRequiredAsync(request.TypeId, ct);
        await access.EnsureAsync(type, PermissionOperation.Enter, request.Security ?? 1, ct);
        var (currencyId, rate) = await currencies.ResolveAsync(request.CurrencyId, request.CurrencyRate, request.Date, ct);

        await accounts.EnsureExistAsync(ct, request.AccountId);
        await banks.EnsureExistAsync(ct, request.BankId);

        var cheque = new Cheque(type, request.Direction, request.Value * rate, request.Date, rate);
        cheque.KeepImportedId(id);
        cheque.Update(security: request.Security ?? 1, dueDate: request.DueDate, chequeNumber: request.ChequeNumber, issuerName: request.IssuerName,
            notes: request.Notes, notes2: request.Notes, accountId: request.AccountId, currencyId: currencyId,
            costCenter1Id: request.CostCenterId ?? type.CostCenterId, costCenter2Id: request.PortfolioCostCenterId ?? type.DefaultCostCenterId,
            branchId: await branches.ResolveAsync(request.BranchId, Guid.Empty, ct), bankId: request.BankId ?? type.BankId,
            number: await cheques.Query().Where(c => c.ChequeTypeId == type.Id).NumberOrNextAsync(request.Number, c => c.Number, ct));
        SetFile(cheque, request.File);
        await LinkBillAsync(cheque, request.BillId, ct);
        await ChoosePortfolioAsync(cheque, type, request.PortfolioId, request.PortfolioAccountId, ct);
        cheque.EnsureComplete(type);
        await branches.EnsureCardsAllowedAsync(cheque.BranchId, [type], ct);
        await mainCards.EnsureCostCentersAllowedAsync([cheque.CostCenter1Id, cheque.CostCenter2Id], ct);
        var repeated = await FindRepeatedNumberAsync(cheque, ct);
        await DescribeAsync(cheque, type, ct);
        await cheques.AddAsync(cheque, ct);
        await log.RecordAsync(cheque, UserLogEvent.Add, ct);
        await distributions.SetAsync(cheque.Id, request.Distributions, DistributionFields, ct);
        // حفظ ضمن الـ transaction نفسها، لأن توليد القيد يقرأ النسب من القاعدة
        await unitOfWork.SaveChangesAsync(ct);

        var result = type.GeneratesEntryOnIssue ? await IssueAsync(cheque, type, null, [], ct) : await SaveWithoutEntryAsync(cheque, type);
        return result with { Warnings = [.. repeated, .. result.Warnings] };
    }

    public Task<SaveResult> UpdateAsync(Guid id, ChequeUpdateRequest r, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(() => ModifyAsync(id, r, ct), ct);

    /// <summary>يعمل داخل IUnitOfWork.ExecuteAsync.</summary>
    internal async Task<SaveResult> ModifyAsync(Guid id, ChequeUpdateRequest r, CancellationToken ct)
    {
        var (cheque, type) = await OpenAsync(id, PermissionOperation.Modify, ct);
        await access.EnsureAsync(type, PermissionOperation.Modify, r.Security ?? 0, ct);
        var changesEntry = r is not { Date: null, Value: null, CurrencyId: null, CurrencyRate: null, AccountId: null, PortfolioId: null, PortfolioAccountId: null,
            CostCenterId: null, PortfolioCostCenterId: null, Distributions: null };
        if (changesEntry)
            cheque.EnsureNoOperations(Messages.ChequeFieldsLocked);

        if (r.AccountId is { } accountId)
            await accounts.GetRequiredAsync(accountId, ct);
        if (r.BankId is { } bankId && bankId != Guid.Empty)
            await banks.GetRequiredAsync(bankId, ct);
        if (r.Value is not null || r.CurrencyId is not null || r.CurrencyRate is not null)
        {
            var own = cheque.Value / cheque.CurrencyRate;
            var (currencyId, rate) = await currencies.ResolveAsync(r.CurrencyId ?? cheque.CurrencyId,
                r.CurrencyRate ?? (r.CurrencyId is null || r.CurrencyId == cheque.CurrencyId ? cheque.CurrencyRate : null), r.Date ?? cheque.Date, ct);
            cheque.ChangeValue((r.Value ?? own) * rate, rate);
            cheque.Update(currencyId: currencyId);
        }
        cheque.Update(security: r.Security, date: r.Date, dueDate: r.DueDate, chequeNumber: r.ChequeNumber, issuerName: r.IssuerName, notes: r.Notes, notes2: r.Notes,
            accountId: r.AccountId, costCenter1Id: r.CostCenterId, costCenter2Id: r.PortfolioCostCenterId, bankId: r.BankId);
        SetFile(cheque, r.File);
        await LinkBillAsync(cheque, r.BillId, ct);
        await ChoosePortfolioAsync(cheque, type, r.PortfolioId, r.PortfolioAccountId, ct);
        cheque.EnsureComplete(type);
        await mainCards.EnsureCostCentersAllowedAsync([cheque.CostCenter1Id, cheque.CostCenter2Id], ct);
        if (r.Notes is not null)
            await DescribeAsync(cheque, type, ct);
        await distributions.SetAsync(cheque.Id, r.Distributions, DistributionFields, ct);
        cheque.RecordEdit(DateTime.Today);
        var repeated = r.ChequeNumber is null ? [] : await FindRepeatedNumberAsync(cheque, ct);

        // قيد الإصدار يتبع الورقة ما دامت بلا عمليات
        var result = !cheque.HasOperations && (await ledger.GetByDocumentAsync(id, ct, JournalEntrySourceType.Cheque)).Count > 0
            ? await ReissueAsync(cheque, type, ct)
            : new SaveResult(cheque.Id, cheque.Number, []);
        return result with { Warnings = [.. repeated, .. result.Warnings] };
    }

    /// <summary>الورقة للتغيير: بصلاحيتها، وبلا علامة مراجعة لمن لا يحق له تعديل ما روجع.</summary>
    private async Task<(Cheque Cheque, ChequeType Type)> OpenAsync(Guid id, PermissionOperation operation, CancellationToken ct, string notes = "")
    {
        var cheque = await cheques.GetRequiredAsync(id, ct);
        var type = await types.GetRequiredAsync(cheque.ChequeTypeId, ct);
        await access.EnsureAsync(type, operation, cheque, ct);
        await access.EnsureNotReviewedAsync(cheque, ct);
        await log.RecordAsync(cheque, operation == PermissionOperation.Delete ? UserLogEvent.Delete : UserLogEvent.Modify, ct, notes);
        return (cheque, type);
    }

    /// <summary>تنبيه لا منع: الرقم نفسه قد يصدر عن مصرفين.</summary>
    private async Task<IReadOnlyList<DomainWarning>> FindRepeatedNumberAsync(Cheque cheque, CancellationToken ct)
    {
        if (cheque.ChequeNumber.Length == 0 || await options.IsOnAsync(OptionNames.ChequeNumberCanRepeat, ct))
            return [];
        var other = await cheques.Query().AsNoTracking()
            .Where(c => c.ChequeTypeId == cheque.ChequeTypeId && c.ChequeNumber == cheque.ChequeNumber && c.Id != cheque.Id)
            .Select(c => new { c.Id, c.Number }).FirstOrDefaultAsync(ct);
        return other is null ? [] : [new DomainWarning("ChequeNumberRepeated", other.Id, Messages.ChequeNumberRepeated, cheque.ChequeNumber, other.Number)];
    }

    public Task<SaveResult> ExecuteAsync(Guid id, ChequeOperationRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var (cheque, type) = await OpenAsync(id, PermissionOperation.Modify, ct, request.Operation.ToText());
            var amount = request.Amount * cheque.CurrencyRate;
            var endorseAccountId = request.EndorseAccountId ?? Guid.Empty;
            var commissionAccountId = request.CommissionAccountId ?? Guid.Empty;
            if (request.CurrencyRate is { } sent)
                EnsureRateAllowed(request.Operation, sent);
            type.EnsureAccountsCanChange(request.PortfolioId is not null || request.CashAccountId is not null);
            if (request.CashAccountId is { } cashAccountId)
                (await accounts.GetRequiredAsync(cashAccountId, ct)).EnsureUsableAsDefault();
            var used = ChequeAccounts.Of(type)
                .Override(request.PortfolioId is { } portfolioId ? ChequeAccounts.Of(await portfolios.GetRequiredAsync(portfolioId, ct)) : new())
                .Override(new(Cash: request.CashAccountId ?? Guid.Empty)).Override(cheque.UsedAccounts(request.Operation));

            var value = request.Operation == ChequeEvent.SettlePartially ? amount ?? cheque.Remaining : cheque.Value;
            var movement = ChequeEntryGenerator.MovementOf(cheque, type, request.Operation, endorseAccountId, used)
                with { CurrencyRate = request.CurrencyRate ?? cheque.CurrencyRate };
            var entry = request.GenerateEntry ?? !type.IsManual(request.Operation)
                ? (await CreateGeneratorAsync(cheque, type, [endorseAccountId, commissionAccountId], used, ct)).ForOperation(cheque, type, request.Operation, request.Date,
                    await ledger.NextNumberAsync(cheque.BranchId, ct), amount, endorseAccountId, request.Commission * movement.CurrencyRate, commissionAccountId, used,
                    request.CurrencyRate, await BaseCurrencyAsync(ct))
                : null;
            if (entry is not null)
                movement = movement with
                {
                    EntryId = entry.Entry.Id, EntryNumber = entry.Entry.Number, EntryType = entry.Source.SourceType,
                    ExchangeDifference = ChequeEntryGenerator.ExchangeDifference(cheque, request.Operation, value, request.CurrencyRate)
                };
            var entryId = movement.EntryId;

            switch (request.Operation)
            {
                case ChequeEvent.Endorse:
                    cheque.Endorse(type, endorseAccountId, request.Date, entryId);
                    break;
                case ChequeEvent.SettlePartially:
                    cheque.SettlePartially(type, new ChequeCollection(amount ?? cheque.Remaining, request.Date,
                        currencyRate: cheque.CurrencyRate, entryId: entryId, currencyId: cheque.CurrencyId, userId: currentUser.UserId,
                        currentCurrencyRate: movement.CurrencyRate));
                    break;
                default:
                    cheque.Execute(request.Operation, type, request.Date, entryId);
                    break;
            }
            cheque.SetMovement(movement);
            return await SaveAsync(cheque, type, entry, ct);
        }, ct);

    public Task CancelLastOperationAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var (cheque, _) = await OpenAsync(id, PermissionOperation.Modify, ct);
            var entryId = cheque.State == ChequeState.PartiallySettled
                ? cheque.CancelPartial(cheque.Collections.MaxBy(c => c.Number)!.Id)
                : cheque.CancelLastOperation();
            await ledger.DeleteAsync(entryId, ct);
            return true;
        }, ct);

    /// <summary>القيد كما كان سيولَّد مع العملية: بتاريخها وقيمتها وسعرها وحساباتها المسجّلة.</summary>
    public Task<SaveResult> GenerateOperationEntryAsync(Guid id, int number, ChequeOperationEntryRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var (cheque, type) = await OpenAsync(id, PermissionOperation.Modify, ct);
            var operation = cheque.FindOperation(number);
            if (operation.EntryId != Guid.Empty)
                throw new DomainException("ChequeEntryExists", Messages.ChequeEntryExists, number);
            if (!ChequeEntryGenerator.GeneratesEntry(type, operation.EventNumber))
                throw new DomainException("ChequeEntry", Messages.ChequeOperationNoEntry, type.Name, operation.EventNumber.ToText());

            var endorseeId = cheque.EndorseeAt(number);
            var commissionAccountId = request.CommissionAccountId ?? Guid.Empty;
            var used = ChequeEntryGenerator.AccountsOf(operation, ChequeAccounts.Of(type).Override(cheque.UsedAccounts(operation.EventNumber, number)), cheque.Direction);
            decimal? rate = ChequeEntryGenerator.AcceptsCashRate(operation.EventNumber) && operation.CurrencyRate != 0 && operation.CurrencyRate != cheque.CurrencyRate
                ? operation.CurrencyRate : null;
            var entry = (await CreateGeneratorAsync(cheque, type, [endorseeId, commissionAccountId], used, ct)).ForOperation(cheque, type, operation.EventNumber,
                operation.Date, await ledger.NextNumberAsync(cheque.BranchId, ct), operation.EventValue, endorseeId,
                request.Commission * (rate ?? cheque.CurrencyRate), commissionAccountId, used, rate, await BaseCurrencyAsync(ct))!;
            cheque.LinkEntry(operation, entry.Entry.Id, entry.Entry.Number, entry.Source.SourceType,
                ChequeEntryGenerator.ExchangeDifference(cheque, operation.EventNumber, operation.EventValue, rate));
            return await SaveAsync(cheque, type, entry, ct);
        }, ct);

    public Task DeleteOperationEntryAsync(Guid id, int number, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var (cheque, _) = await OpenAsync(id, PermissionOperation.Modify, ct);
            var operation = cheque.FindOperation(number);
            await ledger.DeleteAsync(operation.EntryId, ct);
            cheque.LinkEntry(operation, Guid.Empty, 0, null, 0);
            return true;
        }, ct);

    // المصدر: prcChecksSetSecurity
    public Task<int> SetSecurityAsync(ChequeSecurityRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await access.EnsureAsync(await types.GetRequiredAsync(request.TypeId, ct), PermissionOperation.Modify, request.Security, ct);
            var (first, next, typeId, security) = (request.From.Date, request.To.Date.AddDays(1), request.TypeId, request.Security);
            // ما سريته أعلى من درجته لا يراه، فلا يغيّره
            var selected = await access.VisibleAsync(cheques.Query().Where(c => c.ChequeTypeId == typeId && c.Date >= first && c.Date < next), ct);
            var changed = await selected.Where(c => c.Security != security).ToListAsync(ct);
            changed.ForEach(c => c.Update(security: security));
            foreach (var cheque in changed)
                await log.RecordAsync(cheque, UserLogEvent.Modify, ct);
            if (request.IncludesEntries)
                foreach (var entry in await entries.Query().Where(e => e.Security != security
                    && sources.Query().Any(s => s.JournalEntryId == e.Id && selected.Any(c => c.Id == s.SourceId))).ToListAsync(ct))
                    entry.ChangeSecurity(security);
            return changed.Count;
        }, ct);

    public Task<SaveResult> GenerateEntryAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var (cheque, type) = await OpenAsync(id, PermissionOperation.Modify, ct);
            if (type.NoEntry)
                throw new DomainException("NoEntry", Messages.BillTypeNoEntry, type.Name);
            return await ReissueAsync(cheque, type, ct);
        }, ct);

    public Task DeleteEntryAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var (cheque, type) = await OpenAsync(id, PermissionOperation.Modify, ct);
            var number = await DeleteIssueEntryAsync(cheque, ct);
            cheque.SetIssueMovement(ChequeEntryGenerator.MovementOf(cheque, type, ChequeEvent.Issue));
            return number is not null;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var (cheque, _) = await OpenAsync(id, PermissionOperation.Delete, ct);
            cheque.EnsureNotCarriedOver();
            await RemoveAsync(cheque, ct);
            return true;
        }, ct);

    private async Task RemoveAsync(Cheque cheque, CancellationToken ct)
    {
        await ledger.DeleteByDocumentAsync(cheque.Id, ct);
        await distributions.DeleteAsync(cheque.Id, ct);
        await log.RecordAsync(cheque, UserLogEvent.Delete, ct);
        cheques.Remove(cheque);
    }

    /// <summary>الفاتورة التي حلت محلها أخرى تنتقل أوراقها إليها.</summary>
    internal async Task MoveToBillAsync(Guid fromBillId, Guid toBillId, CancellationToken ct)
    {
        foreach (var cheque in await cheques.Query().Where(c => c.ParentId == fromBillId).ToListAsync(ct))
            cheque.Update(parentId: toBillId);
    }

    /// <summary>أوراق الفاتورة تُحذف معها، إلا إذا جرت عليها عمليات. المصدر: prcBill_RelatedCheques.</summary>
    internal async Task RemoveByBillAsync(Guid billId, int billNumber, CancellationToken ct)
    {
        var related = await cheques.Query().Where(c => c.ParentId == billId).ToListAsync(ct);
        if (related.Exists(c => c.HasOperations))
            throw new DomainException("BillCheques", Messages.BillHasCheques, billNumber);
        foreach (var cheque in related)
            await RemoveAsync(cheque, ct);
    }

    // ── أدوات ────────────────────────────────────────────────────────────────

    /// <param name="number">رقم القيد المحذوف إذا كان القيد الجديد بدلاً منه.</param>
    /// <param name="links">دفعات القيد المحذوف، لتُنقل إلى الجديد.</param>
    private async Task<SaveResult> IssueAsync(Cheque cheque, ChequeType type, int? number, IReadOnlyList<DebtLinks.Loose> links, CancellationToken ct)
    {
        var generator = await CreateGeneratorAsync(cheque, type, [], ChequeAccounts.Of(type), ct);
        if (generator.Issue(cheque, type, number ?? await ledger.NextNumberAsync(cheque.BranchId, ct)) is not { } entry)
            return await SaveWithoutEntryAsync(cheque, type);
        cheque.SetIssueMovement(ChequeEntryGenerator.MovementOf(cheque, type, ChequeEvent.Issue) with
        {
            CurrencyRate = cheque.CurrencyRate, EntryId = entry.Entry.Id, EntryNumber = entry.Entry.Number, EntryType = entry.Source.SourceType
        });
        var result = await SaveAsync(cheque, type, entry, ct);
        return result with { Warnings = [.. result.Warnings, .. await debtLinks.RestoreAsync(links, entry.Entry, cheque.Id, ct)] };
    }

    private static Task<SaveResult> SaveWithoutEntryAsync(Cheque cheque, ChequeType type)
    {
        cheque.SetIssueMovement(ChequeEntryGenerator.MovementOf(cheque, type, ChequeEvent.Issue));
        return Task.FromResult(new SaveResult(cheque.Id, cheque.Number, []));
    }

    internal async Task<SaveResult> ReissueAsync(Cheque cheque, ChequeType type, CancellationToken ct)
    {
        var links = await debtLinks.TakeAsync(await ledger.GetByDocumentAsync(cheque.Id, ct, JournalEntrySourceType.Cheque), ct);
        return await IssueAsync(cheque, type, await DeleteIssueEntryAsync(cheque, ct), links, ct);
    }

    private static void SetFile(Cheque cheque, ChequeFile? file) => cheque.Update(internalNumber: file?.InternalNumber, internalFile: file?.InternalFile,
        externalFile: file?.ExternalFile, fileDate: file?.Date);

    private async Task LinkBillAsync(Cheque cheque, Guid? billId, CancellationToken ct)
    {
        if (billId is { } id && id != Guid.Empty)
            await bills.GetRequiredAsync(id, ct);
        cheque.Update(parentId: billId);
    }

    /// <summary>المحفظة تُنسخ حساباتها، ولا تُربط بها الورقة.</summary>
    private async Task ChoosePortfolioAsync(Cheque cheque, ChequeType type, Guid? portfolioId, Guid? accountId, CancellationToken ct)
    {
        type.EnsureAccountsCanChange(portfolioId is not null || accountId is not null);
        if (accountId is null && portfolioId is { } id)
        {
            var portfolio = await portfolios.GetRequiredAsync(id, ct);
            accountId = cheque.Direction == ChequeDirection.Received ? portfolio.ReceiveAccountId : portfolio.PayAccountId;
        }
        await accounts.EnsureUsableAsDefaultAsync(ct, accountId);
        cheque.Update(account2Id: accountId);
    }

    private static void EnsureRateAllowed(ChequeEvent operation, decimal rate)
    {
        if (!ChequeEntryGenerator.AcceptsCashRate(operation))
            throw new DomainException("ChequeRate", Messages.ChequeRateNotAllowed, operation.ToText());
        CurrencyService.EnsurePositive(rate);
    }

    private async Task<Guid> BaseCurrencyAsync(CancellationToken ct) => (await currencies.ResolveAsync(null, 1, DateTime.Today, ct)).Id;

    private Task<int?> DeleteIssueEntryAsync(Cheque cheque, CancellationToken ct)
    {
        cheque.EnsureIssueEntryEditable();
        return ledger.DeleteByDocumentAsync(cheque.Id, ct, JournalEntrySourceType.Cheque);
    }

    /// <summary>البيان الآلي حسب خيارات النمط، وبعده ما كتبه المستخدم. المصدر: prcPOSGenerateChecks.</summary>
    private async Task DescribeAsync(Cheque cheque, ChequeType type, CancellationToken ct)
    {
        if (!type.AutoGenerateNote && !type.AutoGenerateContraNote)
            return;

        var account = await accounts.GetRequiredAsync(cheque.AccountId, ct);
        var text = string.Format(cheque.Direction == ChequeDirection.Received ? Messages.ChequeNoteReceived : Messages.ChequeNotePaid,
            account, LocalName.Of(type.Name, type.LatinName), cheque.ChequeNumber, cheque.DueDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        if (cheque.BankId != Guid.Empty)
            text += string.Format(Messages.ChequeNoteBank, await banks.GetRequiredAsync(cheque.BankId, ct));
        text = $"{text} {cheque.Notes}".Trim();
        if (text.Length > Cheque.NotesLength)
            text = text[..Cheque.NotesLength];
        cheque.Update(notes: type.AutoGenerateNote ? text : null, notes2: type.AutoGenerateContraNote ? text : null);
    }

    private async Task<ChequeEntryGenerator> CreateGeneratorAsync(
        Cheque cheque, ChequeType type, IEnumerable<Guid> extraAccounts, ChequeAccounts used, CancellationToken ct)
    {
        Guid[] accountIds =
        [
            cheque.AccountId, cheque.Account2Id, cheque.EndorseAccountId, type.DefaultReceiveAccountId, type.DefaultPayAccountId, used.Cash, used.Collection,
            used.Endorsement, used.UnderDiscount, used.Discount, type.DefaultCommissionAccountId, type.ExchangeRatesAccountId, .. extraAccounts
        ];
        var data = await ledger.LoadAsync(accountIds, [cheque.CostCenter1Id, cheque.CostCenter2Id], [cheque.Id], ct);
        return new ChequeEntryGenerator(data.Distribution);
    }

    private async Task<SaveResult> SaveAsync(Cheque cheque, ChequeType type, GeneratedEntry? entry, CancellationToken ct) =>
        new(cheque.Id, cheque.Number, entry is null ? [] : await ledger.AddAsync(entry, type.AutoPost, ct));
}
