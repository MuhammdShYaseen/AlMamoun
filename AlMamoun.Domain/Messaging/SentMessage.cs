namespace AlMamoun.Domain.Messaging;

/// <summary>رسالة مرسلة. الجدول: SentUserMessage000</summary>
public class SentMessage : AggregateRoot
{
    public Guid SenderId { get; private set; }  // SenderGuid
    public string Subject { get; private set; } = string.Empty;
    public string Body { get; private set; } = string.Empty;
    public DateTime SendTime { get; private set; } = DateTime.Now;
    public int Priority { get; private set; } = 1;
    public bool Status { get; private set; }
    public int ContentType { get; private set; } = 1;
    public int Flag { get; private set; }

    private SentMessage() { }

    public SentMessage(Guid senderId)
    {
        SenderId = NotEmpty(senderId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? subject = null, string? body = null, DateTime? sendTime = null, int? priority = null,
        bool? status = null, int? contentType = null, int? flag = null)
    {
        Subject = Limit(subject, Subject, 500);
        Body = Limit(body, Body, 4000);
        SendTime = sendTime ?? SendTime;
        Priority = priority ?? Priority;
        Status = status ?? Status;
        ContentType = contentType ?? ContentType;
        Flag = flag ?? Flag;
    }
}
