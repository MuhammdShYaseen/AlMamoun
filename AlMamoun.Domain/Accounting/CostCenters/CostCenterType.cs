namespace AlMamoun.Domain.Accounting.CostCenters;

/// <summary>نوع مركز الكلفة.</summary>
public enum CostCenterType
{
    Normal = 0,
    /// <summary>تجميعي: فروعه في جدول CostItem000</summary>
    Composite = 1,
    /// <summary>توزيعي</summary>
    Distributive = 2
}
