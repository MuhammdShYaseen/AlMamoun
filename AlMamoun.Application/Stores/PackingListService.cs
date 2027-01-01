using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Stores;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.PackingLists;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Stores;

/// <summary>قوائم التعبئة. المصدر: trg_Km000_delete، وهو كل ما في الأصل عنها.</summary>
public sealed class PackingListService(
    IRepository<PackingList> lists,
    IRepository<Bill> bills,
    IRepository<Material> materials,
    BranchAccess branches,
    DocumentAccess documents,
    IUnitOfWork unitOfWork) : IPackingListService
{
    public async Task<PagedResult<PackingListSummary>> GetListAsync(
        Guid? billId = null, Guid? materialId = null, DateTime? from = null, DateTime? to = null, string? search = null, Guid? branchId = null,
        int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        await (
            from l in await documents.InBranchesAsync(lists.Query(), ct)
            join b in bills.Query() on l.BillId equals b.Id into linked
            from bill in linked.DefaultIfEmpty()
            where (billId == null || l.BillId == billId) && (branchId == null || l.BranchId == branchId)
                && (@from == null || l.Date >= @from) && (to == null || l.Date <= to)
                && (search == null || l.Code.Contains(search) || l.Notes.Contains(search))
                && (materialId == null || l.Items.Any(i => i.MaterialId == materialId))
            orderby l.Date descending, l.Number descending
            select new PackingListSummary(l.Id, l.Number, l.Code, l.Date, bill == null ? null : bill.Id, bill == null ? null : bill.Number,
                l.TotalCartons, l.TotalQuantity, l.BranchId, l.Notes)).ToPagedAsync(page, pageSize, ct);

    public async Task<PackingListDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var l = await lists.GetRequiredAsync(id, ct);
        await documents.EnsureBranchAsync(l.BranchId, PermissionOperation.Browse, ct);
        // قد تأتي من البرنامج الأصلي قائمة حُذفت فاتورتها
        var bill = l.BillId == Guid.Empty ? null : await bills.GetByIdAsync(l.BillId, ct);
        var cards = await materials.LoadRequiredAsync(l.Items.Select(i => i.MaterialId).Concat(bill?.Items.Select(i => i.MaterialId) ?? []), ct);
        return new PackingListDetails(
            new PackingListSummary(l.Id, l.Number, l.Code, l.Date, bill?.Id, bill?.Number, l.TotalCartons, l.TotalQuantity, l.BranchId, l.Notes),
            l.Items.Sum(i => i.TotalWeight),
            [
                .. from i in l.Items
                   orderby i.Number
                   let card = cards[i.MaterialId]
                   select new PackingListItemResponse(i.Number, card.Code, LocalName.Of(card.Name, card.LatinName), i.TotalQuantity, ToLine(i))
            ],
            bill is null ? [] : Compare(l, bill, cards),
            [l.Number1, l.Number2, l.Number3, l.Number4, l.Number5], [l.Str1, l.Str2, l.Str3, l.Str4],
            [DateOrNull(l.Date1), DateOrNull(l.Date2), DateOrNull(l.Date3)]);
    }

    public Task<Guid> CreateAsync(PackingListRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var bill = await FindBillAsync(request.BillId, ct);
            var branchId = await branches.ResolveAsync(request.BranchId, bill?.BranchId ?? Guid.Empty, ct);
            var list = new PackingList(await NextNumberAsync(branchId, ct), bill?.Date ?? DateTime.Today, branchId);
            await ApplyAsync(list, request with { Items = request.Items ?? [] }, ct);
            await lists.AddAsync(list, ct);
            return list.Id;
        }, ct);

    public Task UpdateAsync(Guid id, PackingListRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var list = await lists.GetRequiredAsync(id, ct);
            await documents.EnsureBranchAsync(list.BranchId, PermissionOperation.Modify, ct);
            await FindBillAsync(request.BillId, ct);
            var branchId = await branches.ResolveAsync(request.BranchId, list.BranchId, ct);
            // لكل فرع أرقامه
            if (branchId != list.BranchId)
                list.MoveToBranch(branchId, await NextNumberAsync(branchId, ct));
            await ApplyAsync(list, request, ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var list = await lists.GetRequiredAsync(id, ct);
            await documents.EnsureBranchAsync(list.BranchId, PermissionOperation.Delete, ct);
            lists.Remove(list);
            return true;
        }, ct);

    // ── أدوات ────────────────────────────────────────────────────────────────

    private Task<int> NextNumberAsync(Guid branchId, CancellationToken ct) =>
        lists.Query().Where(l => branchId == Guid.Empty || l.BranchId == branchId).NextNumberAsync(l => l.Number, ct);

    private async Task<Bill?> FindBillAsync(Guid? billId, CancellationToken ct) =>
        billId is { } id && id != Guid.Empty ? await bills.GetRequiredAsync(id, ct) : null;

    private async Task ApplyAsync(PackingList list, PackingListRequest r, CancellationToken ct)
    {
        list.Update(r.Code, r.Date, r.Notes, r.BillId);
        list.SetFreeFields(r.Numbers, r.Texts, r.Dates);
        if (r.Items is null)
            return;
        var cards = await materials.LoadRequiredAsync(r.Items.Select(i => i.MaterialId), ct);
        await branches.EnsureCardsAllowedAsync(list.BranchId, cards.Values, ct);
        var items = new List<PackingListItem>();
        foreach (var i in r.Items)
        {
            var item = new PackingListItem(cards[i.MaterialId], i.Unit, i.Quantity, i.FromCarton, i.ToCarton ?? i.FromCarton, i.Weight,
                i.Length, i.Width, i.Height, i.Notes);
            item.SetFreeFields(i.Numbers, i.Texts, i.Dates);
            items.Add(item);
        }
        list.SetItems(items, i => cards[i.MaterialId].UnitFactor(i.Unit));
    }

    private static List<PackingDifference> Compare(PackingList list, Bill bill, Dictionary<Guid, Material> cards)
    {
        var packed = list.Items.ToLookup(i => i.MaterialId, i => i.TotalQuantity * cards[i.MaterialId].UnitFactor(i.Unit));
        var billed = bill.Items.ToLookup(i => i.MaterialId, i => i.Quantity + i.BonusQuantity);
        return
        [
            .. packed.Select(g => g.Key).Union(billed.Select(g => g.Key))
                .Select(id => new PackingDifference(id, cards[id].Code, LocalName.Of(cards[id].Name, cards[id].LatinName), billed[id].Sum(), packed[id].Sum()))
                .Where(d => Math.Abs(d.Remaining) > Tolerance.Quantity).OrderBy(d => d.Code)
        ];
    }

    private static PackingListLine ToLine(PackingListItem i) => new()
    {
        MaterialId = i.MaterialId, FromCarton = (int)i.FromNumber, ToCarton = (int)i.ToNumber, Unit = i.Unit, Quantity = i.Quantity,
        Weight = i.Weight, Length = i.XDim, Width = i.YDim, Height = i.ZDim, Notes = i.Notes,
        Numbers = [i.Number1, i.Number2, i.Number3, i.Number4, i.Number5, i.Number6], Texts = [i.Str1, i.Str2, i.Str3, i.Str4],
        Dates = [DateOrNull(i.Date1), DateOrNull(i.Date2)]
    };

    private static DateTime? DateOrNull(DateTime date) => date == Entity.NoDate ? null : date;
}
