using AlMamoun.Application.Security;
using AlMamoun.Application.Closing;
using AlMamoun.Application.Cheques;
using AlMamoun.Application.Materials;
using AlMamoun.Application.Payments;
using AlMamoun.Application.Orders;
using AlMamoun.Application.Settings;
using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Bills;

/// <summary>
/// توليد فواتير من فواتير. المصدر: prcCopyBills و prcCollectBillsinOneBill و prcCollectCashBills.
/// الطلبيات لا تُنسخ من هنا: تُقسّم من OrderService، وفواتيرها من OrderMovementService.
/// </summary>
public sealed class BillCopyService(
    IRepository<Bill> bills,
    IRepository<BillType> types,
    IRepository<BillCopy> copies,
    IRepository<BillCollection> collections,
    IRepository<BillRelation> relations,
    IRepository<SalesReturnTypeLink> returnLinks,
    IRepository<Customer> customers,
    IRepository<Account> accounts,
    IRepository<Store> stores,
    IRepository<CostCenter> costCenters,
    MainCards mainCards,
    BillService billService,
    BillStock stock,
    BillTerms billTerms,
    ChequeService cheques,
    OrderBills orderBills,
    CustomFieldEditor customFields,
    ConditionFilter conditions,
    MaterialSelector materialSelector,
    CardScope scope,
    BranchAccess branches,
    OperationLog log,
    DocumentLock documentLock,
    DocumentAccess access,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IBillCopyService
{
    /// <summary>فاتورة مختارة، والأقلام المطابقة منها.</summary>
    private sealed record Source(Bill Bill, HashSet<Guid> ItemIds)
    {
        public bool IsPartial => ItemIds.Count < Bill.Items.Count;
    }

    /// <summary>فاتورة جديدة لم تُحفظ بعد، ومصادرها، والأرقام التسلسلية لأقلامها.</summary>
    private sealed record Draft(Bill Bill, IReadOnlyList<Source> Sources, IReadOnlyList<(BillItem Item, List<string> Serials)> Serials);

    // ── الاختيار ─────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<SelectedBill>> FindAsync(BillSelection selection, CancellationToken ct = default)
    {
        var sources = await SelectAsync(selection, ct);
        var ids = sources.ConvertAll(s => s.Bill.Id);
        var copied = await ReferencesAsync(copies.Query().Where(c => ids.Contains(c.SourceBillId))
            .Select(c => new Link { SourceId = c.SourceBillId, NewId = c.NewBillId }), ct);
        var collected = await ReferencesAsync(collections.Query().Where(c => ids.Contains(c.SourceBillId))
            .Select(c => new Link { SourceId = c.SourceBillId, NewId = c.NewBillId }), ct);
        var toSummary = BillService.ToSummary.Compile();
        var rows = (await billService.HidePricesAsync(sources.ConvertAll(s => toSummary(s.Bill)), ct)).ToDictionary(r => r.Id);
        return sources.ConvertAll(s => new SelectedBill(rows[s.Bill.Id], [.. copied[s.Bill.Id]], [.. collected[s.Bill.Id]], s.IsPartial));
    }

    private sealed class Link
    {
        public Guid SourceId { get; init; }
        public Guid NewId { get; init; }
    }

    private async Task<ILookup<Guid, BillReference>> ReferencesAsync(IQueryable<Link> links, CancellationToken ct) =>
        (await (
            from l in links
            join b in bills.Query() on l.NewId equals b.Id
            join t in types.Query() on b.BillTypeId equals t.Id
            orderby b.Date, b.Number
            select new { l.SourceId, b.Id, b.Number, b.Date, t.Name, t.LatinName }).ToListAsync(ct))
        .ToLookup(x => x.SourceId, x => new BillReference(x.Id, x.Number, x.Date, LocalName.Of(x.Name, x.LatinName)));

    private async Task<List<Source>> SelectAsync(BillSelection s, CancellationToken ct)
    {
        BillService.EnsureOrdinary(await types.GetRequiredAsync(s.BillTypeId, ct));
        var query = (await access.VisibleAsync(bills.Query(), ct)).Where(b => b.BillTypeId == s.BillTypeId)
            .Where(b => (s.From == null || b.Date >= s.From) && (s.To == null || b.Date <= s.To))
            .Where(b => (s.NumberFrom == null || b.Number >= s.NumberFrom) && (s.NumberTo == null || b.Number <= s.NumberTo))
            .Where(b => s.CustomerId == null || b.CustomerId == s.CustomerId)
            .Where(b => !s.WithCustomerOnly || b.CustomerId != Guid.Empty)
            .Where(b => !s.WithoutCustomerOnly || b.CustomerId == Guid.Empty)
            .Where(b => s.BranchId == null || b.BranchId == s.BranchId)
            .Where(b => s.PaymentMethod == null || b.PaymentMethod == s.PaymentMethod)
            .Where(b => s.IsPosted == null || b.IsPosted == s.IsPosted)
            .Where(b => s.NotesContain == null || b.Notes.Contains(s.NotesContain));
        if (!string.IsNullOrEmpty(s.NotesNotContain))
            query = query.Where(b => !b.Notes.Contains(s.NotesNotContain));
        if (s.BillIds is { } billIds)
            query = query.Where(b => billIds.Contains(b.Id));
        if (s.AccountId is { } accountId)
        {
            var accountIds = (await scope.OfAccountAsync(accountId, ct)).ConvertAll(a => a.Id);
            query = query.Where(b => accountIds.Contains(b.CustomerAccountId));
        }
        if (s.StoreId is { } storeId)
        {
            var storeIds = await scope.OfStoreAsync(storeId, ct);
            query = query.Where(b => storeIds.Contains(b.StoreId));
        }
        if (s.CustomerConditionId is { } customerConditionId)
        {
            var customerIds = (await conditions.ApplyAsync(customers.Query(), customerConditionId, ct)).Select(c => c.Id);
            query = query.Where(b => customerIds.Contains(b.CustomerId));
        }
        var centers = s.CostCenterId is { } costCenterId ? await scope.OfCostCenterAsync(costCenterId, ct) : null;
        if (centers is not null && !s.CostCenterOfItems)
            query = query.Where(b => centers.Contains(b.CostCenterId));

        var itemIds = await MatchItemsAsync(query, s, centers, ct);
        if (itemIds is not null)
            query = query.Where(b => b.Items.Any(i => itemIds.Contains(i.Id)));
        return (await query.OrderBy(b => b.Date).ThenBy(b => b.Number).ToListAsync(ct))
            .ConvertAll(b => new Source(b, [.. b.Items.Select(i => i.Id).Where(id => itemIds is null || itemIds.Contains(id))]));
    }

    /// <summary>الأقلام المطابقة، أو null إذا لم يكن في الاختيار شرط على الأقلام.</summary>
    private async Task<HashSet<Guid>?> MatchItemsAsync(IQueryable<Bill> query, BillSelection s, List<Guid>? centers, CancellationToken ct)
    {
        var byMaterial = s.MaterialGroupId is not null || s.MaterialConditionId is not null;
        if (!byMaterial && s.BillConditionId is null && !(centers is not null && s.CostCenterOfItems))
            return null;
        var lines = await conditions.ApplyAsync(BillLine.Of(query), s.BillConditionId, ct);
        if (byMaterial)
        {
            var materialIds = (await materialSelector.SelectAsync(new MaterialFilter { GroupId = s.MaterialGroupId, ConditionId = s.MaterialConditionId }, ct))
                .Select(m => m.Id);
            lines = lines.Where(l => materialIds.Contains(l.Item.MaterialId));
        }
        if (centers is not null && s.CostCenterOfItems)
            lines = lines.Where(l => centers.Contains(l.Item.CostCenterId == Guid.Empty ? l.Bill.CostCenterId : l.Item.CostCenterId));
        return [.. await lines.Select(l => l.Item.Id).ToListAsync(ct)];
    }

    // ── النسخ والتجميع ───────────────────────────────────────────────────────

    public Task<BillCopyResult> CopyAsync(BillCopyRequest request, CancellationToken ct = default) =>
        RunAsync(request, async (type, sources) =>
        {
            var typeName = await SourceNameAsync(request, ct);
            var number = await copies.Query().NextNumberAsync(c => c.Number, ct);
            var drafts = new List<Draft>();
            foreach (var source in sources)
            {
                var materials = await stock.LoadMaterialsAsync(source.Bill, ct);
                var bill = Bill.CopyOf(source.Bill, type, source.Bill.Date, PartsOf([source]), withAdjustments: true, id => materials[id], out var taken);
                bill.Update(notes: Shorten($"{source.Bill.Notes} ({string.Format(Messages.NoteBillCopied, typeName, source.Bill.Number)})".Trim()));
                drafts.Add(await DraftAsync(bill, [source], taken, ct));
                if (!request.DeleteSource)
                    await copies.AddAsync(new BillCopy(number++, source.Bill.Id, bill.Id), ct);
            }
            return drafts;
        }, s => copies.Query().Where(c => c.SourceBillId == s && bills.Query().Any(b => b.Id == c.NewBillId)).AnyAsync(ct), ct);

    public Task<BillCopyResult> CollectAsync(BillCollectRequest request, CancellationToken ct = default) =>
        RunAsync(request, async (type, sources) =>
        {
            var typeName = await SourceNameAsync(request, ct);
            var number = await collections.Query().NextNumberAsync(c => c.Number, ct);
            var drafts = new List<Draft>();
            var target = await TargetOfAsync(request, ct);
            foreach (var group in sources.GroupBy(s => (Key: s.Bill.CollectionKeyFor(target), Date: request.Daily ? s.Bill.Date.Date : (request.Date ?? DateTime.Today))))
            {
                var members = group.ToList();
                var materials = await stock.LoadMaterialsAsync(members.SelectMany(s => s.Bill.Items).Select(i => i.MaterialId), ct);
                var bill = Bill.CollectOf(members.ConvertAll(s => s.Bill), type, group.Key.Date, PartsOf(members), id => materials[id], target, out var taken);
                bill.Update(notes: Shorten(string.Format(Messages.NoteBillsCollected, typeName, members.Min(s => s.Bill.Number),
                    members.Max(s => s.Bill.Number), members.Count)));
                drafts.Add(await DraftAsync(bill, members, taken, ct));
                if (!request.DeleteSource)
                    foreach (var member in members)
                        await collections.AddAsync(new BillCollection(number++, member.Bill.Id, bill.Id), ct);
            }
            return drafts;
        }, s => collections.Query().Where(c => c.SourceBillId == s && bills.Query().Any(b => b.Id == c.NewBillId)).AnyAsync(ct), ct);

    /// <param name="wasTaken">هل نُسخت الفاتورة أو جُمعت من قبل، والناتج ما زال موجوداً؟</param>
    private Task<BillCopyResult> RunAsync(
        BillCopyRequest request, Func<BillType, List<Source>, Task<List<Draft>>> build, Func<Guid, Task<bool>> wasTaken, CancellationToken ct) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = await types.GetRequiredAsync(request.ToTypeId, ct);
            BillService.EnsureOrdinary(type);
            var sourceType = await types.GetRequiredAsync(request.Selection.BillTypeId, ct);
            var sources = new List<Source>();
            foreach (var source in await SelectAsync(request.Selection, ct))
                if ((request.Again || !await wasTaken(source.Bill.Id))
                    // ما لا يحق له حذفه لا يُنقل. المصدر: prcCopyBills
                    && (!request.DeleteSource || await access.CanAsync(sourceType, DocumentAccess.DeleteOf(source.Bill), source.Bill, ct)))
                    sources.Add(source);
            if (sources.Count == 0)
                throw new DomainException("NoBills", Messages.BillsNothingSelected);

            var drafts = await build(type, sources);
            foreach (var draft in drafts)
                await SaveAsync(draft, type, ct);
            // الأصل يخرج قبل ترحيل الجديد، وإلا نقصت الكمية مرتين أو وُجد الرقم التسلسلي مرتين
            var warnings = new List<DomainWarning>();
            if (request.DeleteSource)
            {
                foreach (var draft in drafts)
                    foreach (var source in draft.Sources.Where(s => !s.IsPartial))
                    {
                        await cheques.MoveToBillAsync(source.Bill.Id, draft.Bill.Id, ct);
                        await orderBills.MoveToBillAsync(source.Bill.Id, draft.Bill.Id, ct);
                    }
                await unitOfWork.SaveChangesAsync(ct);
                warnings.AddRange(await RemoveSourcesAsync(sources, ct));
            }
            warnings.AddRange(await billService.InOrderAsync(drafts.Select(d =>
                (Func<Task<IReadOnlyList<DomainWarning>>>)(() => billService.CompleteAsync(d.Bill, type, ct, request.Post))), ct));
            return new BillCopyResult(
                drafts.ConvertAll(d => new NewBill(d.Bill.Id, d.Bill.Number, d.Bill.Date, d.Bill.NetTotal, [.. d.Sources.Select(s => s.Bill.Number)])),
                warnings);
        }, ct);

    // ── فاتورة من فاتورة واحدة ───────────────────────────────────────────────

    public Task<SaveResult> GenerateAsync(Guid billId, GenerateBillRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var source = await bills.GetRequiredAsync(billId, ct);
            var sourceType = await types.GetRequiredAsync(source.BillTypeId, ct);
            BillService.EnsureOrdinary(sourceType);
            await access.EnsureAsync(sourceType, DocumentAccess.BrowseOf(source), source, ct);
            var toTypeId = request.ToTypeId
                ?? await returnLinks.Query().Where(l => l.SalesTypeId == sourceType.Id).OrderBy(l => l.Number).Select(l => l.ReturnTypeId).FirstOrDefaultAsync(ct);
            if (toTypeId == Guid.Empty)
                throw new DomainException("Required", Messages.ValueRequired, nameof(request.ToTypeId));
            var type = await types.GetRequiredAsync(toTypeId, ct);
            BillService.EnsureOrdinary(type);

            var materials = await stock.LoadMaterialsAsync(source, ct);
            var parts = new Dictionary<Guid, (decimal, decimal)?>();
            foreach (var wanted in request.Items ?? [])
            {
                var item = source.Items.FirstOrDefault(i => i.Number == wanted.Number)
                    ?? throw new DomainException("BillItem", Messages.BillItemNotFound, wanted.Number, source.Number);
                var (available, bonus) = (item.QuantityInUnit(materials[item.MaterialId]), item.BonusInUnit(materials[item.MaterialId]));
                if (wanted.Quantity > available + Tolerance.Quantity || wanted.BonusQuantity > bonus + Tolerance.Quantity)
                    throw new DomainException("BillItemQuantity", Messages.BillItemQuantityExceeded, item.Number, available, wanted.Quantity);
                materials[item.MaterialId].EnsureQuantity(wanted.Quantity == 0 ? wanted.BonusQuantity : wanted.Quantity);
                parts[item.Id] = (available == 0 ? 0 : item.Quantity * wanted.Quantity / available, bonus == 0 ? 0 : item.BonusQuantity * wanted.BonusQuantity / bonus);
            }
            if (request.Items is null)
                parts = source.Items.ToDictionary(i => i.Id, _ => ((decimal, decimal)?)null);

            var bill = Bill.CopyOf(source, type, request.Date ?? source.Date, parts, withAdjustments: request.Items is null, id => materials[id], out var taken);
            bill.Update(firstPayment: 0, notes: request.Notes
                ?? Shorten(string.Format(Messages.NoteBillGenerated, LocalName.Of(sourceType.Name, sourceType.LatinName), source.Number)));
            var draft = await DraftAsync(bill, [new Source(source, [.. parts.Keys])], taken, ct,
                item => request.Items?.FirstOrDefault(i => i.Number == item.Number)?.SerialNumbers);
            await SaveAsync(draft, type, ct);
            if (request.Relate)
                await relations.AddAsync(new BillRelation(bill.Id, source.Id, (_, _) => false), ct);
            return new SaveResult(bill.Id, bill.Number, await billService.CompleteAsync(bill, type, ct));
        }, ct);

    // ── أدوات ────────────────────────────────────────────────────────────────

    private async Task<string> SourceNameAsync(BillCopyRequest request, CancellationToken ct)
    {
        var type = await types.GetRequiredAsync(request.Selection.BillTypeId, ct);
        return LocalName.Of(type.Name, type.LatinName);
    }

    private async Task<Bill.CollectionTarget> TargetOfAsync(BillCollectRequest request, CancellationToken ct)
    {
        var customer = request.ToCustomerId is { } customerId ? await customers.GetRequiredAsync(customerId, ct) : null;
        if (request.ToAccountId is { } accountId)
            (await accounts.GetRequiredAsync(accountId, ct)).EnsureAcceptsEntries();
        if (request.ToStoreId is { } storeId)
        {
            (await stores.GetRequiredAsync(storeId, ct)).EnsureHoldsMaterials();
            await mainCards.EnsureStoresAllowedAsync([storeId], ct);
        }
        if (request.ToCostCenterId is { } costCenterId)
        {
            await costCenters.GetRequiredAsync(costCenterId, ct);
            await mainCards.EnsureCostCentersAllowedAsync([costCenterId], ct);
        }
        return new Bill.CollectionTarget(customer?.Id, customer?.CustomerName, request.ToAccountId, request.ToStoreId, request.ToCostCenterId);
    }

    private static Dictionary<Guid, (decimal, decimal)?> PartsOf(IEnumerable<Source> sources) =>
        sources.SelectMany(s => s.ItemIds).ToDictionary(id => id, _ => ((decimal, decimal)?)null);

    private static string Shorten(string notes) => notes.Length <= 1000 ? notes : notes[..1000];

    /// <param name="chosen">أرقام اختارها المستخدم لقلم، أو null لكل أرقامه.</param>
    private async Task<Draft> DraftAsync(
        Bill bill, IReadOnlyList<Source> sources, IReadOnlyList<Bill.TakenItem> taken, CancellationToken ct, Func<BillItem, IReadOnlyList<string>?>? chosen = null)
    {
        var values = new List<(BillItem Item, List<string> Serials)>();
        foreach (var source in sources)
        {
            var known = await stock.GetSerialsAsync(source.Bill.Id, ct);
            foreach (var (item, target) in taken.Where(t => t.Source.BillId == source.Bill.Id))
            {
                var own = known.Where(s => s.Movements.Any(m => m.BillItemId == item.Id)).Select(s => s.Value).ToList();
                // الرقم يُؤخذ كما هو محفوظ في الأصل، ولو كُتب بأحرف كبيرة أو صغيرة
                values.Add((target, chosen?.Invoke(item)?.Select(v => own.Find(o => string.Equals(o, v, StringComparison.OrdinalIgnoreCase))
                    ?? throw new DomainException("SerialNotInBill", Messages.SerialNotInStock, v)).ToList() ?? own));
            }
        }
        // الأقلام التي صارت قلماً واحداً تجتمع أرقامها فيه
        return new Draft(bill, sources, [.. values.GroupBy(v => v.Item).Select(g => (g.Key, g.SelectMany(v => v.Serials).ToList()))]);
    }

    /// <summary>يحفظ فاتورة أو طلبية أُخذت من طلبية، مع رقمها وحقولها الإضافية، دون ترحيل.</summary>
    /// <param name="serialsOf">الأرقام التسلسلية لكل قلم من الأصل.</param>
    internal Task SaveGeneratedAsync(
        Bill bill, Bill source, BillType type, IReadOnlyList<Bill.TakenItem> taken, Func<BillItem, IReadOnlyList<string>> serialsOf, CancellationToken ct) =>
        SaveAsync(new Draft(bill, [new Source(source, [])], [.. taken.Select(t => (t.New, serialsOf(t.Source).ToList()))]), type, ct);

    private async Task SaveAsync(Draft draft, BillType type, CancellationToken ct)
    {
        var bill = draft.Bill;
        await access.EnsureAsync(type, PermissionOperation.Enter, 1, ct);
        await access.EnsureBranchAsync(bill.BranchId, PermissionOperation.Enter, ct);
        await documentLock.EnsureOpenAsync(bill.Date, type, ct);
        await branches.EnsureCardsAllowedAsync(bill.BranchId, [type], ct);
        bill.Update(security: 1, userId: currentUser.UserId, number: await billService.NextNumberAsync(type.Id, bill.BranchId, ct));
        await bills.AddAsync(bill, ct);
        await log.RecordAsync(bill, UserLogEvent.Add, ct);
        await billTerms.FollowAsync(bill, type, null, ct);
        if (draft.Sources is [var only])
            await customFields.CopyAsync(CustomFieldTarget.Bill, only.Bill.Id, bill.Id, type.Id, ct);
        else
            await customFields.SaveAsync(CustomFieldTarget.Bill, bill.Id, null, isNew: true, ct, type.Id);
        foreach (var (item, serials) in draft.Serials)
            await stock.AddSerialsAsync(bill, item, type, serials, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    private async Task<IReadOnlyList<DomainWarning>> RemoveSourcesAsync(List<Source> sources, CancellationToken ct)
    {
        var warnings = new List<DomainWarning>();
        foreach (var source in sources)
        {
            await billService.EnsureStandaloneAsync(source.Bill.Id, ct);
            var type = await types.GetRequiredAsync(source.Bill.BillTypeId, ct);
            if (source.IsPartial)
                warnings.AddRange(await billService.RemoveItemsAsync(source.Bill, type, source.ItemIds, ct));
            else
                await billService.RemoveAsync(source.Bill, type, isGeneratedFromAssembly: false, ct);
            await unitOfWork.SaveChangesAsync(ct);
        }
        return warnings;
    }
}
