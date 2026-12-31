using AlMamoun.Application.Accounts;
using AlMamoun.Application.Allotments;
using AlMamoun.Application.Bills;
using AlMamoun.Application.Branches;
using AlMamoun.Application.Budgets;
using AlMamoun.Application.Cheques;
using AlMamoun.Application.Closing;
using AlMamoun.Application.CostCenters;
using AlMamoun.Application.Costing;
using AlMamoun.Application.Currencies;
using AlMamoun.Application.Customers;
using AlMamoun.Application.Files;
using AlMamoun.Application.JournalEntries;
using AlMamoun.Application.Maintenance;
using AlMamoun.Application.Materials;
using AlMamoun.Application.Offers;
using AlMamoun.Application.Orders;
using AlMamoun.Application.Payments;
using AlMamoun.Application.Pictures;
using AlMamoun.Application.Reports;
using AlMamoun.Application.Security;
using AlMamoun.Application.Settings;
using AlMamoun.Application.Stores;
using AlMamoun.Application.Vouchers;
using AlMamoun.Application.Years;
using Microsoft.Extensions.DependencyInjection;

namespace AlMamoun.Application;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// يسجل خدمات التطبيق. يلزم معها AddInfrastructure، وتسجيل ICurrentUser في طبقة الـ API.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // ── البطاقات ──────────────────────────────────────────────────────────
        services.AddScoped<IAccountService>(p => p.GetRequiredService<AccountService>());
        services.AddScoped<IFinancialStatementService, FinancialStatementService>();
        services.AddScoped<ICostCenterService, CostCenterService>();
        services.AddScoped<IBudgetPeriodService, BudgetPeriodService>();
        services.AddScoped<IAccountBudgetService, AccountBudgetService>();
        services.AddScoped<ICurrencyService>(p => p.GetRequiredService<CurrencyService>());
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IMaterialService, MaterialService>();
        services.AddScoped<IMaterialGroupService, MaterialGroupService>();
        services.AddScoped<IMaterialPriceService, MaterialPriceService>();
        services.AddScoped<IMaterialCodeService, MaterialCodeService>();
        services.AddScoped<IMaterialTargetService, MaterialTargetService>();
        services.AddScoped<IAlternativeMaterialService, AlternativeMaterialService>();
        services.AddScoped<IStoreService, StoreService>();
        services.AddScoped<IBankService, BankService>();
        services.AddScoped<IBranchService, BranchService>();
        services.AddScoped<IDepartmentService, DepartmentService>();
        services.AddScoped<IChequePortfolioService, ChequePortfolioService>();
        services.AddScoped<IPictureService, PictureService>();
        services.AddScoped<ISavedConditionService, SavedConditionService>();
        services.AddScoped<ICustomFieldService, CustomFieldService>();

        // ── الأنماط ───────────────────────────────────────────────────────────
        services.AddScoped<IBillTypeService>(p => p.GetRequiredService<BillTypeService>());
        services.AddScoped<IStoreTransferTypeService, StoreTransferTypeService>();
        services.AddScoped<IAssemblyBillTypeService, AssemblyBillTypeService>();
        services.AddScoped<IOrderTypeService, OrderTypeService>();
        services.AddScoped<IOrderStateService, OrderStateService>();
        services.AddScoped<IOrderDocumentService, OrderDocumentService>();
        services.AddScoped<IVoucherTypeService, VoucherTypeService>();
        services.AddScoped<IChequeTypeService, ChequeTypeService>();
        services.AddScoped<ITypeGroupService, TypeGroupService>();

        // ── الحركات ───────────────────────────────────────────────────────────
        services.AddScoped<IJournalEntryService>(p => p.GetRequiredService<JournalEntryService>());
        services.AddScoped<IVoucherService>(p => p.GetRequiredService<VoucherService>());
        services.AddScoped<IClosingService, ClosingService>();
        services.AddScoped<INewYearService, NewYearService>();
        services.AddScoped<ILinkedFileService, LinkedFileService>();
        services.AddScoped<IFileGroupService, FileGroupService>();
        services.AddScoped<IContraTypeService, ContraTypeService>();
        services.AddScoped<IAllotmentService, AllotmentService>();
        services.AddScoped<IDebtSettlementService>(p => p.GetRequiredService<DebtSettlementService>());
        services.AddScoped<IAccountReconciliationService, AccountReconciliationService>();
        services.AddScoped<IDebtAgeService, DebtAgeService>();
        services.AddScoped<IPaymentTermService, PaymentTermService>();
        services.AddScoped<IDueBillService, DueBillService>();
        services.AddScoped<IBillService>(p => p.GetRequiredService<BillService>());
        services.AddScoped<IDiscountTypeService>(p => p.GetRequiredService<DiscountTypeService>());
        services.AddScoped<IDiscountCardService, DiscountCardService>();
        services.AddScoped<ILoyaltyService, LoyaltyService>();
        services.AddScoped<ILetterOfCreditService, LetterOfCreditService>();
        services.AddScoped<ISpecialOfferService, SpecialOfferService>();
        services.AddScoped<IOfferContractService, OfferContractService>();
        services.AddScoped<IBillCopyService>(p => p.GetRequiredService<BillCopyService>());
        services.AddScoped<IAssemblyBillService, AssemblyBillService>();
        services.AddScoped<IOrderService>(p => p.GetRequiredService<OrderService>());
        services.AddScoped<IPurchasePlanService, PurchasePlanService>();
        services.AddScoped<ISupplierEvaluationService, SupplierEvaluationService>();
        services.AddScoped<IMaterialEvaluationService, MaterialEvaluationService>();
        services.AddScoped<IOrderMovementService, OrderMovementService>();
        services.AddScoped<IOrderApprovalService, OrderApprovalService>();
        services.AddScoped<IOrderPaymentService, OrderPaymentService>();
        services.AddScoped<IOrderScheduleService, OrderScheduleService>();
        services.AddScoped<IOrderAlternativeUserService, OrderAlternativeUserService>();
        services.AddScoped<IStoreTransferService>(p => p.GetRequiredService<StoreTransferService>());
        services.AddScoped<IStockCountService, StockCountService>();
        services.AddScoped<IPackingListService, PackingListService>();
        services.AddScoped<ISerialNumberService, SerialNumberService>();
        services.AddScoped<IExpiryDateService, ExpiryDateService>();
        services.AddScoped<IInventoryCostService, InventoryCostService>();
        services.AddScoped<IPeriodAverageService, PeriodAverageService>();
        services.AddScoped<IMaterialRecostService, MaterialRecostService>();
        services.AddScoped<IChequeService>(p => p.GetRequiredService<ChequeService>());
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<ILedgerReportService>(p => p.GetRequiredService<LedgerReportService>());
        services.AddScoped<IAccountReportService, AccountReportService>();
        services.AddScoped<IStatementReportService, StatementReportService>();
        services.AddScoped<IFinalAccountReportService, FinalAccountReportService>();
        services.AddScoped<IStockReportService, StockReportService>();
        services.AddScoped<IMaterialMoveReportService, MaterialMoveReportService>();
        services.AddScoped<IMaterialListReportService, MaterialListReportService>();
        services.AddScoped<ISalesReportService, SalesReportService>();
        services.AddScoped<IBillReportService, BillReportService>();
        services.AddScoped<ICustomerReportService, CustomerReportService>();
        services.AddScoped<IChequeReportService, ChequeReportService>();
        services.AddScoped<IOrderReportService, OrderReportService>();
        services.AddScoped<IOrderMaterialReportService, OrderMaterialReportService>();
        services.AddScoped<IEntryReportService, EntryReportService>();
        services.AddScoped<IExchangeDifferenceService, ExchangeDifferenceService>();
        services.AddScoped<IRateMismatchService, RateMismatchService>();
        services.AddScoped<IBudgetReportService, BudgetReportService>();
        services.AddScoped<IReportCheckService, ReportCheckService>();
        services.AddScoped<IStockAccountCheckService, StockAccountCheckService>();
        services.AddScoped<ICustomerStatementService, CustomerStatementService>();
        services.AddScoped<IAccountRoundingService, AccountRoundingService>();
        services.AddScoped<IMaterialAgeService, MaterialAgeService>();
        services.AddScoped<IMaintenanceService, MaintenanceService>();
        services.AddScoped<UserCards>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<UserAccess>();
        services.AddScoped<IPermissionService, PermissionService>();
        services.AddScoped<IFavoriteAccountService, FavoriteAccountService>();
        services.AddScoped<IMaintenanceLogService, MaintenanceLogService>();
        services.AddScoped<StockRebuilder>();
        services.AddScoped<CardUsage>();
        services.AddScoped<ICardMaintenanceService, CardMaintenanceService>();
        services.AddScoped<IRegenerationService, RegenerationService>();
        services.AddScoped<ICardMovementService, CardMovementService>();
        services.AddScoped<IOptionService, OptionService>();

        // ── تخصيص الواجهة ─────────────────────────────────────────────────────
        services.AddScoped<IReportLayoutService, ReportLayoutService>();
        services.AddScoped<ICustomReportService, CustomReportService>();
        services.AddScoped<IAnalyticalReportService, AnalyticalReportService>();
        services.AddScoped<IDesktopService, DesktopService>();
        services.AddScoped<IShortcutService, ShortcutService>();

        // ── أدوات مشتركة بين الخدمات ──────────────────────────────────────────
        // الخدمات الأخرى تستعمل من هذه الخدمات دوال داخلية ليست في الواجهة
        services.AddScoped<AccountService>();
        services.AddScoped<CurrencyService>();
        services.AddScoped<BillService>();
        services.AddScoped<ChequeService>();
        services.AddScoped<LedgerReportService>();
        services.AddScoped<ReportCustomers>();
        services.AddScoped<OrderLines>();
        services.AddScoped<EntryKeyCards>();
        services.AddScoped<ReportChecks>();
        services.AddScoped<BillCopyService>();
        services.AddScoped<StoreTransferService>();
        services.AddScoped<BillTypeService>();
        services.AddScoped<DiscountTypeService>();
        services.AddScoped<Ledger>();
        services.AddScoped<BudgetGuard>();
        services.AddScoped<DocumentLock>();
        services.AddScoped<YearCarryover>();
        services.AddScoped<YearOpening>();
        services.AddScoped<YearReplacement>();
        services.AddScoped<JournalEntryService>();
        services.AddScoped<VoucherService>();
        services.AddScoped<DebtSettlementService>();
        services.AddScoped<DebtLinks>();
        services.AddScoped<BillTerms>();
        services.AddScoped<BillDebts>();
        services.AddScoped<JournalEntrySelector>();
        services.AddScoped<DocumentDistributions>();
        services.AddScoped<CardScope>();
        services.AddScoped<MainCards>();
        services.AddScoped<BranchAccess>();
        services.AddScoped<BranchCards>();
        services.AddScoped<BillStock>();
        services.AddScoped<BillOffers>();
        services.AddScoped<BillLoyalty>();
        services.AddScoped<BillLetterCosts>();
        services.AddScoped<OrderService>();
        services.AddScoped<OrderTracker>();
        services.AddScoped<OrderApprovals>();
        services.AddScoped<OrderDues>();
        services.AddScoped<OrderBills>();
        services.AddScoped<OrderRecords>();
        services.AddScoped<OfferScope>();
        services.AddScoped<OfferProposer>();
        services.AddScoped<EntryLines>();
        services.AddScoped<ReportLines>();
        services.AddScoped<AccountTrees>();
        services.AddScoped<GoodsValue>();
        services.AddScoped<StockLines>();
        services.AddScoped<StockNames>();
        services.AddScoped<StockPrices>();
        services.AddScoped<StockOnHand>();
        services.AddScoped<StockMovements>();
        services.AddScoped<ConditionFilter>();
        services.AddScoped<CustomFieldEditor>();
        services.AddScoped<MaterialSelector>();
        services.AddScoped<MaterialParts>();
        services.AddScoped<MaterialAccountsEditor>();
        return services;
    }
}
