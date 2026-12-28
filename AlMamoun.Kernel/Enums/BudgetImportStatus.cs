namespace AlMamoun.Kernel.Enums;

/// <summary>ما حدث لسطر من ملف استيراد الموازنات.</summary>
public enum BudgetImportStatus
{
    Added = 0,
    Updated = 1,
    /// <summary>للحساب موازنة بالمركز والفترة والفرع نفسها، ولم يُطلب تحديث الموجود.</summary>
    AlreadyExists = 2,
    UnknownAccount = 3,
    UnknownCostCenter = 4,
    UnknownPeriod = 5,
    UnknownBranch = 6,
    /// <summary>المبلغ سالب، أو تساوى المدين والدائن.</summary>
    InvalidAmount = 7,
    /// <summary>الحساب أو المركز أو الفرع من نوع لا توضع عليه موازنة.</summary>
    CardNotAllowed = 8
}
