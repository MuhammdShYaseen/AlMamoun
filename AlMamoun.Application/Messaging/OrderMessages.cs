using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Messaging;
using AlMamoun.Domain.Orders;
using AlMamoun.Domain.Security;

namespace AlMamoun.Application.Messaging;

/// <summary>
/// رسالة إلى متلقي رسائل نمط الطلبيات عند إضافة طلبية أو تعديلها أو إلغائها أو إنهائها أو حذفها. تُحفظ مع العملية نفسها: إذا فشلت لا تُرسل.
/// المرسل أول مدير، والنوع والأهمية والعلامة ثابتة، ولا تُكتب في سجل الرسائل. المصدر: prcSaveOrderMsgReciver.
/// </summary>
public sealed class OrderMessages(
    IRepository<OrderTypeMessageRecipient> recipients,
    IRepository<SentMessage> sent,
    IRepository<ReceivedMessage> received,
    IRepository<User> users,
    ICurrentUser currentUser)
{
    internal async Task SendAsync(Bill order, BillType type, OrderMessageEvent happened, CancellationToken ct)
    {
        var typeId = type.Id;
        var receivers = await users.Query().Where(u => recipients.Query().Any(r => r.OrderTypeId == typeId && r.ReceiverId == u.Id)).Select(u => u.Id).ToListAsync(ct);
        if (receivers.Count == 0)
            return;
        var senderId = await users.Query().Where(u => u.Admin && u.Type == User.UserType).OrderBy(u => u.Number).Select(u => u.Id).FirstOrDefaultAsync(ct);
        if (senderId == Guid.Empty)
            senderId = currentUser.UserId;
        if (senderId == Guid.Empty)
            return;
        var text = $"{happened.ToText()} {LocalName.Of(type.Name, type.LatinName)} {order.Number}";
        var message = new SentMessage(senderId, text, text, MessageKind.Notice, MessagePriority.High);
        await sent.AddAsync(message, ct);
        await received.AddRangeAsync(receivers.Select(id => new ReceivedMessage(message, id)), ct);
    }
}
