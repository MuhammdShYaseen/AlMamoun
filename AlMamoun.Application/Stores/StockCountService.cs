using AlMamoun.Application.Bills;
using AlMamoun.Application.Materials;
using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Contracts.DTOs.Stores;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Stores;

/// <summary>محاضر الجرد، وتسوية الفرق بفاتورتين: إدخال للزيادة وإخراج للنقص.</summary>
public sealed class StockCountService(
    IRepository<StockCount> counts,
    IRepository<InventoryAdjustmentSettings> settings,
    IRepository<Store> stores,
    IRepository<Material> materials,
    IRepository<Bill> bills,
    IRepository<BillType> types,
    IRepository<BillSource> origins,
    IRepository<Customer> customers,
    IRepository<CostCenter> costCenters,
    StockOnHand stock,
    MaterialSelector selector,
    BillService billService,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IStockCountService
{
    /// <summary>رقما نمطي "إدخال مستودع" و"إخراج مستودع" بين أنماط النظام.</summary>
    private const int StoreInNumber = 3, StoreOutNumber = 4;

    // ── ما في المستودع ───────────────────────────────────────────────────────

    public async Task<IReadOnlyList<StockSheetRow>> GetSheetAsync(
        Guid storeId, DateTime? date = null, Guid? materialId = null, Guid? groupId = null, Guid? conditionId = null, bool includeEmpty = false,
        CancellationToken ct = default)
    {
        (await stores.GetRequiredAsync(storeId, ct)).EnsureHoldsMaterials();
        var selected = (await selector.SelectAsync(new MaterialFilter
        {
            GroupId = groupId, ConditionId = conditionId, MaterialIds = materialId is { } id ? [id] : null
        }, ct)).Where(m => m.Type != MaterialType.Service);
        var rows = (await stock.GetAsync(storeId, date ?? DateTime.Today, selected, ct)).ToLookup(r => r.MaterialId);
        var cards = await selected.OrderBy(m => m.Code).Select(m => new { m.Id, m.Code, m.Name, m.LatinName, m.Unit1 }).ToListAsync(ct);
        return
        [
            .. from m in cards
               from r in rows[m.Id].OrderBy(r => r.ExpireDate).ThenBy(r => r.Serial)
                   .DefaultIfEmpty(includeEmpty ? new StockOnHand.Row(m.Id, Entity.NoDate, "", 0, 0, 0) : null)
               where r is not null
               select new StockSheetRow(m.Id, m.Code, LocalName.Of(m.Name, m.LatinName), m.Unit1, DateOrNull(r.ExpireDate), TextOrNull(r.Serial),
                   r.Quantity, r.Quantity2, r.Quantity3)
        ];
    }

    // ── المحاضر ──────────────────────────────────────────────────────────────

    public Task<PagedResult<StockCountSummary>> GetListAsync(
        DateTime? from = null, DateTime? to = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        counts.Query().AsNoTracking().IgnoreAutoIncludes()
            .Where(c => (from == null || c.Date >= from) && (to == null || c.Date <= to))
            .OrderByDescending(c => c.Date).ThenByDescending(c => c.Number)
            .Select(c => new StockCountSummary(c.Id, c.Number, c.Date, c.Description, c.Note, c.Items.Count,
                origins.Query().Any(o => o.ParentId == c.Id)))
            .ToPagedAsync(page, pageSize, ct);

    public async Task<StockCountDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var count = await counts.GetRequiredAsync(id, ct);
        var cards = await materials.LoadRequiredAsync(count.Items.Select(i => i.MaterialId), ct);
        var billIds = await AdjustmentIdsAsync(id, ct);
        var storeIds = await bills.Query().Where(b => billIds.Contains(b.Id)).Select(b => b.StoreId).ToListAsync(ct);
        return new StockCountDetails(count.Id, count.Number, count.Date, count.Description, count.Note, count.UserId,
            storeIds.Count == 0 ? null : storeIds[0], billIds,
            [.. count.Items.OrderBy(i => i.Number).Select(i => new StockCountItemResponse(i.Number, i.MaterialId, cards[i.MaterialId].Code,
                LocalName.Of(cards[i.MaterialId].Name, cards[i.MaterialId].LatinName), i.Unit, i.UnitFactor, DateOrNull(i.ExpireDate),
                TextOrNull(i.SerialNumber), i.Quantity / i.UnitFactor, i.StockQuantity / i.UnitFactor, i.Difference / i.UnitFactor,
                i.Quantity2, i.StockQuantity2, i.Quantity3, i.StockQuantity3))]);
    }

    public Task<Guid> CreateAsync(StockCountRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var store = await stores.GetRequiredAsync(request.StoreId ?? Guid.Empty, ct);
            var count = new StockCount(await counts.Query().NextNumberAsync(c => c.Number, ct), request.Date ?? DateTime.Today, currentUser.UserId);
            count.Update(description: store.Name);
            await ApplyAsync(count, request with { Items = request.Items ?? [] }, ct);
            await counts.AddAsync(count, ct);
            return count.Id;
        }, ct);

    public Task UpdateAsync(Guid id, StockCountRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await ApplyAsync(await GetOpenAsync(id, ct), request, ct);
            return true;
        }, ct);

    // المصدر: TrgInvReconcileHeader
    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            counts.Remove(await GetOpenAsync(id, ct));
            return true;
        }, ct);

    private async Task ApplyAsync(StockCount count, StockCountRequest r, CancellationToken ct)
    {
        count.Update(r.Date, r.Description, r.Note);
        if (r.Items is null)
            return;

        var cards = await materials.LoadRequiredAsync(r.Items.Select(i => i.MaterialId), ct);
        var lines = r.Items.Select(l => (Line: l,
            Item: new StockCountItem(cards[l.MaterialId], l.Quantity, l.Unit, l.UnitFactor, l.ExpireDate, l.SerialNumber))).ToList();
        count.SetItems([.. lines.Select(l => l.Item)], id => cards[id].ToString());
        var found = await MatchAsync(count, r.StoreId ?? Guid.Empty, cards, ct);
        foreach (var (line, item) in lines)
            item.SetStock(found[item].Quantity, found[item].Quantity2, found[item].Quantity3,
                line.Unit == MaterialUnit.Second ? line.Quantity : line.Quantity2, line.Unit == MaterialUnit.Third ? line.Quantity : line.Quantity3);
    }

    /// <summary>ما في المستودع لكل سطر من المحضر.</summary>
    private async Task<Dictionary<StockCountItem, StockOnHand.Row>> MatchAsync(
        StockCount count, Guid storeId, Dictionary<Guid, Material> cards, CancellationToken ct)
    {
        (await stores.GetRequiredAsync(storeId, ct)).EnsureHoldsMaterials();
        var ids = cards.Keys.ToList();
        var rows = (await stock.GetAsync(storeId, count.Date, materials.Query().Where(m => ids.Contains(m.Id)), ct)).ToLookup(r => r.MaterialId);
        return count.Items.ToDictionary(i => i, i =>
        {
            if (rows[i.MaterialId].FirstOrDefault(r => r.IsFor(i.MaterialId, i.ExpireDate, i.SerialNumber)) is { } row)
                return row;
            // كمية إجمالية لمادة موجودة بتواريخ أو أرقام: مقارنتها بالصفر تضاعف الموجود
            if (i.ExpireDate == Entity.NoDate && i.SerialNumber.Length == 0 && rows[i.MaterialId].Any())
                throw new DomainException("StockCountItem", Messages.StockCountDetailRequired, cards[i.MaterialId]);
            return new StockOnHand.Row(i.MaterialId, i.ExpireDate, i.SerialNumber, 0, 0, 0);
        });
    }

    /// <summary>المحضر الذي سُوّي لا يتغير حتى تُلغى تسويته.</summary>
    private async Task<StockCount> GetOpenAsync(Guid id, CancellationToken ct)
    {
        var count = await counts.GetRequiredAsync(id, ct);
        return (await AdjustmentIdsAsync(id, ct)).Count == 0
            ? count
            : throw new DomainException("StockCountAdjusted", Messages.StockCountAdjusted, count.Number);
    }

    private Task<List<Guid>> AdjustmentIdsAsync(Guid countId, CancellationToken ct) => (
        from o in origins.Query()
        join b in bills.Query() on o.BillId equals b.Id
        join t in types.Query() on b.BillTypeId equals t.Id
        where o.ParentId == countId
        orderby t.IsInput descending
        select b.Id).ToListAsync(ct);

    // ── التسوية ──────────────────────────────────────────────────────────────

    public Task<StockAdjustmentResult> AdjustAsync(Guid id, Guid storeId, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var count = await GetOpenAsync(id, ct);
            var cards = await materials.LoadRequiredAsync(count.Items.Select(i => i.MaterialId), ct);
            // قد تُدخل فواتير بعد حفظ المحضر، فيُعاد حساب الفرق
            foreach (var (item, row) in await MatchAsync(count, storeId, cards, ct))
                item.RefreshStock(row.Quantity, row.Quantity2, row.Quantity3);
            var different = count.Items.Where(i => Math.Abs(i.Difference) > Tolerance.Quantity).OrderBy(i => i.Number).ToList();
            if (different.Count == 0)
                throw new DomainException("StockCountMatches", Messages.StockCountMatches, count.Number);

            var options = await settings.Query().FirstOrDefaultAsync(s => s.StoreId == storeId, ct)
                ?? await settings.Query().FirstOrDefaultAsync(s => s.StoreId == Guid.Empty, ct)
                ?? new InventoryAdjustmentSettings(storeId, 0);
            var input = await AddBillAsync(count, storeId, SideOf(options, isInput: true), StoreInNumber,
                different.FindAll(i => i.Difference > 0), cards, ct);
            var output = await AddBillAsync(count, storeId, SideOf(options, isInput: false), StoreOutNumber,
                different.FindAll(i => i.Difference < 0), cards, ct);
            var warnings = await billService.InOrderAsync(() => CompleteAsync(input), () => CompleteAsync(output), ct);
            return new StockAdjustmentResult(input?.Bill.Id, output?.Bill.Id, warnings);

            async Task<IReadOnlyList<DomainWarning>> CompleteAsync((Bill Bill, BillType Type)? side) =>
                side is { } s ? await billService.CompleteAsync(s.Bill, s.Type, ct) : [];
        }, ct);

    public Task CancelAdjustmentAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await counts.GetRequiredAsync(id, ct);
            foreach (var billId in Enumerable.Reverse(await AdjustmentIdsAsync(id, ct)))
            {
                var bill = await bills.GetRequiredAsync(billId, ct);
                await billService.RemoveAsync(bill, await types.GetRequiredAsync(bill.BillTypeId, ct), isGeneratedFromAssembly: false, ct);
            }
            return true;
        }, ct);

    private async Task<(Bill Bill, BillType Type)?> AddBillAsync(
        StockCount count, Guid storeId, StockAdjustmentSide side, int systemNumber, List<StockCountItem> items, Dictionary<Guid, Material> cards,
        CancellationToken ct)
    {
        if (items.Count == 0)
            return null;
        var type = side.BillTypeId != Guid.Empty
            ? await types.GetRequiredAsync(side.BillTypeId, ct)
            : await types.Query().FirstOrDefaultAsync(t => t.Group == BillTypeGroup.System && t.SortNumber == systemNumber, ct)
                ?? throw new DomainException("StockCountSettings", Messages.StockCountSettingsRequired);

        // الأرقام التسلسلية للمادة نفسها في قلم واحد
        var lines = items.GroupBy(i => i.SerialNumber.Length > 0 ? (i.MaterialId, i.ExpireDate, Guid.Empty) : (i.MaterialId, i.ExpireDate, i.Id))
            .Select(g => new BillItemRequest
            {
                MaterialId = g.Key.MaterialId, Quantity = Math.Abs(g.Sum(i => i.Difference)),
                Quantity2 = cards[g.Key.MaterialId].HasVariableFactor(MaterialUnit.Second) ? Math.Abs(g.Sum(i => i.Quantity2 - i.StockQuantity2)) : null,
                Quantity3 = cards[g.Key.MaterialId].HasVariableFactor(MaterialUnit.Third) ? Math.Abs(g.Sum(i => i.Quantity3 - i.StockQuantity3)) : null,
                ExpireDate = DateOrNull(g.Key.ExpireDate), SerialNumbers = [.. g.Select(i => i.SerialNumber).Where(s => s.Length > 0)]
            });
        var bill = await billService.AddAsync(type, new BillRequest
        {
            BillTypeId = type.Id, Date = count.Date, StoreId = storeId, Items = [.. lines],
            CostCenterId = side.CostCenterId == Guid.Empty ? null : side.CostCenterId, PaymentMethod = side.PaymentMethod,
            CustomerId = side.CustomerId, Notes = string.Format(Messages.NoteStockCount, count.Number)
        }, null, ct, side.Price);
        bill.Update(vendorNumber: side.VendorNumber, salesmanNumber: side.SalesmanNumber);

        var origin = new BillSource(count.Id);
        origin.Update(billId: bill.Id, parentNumber: count.Number);
        await origins.AddAsync(origin, ct);
        return (bill, type);
    }

    // ── إعداد فاتورتي التسوية ────────────────────────────────────────────────

    public async Task<IReadOnlyList<StockAdjustmentSettingsResponse>> GetSettingsAsync(CancellationToken ct = default) =>
        (await settings.Query().AsNoTracking().OrderBy(s => s.Number).ToListAsync(ct))
            .ConvertAll(s => new StockAdjustmentSettingsResponse(s.StoreId, SideOf(s, isInput: true), SideOf(s, isInput: false)));

    public Task SaveSettingsAsync(Guid storeId, StockAdjustmentSettingsRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            if (storeId != Guid.Empty)
                (await stores.GetRequiredAsync(storeId, ct)).EnsureHoldsMaterials();
            var (input, output) = (request.In ?? new(), request.Out ?? new());
            await customers.LoadRequiredAsync(Given(input.CustomerId, output.CustomerId), ct);
            await costCenters.LoadRequiredAsync(Given(input.CostCenterId, output.CostCenterId), ct);

            var saved = await settings.Query().FirstOrDefaultAsync(s => s.StoreId == storeId, ct);
            if (saved is null)
                await settings.AddAsync(saved = new InventoryAdjustmentSettings(storeId,
                    await settings.Query().NextNumberAsync(s => s.Number, ct)), ct);
            saved.SetBillTypes(await FindTypeAsync(input.BillTypeId), await FindTypeAsync(output.BillTypeId));
            saved.UpdateInput(input.CostCenterId, input.VendorNumber, input.SalesmanNumber, input.Price, input.CustomerId, input.PaymentMethod);
            saved.UpdateOutput(output.CostCenterId, output.VendorNumber, output.SalesmanNumber, output.Price, output.CustomerId, output.PaymentMethod);
            return true;

            async Task<BillType?> FindTypeAsync(Guid? id) => id is { } given ? await types.GetRequiredAsync(given, ct) : null;
            static IEnumerable<Guid> Given(params Guid?[] ids) => ids.OfType<Guid>().Where(i => i != Guid.Empty);
        }, ct);

    public Task DeleteSettingsAsync(Guid storeId, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            settings.RemoveRange(await settings.Query().Where(s => s.StoreId == storeId).ToListAsync(ct));
            return true;
        }, ct);

    private static StockAdjustmentSide SideOf(InventoryAdjustmentSettings s, bool isInput) => isInput
        ? new StockAdjustmentSide(s.InBillTypeId, s.InCostCenterId, s.InPrice, s.InCustomerId, s.InPaymentMethod, s.InVendor, s.InSalesman)
        : new StockAdjustmentSide(s.OutBillTypeId, s.OutCostCenterId, s.OutPrice, s.OutCustomerId, s.OutPaymentMethod, s.OutVendor, s.OutSalesman);

    private static DateTime? DateOrNull(DateTime date) => date == Entity.NoDate ? null : date;

    private static string? TextOrNull(string text) => text.Length == 0 ? null : text;
}
