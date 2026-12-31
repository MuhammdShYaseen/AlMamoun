using AlMamoun.Application.Bills;
using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Contracts.DTOs.Stores;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Inventory.Stores;

namespace AlMamoun.Application.Stores;

/// <summary>
/// المناقلات بين المستودعات. كل مناقلة فاتورتان، إخراج وإدخال، برقم واحد، تُحفظان وتُرحّلان وتُحذفان معاً.
/// المصدر: prcTransfer_Check و prcDistGenOrderTransfer و trg_bu000_delete.
/// </summary>
public sealed class StoreTransferService(
    IRepository<StoreTransfer> transfers,
    IRepository<StoreTransferType> transferTypes,
    IRepository<Bill> bills,
    IRepository<BillType> types,
    BillService billService,
    BranchAccess branches,
    DocumentAccess access,
    IUnitOfWork unitOfWork) : IStoreTransferService
{
    /// <summary>إحدى فاتورتي المناقلة مع نمطها.</summary>
    private sealed record Side(Bill Bill, BillType Type);

    // ── القراءة ──────────────────────────────────────────────────────────────

    public async Task<StoreTransferResponse> GetAsync(Guid id, CancellationToken ct = default)
    {
        var transfer = await transfers.GetRequiredAsync(id, ct);
        var (output, input) = (await billService.GetAsync(transfer.OutBillId, ct), await billService.GetAsync(transfer.InBillId, ct));
        var type = await FindTypeAsync(output.BillTypeId, input.BillTypeId, ct);
        return new StoreTransferResponse(id, type?.Id ?? Guid.Empty, output, input);
    }

    public async Task<PagedResult<StoreTransferSummary>> GetListAsync(
        Guid? typeId = null, Guid? storeId = null, Guid? materialId = null, DateTime? from = null, DateTime? to = null, bool? isPosted = null,
        Guid? branchId = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
    {
        var visible = await access.VisibleAsync(bills.Query(), ct);
        var sides =
            from t in transfers.Query()
            join output in visible on t.OutBillId equals output.Id
            join input in bills.Query() on t.InBillId equals input.Id
            select new { t.Id, Out = output, In = input };
        if (typeId is not null)
            sides = sides.Where(s => transferTypes.Query().Any(t => t.Id == typeId && t.OutTypeId == s.Out.BillTypeId && t.InTypeId == s.In.BillTypeId));
        if (storeId is not null)
            sides = sides.Where(s => s.Out.StoreId == storeId || s.In.StoreId == storeId
                || s.Out.Items.Any(i => i.StoreId == storeId) || s.In.Items.Any(i => i.StoreId == storeId));
        if (materialId is not null)
            sides = sides.Where(s => s.Out.Items.Any(i => i.MaterialId == materialId));
        var found = await sides
            .Where(s => (from == null || s.Out.Date >= from) && (to == null || s.Out.Date <= to))
            .Where(s => isPosted == null || s.Out.IsPosted == isPosted)
            .Where(s => branchId == null || s.Out.BranchId == branchId || s.In.BranchId == branchId)
            .OrderByDescending(s => s.Out.Date).ThenByDescending(s => s.Out.Number)
            .Select(s => new StoreTransferSummary(s.Id, s.Out.Number, s.Out.Date, s.Out.Id, s.In.Id, s.Out.BillTypeId, s.In.BillTypeId,
                s.Out.StoreId, s.In.StoreId, s.Out.Total, s.Out.IsPosted, s.Out.BranchId, s.In.BranchId, s.Out.Notes))
            .ToPagedAsync(page, pageSize, ct);
        var hidden = await access.WithoutPricesAsync(found.Items.Select(i => i.OutBillId), ct);
        return found with { Items = [.. found.Items.Select(i => hidden.Contains(i.OutBillId) ? i with { Total = 0 } : i)] };
    }

    // ── الحفظ والحذف ─────────────────────────────────────────────────────────

    public Task<SaveResult> CreateAsync(StoreTransferRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () => (await AddAsync(request, ct)).Result, ct);

    /// <summary>يعمل داخل IUnitOfWork.ExecuteAsync، ويستعمله أيضاً توليد المناقلات من الطلبيات.</summary>
    internal async Task<(SaveResult Result, Guid OutBillId)> AddAsync(StoreTransferRequest request, CancellationToken ct)
    {
        var type = await transferTypes.GetRequiredAsync(request.TypeId, ct);
        var (outType, inType) = (await types.GetRequiredAsync(type.OutTypeId, ct), await types.GetRequiredAsync(type.InTypeId, ct));
        var fromBranch = await branches.ResolveAsync(request.BranchId, outType.DefaultBranchId, ct);
        var toBranch = await branches.ResolveAsync(request.ToBranchId ?? request.BranchId, inType.DefaultBranchId, ct);
        var number = await NextNumberAsync(outType, fromBranch, inType, toBranch, ct);

        var output = await billService.AddAsync(outType, ToOutBill(type, outType, request, fromBranch), number, ct,
            prices: (await billService.RulesForNewAsync(outType, null, ct)).Prices);
        var input = await billService.AddAsync(inType, ToInBill(type, inType, request, toBranch, new Side(output, outType)), number, ct);
        StoreTransfer.EnsureStoresDiffer(output, input);
        var transfer = new StoreTransfer(output.Id, input.Id);
        await transfers.AddAsync(transfer, ct);

        // الإخراج أولاً: الرقم التسلسلي لا يدخل مستودعاً قبل أن يخرج من الآخر
        return (new SaveResult(transfer.Id, number, await billService.InOrderAsync(
            () => billService.CompleteAsync(output, outType, ct), () => billService.CompleteAsync(input, inType, ct), ct)), output.Id);
    }

    public Task<SaveResult> UpdateAsync(Guid id, StoreTransferRequest request, CancellationToken ct = default) =>
        ChangeAsync(id, async (output, input) =>
        {
            var type = await FindTypeAsync(output.Type.Id, input.Type.Id, ct) ?? throw RepositoryExtensions.NotFound<StoreTransferType>();
            var fromBranch = await branches.ResolveAsync(request.BranchId, output.Bill.BranchId, ct);
            var toBranch = await branches.ResolveAsync(request.ToBranchId ?? request.BranchId, input.Bill.BranchId, ct);
            var isMoved = fromBranch != output.Bill.BranchId || toBranch != input.Bill.BranchId;
            // الفاتورتان القادمتان برقمين مختلفين تأخذان رقماً واحداً
            int? number = isMoved || output.Bill.Number != input.Bill.Number
                ? await NextNumberAsync(output.Type, fromBranch, input.Type, toBranch, ct)
                : null;

            var outRules = await billService.RulesForChangeAsync(output.Bill, output.Type, null, ct);
            var inRules = await billService.RulesForChangeAsync(input.Bill, input.Type, null, ct);
            var inState = await billService.ClearAsync(input.Bill, input.Type, ct);
            var outState = await billService.ClearAsync(output.Bill, output.Type, ct);
            if (isMoved)
                (outState, inState) = (outState with { EntryNumber = null }, inState with { EntryNumber = null });
            await billService.RefillAsync(output.Bill, output.Type, outRules.Keep(ToOutBill(type, output.Type, request, fromBranch)), fromBranch, number, ct,
                outRules.Prices);
            await billService.RefillAsync(input.Bill, input.Type, inRules.Keep(ToInBill(type, input.Type, request, toBranch, output)), toBranch, number, ct);
            StoreTransfer.EnsureStoresDiffer(output.Bill, input.Bill);
            return await billService.InOrderAsync(
                () => billService.RestoreAsync(output.Bill, output.Type, outState, ct),
                () => billService.RestoreAsync(input.Bill, input.Type, inState, ct), ct);
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var transfer = await transfers.GetRequiredAsync(id, ct);
            // قد تأتي من البرنامج الأصلي مناقلة ضاعت إحدى فاتورتيها، فتُحذف الباقية. المصدر: prcCheckDB_Missing_Transfer_Bill
            foreach (var billId in new[] { transfer.InBillId, transfer.OutBillId })
                if (await bills.GetByIdAsync(billId, ct) is { } bill)
                    await billService.RemoveAsync(bill, await types.GetRequiredAsync(bill.BillTypeId, ct),
                        isGeneratedFromAssembly: transfer.FinalBillId != Guid.Empty, ct);
            transfers.Remove(transfer);
            return true;
        }, ct);

    // ── الترحيل والقيد ───────────────────────────────────────────────────────

    public Task<SaveResult> PostAsync(Guid id, CancellationToken ct = default) =>
        ChangeAsync(id, (output, input) => billService.InOrderAsync(
            () => billService.PostAsync(output.Bill, output.Type, ct), () => billService.PostAsync(input.Bill, input.Type, ct), ct), ct);

    public Task<SaveResult> UnpostAsync(Guid id, CancellationToken ct = default) =>
        ChangeAsync(id, (output, input) => billService.InOrderAsync(
            () => billService.UnpostAsync(input.Bill, input.Type, ct), () => billService.UnpostAsync(output.Bill, output.Type, ct), ct), ct);

    public Task<SaveResult> GenerateEntryAsync(Guid id, CancellationToken ct = default) =>
        ChangeAsync(id, (output, input) => billService.InOrderAsync(
            () => billService.ReplaceEntryAsync(output.Bill, output.Type, ct), () => billService.ReplaceEntryAsync(input.Bill, input.Type, ct), ct), ct);

    // ── أدوات ────────────────────────────────────────────────────────────────

    private Task<SaveResult> ChangeAsync(Guid id, Func<Side, Side, Task<IReadOnlyList<DomainWarning>>> change, CancellationToken ct) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var transfer = await transfers.GetRequiredAsync(id, ct);
            var (output, input) = (await LoadAsync(transfer.OutBillId), await LoadAsync(transfer.InBillId));
            var warnings = await change(output, input);
            return new SaveResult(id, output.Bill.Number, warnings);

            async Task<Side> LoadAsync(Guid billId)
            {
                var bill = await bills.GetRequiredAsync(billId, ct);
                return new Side(bill, await types.GetRequiredAsync(bill.BillTypeId, ct));
            }
        }, ct);

    private Task<StoreTransferType?> FindTypeAsync(Guid outTypeId, Guid inTypeId, CancellationToken ct) =>
        transferTypes.Query().FirstOrDefaultAsync(t => t.OutTypeId == outTypeId && t.InTypeId == inTypeId, ct);

    /// <summary>رقم غير مستعمل في أي من النمطين.</summary>
    private async Task<int> NextNumberAsync(BillType outType, Guid fromBranch, BillType inType, Guid toBranch, CancellationToken ct) =>
        Math.Max(await billService.NextNumberAsync(outType.Id, fromBranch, ct), await billService.NextNumberAsync(inType.Id, toBranch, ct));

    private static BillRequest ToOutBill(StoreTransferType type, BillType outType, StoreTransferRequest r, Guid branchId)
    {
        foreach (var i in r.Items)
            type.EnsureCarries(i.Discount, i.Extra, i.Class);
        foreach (var a in r.Adjustments)
            type.EnsureCarries(a.Discount, a.Extra, null);
        return ToBill(outType, r, branchId, r.FromStoreId, r.CostCenterId, [.. r.Items.Select(i => ToItem(i, i.Price, i.FromStoreId,
            type.DiscountBelongsToOut, type.ExtraBelongsToOut, type.ClassBelongsToOut))], type.DiscountBelongsToOut, type.ExtraBelongsToOut);
    }

    /// <param name="output">فاتورة الإخراج بعد تعبئتها: القلم الذي لم يُرسل سعره يدخل بالسعر الذي خرج به.</param>
    private static BillRequest ToInBill(StoreTransferType type, BillType inType, StoreTransferRequest r, Guid branchId, Side output) =>
        ToBill(inType, r, branchId, r.ToStoreId, r.ToCostCenterId ?? r.CostCenterId, [.. r.Items.Zip(output.Bill.Items, (i, o) => ToItem(i,
            i.Price ?? o.Price * (output.Type.VatSystem == VatSystem.Included ? 1 + o.VatRatio / 100 : 1) / output.Bill.CurrencyRate,
            i.ToStoreId, type.DiscountBelongsToIn, type.ExtraBelongsToIn, type.ClassBelongsToIn))], type.DiscountBelongsToIn, type.ExtraBelongsToIn);

    private static BillRequest ToBill(
        BillType type, StoreTransferRequest r, Guid branchId, Guid? storeId, Guid? costCenterId, IReadOnlyList<BillItemRequest> items,
        bool withDiscount, bool withExtra) => new()
    {
        BillTypeId = type.Id, Date = r.Date, StoreId = storeId, CostCenterId = costCenterId, BranchId = branchId,
        CurrencyId = r.CurrencyId, CurrencyRate = r.CurrencyRate, Notes = r.Notes, CustomFields = r.CustomFields, Items = items,
        Adjustments = [.. r.Adjustments
            .Select(a => a with { Discount = withDiscount ? a.Discount : 0, Extra = withExtra ? a.Extra : 0 })
            .Where(a => a.Discount != 0 || a.Extra != 0)]
    };

    private static BillItemRequest ToItem(
        StoreTransferItemRequest i, decimal? price, Guid? storeId, bool withDiscount, bool withExtra, bool withClass) => new()
    {
        MaterialId = i.MaterialId, Quantity = i.Quantity, Price = price, Unit = i.Unit, UnitFactor = i.UnitFactor,
        Quantity2 = i.Quantity2, Quantity3 = i.Quantity3, Discount = withDiscount ? i.Discount : 0, Extra = withExtra ? i.Extra : 0,
        StoreId = storeId, Class = withClass ? i.Class : null, ExpireDate = i.ExpireDate, SerialNumbers = i.SerialNumbers, Notes = i.Notes
    };
}
