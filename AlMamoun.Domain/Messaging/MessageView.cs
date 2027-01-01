namespace AlMamoun.Domain.Messaging;

/// <summary>
/// ما يختار المستخدم أن يراه في الوارد وترتيبه. الجدول: UserMessagesProfile000.
/// كل قناع فيه بت لكل قيمة، والصفر في الأهمية والعلامتين يعني الكل. المصدر: prcGetReceivedMessages و fnDoBitwise.
/// </summary>
public class MessageView : AggregateRoot
{
    public const int All = 65535;
    /// <summary>عدد أيام يعني بلا حد.</summary>
    public const int NoLimit = 36500;

    public Guid UserId { get; private set; }  // UserGuid
    public Guid SenderUserId { get; private set; }  // FilterBySender
    public int Days { get; private set; } = NoLimit;  // FilterMessagesSentFrom
    public int Flags { get; private set; } = All;  // FilterByRecieverFlag
    public int SenderFlags { get; private set; } = All;  // FilterBySenderFlag
    public int Kinds { get; private set; } = All;  // FilterByType
    public int Priorities { get; private set; } = All;  // FilterByPriority
    public int ReadStates { get; private set; } = All;  // FilterByStatus
    public int Responses { get; private set; } = All;  // FilterByAction
    public string SortBy { get; private set; } = string.Empty;

    private MessageView() { }

    public MessageView(Guid userId)
    {
        UserId = NotEmpty(userId);
        Sort(MessageSort.SendTime, true);
    }

    /// <summary>القائمة null تعني الكل.</summary>
    public void Choose(
        Guid? senderUserId, int? days, IEnumerable<int>? flags, IEnumerable<int>? senderFlags, IEnumerable<MessageKindChoice>? kinds,
        IEnumerable<MessagePriority>? priorities, bool? isRead, IEnumerable<MessageResponse>? responses)
    {
        Ensure(days is null or >= 0, "MessageDays", Messages.MessageDaysInvalid);
        SenderUserId = senderUserId ?? Guid.Empty;
        Days = Math.Min(days ?? NoLimit, NoLimit);
        Flags = MaskOf(flags?.Select(f => SentMessage.ValidFlag(f) - 1));
        SenderFlags = MaskOf(senderFlags?.Select(f => SentMessage.ValidFlag(f) - 1));
        Kinds = MaskOf(kinds?.Select(k => (int)k));
        Priorities = MaskOf(priorities?.Select(p => (int)p - 1));
        ReadStates = isRead is { } read ? 1 << (read ? 1 : 0) : All;
        Responses = MaskOf(responses?.Select(r => (int)r));
    }

    // الأصل ينفّذ النص كما هو ضمن ORDER BY، فلا يُكتب إلا اسم عمود معروف
    public void Sort(MessageSort by, bool descending) => SortBy = ColumnOf(by) + (descending ? " desc" : "");

    public (MessageSort By, bool Descending) Order
    {
        get
        {
            var parts = SortBy.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            foreach (var by in Enum.GetValues<MessageSort>())
                if (parts.Length > 0 && parts[0].Trim('[', ']').Equals(ColumnOf(by), StringComparison.OrdinalIgnoreCase))
                    return (by, parts.Length > 1 && parts[1].Equals("desc", StringComparison.OrdinalIgnoreCase));
            return (MessageSort.SendTime, true);
        }
    }

    /// <summary>القيم المختارة في قناع، بدءاً من أول قيمة.</summary>
    public static List<int> ValuesOf(int mask, int first) => [.. Enumerable.Range(0, 16).Where(i => (mask & (1 << i)) != 0).Select(i => i + first)];

    private static int MaskOf(IEnumerable<int>? bits)
    {
        if (bits is null)
            return All;
        var mask = bits.Aggregate(0, (sum, bit) => bit is >= 0 and < 16 ? sum | (1 << bit) : sum);
        return mask == 0 ? All : mask;
    }

    private static string ColumnOf(MessageSort by) => by switch
    {
        MessageSort.Subject => "Subject",
        MessageSort.Sender => "LoginName",
        MessageSort.Priority => "Priority",
        MessageSort.Kind => "ContentType",
        MessageSort.ReadStatus => "ReadStatus",
        _ => "SendTime"
    };
}
