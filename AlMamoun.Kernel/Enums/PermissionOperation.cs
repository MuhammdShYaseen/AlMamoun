namespace AlMamoun.Kernel.Enums;

/// <summary>
/// العملية. الأرقام من القاعدة الأصلية (ui000.PermType). في الفواتير: 1 استعراض غير المرحّل، و2 و3 تعديل المرحّل وحذفه،
/// ولمقابلاتها أرقام مستقلة. المصدر: fnGetUserSec ودوال fnGetUserBillSec_*.
/// </summary>
public enum PermissionOperation
{
    Enter = 0,
    Browse = 1,
    Modify = 2,
    Delete = 3,
    Post = 4,
    GenerateEntry = 5,
    PostEntry = 6,
    ChangePrice = 7,
    ReadPrice = 8,
    BrowsePosted = 9,
    ModifyUnposted = 10,
    DeleteUnposted = 11
}
