using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Billing.Discounts;
using AlMamoun.Domain.Customers;

namespace AlMamoun.Application.Customers;

/// <summary>تسجيل الفاتورة في برنامج النقاط، حتى يتبعها إذا عُدّلت أو حُذفت.</summary>
public sealed class BillLoyalty(
    IRepository<LoyaltyPurchase> purchases,
    IRepository<LoyaltyCustomer> members,
    IRepository<DiscountCard> cards,
    IRepository<BillSource> origins)
{
    internal async Task<LoyaltyPurchase?> FindAsync(Guid billId, CancellationToken ct)
    {
        var ids = origins.Query().Where(o => o.BillId == billId).Select(o => o.ParentId);
        return await purchases.Query().FirstOrDefaultAsync(p => ids.Contains(p.Id), ct);
    }

    internal async Task AddAsync(LoyaltyPurchase purchase, Guid billId, CancellationToken ct)
    {
        await purchases.AddAsync(purchase, ct);
        var origin = new BillSource(purchase.Id);
        origin.Update(billId: billId);
        await origins.AddAsync(origin, ct);
        await ChangeCardAsync(purchase.CardNumber, purchase.TotalBuy, purchase.Points, ct);
    }

    /// <summary>بعد تعديل الفاتورة: المبلغ والتاريخ منها، والنقاط كما كانت.</summary>
    internal async Task FollowAsync(Bill bill, BillType type, CancellationToken ct)
    {
        if (await FindAsync(bill.Id, ct) is not { } purchase)
            return;
        var code = purchase.SubscriptionNumber.ToString();
        if (await members.Query().FirstOrDefaultAsync(m => m.SubscriptionCode == code, ct) is { } member)
            EnsureOwner(bill, member);
        var before = purchase.TotalBuy;
        purchase.Follow(bill, type);
        await ChangeCardAsync(purchase.CardNumber, purchase.TotalBuy - before, 0, ct);
    }

    internal async Task FollowNumberAsync(Bill bill, CancellationToken ct) => (await FindAsync(bill.Id, ct))?.ChangeBillNumber(bill.Number);

    internal async Task RemoveByBillAsync(Guid billId, CancellationToken ct)
    {
        if (await FindAsync(billId, ct) is { } purchase)
            await RemoveAsync(purchase, ct);
    }

    internal async Task RemoveAsync(LoyaltyPurchase purchase, CancellationToken ct)
    {
        origins.RemoveRange(await origins.Query().Where(o => o.ParentId == purchase.Id).ToListAsync(ct));
        await ChangeCardAsync(purchase.CardNumber, -purchase.TotalBuy, -purchase.Points, ct);
        purchases.Remove(purchase);
    }

    /// <summary>الفاتورة بلا زبون تُقبل، لأن مشتري النقد قد لا يُكتب فيها.</summary>
    internal static void EnsureOwner(Bill bill, LoyaltyCustomer member)
    {
        if (bill.CustomerId != Guid.Empty && bill.CustomerId != member.CustomerId)
            throw new DomainException("LoyaltyBillCustomer", Messages.LoyaltyBillCustomer, bill.Number, member);
    }

    /// <summary>مجموعا البطاقة يتبعان ما سُجّل عليها.</summary>
    internal async Task ChangeCardAsync(int cardNumber, decimal purchased, decimal points, CancellationToken ct)
    {
        if (cardNumber != 0 && await cards.Query().FirstOrDefaultAsync(c => c.CardNumber == cardNumber, ct) is { } card)
            card.AddLoyalty(purchased, points);
    }
}
