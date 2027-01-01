using AlMamoun.Application.Security;
using System.Linq.Expressions;
using AlMamoun.Application.Bills;
using AlMamoun.Application.Stores;
using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Contracts.DTOs.Costing;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Inventory.Costing;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Costing;

/// <summary>
/// بطاقات إعادة تكليف المواد. البطاقة تخرج الكمية الموجودة بكلفتها، وتعيدها بالكلفة الجديدة، فيتغير السعر الوسطي ولا تتغير الكمية.
/// </summary>
public sealed class MaterialRecostService(
    IRepository<MaterialRecost> recosts,
    IRepository<Material> materials,
    IRepository<StoreBalance> balances,
    IRepository<Store> stores,
    IRepository<Bill> bills,
    IRepository<BillType> types,
    StockOnHand stock,
    StockMovements stockMovements,
    BillService billService,
    BranchAccess branches,
    DocumentAccess access,
    IUnitOfWork unitOfWork) : IMaterialRecostService
{
    /// <summary>نمطا البطاقة: مجموعة الإدخال نفسها للاثنين، ورقمهما صفر. أنماط المناقلات أرقامها تبدأ من 1.</summary>
    internal static readonly Expression<Func<BillType, bool>> IsRecostType = t => t.Group == BillTypeGroup.TransferInput && t.SortNumber == 0;

    public async Task<PagedResult<MaterialRecostSummary>> GetListAsync(
        DateTime? from = null, DateTime? to = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
    {
        await EnsureAsync(PermissionOperation.Browse, ct);
        return await (await SummariesAsync(ct)).Where(c => (from == null || c.Date >= from) && (to == null || c.Date <= to))
            .OrderByDescending(c => c.Date).ThenByDescending(c => c.Number)
            .Select(c => new MaterialRecostSummary(c.Id, c.Number, c.Date, c.StoreId, c.BranchId, c.OutBillId, c.InBillId, c.OldValue, c.NewValue))
            .ToPagedAsync(page, pageSize, ct);
    }

    private Task EnsureAsync(PermissionOperation operation, CancellationToken ct) => access.EnsureAsync(PermissionSubject.MaterialCostCard, operation, 1, ct);

    public async Task<MaterialRecostDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        await EnsureAsync(PermissionOperation.Browse, ct);
        var c = await (await SummariesAsync(ct)).FirstOrDefaultAsync(c => c.Id == id, ct) ?? throw RepositoryExtensions.NotFound<MaterialRecost>();
        var (output, input) = (await bills.GetRequiredAsync(c.OutBillId, ct), await bills.GetRequiredAsync(c.InBillId, ct));
        var cards = await materials.LoadRequiredAsync(output.Items.Select(i => i.MaterialId), ct);
        return new MaterialRecostDetails(
            new MaterialRecostSummary(c.Id, c.Number, c.Date, c.StoreId, c.BranchId, c.OutBillId, c.InBillId, c.OldValue, c.NewValue), output.Notes,
            [
                .. from i in output.Items.OrderBy(i => i.Number)
                   group i by i.MaterialId into g
                   let card = cards[g.Key]
                   select new MaterialRecostItem(card.Id, card.Code, LocalName.Of(card.Name, card.LatinName), g.Sum(i => i.Quantity),
                       g.First().UnitPrice(card), input.Items.First(i => i.MaterialId == g.Key).UnitPrice(card))
            ]);
    }

    public Task<SaveResult> CreateAsync(MaterialRecostRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await EnsureAsync(PermissionOperation.Enter, ct);
            var (date, storeId) = (request.Date ?? DateTime.Today, request.StoreId ?? Guid.Empty);
            var cards = await materials.LoadRequiredAsync(request.Items.Select(i => i.MaterialId), ct);
            if (request.Items.FirstOrDefault(i => i.Cost <= 0) is not null)
                throw new DomainException("NotPositive", Messages.ValueNotPositive, nameof(MaterialRecostLine.Cost));
            if (cards.Count != request.Items.Count || cards.Count == 0)
                throw new DomainException("RecostItems", Messages.RecostItemsInvalid);
            var costs = request.Items.ToDictionary(i => i.MaterialId, i => i.Cost);
            var lines = await GetLinesAsync(storeId, date, cards, ct);

            var (outType, inType) = (await GetTypeAsync(BillKind.Output, ct), await GetTypeAsync(BillKind.Input, ct));
            var branchId = await branches.ResolveAsync(request.BranchId, outType.DefaultBranchId, ct);
            var number = Math.Max(await billService.NextNumberAsync(outType.Id, branchId, ct), await billService.NextNumberAsync(inType.Id, branchId, ct));
            // الإخراج بلا سعر يأخذ الكلفة الحالية
            var output = await billService.AddAsync(outType, ToBill(outType, lines), number, ct);
            var input = await billService.AddAsync(inType, ToBill(inType, [.. lines.Select(l => l with { Price = costs[l.MaterialId] })]), number, ct);
            var card = new MaterialRecost(await recosts.Query().NextNumberAsync(r => r.Number, ct), date, storeId, branchId, output.Id, input.Id);
            await recosts.AddAsync(card, ct);
            return new SaveResult(card.Id, card.Number, await billService.InOrderAsync(
                () => billService.CompleteAsync(output, outType, ct), () => billService.CompleteAsync(input, inType, ct), ct));

            BillRequest ToBill(BillType type, IReadOnlyList<BillItemRequest> items) => new()
            {
                BillTypeId = type.Id, Date = date, StoreId = storeId, BranchId = branchId, Notes = request.Notes, Items = items
            };
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await EnsureAsync(PermissionOperation.Delete, ct);
            var card = await recosts.GetRequiredAsync(id, ct);
            var materialIds = new HashSet<Guid>();
            foreach (var billId in new[] { card.InBillId, card.OutBillId })
                if (await bills.GetByIdAsync(billId, ct) is { } bill)
                {
                    materialIds.UnionWith(bill.Items.Select(i => i.MaterialId));
                    await billService.RemoveAsync(bill, await types.GetRequiredAsync(bill.BillTypeId, ct), isGeneratedFromAssembly: false, ct);
                }
            recosts.Remove(card);
            await unitOfWork.SaveChangesAsync(ct);

            // إخراج الكمية كلها لا يُبقي ما يُحسب منه الوسطي القديم، فيُعاد حسابه من الفواتير
            var cards = await materials.LoadRequiredAsync(materialIds, ct);
            var movements = await stockMovements.LoadAsync(cards, null, DateTime.MaxValue.Date.AddDays(-1), ct);
            foreach (var material in cards.Values)
                if (AverageCost.Of(movements[material.Id]) is > 0 and var average)
                    material.CorrectAveragePrice(average);
            return true;
        }, ct);

    /// <summary>كل ما في المستودع من المواد، أو في كل المستودعات، بتواريخ صلاحيته وأرقامه التسلسلية.</summary>
    private async Task<List<BillItemRequest>> GetLinesAsync(Guid storeId, DateTime date, Dictionary<Guid, Material> cards, CancellationToken ct)
    {
        var ids = cards.Keys.ToList();
        if (storeId != Guid.Empty)
            (await stores.GetRequiredAsync(storeId, ct)).EnsureHoldsMaterials();
        var storeIds = storeId != Guid.Empty
            ? [storeId]
            : await balances.Query().Where(b => ids.Contains(b.MaterialId)).Select(b => b.StoreId).Distinct().ToListAsync(ct);

        var lines = new List<BillItemRequest>();
        foreach (var store in storeIds)
            foreach (var g in (await stock.GetAsync(store, date, materials.Query().Where(m => ids.Contains(m.Id)), ct)).Where(r => r.Quantity > Tolerance.Quantity)
                         .GroupBy(r => (r.MaterialId, r.ExpireDate, HasSerial: r.Serial.Length > 0)))
                lines.Add(new BillItemRequest
                {
                    MaterialId = g.Key.MaterialId, StoreId = store, Quantity = g.Sum(r => r.Quantity),
                    Quantity2 = cards[g.Key.MaterialId].HasVariableFactor(MaterialUnit.Second) ? g.Sum(r => r.Quantity2) : null,
                    Quantity3 = cards[g.Key.MaterialId].HasVariableFactor(MaterialUnit.Third) ? g.Sum(r => r.Quantity3) : null,
                    ExpireDate = g.Key.ExpireDate == Entity.NoDate ? null : g.Key.ExpireDate,
                    SerialNumbers = [.. g.Select(r => r.Serial).Where(s => s.Length > 0)]
                });
        if (cards.Values.FirstOrDefault(m => lines.TrueForAll(l => l.MaterialId != m.Id)) is { } missing)
            throw new DomainException("RecostStock", Messages.RecostNoStock, missing);
        return lines;
    }

    /// <summary>يُنشأ النمطان عند أول بطاقة. يبقيان بلا قيد حتى تُحدد حساباتهما من أنماط الفواتير.</summary>
    private async Task<BillType> GetTypeAsync(BillKind kind, CancellationToken ct)
    {
        if (await types.Query().Where(IsRecostType).FirstOrDefaultAsync(t => t.Kind == kind, ct) is { } type)
            return type;
        type = new BillType(kind == BillKind.Input ? MaterialRecost.InTypeName : MaterialRecost.OutTypeName);
        type.UseDefaultsOf(kind);
        // إعادة الترحيل ترتّب فواتير اليوم بأثرها على الكلفة ثم بالأولوية، فيجب أن يسبق الإخراج الإدخال هنا وفي البرنامج الأصلي
        type.Update(group: BillTypeGroup.TransferInput, sortNumber: 0, sortFlag: kind == BillKind.Input ? 1 : 0);
        type.SetPosting(noEntry: true);
        type.SetEffects(affectsCostPrice: true);
        await types.AddAsync(type, ct);
        return type;
    }

    private sealed class Summary
    {
        public Guid Id { get; init; }
        public int Number { get; init; }
        public DateTime Date { get; init; }
        public Guid StoreId { get; init; }
        public Guid BranchId { get; init; }
        public Guid OutBillId { get; init; }
        public Guid InBillId { get; init; }
        public decimal OldValue { get; init; }
        public decimal NewValue { get; init; }
    }

    private async Task<IQueryable<Summary>> SummariesAsync(CancellationToken ct) =>
        from r in await access.InBranchesAsync(recosts.Query(), ct)
        join output in bills.Query() on r.OutBillId equals output.Id
        join input in bills.Query() on r.InBillId equals input.Id
        select new Summary
        {
            Id = r.Id, Number = r.Number, Date = r.Date, StoreId = r.StoreId, BranchId = r.BranchId, OutBillId = r.OutBillId, InBillId = r.InBillId,
            OldValue = output.Total, NewValue = input.Total
        };
}
