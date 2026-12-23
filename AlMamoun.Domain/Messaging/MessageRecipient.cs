namespace AlMamoun.Domain.Messaging;

/// <summary>متلقي رسالة قديمة. الجدول: MsgDetail000</summary>
public class MessageRecipient : AggregateRoot
{
    public Guid MsgId { get; private set; }  // MsgGUID
    public Guid ReceiverId { get; private set; }  // ReciverGUID
    public int ReadStatus { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(Guid? msgId = null, Guid? receiverId = null, int? readStatus = null)
    {
        MsgId = msgId ?? MsgId;
        ReceiverId = receiverId ?? ReceiverId;
        ReadStatus = readStatus ?? ReadStatus;
    }
}
