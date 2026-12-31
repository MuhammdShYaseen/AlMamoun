namespace AlMamoun.Kernel.Enums;

/// <summary>ما تُعطى عليه الصلاحية. الأرقام من القاعدة الأصلية (ui000.ReportId) فلا تتغير. المصدر: دوال fnGetUser*Sec.</summary>
public enum PermissionSubject
{
    MaterialBalance = 0x11,
    AccountBalance = 0x12,
    MaterialLastPrice = 0x1A,
    AveragePrice = 0x1C,
    /// <summary>ترحيل قيد إلى حساب قبل تاريخ مطابقته. المصدر: trg_ce000_CheckConstraints.</summary>
    ChangeReconciled = 0x1024,
    /// <summary>تعديل أو حذف ما وُضعت عليه علامة مراجعة. المصدر: trg_en000_delete و trg_ch000_useFlag.</summary>
    ChangeReviewed = 0x1025,
    Bill = 0x10010000,
    JournalEntry = 0x10014000,
    Cheque = 0x10015000,
    Voucher = 0x10016000,
    Account = 0x10017000,
    Customer = 0x10018000,
    Material = 0x10019000,
    MaterialGroup = 0x1001A000,
    CostCenter = 0x1001B000,
    Store = 0x1001D000,
    Branch = 0x1001F000,
    AssemblyBill = 0x1002E000,
    Manufacturing = 0x20002040,
    MaterialCostCard = 0x20005C70,
    ModifyApprovedOrder = 0x20016F90,
    DeleteApprovedOrder = 0x20016F91
}
