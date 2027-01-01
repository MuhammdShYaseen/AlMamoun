namespace AlMamoun.Domain.Messaging;

/// <summary>سطر في سجل الرسائل. الجدول: UserMessagesLog000</summary>
public class MessageLog : AggregateRoot
{
    public Guid UserId { get; private set; }  // UserGuid
    public MessageAction Action { get; private set; }
    public DateTime ActionTime { get; private set; } = DateTime.Now;
    /// <summary>نسخة المتلقي لا الرسالة المرسلة. فارغ في إفراغ المحذوفات والسجل.</summary>
    public Guid MessageId { get; private set; }  // MessageGuid
    public string Notes { get; private set; } = string.Empty;

    private MessageLog() { }

    public MessageLog(Guid userId, MessageAction action, Guid messageId = default, string notes = "")
    {
        UserId = NotEmpty(userId);
        Action = action;
        MessageId = messageId;
        Notes = Limit(notes, Notes, 250);
    }
}
