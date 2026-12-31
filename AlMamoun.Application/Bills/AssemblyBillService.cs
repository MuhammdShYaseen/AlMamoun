using AlMamoun.Application.Materials;
using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;

namespace AlMamoun.Application.Bills;

/// <summary>
/// فواتير التجميع. الترتيب دائماً: خروج المكوّنات، ثم دخول المادة المجمّعة بكلفتها، ثم بيعها. وفك الترحيل بعكسه.
/// المصدر: prc_GetAssembleMatDetails و fnIsGenOfAssemBill، والتوليد نفسه في شاشة البرنامج الأصلي لا في قاعدته.
/// </summary>
public sealed class AssemblyBillService(
    IRepository<AssemblyBill> assemblies,
    IRepository<AssemblyBillType> assemblyTypes,
    IRepository<BillItemComponent> components,
    IRepository<StoreTransfer> transfers,
    IRepository<Bill> bills,
    IRepository<BillType> types,
    IRepository<Material> materials,
    MaterialParts parts,
    BillService billService,
    BranchAccess branches,
    DocumentAccess access,
    IUnitOfWork unitOfWork) : IAssemblyBillService
{
    /// <summary>إحدى فواتير التجميع مع نمطها.</summary>
    private sealed record Side(Bill Bill, BillType Type);

    /// <summary>مكوّن اختير لقلم مجمّع، وسطره في بطاقة المادة.</summary>
    private sealed record Part(AssemblyComponentRequest Request, MaterialComponent? Card);

    /// <summary>قلم مجمّع بمكوّناته. الكمية بالوحدة الأولى.</summary>
    private sealed record Line(AssemblyItemRequest Request, decimal Quantity, IReadOnlyList<Part> Parts);

    // ── القراءة ──────────────────────────────────────────────────────────────

    public async Task<AssemblyBillResponse> GetAsync(Guid id, CancellationToken ct = default)
    {
        var assembly = await assemblies.GetRequiredAsync(id, ct);
        var (output, input) = (await billService.GetAsync(assembly.OutBillId, ct), await billService.GetAsync(assembly.InBillId, ct));
        // قد تأتي من البرنامج الأصلي فاتورة تجميع ضاعت فاتورة بيعها
        var final = await bills.Query().AnyAsync(b => b.Id == assembly.FinalBillId, ct) ? await billService.GetAsync(assembly.FinalBillId, ct) : null;

        var numbers = (await bills.GetRequiredAsync(assembly.InBillId, ct)).Items.ToDictionary(i => i.Id, i => i.Number);
        var rows = await components.Query().AsNoTracking().Where(c => c.AssemblyInBillId == assembly.InBillId).ToListAsync(ct);
        var cards = await materials.LoadRequiredAsync(rows.Select(c => c.MaterialId), ct);
        var type = await FindTypeAsync(output.BillTypeId, input.BillTypeId, ct);
        return new AssemblyBillResponse(id, type?.Id ?? Guid.Empty, output, input, final,
            [
                .. from c in rows
                   let card = cards[c.MaterialId]
                   let number = numbers.GetValueOrDefault(c.BillItemParentId, -1)
                   orderby number, card.Code
                   select new AssemblyComponentResponse(number, c.ParentMaterialId, card.Id, card.Code, LocalName.Of(card.Name, card.LatinName),
                       c.Quantity, c.Unit, c.Price, c.IsFlexible, c.IsRequired, c.PrintInBill, c.PrintPriceInBill, c.Class, c.Notes)
            ]);
    }

    public async Task<PagedResult<AssemblyBillSummary>> GetListAsync(
        Guid? typeId = null, Guid? materialId = null, Guid? customerId = null, DateTime? from = null, DateTime? to = null, bool? isPosted = null,
        Guid? branchId = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
    {
        var visible = await access.VisibleAsync(bills.Query(), ct);
        var sides =
            from a in assemblies.Query()
            join output in visible on a.OutBillId equals output.Id
            join input in bills.Query() on a.InBillId equals input.Id
            join f in bills.Query() on a.FinalBillId equals f.Id into finals
            from final in finals.DefaultIfEmpty()
            select new { a.Id, Out = output, In = input, Final = final };
        if (typeId is not null)
            sides = sides.Where(s => assemblyTypes.Query().Any(t => t.Id == typeId && t.OutTypeId == s.Out.BillTypeId && t.InTypeId == s.In.BillTypeId));
        if (materialId is not null)
            sides = sides.Where(s => s.Out.Items.Any(i => i.MaterialId == materialId) || s.In.Items.Any(i => i.MaterialId == materialId));
        if (customerId is not null)
            sides = sides.Where(s => s.Final != null && s.Final.CustomerId == customerId);
        var found = await sides
            .Where(s => (from == null || s.Out.Date >= from) && (to == null || s.Out.Date <= to))
            .Where(s => isPosted == null || s.Out.IsPosted == isPosted)
            .Where(s => branchId == null || s.Out.BranchId == branchId)
            .OrderByDescending(s => s.Out.Date).ThenByDescending(s => s.Out.Number)
            .Select(s => new AssemblyBillSummary(s.Id, s.Out.Number, s.Out.Date, s.Out.Id, s.In.Id,
                s.Final == null ? null : s.Final.Id, s.Final == null ? null : s.Final.Number, s.Final == null ? null : s.Final.CustomerName,
                s.Out.StoreId, s.In.StoreId, s.In.Total, s.Out.IsPosted, s.Out.BranchId, s.Out.Notes))
            .ToPagedAsync(page, pageSize, ct);
        var hidden = await access.WithoutPricesAsync(found.Items.Select(i => i.InBillId), ct);
        return found with { Items = [.. found.Items.Select(i => hidden.Contains(i.InBillId) ? i with { Cost = 0 } : i)] };
    }

    // ── الحفظ والحذف ─────────────────────────────────────────────────────────

    public Task<SaveResult> CreateAsync(AssemblyBillRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = await assemblyTypes.GetRequiredAsync(request.TypeId, ct);
            var (outType, inType) = (await types.GetRequiredAsync(type.OutTypeId, ct), await types.GetRequiredAsync(type.InTypeId, ct));
            var finalType = await GetFinalTypeAsync(type, request, ct);
            var lines = await GetLinesAsync(request, ct);
            var branchId = await branches.ResolveAsync(request.BranchId, outType.DefaultBranchId, ct);
            var number = await NextNumberAsync(outType, inType, branchId, ct);

            var output = await billService.AddAsync(outType, ToOutBill(outType, request, branchId, lines), number, ct);
            var input = await billService.AddAsync(inType, ToInBill(inType, request, branchId, lines, output), number, ct);
            await AddComponentsAsync(output, input, lines, ct);
            var assembly = new AssemblyBill(output.Id, input.Id);
            await assemblies.AddAsync(assembly, ct);

            List<Side> sides = [new(output, outType), new(input, inType)];
            if (finalType is not null)
                sides.Add(await AddFinalAsync(assembly, finalType, request, branchId, input, ct));
            return new SaveResult(assembly.Id, number, await billService.InOrderAsync(
                sides.Select(s => (Func<Task<IReadOnlyList<DomainWarning>>>)(() => billService.CompleteAsync(s.Bill, s.Type, ct))), ct));
        }, ct);

    public Task<SaveResult> UpdateAsync(Guid id, AssemblyBillRequest request, CancellationToken ct = default) =>
        ChangeAsync(id, async (assembly, sides) =>
        {
            var (output, input, final) = (sides[0], sides[1], sides.ElementAtOrDefault(2));
            var type = await FindTypeAsync(output.Type.Id, input.Type.Id, ct) ?? throw RepositoryExtensions.NotFound<AssemblyBillType>();
            // فاتورة البيع الموجودة تبقى بنمطها، ولو تغيّر في نمط التجميع بعدها
            var finalType = final?.Type ?? await GetFinalTypeAsync(type, request, ct);
            var lines = await GetLinesAsync(request, ct);
            var branchId = await branches.ResolveAsync(request.BranchId, output.Bill.BranchId, ct);
            var isMoved = branchId != output.Bill.BranchId;
            int? number = isMoved || output.Bill.Number != input.Bill.Number ? await NextNumberAsync(output.Type, input.Type, branchId, ct) : null;

            var states = new Dictionary<Side, BillService.BillState>();
            var rules = new Dictionary<Side, BillService.ChangeRules>();
            foreach (var side in Enumerable.Reverse(sides))
            {
                rules[side] = await billService.RulesForChangeAsync(side.Bill, side.Type, null, ct);
                var state = await billService.ClearAsync(side.Bill, side.Type, ct);
                states[side] = isMoved ? state with { EntryNumber = null } : state;
            }
            components.RemoveRange(await components.Query().Where(c => c.AssemblyInBillId == input.Bill.Id).ToListAsync(ct));

            await billService.RefillAsync(output.Bill, output.Type, rules[output].Keep(ToOutBill(output.Type, request, branchId, lines)), branchId, number, ct);
            await billService.RefillAsync(input.Bill, input.Type, rules[input].Keep(ToInBill(input.Type, request, branchId, lines, output.Bill)), branchId, number, ct);
            await AddComponentsAsync(output.Bill, input.Bill, lines, ct);
            if (final is not null)
                await billService.RefillAsync(final.Bill, final.Type, rules[final].Keep(ToFinalBill(final.Type, request, branchId, input.Bill)), branchId,
                    isMoved ? await billService.NextNumberAsync(final.Type.Id, branchId, ct) : null, ct, rules[final].Prices);

            var steps = sides.Select(s => (Func<Task<IReadOnlyList<DomainWarning>>>)(() => billService.RestoreAsync(s.Bill, s.Type, states[s], ct)));
            if (final is null && finalType is not null)
            {
                var added = await AddFinalAsync(assembly, finalType, request, branchId, input.Bill, ct);
                steps = steps.Append(() => billService.CompleteAsync(added.Bill, added.Type, ct, post: states[input].IsPosted));
            }
            return await billService.InOrderAsync(steps, ct);
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var assembly = await assemblies.GetRequiredAsync(id, ct);
            // المناقلة التي ولّدها البرنامج الأصلي من فاتورة البيع تصير مناقلة عادية، وإلا بقيت لا تُحذف أبداً
            if (assembly.FinalBillId != Guid.Empty)
                foreach (var transfer in await transfers.Query().Where(t => t.FinalBillId == assembly.FinalBillId).ToListAsync(ct))
                    transfer.Update(finalBillId: Guid.Empty);
            foreach (var billId in new[] { assembly.VirtualFinalBillId, assembly.FinalBillId, assembly.InBillId, assembly.OutBillId })
                if (billId != Guid.Empty && await bills.GetByIdAsync(billId, ct) is { } bill)
                    await billService.RemoveAsync(bill, await types.GetRequiredAsync(bill.BillTypeId, ct), isGeneratedFromAssembly: false, ct);
            components.RemoveRange(await components.Query().Where(c => c.AssemblyInBillId == assembly.InBillId).ToListAsync(ct));
            assemblies.Remove(assembly);
            return true;
        }, ct);

    // ── الترحيل والقيد ───────────────────────────────────────────────────────

    public Task<SaveResult> PostAsync(Guid id, CancellationToken ct = default) =>
        ChangeAsync(id, (_, sides) => InOrderAsync(sides, s => billService.PostAsync(s.Bill, s.Type, ct), ct), ct);

    public Task<SaveResult> UnpostAsync(Guid id, CancellationToken ct = default) =>
        ChangeAsync(id, (_, sides) => InOrderAsync(Enumerable.Reverse(sides), s => billService.UnpostAsync(s.Bill, s.Type, ct), ct), ct);

    public Task<SaveResult> GenerateEntriesAsync(Guid id, CancellationToken ct = default) =>
        ChangeAsync(id, (_, sides) =>
        {
            var withEntry = sides.Where(s => !s.Type.NoEntry).ToList();
            return InOrderAsync(withEntry.Count > 0 ? withEntry : sides, s => billService.ReplaceEntryAsync(s.Bill, s.Type, ct), ct);
        }, ct);

    // ── أدوات ────────────────────────────────────────────────────────────────

    private Task<IReadOnlyList<DomainWarning>> InOrderAsync(
        IEnumerable<Side> sides, Func<Side, Task<IReadOnlyList<DomainWarning>>> step, CancellationToken ct) =>
        billService.InOrderAsync(sides.Select(s => (Func<Task<IReadOnlyList<DomainWarning>>>)(() => step(s))), ct);

    /// <param name="change">الفواتير بترتيبها: الإخراج، ثم الإدخال، ثم البيع إن وجد.</param>
    private Task<SaveResult> ChangeAsync(
        Guid id, Func<AssemblyBill, List<Side>, Task<IReadOnlyList<DomainWarning>>> change, CancellationToken ct) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var assembly = await assemblies.GetRequiredAsync(id, ct);
            List<Side> sides = [await LoadAsync(assembly.OutBillId), await LoadAsync(assembly.InBillId)];
            if (await bills.GetByIdAsync(assembly.FinalBillId, ct) is not null)
                sides.Add(await LoadAsync(assembly.FinalBillId));
            var warnings = await change(assembly, sides);
            return new SaveResult(id, sides[0].Bill.Number, warnings);

            async Task<Side> LoadAsync(Guid billId)
            {
                var bill = await bills.GetRequiredAsync(billId, ct);
                return new Side(bill, await types.GetRequiredAsync(bill.BillTypeId, ct));
            }
        }, ct);

    private Task<AssemblyBillType?> FindTypeAsync(Guid outTypeId, Guid inTypeId, CancellationToken ct) =>
        assemblyTypes.Query().FirstOrDefaultAsync(t => t.OutTypeId == outTypeId && t.InTypeId == inTypeId, ct);

    /// <summary>رقم غير مستعمل في أي من النمطين.</summary>
    private async Task<int> NextNumberAsync(BillType outType, BillType inType, Guid branchId, CancellationToken ct) =>
        Math.Max(await billService.NextNumberAsync(outType.Id, branchId, ct), await billService.NextNumberAsync(inType.Id, branchId, ct));

    /// <summary>نمط البيع، أو null إذا كان التجميع إلى المستودع فقط. عندها لا تُقبل بيانات البيع، لأنها ستضيع.</summary>
    private async Task<BillType?> GetFinalTypeAsync(AssemblyBillType type, AssemblyBillRequest r, CancellationToken ct)
    {
        if (type.FinalTypeId != Guid.Empty)
            return await types.GetRequiredAsync(type.FinalTypeId, ct);
        if (r is not { CustomerId: null, AccountId: null, FirstPayment: 0, Adjustments.Count: 0, CustomFields: null }
            || r.Items.Any(i => i is not { Price: null, Discount: 0, Extra: 0 }))
            throw new DomainException("AssemblyNoFinalType", Messages.AssemblyNoFinalType, type);
        return null;
    }

    private async Task<List<Line>> GetLinesAsync(AssemblyBillRequest request, CancellationToken ct)
    {
        var cards = await materials.LoadRequiredAsync(request.Items.Select(i => i.MaterialId), ct);
        var lines = new List<Line>();
        foreach (var item in request.Items)
        {
            var material = cards[item.MaterialId];
            var card = (await parts.GetComponentsAsync(material.Id, ct)).ConvertAll(c => c.Row);
            var chosen = item.Components ?? card.ConvertAll(c => new AssemblyComponentRequest
            {
                MaterialId = c.MaterialId, Quantity = c.Quantity, Unit = c.Unit
            });
            var rows = MaterialComponent.Match(material, card, [.. chosen.Select(c => (c.MaterialId, c.Quantity, c.Unit))]);
            lines.Add(new Line(item, item.Quantity * material.UnitFactor(item.Unit), [.. chosen.Zip(rows, (c, row) => new Part(c, row))]));
        }
        return lines;
    }

    private async Task AddComponentsAsync(Bill output, Bill input, List<Line> lines, CancellationToken ct)
    {
        var outItems = new Queue<BillItem>(output.Items.OrderBy(i => i.Number));
        foreach (var (line, assembled) in lines.Zip(input.Items.OrderBy(i => i.Number)))
            foreach (var part in line.Parts)
                await components.AddAsync(new BillItemComponent(outItems.Dequeue(), assembled, part.Request.Quantity, part.Card), ct);
    }

    private async Task<Side> AddFinalAsync(
        AssemblyBill assembly, BillType type, AssemblyBillRequest request, Guid branchId, Bill input, CancellationToken ct)
    {
        var bill = await billService.AddAsync(type, ToFinalBill(type, request, branchId, input), null, ct,
            prices: (await billService.RulesForNewAsync(type, null, ct)).Prices);
        assembly.SetFinalBill(bill.Id);
        return new Side(bill, type);
    }

    private static BillRequest ToOutBill(BillType type, AssemblyBillRequest r, Guid branchId, List<Line> lines) =>
        ToBill(type, r, branchId, r.FromStoreId,
        [
            .. from line in lines
               from part in line.Parts
               let c = part.Request
               select new BillItemRequest
               {
                   MaterialId = c.MaterialId, Quantity = c.Quantity * line.Quantity, Unit = c.Unit, StoreId = c.StoreId, Class = c.Class,
                   ExpireDate = c.ExpireDate, SerialNumbers = c.SerialNumbers, Notes = c.Notes, VatRatio = 0
               }
        ]);

    /// <param name="output">فاتورة الإخراج بعد تعبئتها: كلفة المادة المجمّعة هي مجموع ما خرج لها.</param>
    private static BillRequest ToInBill(BillType type, AssemblyBillRequest r, Guid branchId, List<Line> lines, Bill output)
    {
        var outItems = new Queue<BillItem>(output.Items.OrderBy(i => i.Number));
        var items = new List<BillItemRequest>();
        foreach (var line in lines)
        {
            var cost = line.Parts.Sum(part => outItems.Dequeue().Price * part.Request.Quantity * line.Quantity);
            var i = line.Request;
            items.Add(new BillItemRequest
            {
                MaterialId = i.MaterialId, Quantity = i.Quantity, Unit = i.Unit, Price = i.Quantity == 0 ? 0 : cost / i.Quantity / output.CurrencyRate,
                Class = i.Class, ExpireDate = i.ExpireDate, SerialNumbers = i.SerialNumbers, Notes = i.Notes, VatRatio = 0
            });
        }
        return ToBill(type, r, branchId, r.ToStoreId, items);
    }

    /// <param name="input">فاتورة الإدخال: تُباع المادة من المستودع الذي دخلت إليه.</param>
    private static BillRequest ToFinalBill(BillType type, AssemblyBillRequest r, Guid branchId, Bill input) =>
        ToBill(type, r, branchId, input.StoreId, [.. r.Items.Select(i => new BillItemRequest
        {
            MaterialId = i.MaterialId, Quantity = i.Quantity, Unit = i.Unit, Price = i.Price, Discount = i.Discount, Extra = i.Extra,
            VatRatio = i.VatRatio, Class = i.Class, ExpireDate = i.ExpireDate, SerialNumbers = i.SerialNumbers, Notes = i.Notes
        })]) with
        {
            CustomerId = r.CustomerId, AccountId = r.AccountId, PaymentMethod = r.PaymentMethod, FirstPayment = r.FirstPayment,
            FirstPaymentAccountId = r.FirstPaymentAccountId, Adjustments = r.Adjustments, CustomFields = r.CustomFields
        };

    private static BillRequest ToBill(BillType type, AssemblyBillRequest r, Guid branchId, Guid? storeId, IReadOnlyList<BillItemRequest> items) => new()
    {
        BillTypeId = type.Id, Date = r.Date, StoreId = storeId, CostCenterId = r.CostCenterId, BranchId = branchId,
        CurrencyId = r.CurrencyId, CurrencyRate = r.CurrencyRate, Notes = r.Notes, Items = items
    };
}
