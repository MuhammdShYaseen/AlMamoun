namespace AlMamoun.Kernel.Enums;

/// <summary>ما يُستورد من ملف نصي.</summary>
public enum ImportKind
{
    Customers,
    Accounts,
    Materials,
    Bills
}

/// <summary>ما فعله الاستيراد بالسطر.</summary>
public enum ImportAction
{
    Add,
    Modify,
    /// <summary>تجاوزه حسب قواعد الاستيراد، والسبب في الملاحظة.</summary>
    Ignore,
    /// <summary>فيه قيمة لا تُقبل، أو رفض البرنامج حفظه.</summary>
    Failed
}

/// <summary>من أين تأتي حسابات الزبائن المستوردين.</summary>
public enum CustomerImportAccounts
{
    /// <summary>رمز الحساب في الملف، ورمز حسابه الرئيسي جزء منه.</summary>
    CodeInFile,
    /// <summary>الحساب الرئيسي في الملف، ويُنشأ إن لم يوجد.</summary>
    ParentInFile,
    /// <summary>حسابات جديدة تحت حساب رئيسي واحد.</summary>
    UnderParent
}
