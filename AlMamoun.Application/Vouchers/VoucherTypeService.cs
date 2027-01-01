using AlMamoun.Application.Security;
using AlMamoun.Application.Settings;
using AlMamoun.Contracts.DTOs.Vouchers;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.Currencies;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Settings.CustomFields;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Vouchers;

/// <summary>أنماط السندات: قبض، دفع، يومية...</summary>
public sealed class VoucherTypeService(
    IRepository<JournalEntryType> types,
    IRepository<Option> options,
    IRepository<Account> accounts,
    IRepository<Currency> currencies,
    BranchAccess branches,
    CustomFieldEditor customFields,
    CardAccess cards,
    IUsageChecker usage,
    IUnitOfWork unitOfWork) : IVoucherTypeService
{
    public async Task<IReadOnlyList<VoucherTypeResponse>> GetAllAsync(CancellationToken ct = default) =>
        await (await cards.InBranchesAsync(types.Query(), ct)).AsNoTracking().OrderBy(t => t.SortNumber)
            .Select(t => new VoucherTypeResponse(t.Id, t.Name, t.LatinName, t.Abbreviation, t.SortNumber, t.DefaultAccountId,
                t.Detailed, t.AutoPost, t.ForceCostCenter, t.IsUsingAddedValue))
            .ToListAsync(ct);

    public async Task<VoucherTypeDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var t = await types.GetRequiredAsync(id, ct);
        return new VoucherTypeDetails
        {
            Id = t.Id,
            Name = t.Name, LatinName = t.LatinName, Abbreviation = t.Abbreviation, LatinAbbreviation = t.LatinAbbreviation,
            SortNumber = t.SortNumber, EntryGroup = t.EntryGroup, EntryType = t.EntryType, DebitTerm = t.DbTerm,
            CreditTerm = t.CrTerm, MenuName = t.MenuName, MenuLatinName = t.MenuLatinName, Color1 = t.Color1, Color2 = t.Color2,
            DefaultAccountId = t.DefaultAccountId, DefaultCurrencyId = t.DefaultCurrencyId, DefaultBranchId = t.DefaultBranchId,
            Detailed = t.Detailed, AutoPost = t.AutoPost, AcceptCostAccount = t.AcceptCostAccount,
            ForceCostCenter = t.ForceCostCenter, CostForBothAccounts = t.CostForBothAccount, UsesVat = t.IsUsingAddedValue,
            ShowDiscountGrid = t.ShowDiscountGrid, RepeatsNotes = t.RepeatedPhrase, FixedAccount = t.FixedAccount,
            FixedCurrency = t.FixedCurrency, FixedNumber = t.FixedNumber, FixedBranch = t.FixedBranch, FixedDate = t.FixedDate,
            UsesStopDate = t.IsStopDate, StopDate = t.StopDate,
            Columns = t.GetColumns(),
            CustomFieldIds = await customFields.GetSelectedAsync(CustomFieldTarget.Voucher, id, ct)
        };
    }

    public Task<Guid> CreateAsync(VoucherTypeRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = new JournalEntryType(request.Name ?? "");
            type.Update(sortNumber: await types.Query().NextNumberAsync(t => t.SortNumber, ct),
                acceptCostAccount: true, detailed: true, autoPost: true);
            type.SetColumns([EntryColumn.AccountName, EntryColumn.Debit, EntryColumn.Credit, EntryColumn.Notes]);
            await ApplyAsync(type, request, ct);
            await cards.PlaceAsync(type, ct);
            await types.AddAsync(type, ct);
            return type.Id;
        }, ct);

    public Task UpdateAsync(Guid id, VoucherTypeRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await ApplyAsync(await types.GetRequiredAsync(id, ct), request, ct);
            return true;
        }, ct);

    // المصدر: trg_et000_useFlag و prcEntryTemplate_delete
    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = await types.GetRequiredAsync(id, ct);
            type.EnsureCanDelete(await usage.IsUsedAsync<JournalEntryType>(id, ct, typeof(CustomFieldSelection))
                || await options.GetGuidAsync(OptionNames.OpeningVoucherType, ct) == id);
            await customFields.DeleteSelectionsAsync(id, ct);
            types.Remove(type);
            return true;
        }, ct);

    private async Task ApplyAsync(JournalEntryType type, VoucherTypeRequest r, CancellationToken ct)
    {
        if (r.DefaultAccountId is { } accountId && accountId != Guid.Empty)
            (await accounts.GetRequiredAsync(accountId, ct)).EnsureUsableAsDefault();
        if (r.DefaultCurrencyId is { } currencyId && currencyId != Guid.Empty)
            await currencies.GetRequiredAsync(currencyId, ct);
        await branches.EnsureUsableAsync(r.DefaultBranchId, ct);

        type.Update(name: r.Name, latinName: r.LatinName, abbreviation: r.Abbreviation, latinAbbreviation: r.LatinAbbreviation,
            sortNumber: r.SortNumber, entryGroup: r.EntryGroup, entryType: r.EntryType, dbTerm: r.DebitTerm, crTerm: r.CreditTerm,
            menuName: r.MenuName, menuLatinName: r.MenuLatinName, color1: r.Color1, color2: r.Color2,
            defaultAccountId: r.DefaultAccountId, defaultCurrencyId: r.DefaultCurrencyId, defaultBranchId: r.DefaultBranchId,
            detailed: r.Detailed, autoPost: r.AutoPost, acceptCostAccount: r.AcceptCostAccount, forceCostCenter: r.ForceCostCenter,
            costForBothAccount: r.CostForBothAccounts, isUsingAddedValue: r.UsesVat, showDiscountGrid: r.ShowDiscountGrid,
            repeatedPhrase: r.RepeatsNotes, fixedAccount: r.FixedAccount, fixedCurrency: r.FixedCurrency, fixedNumber: r.FixedNumber,
            fixedBranch: r.FixedBranch, fixedDate: r.FixedDate, isStopDate: r.UsesStopDate, stopDate: r.StopDate);
        if (r.Columns is not null)
            type.SetColumns(r.Columns);
        await customFields.SetSelectedAsync(CustomFieldTarget.Voucher, type.Id, r.CustomFieldIds, ct);
    }
}
