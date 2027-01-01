using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Cheques;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Cheques;

namespace AlMamoun.Application.Cheques;

/// <summary>أنماط الأوراق المالية.</summary>
public sealed class ChequeTypeService(
    IRepository<ChequeType> types,
    IRepository<Cheque> cheques,
    IRepository<Account> accounts,
    IRepository<CostCenter> costCenters,
    IRepository<Bank> banks,
    CardAccess cards,
    IUsageChecker usage,
    IUnitOfWork unitOfWork) : IChequeTypeService
{
    public async Task<IReadOnlyList<ChequeTypeResponse>> GetAllAsync(CancellationToken ct = default) =>
        await (await cards.InBranchesAsync(types.Query(), ct)).AsNoTracking().OrderBy(t => t.SortNumber)
            .Select(t => new ChequeTypeResponse(t.Id, t.Name, t.LatinName, t.IsReceivable, t.IsPayable, t.CanCollect,
                t.CanEndorse, t.CanDiscount, t.AutoPost))
            .ToListAsync(ct);

    public async Task<ChequeTypeDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var t = await types.GetRequiredAsync(id, ct);
        return new ChequeTypeDetails
        {
            Id = t.Id,
            Name = t.Name, LatinName = t.LatinName, Abbreviation = t.Abbreviation,
            LatinAbbreviation = t.LatinAbbreviation, SortNumber = t.SortNumber, NoteGroup = t.NoteGroup,
            NoteType = t.NoteType, MenuName = t.MenuName, MenuLatinName = t.MenuLatinName, IsActive = t.IsActiveState,
            IsReceivable = t.IsReceivable, IsPayable = t.IsPayable, CanSettle = t.CanReceiveOrPay,
            CanCollect = t.CanCollect, CanEndorse = t.CanEndorse, CanDiscount = t.CanDiscount,
            CanReturn = t.CanReturn, CanFinish = t.CanFinish, CarriesToNextYear = t.IsTransfer,
            GeneratesEntries = !t.NoEntry, AutoEntry = t.AutoEntry, AutoPost = t.AutoPost,
            GenerateEntryOnDelivery = t.GenerateEntryOnDelivery,
            GeneratesSettlementEntry = t.CanGenerateReceiveOrPayEntry,
            GeneratesCollectionEntry = t.CanGenerateCollectionEntry,
            GeneratesEndorsementEntry = t.CanGenerateEndorsementEntry,
            GeneratesDiscountEntry = t.CanGenerateDiscountEntry, GeneratesReturnEntry = t.CanGenerateReturnEntry,
            ManualEntry = t.ManualGenerateEntry, ManualSettleEntry = t.ManualReceiveOrPay,
            ManualCollectionEntry = t.ManualCollect, ManualEndorsementEntry = t.ManualEndorse,
            ManualDiscountEntry = t.ManualDiscount,
            ReceivableAccountId = t.DefaultReceiveAccountId, PayableAccountId = t.DefaultPayAccountId,
            CashAccountId = t.DefaultReceiveOrPayAccountId, CollectionAccountId = t.DefaultCollectionAccountId,
            EndorsementAccountId = t.DefaultEndorseAccountId,
            UnderDiscountAccountId = t.DefaultUnderDiscountAccountId, DiscountAccountId = t.DefaultDiscountAccountId,
            CommissionAccountId = t.DefaultCommissionAccountId, ChargeAccountId = t.DefaultChargeAccountId,
            ExchangeRatesAccountId = t.ExchangeRatesAccountId,
            CostCenterId = t.CostCenterId, PortfolioCostCenterId = t.DefaultCostCenterId, BankId = t.BankId,
            CollectionRatio = t.DefaultCollectionRatio,
            ForceCostCenter = t.ForceCostCenter, ForceBank = t.ForceDestinationBank,
            ForceDefaultAccounts = t.ForceDefaultAccounts,
            AutoGenerateNote = t.AutoGenerateNote, AutoGenerateContraNote = t.AutoGenerateContraNote,
            RepeatsNotes = t.RepeatedPhrase, PrintAfterAdd = t.AutoPrintAfterAdd,
            PrintAfterCollect = t.AutoPrintAfterCollect
        };
    }

    public Task<Guid> CreateAsync(ChequeTypeRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = new ChequeType(request.Name ?? "");
            type.Update(sortNumber: await types.Query().NextNumberAsync(t => t.SortNumber, ct), autoPost: true);
            type.SetOperations(autoEntry: true, isReceivable: true, isPayable: true, canReceiveOrPay: true, canReturn: true);
            await ApplyAsync(type, request with { GeneratesEntries = request.GeneratesEntries ?? true }, ct);
            await cards.PlaceAsync(type, ct);
            await types.AddAsync(type, ct);
            return type.Id;
        }, ct);

    public Task UpdateAsync(Guid id, ChequeTypeRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = await types.GetRequiredAsync(id, ct);
            await ApplyAsync(type, request, ct);
            type.EnsureDirections(
                hasPaidCheques: await cheques.Query().AnyAsync(c => c.ChequeTypeId == id && c.Direction == ChequeDirection.Paid, ct),
                hasReceivedCheques: await cheques.Query().AnyAsync(c => c.ChequeTypeId == id && c.Direction == ChequeDirection.Received, ct));
            return true;
        }, ct);

    // المصدر: prcNoteTemplate_delete و trg_nt000_CheckConstraints
    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = await types.GetRequiredAsync(id, ct);
            type.EnsureCanDelete(await usage.IsUsedAsync<ChequeType>(id, ct));
            types.Remove(type);
            return true;
        }, ct);

    private async Task ApplyAsync(ChequeType type, ChequeTypeRequest r, CancellationToken ct)
    {
        await accounts.EnsureUsableAsDefaultAsync(ct,
            r.ReceivableAccountId, r.PayableAccountId, r.CashAccountId, r.CollectionAccountId, r.EndorsementAccountId,
            r.UnderDiscountAccountId, r.DiscountAccountId, r.CommissionAccountId, r.ChargeAccountId,
            r.ExchangeRatesAccountId);
        await costCenters.LoadRequiredAsync(
            new[] { r.CostCenterId, r.PortfolioCostCenterId }.OfType<Guid>().Where(id => id != Guid.Empty), ct);
        if (r.BankId is { } bankId && bankId != Guid.Empty)
            await banks.GetRequiredAsync(bankId, ct);

        var entries = r.GeneratesEntries;
        type.Update(
            name: r.Name, latinName: r.LatinName, abbreviation: r.Abbreviation,
            latinAbbreviation: r.LatinAbbreviation, sortNumber: r.SortNumber, noteGroup: r.NoteGroup,
            noteType: r.NoteType, menuName: r.MenuName, menuLatinName: r.MenuLatinName, isActiveState: r.IsActive,
            autoPost: r.AutoPost, exchangeRatesAccountId: r.ExchangeRatesAccountId, costCenterId: r.CostCenterId,
            bankId: r.BankId, forceCostCenter: r.ForceCostCenter, forceDestinationBank: r.ForceBank,
            forceDefaultAccounts: r.ForceDefaultAccounts, autoGenerateNote: r.AutoGenerateNote,
            autoGenerateContraNote: r.AutoGenerateContraNote, repeatedPhrase: r.RepeatsNotes,
            autoPrintAfterAdd: r.PrintAfterAdd, autoPrintAfterCollect: r.PrintAfterCollect);
        type.SetOperations(
            isReceivable: r.IsReceivable, isPayable: r.IsPayable, canReceiveOrPay: r.CanSettle,
            canCollect: r.CanCollect, canEndorse: r.CanEndorse, canDiscount: r.CanDiscount, canReturn: r.CanReturn,
            canFinish: r.CanFinish, isTransfer: r.CarriesToNextYear, noEntry: !entries, autoEntry: r.AutoEntry,
            generateEntryOnDelivery: r.GenerateEntryOnDelivery,
            canGenerateReceiveOrPayEntry: r.GeneratesSettlementEntry ?? entries,
            canGenerateCollectionEntry: r.GeneratesCollectionEntry ?? entries,
            canGenerateEndorsementEntry: r.GeneratesEndorsementEntry ?? entries,
            canGenerateDiscountEntry: r.GeneratesDiscountEntry ?? entries,
            canGenerateReturnEntry: r.GeneratesReturnEntry ?? entries, manualGenerateEntry: r.ManualEntry,
            manualReceiveOrPay: r.ManualSettleEntry, manualCollect: r.ManualCollectionEntry,
            manualEndorse: r.ManualEndorsementEntry, manualDiscount: r.ManualDiscountEntry);
        type.SetDefaults(
            defaultReceiveAccountId: r.ReceivableAccountId, defaultPayAccountId: r.PayableAccountId,
            defaultReceiveOrPayAccountId: r.CashAccountId, defaultCollectionAccountId: r.CollectionAccountId,
            defaultEndorseAccountId: r.EndorsementAccountId, defaultUnderDiscountAccountId: r.UnderDiscountAccountId,
            defaultDiscountAccountId: r.DiscountAccountId, defaultCommissionAccountId: r.CommissionAccountId,
            defaultChargeAccountId: r.ChargeAccountId, defaultCostCenterId: r.PortfolioCostCenterId,
            defaultCollectionRatio: r.CollectionRatio);
    }
}
