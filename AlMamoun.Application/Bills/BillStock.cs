using AlMamoun.Application.Closing;
using AlMamoun.Application.Payments;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Branches;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.SerialNumbers;
using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Domain.Settings;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Bills;

/// <summary>
/// أثر الفاتورة في المستودعات: الكميات والسعر الوسطي والأرقام التسلسلية وآخر سعر للزبون.
/// لا يحفظ بنفسه: الحفظ يتم في نهاية IUnitOfWork.ExecuteAsync.
/// </summary>
public sealed class BillStock(
    IRepository<Bill> bills,
    IRepository<BillType> types,
    IRepository<Material> materials,
    IRepository<StoreBalance> balances,
    IRepository<SerialNumber> serialNumbers,
    IRepository<CustomerMaterialPrice> customerPrices,
    IRepository<Branch> branches,
    IRepository<Option> options,
    BillDebts debts,
    DocumentLock documentLock)
{
    internal Task<Dictionary<Guid, Material>> LoadMaterialsAsync(Bill bill, CancellationToken ct) =>
        LoadMaterialsAsync(bill.Items.Select(i => i.MaterialId), ct);

    internal Task<Dictionary<Guid, Material>> LoadMaterialsAsync(IEnumerable<Guid> ids, CancellationToken ct) =>
        materials.LoadRequiredAsync(ids, ct);

    internal async Task<IReadOnlyList<DomainWarning>> PostAsync(Bill bill, BillType type, CancellationToken ct)
    {
        await documentLock.EnsureOpenAsync(bill.Date, type, ct);
        var posting = await PrepareAsync(bill, type, ct);
        var isOverdue = type.IsOutput && bill.CustomerId != Guid.Empty && await options.IsOnAsync(OptionNames.OverdueCustomersAreChecked, ct)
            && await debts.HasOverdueAsync(bill.CustomerId, DateTime.Today, ct);
        var warnings = posting.Post(bill, type, isOverdue).ToList();
        warnings.AddRange(await CheckBranchStockAsync(bill, type, ct));
        await UpdateCustomerPricesAsync(bill, type, ct);
        warnings.AddRange(await CheckLaterBillsAsync(bill, type, ct));
        return warnings;
    }

    internal async Task<IReadOnlyList<DomainWarning>> UnpostAsync(Bill bill, BillType type, CancellationToken ct)
    {
        await documentLock.EnsureOpenAsync(bill.Date, type, ct);
        var posting = await PrepareAsync(bill, type, ct);
        var warnings = posting.Unpost(bill, type).ToList();
        await RestoreLastPricesAsync(bill, type, ct);
        await UpdateCustomerPricesAsync(bill, type, ct);
        warnings.AddRange(await CheckLaterBillsAsync(bill, type, ct));
        return warnings;
    }

    // ── الأرقام التسلسلية ────────────────────────────────────────────────────

    /// <summary>يربط الأرقام التسلسلية بقلم الفاتورة. الرقم الجديد يُنشأ عند الإدخال فقط.</summary>
    internal async Task AddSerialsAsync(Bill bill, BillItem item, BillType type, IReadOnlyList<string> values, CancellationToken ct)
    {
        if (values.Count == 0)
            return;

        var known = await serialNumbers.Query()
            .Where(s => s.MaterialId == item.MaterialId && values.Contains(s.Value)).ToListAsync(ct);
        foreach (var (value, index) in values.Select((v, i) => (v, i)))
        {
            var serial = known.Find(s => string.Equals(s.Value, value, StringComparison.OrdinalIgnoreCase));
            if (serial is null)
            {
                if (type.IsOutput)
                    throw new DomainException("MamE0035", Messages.SerialNotInStock, value);
                serial = new SerialNumber(item.MaterialId, value);
                known.Add(serial);
                await serialNumbers.AddAsync(serial, ct);
            }
            serial.AddMovement(new SerialNumberMovement(index, item.Id, bill.StoreOf(item), billId: bill.Id));
        }
    }

    /// <param name="itemIds">أقلام بعينها، أو null لكل أقلام الفاتورة.</param>
    internal async Task RemoveSerialsAsync(Guid billId, CancellationToken ct, IReadOnlySet<Guid>? itemIds = null)
    {
        foreach (var serial in await GetSerialsAsync(billId, ct))
            foreach (var movement in serial.Movements.Where(m => m.BillId == billId && itemIds?.Contains(m.BillItemId) != false).ToList())
                serial.RemoveMovement(movement.Id);
    }

    internal Task<List<SerialNumber>> GetSerialsAsync(Guid billId, CancellationToken ct) =>
        serialNumbers.Query().Where(s => s.Movements.Any(m => m.BillId == billId)).ToListAsync(ct);

    // ── أدوات ────────────────────────────────────────────────────────────────

    private async Task<BillPosting> PrepareAsync(Bill bill, BillType type, CancellationToken ct)
    {
        var loaded = await LoadMaterialsAsync(bill, ct);
        var stock = await LoadBalancesAsync(bill, ct);
        var serials = await GetSerialsAsync(bill.Id, ct);
        var expiring = new Dictionary<Guid, decimal>();
        foreach (var item in bill.Items.Where(i => type.IsOutput && i.ExpireDate != Entity.NoDate && loaded[i.MaterialId].HasExpireDate))
            expiring[item.Id] = await GetExpireQuantityAsync(item.MaterialId, bill.StoreOf(item), item.ExpireDate, ct);

        return new BillPosting(
            id => loaded[id],
            (store, material) => stock[(store, material)],
            item => serials.FindAll(s => s.Movements.Any(m => m.BillItemId == item.Id)),
            item => expiring.GetValueOrDefault(item.Id),
            await options.IsOnAsync(OptionNames.StockIsCheckedPerStore, ct),
            await options.IsOnAsync(OptionNames.NegativeStockIsPrevented, ct));
    }

    /// <summary>
    /// المادة قد تكون متوفرة في المستودع لكن من فرع آخر. يُفحص إذا كانت الفروع مفعّلة والكمية تُفحص لكل مستودع.
    /// المصدر: trg_bu000_post و fnMatGetQtyByBranch.
    /// </summary>
    private async Task<IReadOnlyList<DomainWarning>> CheckBranchStockAsync(Bill bill, BillType type, CancellationToken ct)
    {
        if (!type.IsOutput || bill.BranchId == Guid.Empty
            || !await options.IsOnAsync(OptionNames.BranchesAreEnabled, ct) || !await options.IsOnAsync(OptionNames.StockIsCheckedPerStore, ct))
            return [];

        var branch = await branches.GetRequiredAsync(bill.BranchId, ct);
        var loaded = await LoadMaterialsAsync(bill, ct);
        var warnings = new List<DomainWarning>();
        foreach (var items in bill.Items.Where(i => !loaded[i.MaterialId].IsService).GroupBy(i => (Store: bill.StoreOf(i), i.MaterialId)))
        {
            var ((storeId, materialId), material) = (items.Key, loaded[items.Key.MaterialId]);
            var others = await (
                from b in bills.Query().Where(b => b.IsPosted && b.Id != bill.Id && b.BranchId == bill.BranchId)
                from i in b.Items
                join t in types.Query() on b.BillTypeId equals t.Id
                where i.MaterialId == materialId && (i.StoreId == storeId || (i.StoreId == Guid.Empty && b.StoreId == storeId))
                select new { t.IsInput, i.Quantity, i.BonusQuantity }).ToListAsync(ct);
            var quantity = others.Sum(m => (m.IsInput ? 1 : -1) * (m.Quantity + m.BonusQuantity)) - items.Sum(i => i.Quantity + i.BonusQuantity);
            if (quantity < -Tolerance.Quantity)
                warnings.Add(new("MamW0062", materialId, Messages.StockNegativeInBranch, material, branch, quantity));
        }
        return warnings;
    }

    private async Task<Dictionary<(Guid Store, Guid Material), StoreBalance>> LoadBalancesAsync(Bill bill, CancellationToken ct)
    {
        var keys = bill.Items.Select(i => (Store: bill.StoreOf(i), Material: i.MaterialId)).Distinct().ToList();
        var storeIds = keys.Select(k => k.Store).Distinct().ToList();
        var materialIds = keys.Select(k => k.Material).Distinct().ToList();
        var stock = (await balances.Query()
                .Where(b => storeIds.Contains(b.StoreId) && materialIds.Contains(b.MaterialId)).ToListAsync(ct))
            .ToDictionary(b => (b.StoreId, b.MaterialId));

        foreach (var key in keys.Where(k => !stock.ContainsKey(k)))
        {
            stock[key] = new StoreBalance(key.Store, key.Material);
            await balances.AddAsync(stock[key], ct);
        }
        return stock;
    }

    /// <summary>المتوفر من المادة بتاريخ صلاحية معيّن في مستودع: مجموع حركات الفواتير المرحّلة.</summary>
    private async Task<decimal> GetExpireQuantityAsync(Guid materialId, Guid storeId, DateTime expireDate, CancellationToken ct)
    {
        var movements = await (
            from b in bills.Query().Where(b => b.IsPosted)
            from i in b.Items
            join t in types.Query() on b.BillTypeId equals t.Id
            where i.MaterialId == materialId && i.ExpireDate == expireDate
                && (i.StoreId == storeId || (i.StoreId == Guid.Empty && b.StoreId == storeId))
            select new { t.IsInput, i.Quantity, i.BonusQuantity }).ToListAsync(ct);
        return movements.Sum(m => (m.IsInput ? 1 : -1) * (m.Quantity + m.BonusQuantity));
    }

    /// <summary>
    /// آخر سعر لكل مادة عند الزبون، من أحدث فاتورة مرحّلة. المصدر: prcBill_post و prcBill_reCalcCP.
    /// يُحسب من الفواتير كل مرة، فيصح بعد الترحيل وبعد فكه.
    /// </summary>
    private async Task UpdateCustomerPricesAsync(Bill bill, BillType type, CancellationToken ct)
    {
        if (!type.AffectsCustomerPrice || bill.CustomerId == Guid.Empty)
            return;

        foreach (var (materialId, unit) in bill.Items.Select(i => (i.MaterialId, i.Unit)).Distinct())
        {
            var latest = await (
                from b in bills.Query().Where(b => b.IsPosted && b.Id != bill.Id && b.CustomerId == bill.CustomerId)
                from i in b.Items
                join t in types.Query() on b.BillTypeId equals t.Id
                where t.AffectsCustomerPrice && i.MaterialId == materialId && i.Unit == unit && i.Price != 0
                orderby b.Date descending, b.Number descending
                select new { Bill = b, Item = i, t.VatSystem }).AsNoTracking().FirstOrDefaultAsync(ct);

            var (source, item, vatSystem) = (latest?.Bill, latest?.Item, latest?.VatSystem ?? VatSystem.None);
            if (bill.IsPosted && (source is null || source.Date <= bill.Date)
                && bill.Items.LastOrDefault(i => i.MaterialId == materialId && i.Unit == unit && i.Price != 0) is { } own)
                (source, item, vatSystem) = (bill, own, type.VatSystem);

            var price = await customerPrices.Query().FirstOrDefaultAsync(
                p => p.CustomerId == bill.CustomerId && p.MaterialId == materialId && p.Unit == (int)unit, ct);
            if (source is null || item is null)
            {
                if (price is not null)
                    customerPrices.Remove(price);
                continue;
            }

            if (price is null)
            {
                price = new CustomerMaterialPrice(bill.CustomerId, materialId);
                await customerPrices.AddAsync(price, ct);
            }
            WritePrice(price, item, source.Date, source.CurrencyId, source.CurrencyRate, vatSystem, await materials.GetRequiredAsync(materialId, ct));
        }
    }

    internal static void WritePrice(
        CustomerMaterialPrice price, BillItem item, DateTime date, Guid currencyId, decimal currencyRate, VatSystem vatSystem, Material material)
    {
        var factor = item.Quantity == 0 ? 0 : material.UnitFactor(item.Unit) / item.Quantity;
        price.Update(unit: (int)item.Unit, date: date, currencyId: currencyId, currencyRate: currencyRate,
            price: item.Price * (vatSystem == VatSystem.Included ? 1 + item.VatRatio / 100 : 1),
            discountValue: item.Discount * factor, extraValue: item.Extra * factor);
    }

    /// <summary>بعد فك الترحيل يعود آخر سعر إلى أحدث فاتورة باقية. المصدر: prcMaterial_SetLastPrice.</summary>
    private async Task RestoreLastPricesAsync(Bill bill, BillType type, CancellationToken ct)
    {
        if (!type.AffectsLastPrice)
            return;
        foreach (var material in (await LoadMaterialsAsync(bill, ct)).Values)
        {
            var latest = await (
                from b in bills.Query().Where(b => b.IsPosted && b.Id != bill.Id)
                from i in b.Items
                join t in types.Query() on b.BillTypeId equals t.Id
                where t.AffectsLastPrice && i.MaterialId == material.Id && i.Price != 0
                orderby b.Date descending, t.SortFlag descending, b.Number descending, i.Number descending
                select new { b.Date, b.CurrencyId, b.CurrencyRate, Item = i }).AsNoTracking().FirstOrDefaultAsync(ct);
            material.RestoreLastPrice(latest?.Item.UnitPrice(material), latest?.Date ?? Entity.NoDate,
                latest?.CurrencyId == material.CurrencyId ? latest.CurrencyRate : material.CurrencyRate);
        }
    }

    /// <summary>السعر الوسطي يعتمد على ترتيب الحركات، فالتغيير بتاريخ قديم لا يصحح ما بعده.</summary>
    private async Task<IReadOnlyList<DomainWarning>> CheckLaterBillsAsync(Bill bill, BillType type, CancellationToken ct)
    {
        if (!type.AffectsCostPrice)
            return [];

        var materialIds = bill.Items.Select(i => i.MaterialId).Distinct().ToList();
        var hasLater = await bills.Query().AnyAsync(
            b => b.IsPosted && b.Id != bill.Id && b.Date > bill.Date && b.Items.Any(i => materialIds.Contains(i.MaterialId)), ct);
        return hasLater ? [new DomainWarning("LaterBills", bill.Id, Messages.LaterBillsNeedRecalculation)] : [];
    }
}
