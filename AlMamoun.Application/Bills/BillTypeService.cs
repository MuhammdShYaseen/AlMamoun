using AlMamoun.Application.Security;
using AlMamoun.Application.JournalEntries;
using AlMamoun.Application.Payments;
using AlMamoun.Application.Settings;
using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Accounting.Currencies;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Billing.Discounts;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Domain.Settings.CustomFields;
using AlMamoun.Domain.Settings.Customization;
using AlMamoun.Domain.Printing;

namespace AlMamoun.Application.Bills;

/// <summary>أنماط الفواتير: مبيعات، مشتريات، مرتجعات...</summary>
public sealed class BillTypeService(
    IRepository<BillType> types,
    IRepository<BillTypeSalesTax> salesTaxes,
    IRepository<BillTypeMaturityAlert> maturityAlerts,
    IRepository<MaterialAccounts> materialAccounts,
    IRepository<UserDiscountLimit> discountLimits,
    IRepository<BillTypeCustomField> billTypeFields,
    IRepository<BillTypeReportOrder> reportOrders,
    IRepository<SalesReturnTypeLink> returnLinks,
    IRepository<BillPrintOption> printOptions,
    IRepository<Account> accounts,
    IRepository<Store> stores,
    IRepository<CostCenter> costCenters,
    IRepository<Currency> currencies,
    DocumentDistributions distributions,
    CustomFieldEditor customFields,
    BillTerms billTerms,
    BranchAccess branches,
    CardAccess cards,
    IUsageChecker usage,
    IUnitOfWork unitOfWork) : IBillTypeService
{
    private static readonly DistributionField[] DistributionFields = [DistributionField.BillTypeMaterialAccount];

    public async Task<IReadOnlyList<BillTypeResponse>> GetAllAsync(CancellationToken ct = default) =>
        await (await cards.InBranchesAsync(types.Query(), ct)).AsNoTracking().OrderBy(t => t.Group).ThenBy(t => t.SortNumber)
            .Select(t => new BillTypeResponse(t.Id, t.Name, t.LatinName, t.Abbreviation, t.Group, t.Kind, t.SortNumber, t.MenuName,
                t.MenuLatinName, t.Color1, t.Color2, t.IsInput, t.VatSystem, t.DefaultStoreId, t.DefaultBillAccountId, t.DefaultCashAccountId,
                t.ContinuousInventory, t.AutoPost, t.AutoEntry, t.AutoEntryPost, t.NoPost, t.NoEntry))
            .ToListAsync(ct);

    public async Task<BillTypeDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var t = await types.GetRequiredAsync(id, ct);
        return new BillTypeDetails
        {
            Id = t.Id, Group = t.Group, Kind = t.Kind, IsInput = t.IsInput,
            Name = t.Name, LatinName = t.LatinName, Abbreviation = t.Abbreviation, LatinAbbreviation = t.LatinAbbreviation,
            SortNumber = t.SortNumber, PostingPriority = t.SortFlag, MenuName = t.MenuName, MenuLatinName = t.MenuLatinName,
            Color1 = t.Color1, Color2 = t.Color2, StoreId = t.DefaultStoreId, CostCenterId = t.DefaultCostCenterId,
            CurrencyId = t.DefaultCurrencyId, BranchId = t.DefaultBranchId, DefaultPrice = t.DefaultPrice, CostPrice = t.DefaultCostPrice,
            BonusPrice = t.DefaultBonusPrice, MaterialAccountId = t.DefaultBillAccountId, CashAccountId = t.DefaultCashAccountId,
            DiscountAccountId = t.DefaultDiscountAccountId, ExtraAccountId = t.DefaultExtraAccountId,
            VatAccountId = t.DefaultVatAccountId, CostAccountId = t.DefaultCostAccountId, StockAccountId = t.DefaultStockAccountId,
            BonusAccountId = t.DefaultBonusAccountId, BonusContraAccountId = t.DefaultBonusContraAccountId,
            AffectsCostPrice = t.AffectsCostPrice, AffectsLastPrice = t.AffectsLastPrice,
            AffectsCustomerPrice = t.AffectsCustomerPrice, AffectsProfit = t.AffectsProfit,
            DiscountAffectsCost = t.DiscountAffectsCost, ExtraAffectsCost = t.ExtraAffectsCost, VatAffectsCost = t.VatAffectsCost,
            DiscountAffectsProfit = t.DiscountAffectsProfit, ExtraAffectsProfit = t.ExtraAffectsProfit,
            VatAffectsProfit = t.VatAffectsProfit, ConsideredGiftsOfSales = t.ConsideredGiftsOfSales, VatSystem = t.VatSystem,
            TaxBeforeDiscount = t.TaxBeforeDiscount, TaxBeforeExtra = t.TaxBeforeExtra,
            IncludeTaxDifferenceOnSales = t.IncludeTaxDifferenceOnSales, UseSalesTax = t.UseSalesTax,
            ApplySalesTaxOnGifts = t.IsApplyTaxOnGifts, AutoPost = t.AutoPost, AutoEntry = t.AutoEntry,
            AutoEntryPost = t.AutoEntryPost, NoPost = t.NoPost, NoEntry = t.NoEntry, ShortEntry = t.ShortEntry,
            ItemNotesOnCustomerLine = t.GenerateContraAccount, ExtraToCash = t.ExtraToCash,
            ContinuousInventory = t.ContinuousInventory, CostToItems = t.CostToItems, CostToCustomer = t.CostToCustomer,
            RequiresCostCenter = t.ForceCost, HasPaymentTerms = t.PayTerms, RequiresPaymentMethod = t.ForcePayType,
            RequiresDate = t.ForceDate, RequiresCustomer = t.IsDetermineCustomer, IsCashBill = t.CashBill,
            HasFixedDefaults = t.FixedDefaultValues, NoExpiredDate = t.NoExpiredDate, UsesStopDate = t.IsStopDate,
            StopDate = t.StopDate, StopDaysCount = t.StopDaysCount,
            PurchaseMaxLimit = t.PurchaseMaxLimit, TotalDiscountIgnoresItemDiscounts = t.TotalDiscountRegardlessItemDiscount,
            TotalExtraIgnoresItemExtras = t.TotalExtraRegardlessItemExtra, RepeatsNotes = t.RepeatedPhrase,
            ShowsItemsCount = t.ShowItemsCount, IsBarcodeBill = t.BarCodeBill, IsPosBill = t.IsPosBill,
            PrintsReceipt = t.PrintReceipt, HidesCostCenter = t.NoCostField, HidesClass = t.NoStatField,
            HidesVendor = t.NoVendorField, HidesSalesman = t.NoSalesmanField,
            Columns = t.GetColumns(),
            SalesTaxes = await salesTaxes.Query().AsNoTracking().Where(x => x.BillTypeId == id).OrderBy(x => x.Number)
                .Select(x => new BillTypeSalesTaxItem
                {
                    Name = x.Name, IsPercent = x.IsPercent, Value = x.Value, AccountId = x.AccountId, IsWithheld = x.IsWithheld
                }).ToListAsync(ct),
            Distributions = await distributions.GetAsync(id, DistributionFields, ct),
            CustomFieldIds = await customFields.GetSelectedAsync(CustomFieldTarget.Bill, id, ct),
            ReturnTypeId = await returnLinks.Query().Where(l => l.SalesTypeId == id).OrderBy(l => l.Number).Select(l => l.ReturnTypeId).FirstOrDefaultAsync(ct)
        };
    }

    public Task<Guid> CreateAsync(BillTypeRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = new BillType(request.Name ?? "");
            type.UseDefaultsOf(request.Kind);
            type.Update(sortNumber: await types.Query().Where(t => t.Group == type.Group).NextNumberAsync(t => t.SortNumber, ct));
            await ApplyAsync(type, request, ct);
            await cards.PlaceAsync(type, ct);
            await types.AddAsync(type, ct);
            return type.Id;
        }, ct);

    public Task UpdateAsync(Guid id, BillTypeRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await ApplyAsync(await types.GetRequiredAsync(id, ct), request, ct);
            return true;
        }, ct);

    // المصدر: trg_bt000_CheckConstraints و trg_bt000_delete
    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await RemoveAsync(await types.GetRequiredAsync(id, ct), ct);
            return true;
        }, ct);

    /// <param name="ignored">بطاقات تُحذف مع النمط، فلا يمنع وجودها حذفه.</param>
    internal async Task EnsureCanDeleteAsync(BillType type, CancellationToken ct, params Type[] ignored) =>
        type.EnsureCanDelete(await usage.IsUsedAsync<BillType>(type.Id, ct,
        [
            typeof(BillTypeSalesTax), typeof(BillTypeMaturityAlert), typeof(MaterialAccounts), typeof(UserDiscountLimit),
            typeof(CustomFieldSelection), typeof(BillTypeCustomField), typeof(BillTypeReportOrder), typeof(SalesReturnTypeLink),
            typeof(BillPrintOption),
            .. ignored
        ]));

    internal async Task RemoveAsync(BillType type, CancellationToken ct, params Type[] ignored)
    {
        await EnsureCanDeleteAsync(type, ct, ignored);
        var id = type.Id;
        await distributions.DeleteAsync(id, ct);
        salesTaxes.RemoveRange(await salesTaxes.Query().Where(t => t.BillTypeId == id).ToListAsync(ct));
        maturityAlerts.RemoveRange(await maturityAlerts.Query().Where(a => a.BillTypeId == id).ToListAsync(ct));
        materialAccounts.RemoveRange(await materialAccounts.Query().Where(a => a.BillTypeId == id).ToListAsync(ct));
        discountLimits.RemoveRange(await discountLimits.Query().Where(l => l.BillTypeId == id).ToListAsync(ct));
        billTypeFields.RemoveRange(await billTypeFields.Query().Where(f => f.BillTypeId == id).ToListAsync(ct));
        returnLinks.RemoveRange(await returnLinks.Query().Where(l => l.SalesTypeId == id || l.ReturnTypeId == id).ToListAsync(ct));
        printOptions.RemoveRange(await printOptions.Query().Where(o => o.BillTypeId == id).ToListAsync(ct));
        await customFields.DeleteSelectionsAsync(id, ct);
        await billTerms.RemoveAsync(PaymentTermOwner.BillType, id, ct);
        await RemoveFromReportOrdersAsync(id, ct);
        types.Remove(type);
    }

    /// <summary>يحذف النمط من ترتيب التقارير، ويقدّم الأنماط التي بعده في الترتيب نفسه.</summary>
    private async Task RemoveFromReportOrdersAsync(Guid id, CancellationToken ct)
    {
        foreach (var removed in await reportOrders.Query().Where(o => o.BillTypeId == id).ToListAsync(ct))
        {
            var next = await reportOrders.Query().Where(o =>
                o.ReportName == removed.ReportName && o.Category == removed.Category && o.Position > removed.Position).ToListAsync(ct);
            next.ForEach(o => o.MoveTo(o.Position - 1));
            reportOrders.Remove(removed);
        }
    }

    internal async Task ApplyAsync(BillType type, BillTypeRequest r, CancellationToken ct)
    {
        await EnsureCardsUsableAsync(r, ct);
        if (type.IsSystem && r.SortNumber is { } number && number != type.SortNumber)
            throw new DomainException("BillTypeSystem", Messages.BillTypeSystemNumber, type.Name);

        type.Update(name: r.Name, latinName: r.LatinName, abbreviation: r.Abbreviation, latinAbbreviation: r.LatinAbbreviation,
            sortNumber: r.SortNumber, sortFlag: r.PostingPriority, menuName: r.MenuName, menuLatinName: r.MenuLatinName,
            color1: r.Color1, color2: r.Color2, forceCost: r.RequiresCostCenter, payTerms: r.HasPaymentTerms,
            forcePayType: r.RequiresPaymentMethod, forceDate: r.RequiresDate, isDetermineCustomer: r.RequiresCustomer,
            cashBill: r.IsCashBill, fixedDefaultValues: r.HasFixedDefaults, noExpiredDate: r.NoExpiredDate,
            isStopDate: r.UsesStopDate, stopDate: r.StopDate, stopDaysCount: r.StopDaysCount,
            purchaseMaxLimit: r.PurchaseMaxLimit, repeatedPhrase: r.RepeatsNotes, showItemsCount: r.ShowsItemsCount,
            barCodeBill: r.IsBarcodeBill, isPosBill: r.IsPosBill, printReceipt: r.PrintsReceipt);
        type.SetDefaults(defaultStoreId: r.StoreId, defaultCostCenterId: r.CostCenterId, defaultCurrencyId: r.CurrencyId,
            defaultBranchId: r.BranchId,
            defaultPrice: r.DefaultPrice, defaultCostPrice: r.CostPrice, defaultBonusPrice: r.BonusPrice,
            defaultBillAccountId: r.MaterialAccountId, defaultCashAccountId: r.CashAccountId,
            defaultDiscountAccountId: r.DiscountAccountId, defaultExtraAccountId: r.ExtraAccountId,
            defaultVatAccountId: r.VatAccountId, defaultCostAccountId: r.CostAccountId, defaultStockAccountId: r.StockAccountId,
            defaultBonusAccountId: r.BonusAccountId, defaultBonusContraAccountId: r.BonusContraAccountId);
        type.SetEffects(affectsCostPrice: r.AffectsCostPrice, affectsLastPrice: r.AffectsLastPrice,
            affectsCustomerPrice: r.AffectsCustomerPrice, affectsProfit: r.AffectsProfit, discountAffectsCost: r.DiscountAffectsCost,
            extraAffectsCost: r.ExtraAffectsCost, vatAffectsCost: r.VatAffectsCost, discountAffectsProfit: r.DiscountAffectsProfit,
            extraAffectsProfit: r.ExtraAffectsProfit, vatAffectsProfit: r.VatAffectsProfit,
            consideredGiftsOfSales: r.ConsideredGiftsOfSales, vatSystem: r.VatSystem, taxBeforeDiscount: r.TaxBeforeDiscount,
            taxBeforeExtra: r.TaxBeforeExtra, includeTaxDifferenceOnSales: r.IncludeTaxDifferenceOnSales, useSalesTax: r.UseSalesTax,
            isApplyTaxOnGifts: r.ApplySalesTaxOnGifts, continuousInventory: r.ContinuousInventory, costToItems: r.CostToItems,
            costToCustomer: r.CostToCustomer, totalDiscountRegardlessItemDiscount: r.TotalDiscountIgnoresItemDiscounts,
            totalExtraRegardlessItemExtra: r.TotalExtraIgnoresItemExtras);
        type.SetPosting(autoPost: r.AutoPost, autoEntry: r.AutoEntry, autoEntryPost: r.AutoEntryPost, noPost: r.NoPost,
            noEntry: r.NoEntry, shortEntry: r.ShortEntry, generateContraAccount: r.ItemNotesOnCustomerLine, extraToCash: r.ExtraToCash);
        type.SetFields(noCostField: r.HidesCostCenter, noStatField: r.HidesClass, noVendorField: r.HidesVendor,
            noSalesmanField: r.HidesSalesman);
        if (r.Columns is not null)
            type.SetColumns(r.Columns);

        await SetSalesTaxesAsync(type, r.SalesTaxes, ct);
        await distributions.SetAsync(type.Id, r.Distributions, DistributionFields, ct);
        await SyncMaturityAlertAsync(type, ct);
        await SetReturnTypeAsync(type, r.ReturnTypeId, ct);
        await customFields.SetSelectedAsync(CustomFieldTarget.Bill, type.Id, r.CustomFieldIds, ct);
    }

    private async Task EnsureCardsUsableAsync(BillTypeRequest r, CancellationToken ct)
    {
        await accounts.EnsureUsableAsDefaultAsync(ct,
        [
            r.MaterialAccountId, r.CashAccountId, r.DiscountAccountId, r.ExtraAccountId, r.VatAccountId, r.CostAccountId,
            r.StockAccountId, r.BonusAccountId, r.BonusContraAccountId, .. r.SalesTaxes?.Select(t => (Guid?)t.AccountId) ?? []
        ]);

        if (r.StoreId is { } storeId && storeId != Guid.Empty)
            (await stores.GetRequiredAsync(storeId, ct)).EnsureHoldsMaterials();
        if (r.CostCenterId is { } costCenterId && costCenterId != Guid.Empty)
            await costCenters.GetRequiredAsync(costCenterId, ct);
        if (r.CurrencyId is { } currencyId && currencyId != Guid.Empty)
            await currencies.GetRequiredAsync(currencyId, ct);
        await branches.EnsureUsableAsync(r.BranchId, ct);
    }

    /// <param name="requested">null تُبقي الضرائب الحالية.</param>
    private async Task SetSalesTaxesAsync(BillType type, IReadOnlyList<BillTypeSalesTaxItem>? requested, CancellationToken ct)
    {
        if (requested is null)
            return;
        salesTaxes.RemoveRange(await salesTaxes.Query().Where(t => t.BillTypeId == type.Id).ToListAsync(ct));
        await salesTaxes.AddRangeAsync(requested.Select((t, i) =>
            new BillTypeSalesTax(type.Id, i + 1, t.Name, t.IsPercent, t.Value, t.AccountId, t.IsWithheld)), ct);
    }

    /// <param name="returnTypeId">null يُبقي الربط الحالي، و Guid.Empty يلغيه.</param>
    private async Task SetReturnTypeAsync(BillType type, Guid? returnTypeId, CancellationToken ct)
    {
        if (returnTypeId is not { } id)
            return;
        var links = await returnLinks.Query().Where(l => l.SalesTypeId == type.Id).OrderBy(l => l.Number).ToListAsync(ct);
        returnLinks.RemoveRange(links.Skip(id == Guid.Empty ? 0 : 1));
        if (id == Guid.Empty)
            return;
        var returnType = await types.GetRequiredAsync(id, ct);
        if (links.Count > 0)
            links[0].ChangeReturnType(type, returnType);
        else
            await returnLinks.AddAsync(new SalesReturnTypeLink(type, returnType, await returnLinks.Query().NextNumberAsync(l => l.Number, ct)), ct);
    }

    /// <summary>أنماط الطلبيات والأنماط ذات شروط الدفع لها سطر في تنبيهات الاستحقاق. المصدر: trg_bt000_MaturityBills.</summary>
    private async Task SyncMaturityAlertAsync(BillType type, CancellationToken ct)
    {
        var alert = await maturityAlerts.Query().FirstOrDefaultAsync(a => a.BillTypeId == type.Id, ct);
        if (!type.PayTerms && !type.IsOrder)
        {
            if (alert is not null)
                maturityAlerts.Remove(alert);
            return;
        }
        if (alert is null)
            await maturityAlerts.AddAsync(alert = new BillTypeMaturityAlert(type.Id), ct);
        alert.Update(billTypeName: type.Name, type: (int)type.Group);
    }
}
