namespace AlMamoun.Kernel.Enums;

/// <summary>بطاقات يمكن حذف ما لا يُستعمل منها دفعة واحدة. المصدر: prcDelZeroCards.</summary>
public enum UnusedCardKind
{
    /// <summary>الزبون مع حسابه.</summary>
    Customer = 1,
    Account = 2,
    /// <summary>البضاعة والأصول.</summary>
    Material = 3,
    Service = 4
}
