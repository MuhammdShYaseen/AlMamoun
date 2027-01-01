namespace AlMamoun.Kernel.Enums;

/// <summary>صاحب الحسابات الخاصة بنمط فاتورة.</summary>
public enum MaterialAccountsOwner
{
    Material = 1,
    MaterialGroup = 2,
    /// <summary>حسابات المستخدم نفسه. المصدر: prcBill_genEntry.</summary>
    User = 3,
    /// <summary>أسطر يحسبها البرنامج الأصلي لنفسه عند دخول المستخدم، فلا تُقرأ. المصدر: prcUser_BuildBillAccounts.</summary>
    Computed = 5
}
