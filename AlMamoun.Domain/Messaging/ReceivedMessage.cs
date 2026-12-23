namespace AlMamoun.Domain.Messaging;

/// <summary>رسالة مستلمة. الجدول: ReceivedUserMessage000</summary>
public class ReceivedMessage : AggregateRoot
{
    public Guid ParentId { get; private set; }  // ParentGuid
    public Guid ReceiverId { get; private set; }  // ReceiverGuid
    public int Flag { get; private set; }
    public bool IsReplied { get; private set; }
    public bool State { get; private set; }
    public DateTime ReplyTime { get; private set; } = NoDate;
    public bool IsForwarded { get; private set; }
    public DateTime ForwardTime { get; private set; } = NoDate;
    public bool IsDeleted { get; private set; }
    public DateTime DeleteTime { get; private set; } = NoDate;
    public bool IsCompleted { get; private set; }
    public DateTime CompletionTime { get; private set; } = NoDate;

    private ReceivedMessage() { }

    public ReceivedMessage(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? receiverId = null, int? flag = null, bool? isReplied = null, bool? state = null,
        DateTime? replyTime = null, bool? isForwarded = null, DateTime? forwardTime = null, bool? isDeleted = null,
        DateTime? deleteTime = null, bool? isCompleted = null, DateTime? completionTime = null)
    {
        ReceiverId = receiverId ?? ReceiverId;
        Flag = flag ?? Flag;
        IsReplied = isReplied ?? IsReplied;
        State = state ?? State;
        ReplyTime = replyTime ?? ReplyTime;
        IsForwarded = isForwarded ?? IsForwarded;
        ForwardTime = forwardTime ?? ForwardTime;
        IsDeleted = isDeleted ?? IsDeleted;
        DeleteTime = deleteTime ?? DeleteTime;
        IsCompleted = isCompleted ?? IsCompleted;
        CompletionTime = completionTime ?? CompletionTime;
    }
}
