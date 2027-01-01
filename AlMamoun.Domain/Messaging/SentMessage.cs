namespace AlMamoun.Domain.Messaging;

/// <summary>رسالة كما كتبها مرسلها، ولكل متلقٍّ نسخة في <see cref="ReceivedMessage"/>. الجدول: SentUserMessage000</summary>
public class SentMessage : AggregateRoot
{
    /// <summary>العلامات من 1، والصفر يخفي الرسالة في إعداد العرض الأصلي، فلا يُكتب.</summary>
    public const int FirstFlag = 1;
    public const int LastFlag = 16;
    public const int SubjectLength = 500;

    public Guid SenderUserId { get; private set; }  // SenderGuid
    public string Subject { get; private set; } = string.Empty;
    public string Body { get; private set; } = string.Empty;
    public DateTime SendTime { get; private set; } = DateTime.Now;
    public MessagePriority Priority { get; private set; } = MessagePriority.Low;
    public bool Status { get; private set; }  // معناه غير معروف، فيبقى كما جاء
    public MessageKind ContentType { get; private set; } = MessageKind.Message;
    public int Flag { get; private set; }

    private SentMessage() { }

    public SentMessage(Guid senderUserId, string subject, string body, MessageKind kind, MessagePriority priority, int flag = FirstFlag)
    {
        Ensure(Enum.IsDefined(kind) && Enum.IsDefined(priority), "MessageKind", Messages.MessageKindInvalid);
        SenderUserId = NotEmpty(senderUserId);
        Subject = NotBlank(subject, Subject, SubjectLength).Trim();
        Body = Limit(body, Body, 4000);
        ContentType = kind;
        Priority = priority;
        SetFlag(flag);
    }

    public bool IsTask => ContentType >= MessageKind.Task;

    public void SetFlag(int flag) => Flag = ValidFlag(flag);

    internal static int ValidFlag(int flag)
    {
        Ensure(flag is >= FirstFlag and <= LastFlag, "MessageFlag", Messages.MessageFlagInvalid, FirstFlag, LastFlag);
        return flag;
    }
}
