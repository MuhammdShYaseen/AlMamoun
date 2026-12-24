using AlMamoun.Application.Currencies;
using AlMamoun.Application.JournalEntries;
using AlMamoun.Contracts.DTOs.Cheques;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Cheques;

namespace AlMamoun.Application.Cheques;

/// <summary>
/// الشيكات والأوراق المالية: إصدارها وكل عملية عليها. كل عملية تُحفظ مع قيدها، وإلغاؤها يحذف قيدها.
/// </summary>
public sealed class ChequeService(
    IRepository<Cheque> cheques,
    IRepository<ChequeType> types,
    Ledger ledger,
    DocumentDistributions distributions,
    CurrencyService currencies,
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
            await distributions.GetAsync(id, DistributionFields, ct));
    }

    public Task<PagedResult<ChequeSummary>> GetListAsync(
        ChequeDirection? direction = null, ChequeState? state = null, Guid? accountId = null, DateTime? dueFrom = null,
        DateTime? dueTo = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        cheques.Query().AsNoTracking().IgnoreAutoIncludes()
            .Where(c => direction == null || c.Direction == direction)
            .Where(c => state == null || c.State == state)
            .Where(c => accountId == null || c.AccountId == accountId)
            .Where(c => (dueFrom == null || c.DueDate >= dueFrom) && (dueTo == null || c.DueDate <= dueTo))
            .OrderBy(c => c.DueDate).ThenBy(c => c.Number)
            .Select(c => new ChequeSummary(c.Id, c.Number, c.ChequeNumber, c.Direction, c.State, c.Date, c.DueDate, c.Value,
                c.State == ChequeState.Settled || c.State == ChequeState.Collected
                    || c.State == ChequeState.SettledByEndorsement || c.State == ChequeState.SettledByDiscounting
                    ? c.Value : c.CollectedValue,
                c.AccountId))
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
                costCenter1Id: request.CostCenterId, branchId: request.BranchId, bankId: request.BankId,
                number: await cheques.Query().Where(c => c.ChequeTypeId == type.Id).NextNumberAsync(c => c.Number, ct));
            await cheques.AddAsync(cheque, ct);
            await distributions.SetAsync(cheque.Id, request.Distributions, DistributionFields, ct);
            // حفظ ضمن الـ transaction نفسها، لأن توليد القيد يقرأ النسب من القاعدة
            await unitOfWork.SaveChangesAsync(ct);

            var generator = await CreateGeneratorAsync(cheque, type, [], ct);
            var entry = generator.Issue(cheque, type, await ledger.NextNumberAsync(cheque.BranchId, ct));
            return await SaveAsync(cheque, type, entry, ct);
        }, ct);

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
