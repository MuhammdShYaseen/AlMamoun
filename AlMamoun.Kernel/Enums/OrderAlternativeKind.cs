namespace AlMamoun.Kernel.Enums;

/// <summary>في أي موافقة ينوب البديل. المصدر: prcOrderGetAlternativeUsers.</summary>
public enum OrderAlternativeKind
{
    /// <summary>موافقة مستخدم من الموافقين على النمط</summary>
    Approver = 0,
    /// <summary>موافقة مدير المبيعات</summary>
    SalesManager = 1,
    /// <summary>موافقة مدير المشتريات</summary>
    PurchaseManager = 2
}
