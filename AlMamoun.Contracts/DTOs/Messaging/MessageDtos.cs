namespace AlMamoun.Contracts.DTOs.Messaging;

public sealed record MessageUser(Guid Id, string Name);

public sealed record MessageSendRequest
{
    public IReadOnlyList<Guid> ReceiverIds { get; init; } = [];
    public string Subject { get; init; } = "";
    public string Body { get; init; } = "";
    public MessageKind Kind { get; init; } = MessageKind.Message;
    public MessagePriority Priority { get; init; } = MessagePriority.Normal;
    /// <summary>علامة ملوّنة للمرسل، من 1 إلى 16، والأولى تعني بلا علامة.</summary>
    public int Flag { get; init; } = 1;
}

public sealed record MessageReplyRequest
{
    /// <summary>إلى المرسل وكل من وصلتهم الرسالة، لا إلى المرسل وحده.</summary>
    public bool ToAll { get; init; }
    /// <summary>دونه يأتي من الرسالة الأصلية.</summary>
    public string? Subject { get; init; }
    public string Body { get; init; } = "";
    public MessageKind Kind { get; init; } = MessageKind.Message;
    public MessagePriority Priority { get; init; } = MessagePriority.Normal;
}

public sealed record MessageForwardRequest
{
    public IReadOnlyList<Guid> ReceiverIds { get; init; } = [];
    /// <summary>دونه يأتي من الرسالة الأصلية.</summary>
    public string? Subject { get; init; }
    /// <summary>يُكتب قبل النص الأصلي.</summary>
    public string? Body { get; init; }
}

/// <summary>ما لا يُرسل يبقى كما هو.</summary>
public sealed record MessageUpdateRequest
{
    public bool? IsRead { get; init; }
    public int? Flag { get; init; }
    /// <summary>للمهام وحدها.</summary>
    public bool? IsCompleted { get; init; }
}

/// <param name="Id">نسخة المتلقي، وبها تُجرى العمليات عليها.</param>
/// <param name="SenderFlag">علامة المرسل، وFlag علامة المتلقي.</param>
/// <param name="DeletedAt">للرسائل التي في المحذوفات.</param>
public sealed record MessageRow(
    Guid Id, Guid SenderId, string SenderName, string Subject, DateTime SentAt, MessageKind Kind, MessagePriority Priority, int SenderFlag, int Flag,
    bool IsRead, bool IsReplied, bool IsForwarded, bool IsCompleted, DateTime? DeletedAt);

public sealed record MessageDetails(
    MessageRow Message, string Body, IReadOnlyList<MessageUser> Receivers, DateTime? RepliedAt, DateTime? ForwardedAt, DateTime? CompletedAt);

public sealed record MessageReceiver(Guid UserId, string Name, bool IsRead, bool IsReplied, bool IsForwarded, bool IsCompleted, DateTime? CompletedAt);

/// <param name="Receivers">من أفرغها من محذوفاته لا يظهر.</param>
public sealed record SentMessageRow(
    Guid Id, string Subject, string Body, DateTime SentAt, MessageKind Kind, MessagePriority Priority, int Flag, IReadOnlyList<MessageReceiver> Receivers);

/// <summary>ما يظهر في الوارد وترتيبه. القائمة التي لا تُرسل أو الفارغة تعني الكل.</summary>
public sealed record MessageViewSettings
{
    public Guid? SenderId { get; init; }
    /// <summary>ما أُرسل خلال هذا العدد من الأيام.</summary>
    public int? Days { get; init; }
    public IReadOnlyList<MessageKindChoice>? Kinds { get; init; }
    public IReadOnlyList<MessagePriority>? Priorities { get; init; }
    public IReadOnlyList<int>? Flags { get; init; }
    public IReadOnlyList<int>? SenderFlags { get; init; }
    public IReadOnlyList<MessageResponse>? Responses { get; init; }
    public bool? IsRead { get; init; }
    public MessageSort SortBy { get; init; } = MessageSort.SendTime;
    public bool Descending { get; init; } = true;
}

/// <summary>رسالة من الصيغة القديمة، للقراءة وحدها. Priority وType بأرقام القاعدة من 0 إلى 2.</summary>
public sealed record OldMessageRow(Guid Id, Guid SenderId, string SenderName, string Title, string Body, DateTime SentAt, int Priority, int Type, bool IsRead);

public sealed record MessageLogFilter
{
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    /// <summary>دونه يرى المدير الكل، وغيره نفسه.</summary>
    public Guid? UserId { get; init; }
    public string? Subject { get; init; }
    public IReadOnlyList<MessageAction>? Actions { get; init; }
}

public sealed record MessageLogRow(Guid Id, DateTime Time, Guid UserId, string UserName, MessageAction Action, string ActionName, string Subject, string Notes);

/// <summary>ما يُفرَّغ من السجل. المدة مطلوبة.</summary>
public sealed record MessageLogClearRequest
{
    public required DateTime From { get; init; }
    public required DateTime To { get; init; }
    public Guid? UserId { get; init; }
}

/// <summary>رسالة في محذوفات مستخدم.</summary>
public sealed record MessageDeletionRow(string Subject, Guid UserId, string UserName, DateTime DeletedAt);
