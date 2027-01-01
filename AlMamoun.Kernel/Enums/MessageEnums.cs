namespace AlMamoun.Kernel.Enums;

/// <summary>نوع الرسالة (SentUserMessage000.ContentType). ما زاد على 2 مهمة تُنجز. رسائل الطلبيات من النوع 2. المصدر: prcGetReceivedMessages.</summary>
public enum MessageKind
{
    Message = 1,
    Notice = 2,
    Task = 3
}

/// <summary>أهمية الرسالة. الأرقام من القاعدة الأصلية، ورسائل الطلبيات فيها 3، والترتيب من الأدنى إلى الأعلى مستنتج.</summary>
public enum MessagePriority
{
    Low = 1,
    Normal = 2,
    High = 3
}

/// <summary>النوع كما يُختار في إعداد العرض: المهمة المنجزة غير المفتوحة. الرقم موضعه في القناع FilterByType.</summary>
public enum MessageKindChoice
{
    Message = 1,
    Notice = 2,
    CompletedTask = 3,
    OpenTask = 4
}

/// <summary>ما فعله المتلقي بالرسالة. الرقم موضعه في القناع FilterByAction.</summary>
public enum MessageResponse
{
    None = 0,
    Replied = 1,
    Forwarded = 2
}

public enum MessageSort
{
    SendTime,
    Subject,
    Sender,
    Priority,
    Kind,
    ReadStatus
}

/// <summary>
/// العمليات في سجل الرسائل (UserMessagesLog000.Action). الأرقام 0 و 5 و 7 من prcGetMessagesLogDetails، والباقي مستنتج.
/// </summary>
public enum MessageAction
{
    Send = 0,
    Reply = 1,
    Forward = 2,
    Delete = 3,
    Restore = 4,
    EmptyDeleted = 5,
    Complete = 6,
    ClearLog = 7
}
