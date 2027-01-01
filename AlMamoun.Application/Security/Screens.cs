using static AlMamoun.Kernel.Enums.PermissionOperation;

namespace AlMamoun.Application.Security;

/// <summary>
/// الشاشات التي لا يُعرف رقم صلاحيتها في القاعدة الأصلية، وعمليات كل منها: مسموحة أو ممنوعة.
/// ما لا استعراض له مفتوح للقراءة لكل من سجّل الدخول، لأنه يلزم لإدخال المستندات. والبيانات داخل الشاشة تتبع صلاحياتها كالعادة.
/// </summary>
internal static class Screens
{
    private static readonly PermissionOperation[] View = [Browse];
    private static readonly PermissionOperation[] Setup = [Enter, Modify, PermissionOperation.Delete];
    private static readonly PermissionOperation[] Full = [Enter, Browse, Modify, PermissionOperation.Delete];

    public static readonly IReadOnlyDictionary<PermissionSubject, PermissionOperation[]> All = new Dictionary<PermissionSubject, PermissionOperation[]>
    {
        [PermissionSubject.Currencies] = Setup,
        [PermissionSubject.Banks] = Setup,
        [PermissionSubject.Departments] = Setup,
        [PermissionSubject.AlternativeMaterials] = Setup,
        [PermissionSubject.MaterialCodes] = Setup,
        [PermissionSubject.MaterialTargets] = [Modify],
        [PermissionSubject.MaterialPriceHistory] = [Enter, PermissionOperation.Delete],
        [PermissionSubject.DiscountCards] = Setup,
        [PermissionSubject.SpecialOffers] = Setup,
        [PermissionSubject.DocumentTypes] = Setup,
        [PermissionSubject.BranchCards] = Setup,
        [PermissionSubject.CustomFields] = Setup,
        [PermissionSubject.SavedConditions] = Setup,
        [PermissionSubject.CustomReports] = Setup,
        [PermissionSubject.Pictures] = Setup,
        [PermissionSubject.Settings] = [Browse, Modify, PermissionOperation.Delete],
        [PermissionSubject.PaymentTerms] = Full,
        [PermissionSubject.DebtSettlements] = Full,
        [PermissionSubject.AccountReconciliations] = Full,
        [PermissionSubject.Allotments] = Full,
        [PermissionSubject.Budgets] = Full,
        [PermissionSubject.StockCounts] = Full,
        [PermissionSubject.PackingLists] = Full,
        [PermissionSubject.SerialNumbers] = [Browse, Modify],
        [PermissionSubject.LoyaltyCustomers] = Full,
        [PermissionSubject.PurchasePlans] = Full,
        [PermissionSubject.Evaluations] = Full,
        [PermissionSubject.OrderUsers] = Setup,
        [PermissionSubject.CostPrices] = [Browse, Modify],
        [PermissionSubject.Closing] = [Browse, Enter],
        [PermissionSubject.NewYear] = [Enter, Modify],
        [PermissionSubject.LinkedFiles] = Full,
        [PermissionSubject.ImportCustomers] = [Enter],
        [PermissionSubject.ImportAccounts] = [Enter],
        [PermissionSubject.ImportMaterials] = [Enter],
        [PermissionSubject.ImportBills] = [Enter],
        [PermissionSubject.DataExchange] = View,
        [PermissionSubject.XmlExport] = [Enter],
        [PermissionSubject.XmlImport] = [Enter],
        [PermissionSubject.LabelDesigns] = Setup,
        [PermissionSubject.LabelPrinting] = View,
        [PermissionSubject.PrintStyles] = [Browse, Modify, PermissionOperation.Delete],
        [PermissionSubject.BillLayouts] = Setup,
        [PermissionSubject.Backups] = Full,
        [PermissionSubject.Maintenance] = [Browse, Modify, PermissionOperation.Delete],
        [PermissionSubject.ReviewMarks] = [Modify],
        [PermissionSubject.AccountReports] = View,
        [PermissionSubject.FinancialReports] = Full,
        [PermissionSubject.StockReports] = View,
        [PermissionSubject.SalesReports] = View,
        [PermissionSubject.CustomerReports] = View,
        [PermissionSubject.ChequeReports] = View,
        [PermissionSubject.OrderReports] = View,
        [PermissionSubject.UserLog] = [Browse, PermissionOperation.Delete],
        [PermissionSubject.OwnLog] = View
    };
}
