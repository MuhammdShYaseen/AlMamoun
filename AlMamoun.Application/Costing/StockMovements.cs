using AlMamoun.Application.Reports;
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
        var (typeOf, selected) = await BillHeads.OfTypesAsync(
            bills.Query().Where(b => (b.IsPosted || !onlyPosted) && b.Date < end && (since == null || b.Date >= since)), types.Query(),
            t => t.Group != BillTypeGroup.SalesOrder && t.Group != BillTypeGroup.PurchaseOrder, ct);
        var items = selected.SelectMany(b => b.Items);
        if (cards.Count <= BillHeads.Chunk)
        {
            var ids = cards.Keys.ToList();
            items = items.Where(i => ids.Contains(i.MaterialId));
        }
        var rows = await BillHeads.LoadAsync(items, selected, typeOf, cards, ct);

        // القلم المقابل في المناقلة هو الذي يحمل الرقم نفسه في فاتورة الإخراج
        var outBills = await transfers.Query().Select(t => new { t.InBillId, t.OutBillId }).ToDictionaryAsync(t => t.InBillId, t => t.OutBillId, ct);
        var outItems = rows.Where(r => r.Bill.Type.Group == BillTypeGroup.TransferOutput).ToDictionary(r => (r.Bill.Id, r.Item.Number), r => r.Item.Id);
        return StockMovement.InOrder(rows.Select(r =>
        {
            var (i, b) = r;
            var (material, type) = (cards[i.MaterialId], b.Type);
            return new StockMovement
            {
                MaterialId = i.MaterialId, BillId = b.Id, BillTypeId = type.Id, ItemId = i.Id, Date = b.Date, SortFlag = type.SortFlag,
                StoreId = i.StoreId == Guid.Empty ? b.StoreId : i.StoreId, CostCenterId = i.CostCenterId == Guid.Empty ? b.CostCenterId : i.CostCenterId,
                BranchId = b.BranchId, Security = b.Security, CurrencyId = b.CurrencyId, CurrencyRate = b.CurrencyRate, Quantity2 = i.Quantity2, Quantity3 = i.Quantity3, BillNumber = b.Number, ItemNumber = i.Number, IsPosted = b.IsPosted,
                ExpireDate = material.HasExpireDate ? i.ExpireDate : Entity.NoDate, IsInput = type.IsInput, IsPurchase = type.Kind == BillKind.Purchase, Quantity = i.Quantity, Bonus = i.BonusQuantity,
                UnitPrice = i.UnitPrice(material), UnitDiscount = i.UnitDiscount(b.Total, b.Discount, material),
                UnitExtra = i.UnitExtra(b.Total, b.Extra, material), ItemDiscount = i.Discount, ItemExtra = i.Extra,
                AffectsCost = type.AffectsCostPrice, AffectsLastPrice = type.AffectsLastPrice, DiscountAffectsCost = type.DiscountAffectsCost,
                ExtraAffectsCost = type.ExtraAffectsCost, DiscountAffectsProfit = type.DiscountAffectsProfit, ExtraAffectsProfit = type.ExtraAffectsProfit,
                // بطاقة التكليف تحمل مجموعة الإدخال نفسها برقم صفر، وهي تغيّر الكلفة
                IsTransfer = type.Group == BillTypeGroup.TransferOutput || (type.Group == BillTypeGroup.TransferInput && type.SortNumber != 0),
                TransferredFrom = outBills.TryGetValue(b.Id, out var outBill) ? outItems.GetValueOrDefault((outBill, i.Number)) : Guid.Empty
            };
        })).ToLookup(m => m.MaterialId);
    }
}
