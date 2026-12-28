namespace AlMamoun.Kernel.Enums;

/// <summary>لماذا لا يظهر الحساب في القوائم المالية.</summary>
public enum UnclassifiedReason
{
    NoFinalAccount = 0,
    /// <summary>حسابه الختامي لا يمثل قائمة.</summary>
    FinalAccountHasNoStatement = 1,
    /// <summary>لم يُحدد سطره في القائمة.</summary>
    NoLine = 2,
    /// <summary>سطره من قائمة غير التي يمثلها حسابه الختامي.</summary>
    LineOfAnotherStatement = 3
}
