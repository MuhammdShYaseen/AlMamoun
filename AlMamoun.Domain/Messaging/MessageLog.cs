namespace AlMamoun.Domain.Messaging;

/// <summary>سجل حركة الرسائل. الجدول: UserMessagesLog000</summary>
public class MessageLog : AggregateRoot
{
    public Guid UserId { get; private set; }  // UserGuid
    public int Action { get; private set; }
    public DateTime ActionTime { get; private set; } = DateTime.Now;
    public Guid MessageId { get; private set; }  // MessageGuid
    public string Notes { get; private set; } = string.Empty;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? userId = null, int? action = null, DateTime? actionTime = null, Guid? messageId = null,
        string? notes = null)
    {
        UserId = userId ?? UserId;
        Action = action ?? Action;
        ActionTime = actionTime ?? ActionTime;
        MessageId = messageId ?? MessageId;
        Notes = Limit(notes, Notes, 250);
    }
}
