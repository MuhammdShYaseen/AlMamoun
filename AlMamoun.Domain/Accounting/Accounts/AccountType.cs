namespace AlMamoun.Domain.Accounting.Accounts;

/// <summary>نوع الحساب.</summary>
public enum AccountType
{
    /// <summary>عادي</summary>
    Normal = 1,
    /// <summary>ختامي (المتاجرة، الأرباح والخسائر، الميزانية)</summary>
    Final = 2,
    /// <summary>تجميعي</summary>
    Composite = 4,
    /// <summary>توزيعي</summary>
    Distributive = 8
}
