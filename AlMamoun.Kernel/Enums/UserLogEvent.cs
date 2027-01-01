namespace AlMamoun.Kernel.Enums;

/// <summary>ماذا حدث. الثلاثة الأولى بأرقام القاعدة الأصلية (lg000.OperationType)، والباقي يُستنتج من الشاشة. المصدر: prcCopyBills.</summary>
public enum UserLogEvent
{
    Add = 1,
    Delete = 2,
    Modify = 3,
    Login = 101,
    Logout = 102,
    PasswordChange = 103,
    /// <summary>بدء التسجيل. في القاعدة 2 مع شاشة السجل.</summary>
    LogStart = 201,
    /// <summary>إيقاف التسجيل. في القاعدة 3 مع شاشة السجل.</summary>
    LogStop = 202,
    /// <summary>إفراغ السجل. في القاعدة 4 مع شاشة السجل.</summary>
    LogClear = 203
}
