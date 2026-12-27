namespace AlMamoun.Kernel.Enums;

/// <summary>ما يُطبَّق عليه الشرط المحفوظ.</summary>
public enum SavedConditionKind
{
    Material = 17,
    Customer = 23,
    /// <summary>فواتير، والشرط على كل قلم منها</summary>
    Bill = 40,
    /// <summary>طلبيات، والشرط على كل قلم منها</summary>
    Order = 60,
    Voucher = 70
}
