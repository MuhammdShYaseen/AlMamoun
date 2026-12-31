using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Inventory.Costing;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;

namespace AlMamoun.Application.Costing;

/// <summary>حركات المواد من الفواتير المرحّلة، جاهزة لحساب الكلفة. تقابل fnExtended_Bi_Fixed.</summary>
public sealed class StockMovements(IRepository<Bill> bills, IRepository<BillType> types, IRepository<StoreTransfer> transfers)
{
    /// <summary>حركات كل مادة مرتبة ترتيب الحساب.</summary>
    /// <param name="cards">المواد المطلوبة.</param>
    /// <param name="to">حتى نهاية هذا اليوم.</param>
    /// <param name="onlyPosted">false تضيف الفواتير غير المرحّلة. لا تصلح لحساب الكميات والكلفة.</param>
    internal async Task<ILookup<Guid, StockMovement>> LoadAsync(
        IReadOnlyDictionary<Guid, Material> cards, DateTime? since, DateTime to, CancellationToken ct, bool onlyPosted = true)
    {
        var end = to.Date.AddDays(1);
        var ids = cards.Keys.ToList();
        var rows = await (
            from b in bills.Query().Where(b => (b.IsPosted || !onlyPosted) && b.Date < end && (since == null || b.Date >= since))
            from i in b.Items
            join t in types.Query() on b.BillTypeId equals t.Id
            where ids.Contains(i.MaterialId) && t.Group != BillTypeGroup.SalesOrder && t.Group != BillTypeGroup.PurchaseOrder
            select new
            {
                Item = i, b.Id, b.Date, b.Number, b.CurrencyId, b.CurrencyRate, b.IsPosted, b.Security, b.StoreId, b.CostCenterId, b.BranchId, b.Total, Discount = b.Adjustments.Sum(a => a.Discount),
                Extra = b.Adjustments.Sum(a => a.Extra), TypeId = t.Id, t.Group, t.SortNumber, t.SortFlag, t.Kind, t.IsInput, t.AffectsCostPrice, t.AffectsLastPrice,
                t.DiscountAffectsCost, t.ExtraAffectsCost, t.DiscountAffectsProfit, t.ExtraAffectsProfit
            }).AsNoTracking().ToListAsync(ct);

        // القلم المقابل في المناقلة هو الذي يحمل الرقم نفسه في فاتورة الإخراج
        var outBills = await transfers.Query().Select(t => new { t.InBillId, t.OutBillId }).ToDictionaryAsync(t => t.InBillId, t => t.OutBillId, ct);
        var outItems = rows.Where(r => r.Group == BillTypeGroup.TransferOutput).ToDictionary(r => (r.Id, r.Item.Number), r => r.Item.Id);
        return StockMovement.InOrder(rows.Select(r =>
        {
            var (i, material) = (r.Item, cards[r.Item.MaterialId]);
            return new StockMovement
            {
                MaterialId = i.MaterialId, BillId = r.Id, BillTypeId = r.TypeId, ItemId = i.Id, Date = r.Date, SortFlag = r.SortFlag,
                StoreId = i.StoreId == Guid.Empty ? r.StoreId : i.StoreId, CostCenterId = i.CostCenterId == Guid.Empty ? r.CostCenterId : i.CostCenterId,
                BranchId = r.BranchId, Security = r.Security, CurrencyId = r.CurrencyId, CurrencyRate = r.CurrencyRate, Quantity2 = i.Quantity2, Quantity3 = i.Quantity3, BillNumber = r.Number, ItemNumber = i.Number, IsPosted = r.IsPosted,
                ExpireDate = material.HasExpireDate ? i.ExpireDate : Entity.NoDate, IsInput = r.IsInput, IsPurchase = r.Kind == BillKind.Purchase, Quantity = i.Quantity, Bonus = i.BonusQuantity,
                UnitPrice = i.UnitPrice(material), UnitDiscount = i.UnitDiscount(r.Total, r.Discount, material),
                UnitExtra = i.UnitExtra(r.Total, r.Extra, material), ItemDiscount = i.Discount, ItemExtra = i.Extra,
                AffectsCost = r.AffectsCostPrice, AffectsLastPrice = r.AffectsLastPrice, DiscountAffectsCost = r.DiscountAffectsCost,
                ExtraAffectsCost = r.ExtraAffectsCost, DiscountAffectsProfit = r.DiscountAffectsProfit, ExtraAffectsProfit = r.ExtraAffectsProfit,
                // بطاقة التكليف تحمل مجموعة الإدخال نفسها برقم صفر، وهي تغيّر الكلفة
                IsTransfer = r.Group == BillTypeGroup.TransferOutput || (r.Group == BillTypeGroup.TransferInput && r.SortNumber != 0),
                TransferredFrom = outBills.TryGetValue(r.Id, out var outBill) ? outItems.GetValueOrDefault((outBill, i.Number)) : Guid.Empty
            };
        })).ToLookup(m => m.MaterialId);
    }
}
