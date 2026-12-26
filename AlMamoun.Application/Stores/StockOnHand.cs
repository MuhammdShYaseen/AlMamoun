using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.SerialNumbers;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Stores;

/// <summary>
/// ما في مستودع حتى نهاية يوم، من الفواتير المرحّلة: لكل مادة، ولكل تاريخ صلاحية ورقم تسلسلي.
/// المصدر: GetMatStockCount و reStkCmpSn.
/// </summary>
public sealed class StockOnHand(
    IRepository<Bill> bills, IRepository<BillType> types, IRepository<Material> materials, IRepository<SerialNumber> serialNumbers)
{
    /// <param name="Serial">فارغ إذا لم يكن السطر لرقم تسلسلي.</param>
    internal sealed record Row(Guid MaterialId, DateTime ExpireDate, string Serial, decimal Quantity, decimal Quantity2, decimal Quantity3)
    {
        public bool IsFor(Guid materialId, DateTime expireDate, string serial) =>
            MaterialId == materialId && string.Equals(Serial, serial, StringComparison.OrdinalIgnoreCase)
            && (Serial.Length > 0 || ExpireDate == expireDate);
    }

    internal async Task<List<Row>> GetAsync(Guid storeId, DateTime date, IQueryable<Material> selected, CancellationToken ct)
    {
        var end = date.Date.AddDays(1);
        var posted = bills.Query().Where(b => b.IsPosted && b.Date < end);
        var ids = selected.Select(m => m.Id);
        var movements = await (
            from b in posted
            from i in b.Items
            join t in types.Query() on b.BillTypeId equals t.Id
            where ids.Contains(i.MaterialId) && (i.StoreId == storeId || (i.StoreId == Guid.Empty && b.StoreId == storeId))
            group i by new { i.MaterialId, i.ExpireDate, t.IsInput } into g
            select new
            {
                g.Key.MaterialId, g.Key.ExpireDate, g.Key.IsInput, Quantity = g.Sum(i => i.Quantity), Bonus = g.Sum(i => i.BonusQuantity),
                Quantity2 = g.Sum(i => i.Quantity2), Quantity3 = g.Sum(i => i.Quantity3)
            }).ToListAsync(ct);
        var cards = await materials.Query().Where(m => ids.Contains(m.Id) && (m.HasExpireDate || m.HasSerialNumbers || m.IsUnit2FactorVariable
            || m.IsUnit3FactorVariable)).Select(m => new { m.Id, m.HasExpireDate, m.IsUnit2FactorVariable, m.IsUnit3FactorVariable })
            .ToDictionaryAsync(m => m.Id, ct);

        var rows = movements
            .GroupBy(m => (m.MaterialId, ExpireDate: cards.GetValueOrDefault(m.MaterialId) is { HasExpireDate: true } ? m.ExpireDate : Entity.NoDate))
            .Select(g => new Row(g.Key.MaterialId, g.Key.ExpireDate, "", g.Sum(m => Sign(m.IsInput) * (m.Quantity + m.Bonus)),
                cards.GetValueOrDefault(g.Key.MaterialId) is { IsUnit2FactorVariable: true } ? g.Sum(m => Sign(m.IsInput) * m.Quantity2) : 0,
                cards.GetValueOrDefault(g.Key.MaterialId) is { IsUnit3FactorVariable: true } ? g.Sum(m => Sign(m.IsInput) * m.Quantity3) : 0))
            .ToList();
        var serials = await GetSerialsAsync(storeId, posted, ids, ct);
        // الأرقام التسلسلية اختيارية في بعض المواد: ما ليس له رقم يبقى في سطر وحده
        return
        [
            .. rows.Select(r => r with { Quantity = r.Quantity - serials.Count(s => s.MaterialId == r.MaterialId && s.ExpireDate == r.ExpireDate) })
                .Where(r => Math.Abs(r.Quantity) > Tolerance.Quantity),
            .. serials
        ];
    }

    private async Task<List<Row>> GetSerialsAsync(Guid storeId, IQueryable<Bill> posted, IQueryable<Guid> materialIds, CancellationToken ct)
    {
        var movements = await (
            from s in serialNumbers.Query()
            from m in s.Movements
            join b in posted on m.BillId equals b.Id
            join t in types.Query() on b.BillTypeId equals t.Id
            join card in materials.Query() on s.MaterialId equals card.Id
            where m.StoreId == storeId && materialIds.Contains(s.MaterialId)
            select new
            {
                s.MaterialId, s.Value, t.IsInput, b.Date, card.HasExpireDate,
                ExpireDate = b.Items.Where(i => i.Id == m.BillItemId).Select(i => i.ExpireDate).FirstOrDefault()
            }).ToListAsync(ct);
        return
        [
            .. movements.GroupBy(m => (m.MaterialId, m.Value)).Where(g => g.Sum(m => Sign(m.IsInput)) > 0)
                .Select(g => g.OrderByDescending(m => m.Date).First())
                .Select(m => new Row(m.MaterialId, m.HasExpireDate ? m.ExpireDate : Entity.NoDate, m.Value, 1, 0, 0))
        ];
    }

    private static int Sign(bool isInput) => isInput ? 1 : -1;
}
