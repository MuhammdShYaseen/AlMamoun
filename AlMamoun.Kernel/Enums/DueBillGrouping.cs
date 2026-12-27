namespace AlMamoun.Kernel.Enums;

/// <summary>على ماذا تُجمع الفواتير المستحقة. المصدر: repMaturityBill.</summary>
public enum DueBillGrouping
{
    Customer = 1,
    BillDate = 2,
    DueDate = 3,
    CostCenter = 4,
    /// <summary>المندوب</summary>
    Vendor = 5,
    /// <summary>البائع</summary>
    Salesman = 6
}
