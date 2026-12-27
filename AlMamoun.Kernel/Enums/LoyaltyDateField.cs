namespace AlMamoun.Kernel.Enums;

/// <summary>التاريخ الذي تُفلتر به قائمة زبائن النقاط.</summary>
public enum LoyaltyDateField
{
    /// <summary>أي من التاريخين.</summary>
    Any = 0,
    /// <summary>استلام الاستمارة، وهو نفسه تاريخ الانتساب.</summary>
    FormReceipt = 1,
    /// <summary>تقديم الاستمارة.</summary>
    FormSubmit = 2
}
