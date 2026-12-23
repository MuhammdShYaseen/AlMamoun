namespace AlMamoun.Domain.Messaging;

/// <summary>رسالة قديمة. الجدول: MsgHeader000</summary>
public class Message : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid Sender { get; private set; }
    public string Body { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public DateTime SendDate { get; private set; } = NoDate;
    public int Priority { get; private set; }
    public int Type { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, Guid? sender = null, string? body = null, string? title = null, DateTime? sendDate = null,
        int? priority = null, int? type = null)
    {
        Number = number ?? Number;
        Sender = sender ?? Sender;
        Body = Limit(body, Body, 4000);
        Title = Limit(title, Title, 250);
        SendDate = sendDate ?? SendDate;
        Priority = priority ?? Priority;
        Type = type ?? Type;
    }
}
