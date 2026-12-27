using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Orders;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Orders;

/// <summary>
/// أثر تعديل الفاتورة المولّدة وحذفها على طلبيتها. تستعمله BillService، فلا يعتمد عليها.
/// </summary>
public sealed class OrderBills(
    IRepository<OrderItemMovement> movements, IRepository<OrderInfo> infos, IRepository<Bill> bills, IRepository<Material> materials)
{
    internal Task<bool> IsLinkedAsync(Guid billId, CancellationToken ct) => movements.Query().AnyAsync(m => m.BillId == billId, ct);

    /// <summary>
    /// حذف الفاتورة يعيد كمياتها إلى الحالة التي خرجت منها، ويعيد فتح الطلبية التي انتهت آلياً.
    /// المصدر: prcFixOriTable، والأصل يترك ذلك حتى تُشغَّل الصيانة.
    /// </summary>
    internal async Task RemoveByBillAsync(Bill bill, CancellationToken ct)
    {
        var removed = await movements.Query().Where(m => m.BillId == bill.Id).ToListAsync(ct);
        if (removed.Count == 0)
            return;
        var itemIds = removed.Select(m => m.OrderItemId).Distinct().ToList();
        var left = (await movements.Query().Where(m => itemIds.Contains(m.OrderItemId)).ToListAsync(ct)).Except(removed);
        if (left.GroupBy(m => (m.OrderItemId, m.OrderStateId)).Any(g => g.Sum(m => m.Quantity) < -Tolerance.Quantity))
            throw new DomainException("OrderBillMoved", Messages.OrderBillQuantitiesMoved, bill.Number);
        movements.RemoveRange(removed);

        var orderIds = removed.Select(m => m.OrderId).Distinct().ToList();
        foreach (var info in await infos.Query().Where(i => orderIds.Contains(i.OrderId)).ToListAsync(ct))
            info.FollowQuantities(isComplete: false, DateTime.Today);
    }

    /// <summary>الفاتورة التي حلت محل أخرى تأخذ مكانها في الطلبية.</summary>
    internal async Task MoveToBillAsync(Guid fromBillId, Guid toBillId, CancellationToken ct)
    {
        foreach (var movement in await movements.Query().Where(m => m.BillId == fromBillId).ToListAsync(ct))
            movement.MoveToBill(toBillId);
    }

    /// <summary>الفاتورة المعدّلة قد تزيد على ما سلّمته من الطلبية، ولا تنقص عنه.</summary>
    internal async Task EnsureQuantitiesAsync(Bill bill, CancellationToken ct)
    {
        var delivered = await movements.Query().Where(m => m.BillId == bill.Id && m.Quantity > 0)
            .Select(m => new { m.OrderItemId, m.Quantity }).ToListAsync(ct);
        if (delivered.Count == 0)
            return;
        var itemIds = delivered.Select(d => d.OrderItemId).Distinct().ToList();
        var materialOf = await bills.Query().SelectMany(b => b.Items).Where(i => itemIds.Contains(i.Id))
            .Select(i => new { i.Id, i.MaterialId }).ToDictionaryAsync(i => i.Id, i => i.MaterialId, ct);
        foreach (var group in delivered.Where(d => materialOf.ContainsKey(d.OrderItemId)).GroupBy(d => materialOf[d.OrderItemId]))
        {
            var needed = group.Sum(d => d.Quantity);
            if (bill.Items.Where(i => i.MaterialId == group.Key).Sum(i => i.Quantity) < needed - Tolerance.Quantity)
                throw new DomainException("OrderBillQuantity", Messages.OrderBillQuantityLess, await materials.GetRequiredAsync(group.Key, ct), needed);
        }
    }
}
