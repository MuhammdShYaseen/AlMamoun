namespace AlMamoun.Domain.Exchange.Transfers;

/// <summary>تبليغ مستلم. الجدول: TrnNotify000</summary>
public class TransferNotification : AggregateRoot
{
    public int Number { get; private set; }
    public Guid VoucherId { get; private set; }  // VoucherGUID
    public Guid AmeenUserId { get; private set; }  // MamUserGUID
    public string PersonNotified { get; private set; } = string.Empty;
    public DateTime DateTime { get; private set; } = NoDate;
    public int Result { get; private set; }
    public string Notes { get; private set; } = string.Empty;
    public DateTime Time { get; private set; } = NoDate;
    public int PersonKind { get; private set; }

    private TransferNotification() { }

    public TransferNotification(Guid voucherId)
    {
        VoucherId = NotEmpty(voucherId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, Guid? ameenUserId = null, string? personNotified = null, DateTime? dateTime = null,
        int? result = null, string? notes = null, DateTime? time = null, int? personKind = null)
    {
        Number = number ?? Number;
        AmeenUserId = ameenUserId ?? AmeenUserId;
        PersonNotified = Limit(personNotified, PersonNotified, 100);
        DateTime = dateTime ?? DateTime;
        Result = result ?? Result;
        Notes = Limit(notes, Notes, 100);
        Time = time ?? Time;
        PersonKind = personKind ?? PersonKind;
    }
}
