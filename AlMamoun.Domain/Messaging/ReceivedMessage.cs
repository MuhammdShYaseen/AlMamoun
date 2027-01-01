namespace AlMamoun.Domain.Messaging;

/// <summary>نسخة متلقٍّ واحد من رسالة. الجدول: ReceivedUserMessage000</summary>
public class ReceivedMessage : AggregateRoot
{
    public Guid ParentId { get; private set; }  // ParentGuid
    public Guid ReceiverId { get; private set; }  // ReceiverGuid
    public int Flag { get; private set; }
    public bool IsReplied { get; private set; }
    public bool IsRead { get; private set; }  // State
    public DateTime ReplyTime { get; private set; } = NoDate;
    public bool IsForwarded { get; private set; }
    public DateTime ForwardTime { get; private set; } = NoDate;
    public bool IsDeleted { get; private set; }
    public DateTime DeleteTime { get; private set; } = NoDate;
    public bool IsCompleted { get; private set; }
    public DateTime CompletionTime { get; private set; } = NoDate;

    private ReceivedMessage() { }

    public ReceivedMessage(SentMessage message, Guid receiverId)
    {
        ParentId = message.Id;
        ReceiverId = NotEmpty(receiverId);
        Flag = SentMessage.FirstFlag;
    }

    public void MarkRead(bool isRead) => IsRead = isRead;

    public void SetFlag(int flag) => Flag = SentMessage.ValidFlag(flag);

    public void MarkReplied(DateTime time) => (IsRead, IsReplied, ReplyTime) = (true, true, time);

    public void MarkForwarded(DateTime time) => (IsRead, IsForwarded, ForwardTime) = (true, true, time);

    /// <summary>إلى المحذوفات. يعيد false إذا كانت فيها.</summary>
    public bool Delete(DateTime time)
    {
        if (IsDeleted)
            return false;
        (IsDeleted, DeleteTime) = (true, time);
        return true;
    }

    public bool Restore()
    {
        if (!IsDeleted)
            return false;
        (IsDeleted, DeleteTime) = (false, NoDate);
        return true;
    }

    /// <summary>إنجاز المهمة أو إعادة فتحها. يعيد true إذا أُنجزت الآن.</summary>
    public bool Complete(SentMessage message, bool isCompleted, DateTime time)
    {
        Ensure(message.IsTask, "MessageNotTask", Messages.MessageNotTask);
        if (IsCompleted == isCompleted)
            return false;
        (IsCompleted, CompletionTime) = (isCompleted, isCompleted ? time : NoDate);
        return isCompleted;
    }
}
