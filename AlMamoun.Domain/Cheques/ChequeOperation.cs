using static AlMamoun.Domain.Cheques.ChequeState;

namespace AlMamoun.Domain.Cheques;

/// <summary>
/// عملية تنقل الورقة المالية من حالة إلى أخرى.
/// المصدر: صفحة "Commercial paper lifecycle" في دليل المأمون 10.
/// https://docs.alameensoft.com/en/Mam10/entries/commercial-paper-lifecycle/
/// </summary>
/// <param name="Event">الحدث الذي يسجَّل في سجل الورقة.</param>
/// <param name="From">الحالة المطلوبة قبل العملية.</param>
/// <param name="To">الحالة بعدها.</param>
/// <param name="Direction">الاتجاه الذي تخصه العملية، أو null إذا كانت للاتجاهين.</param>
/// <param name="AllowedBy">خيار النمط الذي يسمح بها.</param>
/// <param name="CanCancel">هل لها إلغاء؟ العمليات التي تعيد الورقة إلى المحفظة لا تلغى.</param>
public sealed record ChequeOperation(
    ChequeEvent Event, ChequeState From, ChequeState To,
    ChequeDirection? Direction, Func<ChequeType, bool> AllowedBy, bool CanCancel = true)
{
    private const ChequeDirection Received = ChequeDirection.Received;

    /// <summary>اسم العملية للعرض، بلغة المستخدم الحالية.</summary>
    public string Title => Event.ToText();

    public static readonly IReadOnlyList<ChequeOperation> All =
    [
        new(ChequeEvent.Settle, Pending, Settled, null, t => t.CanReceiveOrPay),
        new(ChequeEvent.ReturnToOrigin, Pending, Returned, null, _ => true),

        new(ChequeEvent.SendToCollection, Pending, UnderCollection, Received, t => t.CanCollect),
        new(ChequeEvent.Collect, UnderCollection, Collected, Received, t => t.CanCollect),
        new(ChequeEvent.ReturnFromCollection, UnderCollection, Pending, Received, t => t.CanCollect, false),
        new(ChequeEvent.ReturnToOriginFromCollection, UnderCollection, ReturnedFromCollection, Received, t => t.CanCollect),

        new(ChequeEvent.Endorse, Pending, Endorsed, Received, t => t.CanEndorse),
        new(ChequeEvent.RetrieveFromEndorsement, Endorsed, Pending, Received, t => t.CanEndorse, false),
        new(ChequeEvent.SettleEndorsed, Endorsed, SettledByEndorsement, Received, t => t.CanEndorse),
        new(ChequeEvent.ReturnEndorsed, Endorsed, ReturnedFromEndorsement, Received, t => t.CanEndorse),

        new(ChequeEvent.SendToDiscounting, Pending, UnderDiscounting, Received, t => t.CanDiscount),
        new(ChequeEvent.ReturnFromDiscounting, UnderDiscounting, Pending,
            Received, t => t.CanDiscount, false),
        new(ChequeEvent.ApproveDiscounting, UnderDiscounting, Discounted, Received, t => t.CanDiscount),
        new(ChequeEvent.SettleDiscounted, Discounted, SettledByDiscounting, Received, t => t.CanDiscount),
        new(ChequeEvent.ReturnDiscounted, Discounted, ReturnedFromDiscounting, Received, t => t.CanDiscount),

        new(ChequeEvent.Deliver, Undelivered, Pending, ChequeDirection.Paid, t => t.GenerateEntryOnDelivery)
    ];
}
