namespace AlMamoun.Kernel.Enums;

/// <summary>حالة الطلبية كلها. حالات كمياتها في OrderState.</summary>
public enum OrderStatus
{
    Active = 0,
    /// <summary>أنهاها المستخدم.</summary>
    Finished = 1,
    /// <summary>انتهت وحدها حين وصلت كمياتها إلى الحالة الأخيرة. المصدر: AutoFinishAchievedOrders.</summary>
    Completed = 2,
    Cancelled = 3
}
