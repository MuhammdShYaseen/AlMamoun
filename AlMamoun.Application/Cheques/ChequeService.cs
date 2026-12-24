using System.Globalization;
using AlMamoun.Application.Currencies;
using AlMamoun.Application.JournalEntries;
using AlMamoun.Contracts.DTOs.Cheques;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.JournalEntries;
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
    Ledger ledger,
    DocumentDistributions distributions,
    CurrencyService currencies,
    MainCards mainCards,
    BranchAccess branches,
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
        return new ChequeResponse(c.Id, c.Number, c.ChequeNumber, type.Id, LocalName.Of(type.Name, type.LatinName), c.Direction,
            c.State, c.State.ToText(), c.IsClosed, c.Date, c.DueDate, c.Value, c.Remaining, c.AccountId, c.EndorseAccountId,
            c.CurrencyId, c.CurrencyRate, c.IssuerName, c.Notes,
            [.. c.History.OrderBy(h => h.Number).Select(h =>
                new ChequeHistoryResponse(h.Number, h.EventNumber, h.EventNumber.ToText(), h.Date, h.EventValue, h.EntryId))],
            [.. c.AvailableOperations(type).Select(o => new ChequeOperationOption(o.Event, o.Title))],
            await distributions.GetAsync(id, DistributionFields, ct), c.BankId, c.CostCenter1Id, c.CostCenter2Id, c.BranchId);
    }

    public Task<PagedResult<ChequeSummary>> GetListAsync(
        ChequeDirection? direction = null, ChequeState? state = null, Guid? accountId = null, DateTime? dueFrom = null,
        DateTime? dueTo = null, Guid? branchId = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        cheques.Query().AsNoTracking().IgnoreAutoIncludes()
            .Where(c => direction == null || c.Direction == direction)
            .Where(c => state == null || c.State == state)
            .Where(c => accountId == null || c.AccountId == accountId)
            .Where(c => branchId == null || c.BranchId == branchId)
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
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = await types.GetRequiredAsync(request.TypeId, ct);
            var (currencyId, rate) = await currencies.ResolveAsync(request.CurrencyId, request.CurrencyRate, request.Date, ct);

            var cheque = new Cheque(type, request.Direction, request.Value * rate, request.Date, rate);
            cheque.Update(security: 1, dueDate: request.DueDate, chequeNumber: request.ChequeNumber, issuerName: request.IssuerName,
                notes: request.Notes, notes2: request.Notes, accountId: request.AccountId, currencyId: currencyId,
                costCenter1Id: request.CostCenterId ?? type.CostCenterId, costCenter2Id: request.PortfolioCostCenterId ?? type.DefaultCostCenterId,
                branchId: await branches.ResolveAsync(request.BranchId, Guid.Empty, ct), bankId: request.BankId ?? type.BankId,
                number: await cheques.Query().Where(c => c.ChequeTypeId == type.Id).NextNumberAsync(c => c.Number, ct));
            cheque.EnsureComplete(type);
            await branches.EnsureCardsAllowedAsync(cheque.BranchId, [type], ct);
            await mainCards.EnsureCostCentersAllowedAsync([cheque.CostCenter1Id, cheque.CostCenter2Id], ct);
            var repeated = await FindRepeatedNumberAsync(cheque, ct);
            await DescribeAsync(cheque, type, ct);
            await cheques.AddAsync(cheque, ct);
            await distributions.SetAsync(cheque.Id, request.Distributions, DistributionFields, ct);
            // حفظ ضمن الـ transaction نفسها، لأن توليد القيد يقرأ النسب من القاعدة
            await unitOfWork.SaveChangesAsync(ct);

            var result = type.GeneratesEntryOnIssue ? await IssueAsync(cheque, type, null, ct) : await SaveAsync(cheque, type, null, ct);
            return result with { Warnings = [.. repeated, .. result.Warnings] };
        }, ct);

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
            var cheque = await cheques.GetRequiredAsync(id, ct);
            var type = await types.GetRequiredAsync(cheque.ChequeTypeId, ct);
            var amount = request.Amount * cheque.CurrencyRate;
            var endorseAccountId = request.EndorseAccountId ?? Guid.Empty;
            var commissionAccountId = request.CommissionAccountId ?? Guid.Empty;

            var generator = await CreateGeneratorAsync(cheque, type, [endorseAccountId, commissionAccountId], ct);
            var entry = generator.ForOperation(cheque, type, request.Operation, request.Date,
                await ledger.NextNumberAsync(cheque.BranchId, ct), amount, endorseAccountId,
                request.Commission * cheque.CurrencyRate, commissionAccountId);
            var entryId = entry?.Entry.Id ?? Guid.Empty;

            switch (request.Operation)
            {
                case ChequeEvent.Endorse:
                    cheque.Endorse(type, endorseAccountId, request.Date, entryId);
                    break;
                case ChequeEvent.SettlePartially:
                    cheque.SettlePartially(type, new ChequeCollection(amount ?? cheque.Remaining, request.Date,
                        currencyRate: cheque.CurrencyRate, entryId: entryId, currencyId: cheque.CurrencyId, userId: currentUser.UserId));
                    break;
                default:
                    cheque.Execute(request.Operation, type, request.Date, entryId);
                    break;
            }
            return await SaveAsync(cheque, type, entry, ct);
        }, ct);

    public Task CancelLastOperationAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var cheque = await cheques.GetRequiredAsync(id, ct);
            var entryId = cheque.State == ChequeState.PartiallySettled
                ? cheque.CancelPartial(cheque.Collections.MaxBy(c => c.Number)!.Id)
                : cheque.CancelLastOperation();
            await ledger.DeleteAsync(entryId, ct);
            return true;
        }, ct);

    public Task<SaveResult> GenerateEntryAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var cheque = await cheques.GetRequiredAsync(id, ct);
            var type = await types.GetRequiredAsync(cheque.ChequeTypeId, ct);
            if (type.NoEntry)
                throw new DomainException("NoEntry", Messages.BillTypeNoEntry, type.Name);
            return await IssueAsync(cheque, type, await DeleteIssueEntryAsync(cheque, ct), ct);
        }, ct);

    public Task DeleteEntryAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () => await DeleteIssueEntryAsync(await cheques.GetRequiredAsync(id, ct), ct) is not null, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var cheque = await cheques.GetRequiredAsync(id, ct);
            await ledger.DeleteByDocumentAsync(id, ct);
            await distributions.DeleteAsync(id, ct);
            cheques.Remove(cheque);
            return true;
        }, ct);

    // ── أدوات ────────────────────────────────────────────────────────────────

    /// <param name="number">رقم القيد المحذوف إذا كان القيد الجديد بدلاً منه.</param>
    private async Task<SaveResult> IssueAsync(Cheque cheque, ChequeType type, int? number, CancellationToken ct)
    {
        var generator = await CreateGeneratorAsync(cheque, type, [], ct);
        return await SaveAsync(cheque, type, generator.Issue(cheque, type, number ?? await ledger.NextNumberAsync(cheque.BranchId, ct)), ct);
    }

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
        Cheque cheque, ChequeType type, IEnumerable<Guid> extraAccounts, CancellationToken ct)
    {
        Guid[] accountIds =
        [
            cheque.AccountId, cheque.Account2Id, cheque.EndorseAccountId, type.DefaultReceiveAccountId, type.DefaultPayAccountId,
            type.DefaultReceiveOrPayAccountId, type.DefaultCollectionAccountId, type.DefaultEndorseAccountId,
            type.DefaultUnderDiscountAccountId, type.DefaultDiscountAccountId, type.DefaultCommissionAccountId, .. extraAccounts
        ];
        var data = await ledger.LoadAsync(accountIds, [cheque.CostCenter1Id, cheque.CostCenter2Id], [cheque.Id], ct);
        return new ChequeEntryGenerator(data.Distribution);
    }

    private async Task<SaveResult> SaveAsync(Cheque cheque, ChequeType type, GeneratedEntry? entry, CancellationToken ct) =>
        new(cheque.Id, cheque.Number, entry is null ? [] : await ledger.AddAsync(entry, type.AutoPost, ct));
}
