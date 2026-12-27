using AlMamoun.Application.Currencies;
using AlMamoun.Application.Settings;
using AlMamoun.Contracts.DTOs.Offers;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.Budgets;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Offers;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Offers;

/// <summary>العروض الخاصة.</summary>
public sealed class SpecialOfferService(
    IRepository<SpecialOffer> offers,
    IRepository<LegacySpecialOffer> oldOffers,
    IRepository<ContractBillItem> contractItems,
    IRepository<SpecialOfferPeriodEntry> periodEntries,
    IRepository<JournalEntry> entries,
    IRepository<BudgetPeriod> periods,
    IRepository<Bill> bills,
    IRepository<BillType> billTypes,
    IRepository<Material> materials,
    IRepository<Customer> customers,
    IRepository<Account> accounts,
    IRepository<CostCenter> costCenters,
    OfferProposer proposer,
    OfferScope offerScope,
    ConditionFilter conditions,
    CurrencyService currencies,
    CardScope scope,
    IUnitOfWork unitOfWork) : ISpecialOfferService
{
    // ── القراءة ──────────────────────────────────────────────────────────────

    // المصدر: repSearchSpecialOffers
    public async Task<PagedResult<SpecialOfferSummary>> GetListAsync(
        string? search = null, SpecialOfferKind? kind = null, Guid? materialId = null, Guid? accountId = null, Guid? costCenterId = null,
        bool? isRunning = null, bool? isUsed = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
    {
        var today = DateTime.Today;
        var accountIds = accountId is { } account ? (await scope.OfAccountAsync(account, ct)).ConvertAll(a => a.Id) : null;
        var centerIds = costCenterId is { } center ? await scope.OfCostCenterAsync(center, ct) : null;
        var query = offers.Query().IgnoreAutoIncludes()
            .Where(o => (kind == null || o.Kind == kind) && (search == null || o.Code == search || o.Name.Contains(search) || o.LatinName.Contains(search)))
            .Where(o => materialId == null || o.Items.Any(i => i.ItemType == OfferItemType.Material && i.ItemId == materialId));
        if (accountIds is not null)
            query = query.Where(o => accountIds.Contains(o.AccountId));
        if (centerIds is not null)
            query = query.Where(o => centerIds.Contains(o.CostCenterId));
        return await Summaries(query, today).Where(o => (isRunning == null || o.IsRunning == isRunning) && (isUsed == null || o.IsUsed == isUsed))
            .OrderByDescending(o => o.Number).ThenBy(o => o.Code)
            .Select(o => new SpecialOfferSummary(o.Id, o.Number, o.Code, o.Name, o.LatinName, o.Kind, o.StartDate == Entity.NoDate ? null : o.StartDate,
                o.EndDate == Entity.NoDate ? null : o.EndDate, o.IsActive, o.IsRunning, o.IsUsed)).ToPagedAsync(page, pageSize, ct);
    }

    private sealed class Summary
    {
        public Guid Id { get; init; }
        public int Number { get; init; }
        public required string Code { get; init; }
        public required string Name { get; init; }
        public required string LatinName { get; init; }
        public SpecialOfferKind Kind { get; init; }
        public DateTime StartDate { get; init; }
        public DateTime EndDate { get; init; }
        public bool IsActive { get; init; }
        public bool IsRunning { get; init; }
        public bool IsUsed { get; init; }
    }

    // المصدر: fnIsSpcialOfferUsed
    private IQueryable<Summary> Summaries(IQueryable<SpecialOffer> query, DateTime today)
    {
        var tomorrow = today.AddDays(1);
        var lines = bills.Query().IgnoreAutoIncludes().SelectMany(b => b.Items);
        var contracts = contractItems.Query();
        return query.Select(o => new Summary
        {
            Id = o.Id, Number = o.Number, Code = o.Code, Name = o.Name, LatinName = o.LatinName, Kind = o.Kind, StartDate = o.StartDate, EndDate = o.EndDate,
            IsActive = o.IsActive,
            IsRunning = o.IsActive && (o.Kind == SpecialOfferKind.PeriodBudget || (o.StartDate < tomorrow && o.EndDate >= today)),
            IsUsed = o.Items.Any(i => lines.Any(l => l.SpecialOfferId == i.Id)) || o.Gifts.Any(g => lines.Any(l => l.SpecialOfferId == g.Id))
                || o.Budgets.Any(b => lines.Any(l => l.SpecialOfferId == b.Id)) || o.Items.Any(i => contracts.Any(c => c.ContractItemId == i.Id))
        });
    }

    public async Task<SpecialOfferDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var o = await offers.GetRequiredAsync(id, ct);
        var usage = await LoadUsageAsync(o, ct);
        var names = await offerScope.LoadNamesAsync([.. o.Items, .. o.Gifts, .. o.ConditionalDiscounts], ct);
        (string Code, string Name) NameOf(Guid itemId) => names.GetValueOrDefault(itemId, ("", ""));
        var gifts = o.Gifts.OrderBy(g => g.Number).ToList();
        var inBills = usage.Where(u => u.BillTypeId is not null).ToList();
        var isRunning = o.IsActive && o.Covers(DateTime.Today);

        return new SpecialOfferDetails(
            new SpecialOfferSummary(o.Id, o.Number, o.Code, o.Name, o.LatinName, o.Kind, DateOrNull(o.StartDate), DateOrNull(o.EndDate), o.IsActive,
                isRunning, inBills.Count > 0),
            o.AccountId, o.CostCenterId, o.CustomerConditionId, o.IsAllBillTypes ? [] : [.. o.BillTypes.Select(t => t.BillTypeId)], o.Class, o.Group,
            o.ItemsCondition, o.GiftsCondition, o.Quantity, o.Unit, o.IsApplicableToCombine, o.ItemsAccount, o.ItemsDiscountAccount, o.GiftsAccount,
            o.GiftsDiscountAccount,
            [.. o.Items.OrderBy(i => i.Number).Select(i => new SpecialOfferItemResponse(NameOf(i.ItemId).Code, NameOf(i.ItemId).Name, new SpecialOfferItemLine
            {
                Id = i.Id, ItemType = i.ItemType, ItemId = i.ItemId, IncludesSubgroups = i.IsIncludeGroups, IsSpecified = i.IsSpecified, Quantity = i.Quantity,
                Unit = i.Unit, PriceKind = i.PriceKind, PriceType = i.PriceType == 0 ? null : i.PriceType, Price = i.Price, DiscountKind = i.DiscountKind,
                Discount = i.Discount, DiscountRatio = i.DiscountRatio, BonusQuantity = i.BonusQuantity,
                GiftNumber = gifts.FindIndex(g => g.Id == i.GiftId) is >= 0 and var index ? index + 1 : null
            }))],
            [.. gifts.Select(g => new SpecialOfferGiftResponse(NameOf(g.ItemId).Code, NameOf(g.ItemId).Name, new SpecialOfferGiftLine
            {
                Id = g.Id, ItemType = g.ItemType, ItemId = g.ItemId == Guid.Empty ? null : g.ItemId, IncludesSubgroups = g.IsIncludeGroups,
                Quantity = g.Quantity, Unit = g.Unit, PriceKind = g.PriceKind, PriceType = g.PriceType == 0 ? null : g.PriceType, Price = g.Price,
                CurrencyId = g.CurrencyId, CurrencyRate = g.CurrencyRate, IsBonus = g.IsBonus, DiscountKind = g.DiscountKind, Discount = g.Discount
            }))],
            [.. o.ConditionalDiscounts.OrderBy(d => d.Number).Select(d => new ConditionalDiscountResponse(NameOf(d.ItemId).Code, NameOf(d.ItemId).Name,
                new ConditionalDiscountLine
                {
                    Id = d.Id, ItemType = d.ItemType, ItemId = d.ItemId, ThresholdKind = d.ThresholdKind, Threshold = d.Value, Unit = d.Unit,
                    DiscountRatio = d.DiscountRatio
                }))],
            await GetBudgetsAsync(o, ct), inBills.Count == 0 ? null : inBills.Max(u => u.Date), [.. inBills.Select(u => u.BillTypeId!.Value).Distinct()]);
    }

    private static DateTime? DateOrNull(DateTime date) => date == Entity.NoDate ? null : date;

    // المصدر: prcGetSOBudgetPeriod
    private async Task<IReadOnlyList<OfferBudgetResponse>> GetBudgetsAsync(SpecialOffer offer, CancellationToken ct)
    {
        if (offer.Budgets.Count == 0)
            return [];
        var ids = offer.Budgets.Select(b => b.PeriodId).ToList();
        var found = await periods.Query().Where(p => ids.Contains(p.Id)).ToDictionaryAsync(p => p.Id, ct);
        var applied = await proposer.GetAppliedAsync(offer.Budgets.Select(b => b.Id), ct);
        return [.. offer.Budgets.OrderBy(b => b.Number).Select(b =>
        {
            var period = found.GetValueOrDefault(b.PeriodId);
            return new OfferBudgetResponse(period is null ? "" : LocalName.Of(period.Name, period.LatinName), period?.StartDate, period?.EndDate,
                applied.GetValueOrDefault(b.Id), new OfferBudgetLine { Id = b.Id, PeriodId = b.PeriodId, Budget = b.Budget });
        })];
    }

    public Task<IReadOnlyList<OfferProposal>> ProposeAsync(OfferProposalRequest request, CancellationToken ct = default) =>
        proposer.ProposeAsync(request, ct);

    // ── الاستعمال ────────────────────────────────────────────────────────────

    /// <param name="BillTypeId">null إذا كان الاستعمال في قيد فترة لا في فاتورة.</param>
    private sealed record Usage(Guid LineId, Guid? BillTypeId, DateTime Date);

    // المصدر: prcSO_UsedBillTypes و prc_GetDateOfLastBillUsesOffer و prcIsSOConditionalContractUsed
    private async Task<List<Usage>> LoadUsageAsync(SpecialOffer offer, CancellationToken ct)
    {
        var lineIds = BillOffers.LineIdsOf(offer).ToList();
        var lines = BillLine.Of(bills.Query());
        var usage = await lines.Where(l => lineIds.Contains(l.Item.SpecialOfferId))
            .Select(l => new { LineId = l.Item.SpecialOfferId, l.Bill.BillTypeId, l.Bill.Date }).Distinct().ToListAsync(ct);
        if (offer.Kind == SpecialOfferKind.Contract)
            usage.AddRange(await (
                from c in contractItems.Query()
                join l in lines on c.BillItemId equals l.Item.Id
                where lineIds.Contains(c.ContractItemId)
                select new { LineId = c.ContractItemId, l.Bill.BillTypeId, l.Bill.Date }).Distinct().ToListAsync(ct));
        var result = usage.ConvertAll(u => new Usage(u.LineId, u.BillTypeId, u.Date));

        if (offer.ConditionalDiscounts.Count > 0)
        {
            var classes = offer.ConditionalDiscounts.ToDictionary(d => d.EntryClass, d => d.Id);
            var names = classes.Keys.ToList();
            var recorded = await (
                from p in periodEntries.Query()
                join e in entries.Query() on p.EntryId equals e.Id
                from l in e.Lines
                where names.Contains(l.Class)
                select new { l.Class, p.ToDate }).Distinct().ToListAsync(ct);
            // الفترة قد تنتهي بعد العقد
            result.AddRange(recorded.Select(r => new Usage(classes[r.Class], null, r.ToDate < offer.EndDate ? r.ToDate : offer.EndDate)));
        }
        return result;
    }

    // ── الحفظ والحذف ─────────────────────────────────────────────────────────

    public Task<Guid> CreateAsync(SpecialOfferRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var offer = new SpecialOffer(request.Name ?? "", request.Kind ?? SpecialOfferKind.Gift, await offers.Query().NextNumberAsync(o => o.Number, ct));
            await ApplyAsync(offer, request, [], ct);
            await offers.AddAsync(offer, ct);
            return offer.Id;
        }, ct);

    public Task UpdateAsync(Guid id, SpecialOfferRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var offer = await offers.GetRequiredAsync(id, ct);
            await ApplyAsync(offer, request, await LoadUsageAsync(offer, ct), ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var offer = await offers.GetRequiredAsync(id, ct);
            offer.EnsureCanDelete((await LoadUsageAsync(offer, ct)).Count > 0);
            offers.Remove(offer);
            return true;
        }, ct);

    private async Task ApplyAsync(SpecialOffer offer, SpecialOfferRequest r, List<Usage> usage, CancellationToken ct)
    {
        if (r.Kind is { } kind && kind != offer.Kind)
            throw new DomainException("OfferKind", Messages.OfferKindFixed, offer.Name);
        if (r.Code is { } code && await offers.Query().AnyAsync(o => o.Code == code && o.Id != offer.Id, ct))
            throw new DomainException("CodeUsed", Messages.CodeAlreadyUsed, code);
        if (r.AccountId is { } accountId && accountId != Guid.Empty)
            await accounts.GetRequiredAsync(accountId, ct);
        if (r.CostCenterId is { } costCenterId && costCenterId != Guid.Empty)
            await costCenters.GetRequiredAsync(costCenterId, ct);
        await offerScope.EnsureCustomerConditionAsync(r.CustomerConditionId, ct);
        await accounts.EnsureUsableAsDefaultAsync(ct, r.ItemsAccountId, r.ItemsDiscountAccountId, r.GiftsAccountId, r.GiftsDiscountAccountId);
        await offerScope.EnsureLinesValidAsync(
        [
            .. (r.Items ?? []).Select(i => (i.ItemType, i.ItemId, i.Unit)),
            .. (r.Gifts ?? []).Where(g => g.ItemId is not null).Select(g => (g.ItemType, g.ItemId!.Value, g.Unit)),
            .. (r.ConditionalDiscounts ?? []).Select(d => (d.ItemType, d.ItemId, d.Unit))
        ], ct);

        offer.Update(r.Code, r.Name, r.LatinName, r.AccountId, r.CostCenterId, r.CustomerConditionId, r.IsActive, r.Class, r.Group, r.ItemsCondition,
            r.GiftsCondition, r.Quantity, r.Unit, r.CanCombine);
        offer.SetAccounts(r.ItemsAccountId, r.ItemsDiscountAccountId, r.GiftsAccountId, r.GiftsDiscountAccountId);
        if (r.StartDate is not null || r.EndDate is not null)
            offer.SetPeriod(r.StartDate, r.EndDate, [.. usage.Select(u => u.Date)]);
        await SetBillTypesAsync(offer, r.BillTypeIds, usage, ct);

        // الهدايا قبل المواد، لأن حسم المادة قد يشير إلى هدية
        if (r.Gifts is not null)
        {
            var gifts = new List<SpecialOfferGift>();
            foreach (var line in r.Gifts)
            {
                var (currencyId, rate) = await currencies.ResolveAsync(line.CurrencyId, line.CurrencyRate, DateTime.Today, ct);
                var gift = line.Id is { } id ? Existing(offer.Gifts, id) : new SpecialOfferGift(line.ItemId ?? Guid.Empty);
                gift.Update(line.ItemType, line.ItemId ?? Guid.Empty, line.IncludesSubgroups, line.Quantity, line.Unit, line.PriceKind, line.PriceType ?? 0,
                    line.Price, currencyId, rate, line.IsBonus, line.DiscountKind, line.Discount);
                gifts.Add(gift);
            }
            foreach (var removed in offer.Gifts.Except(gifts))
                removed.EnsureCanDelete(IsUsed(removed.Id));
            offer.SetGifts(gifts);
        }
        if (r.Items is not null)
        {
            var gifts = offer.Gifts.OrderBy(g => g.Number).ToList();
            var items = r.Items.Select(line =>
            {
                var item = line.Id is { } id ? Existing(offer.Items, id) : new SpecialOfferItem(line.ItemId);
                item.Update(line.ItemType, line.ItemId, line.IsSpecified, line.IncludesSubgroups, line.Quantity, line.Unit, line.PriceKind, line.PriceType ?? 0,
                    line.Price, offer.Kind == SpecialOfferKind.Contract ? OfferDiscountKind.Amount : line.DiscountKind, line.Discount,
                    line.GiftNumber is { } number ? gifts.ElementAtOrDefault(number - 1)?.Id ?? Guid.Empty : Guid.Empty, line.BonusQuantity, line.DiscountRatio);
                return item;
            }).ToList();
            foreach (var removed in offer.Items.Except(items))
                removed.EnsureCanDelete(IsUsed(removed.Id));
            offer.SetItems(items);
        }
        if (r.ConditionalDiscounts is not null)
        {
            var discounts = r.ConditionalDiscounts.Select(line =>
            {
                var discount = line.Id is { } id ? Existing(offer.ConditionalDiscounts, id) : new SpecialOfferConditionalDiscount(line.ItemId);
                discount.Update(line.ItemType, line.ItemId, line.ThresholdKind, line.Threshold, line.Unit, line.DiscountRatio);
                return discount;
            }).ToList();
            foreach (var removed in offer.ConditionalDiscounts.Except(discounts))
                removed.EnsureCanDelete(IsUsed(removed.Id));
            offer.SetConditionalDiscounts(discounts);
        }
        if (r.Budgets is not null)
        {
            await periods.LoadRequiredAsync(r.Budgets.Select(b => b.PeriodId), ct);
            var budgets = r.Budgets.Select(line =>
            {
                var budget = line.Id is { } id ? Existing(offer.Budgets, id) : new SpecialOfferPeriodBudget(line.PeriodId);
                budget.Update(line.PeriodId, line.Budget);
                return budget;
            }).ToList();
            foreach (var removed in offer.Budgets.Except(budgets))
                removed.EnsureCanDelete(IsUsed(removed.Id));
            offer.SetBudgets(budgets);
        }
        offer.EnsureComplete();

        bool IsUsed(Guid lineId) => usage.Exists(u => u.LineId == lineId);
    }

    private static T Existing<T>(IReadOnlyList<T> lines, Guid id) where T : Entity =>
        lines.FirstOrDefault(l => l.Id == id) ?? throw RepositoryExtensions.NotFound<SpecialOffer>();

    private async Task SetBillTypesAsync(SpecialOffer offer, IReadOnlyList<Guid>? ids, List<Usage> usage, CancellationToken ct)
    {
        if (ids is null)
            return;
        await billTypes.LoadRequiredAsync(ids, ct);
        offer.SetBillTypes([.. ids]);
        if (usage.Exists(u => u.BillTypeId is { } used && !offer.IsFor(used)))
            throw new DomainException("OfferBillType", Messages.OfferBillTypeUsed, offer.Name);
    }

    // ── التقارير ─────────────────────────────────────────────────────────────

    // المصدر: PrcDetailedSpecialOfferReport
    public async Task<IReadOnlyList<OfferUsageRow>> GetUsageAsync(
        DateTime? from = null, DateTime? to = null, SpecialOfferKind? kind = null, Guid? offerId = null, Guid? accountId = null, Guid? customerId = null,
        Guid? customerConditionId = null, CancellationToken ct = default)
    {
        var selected = await offers.Query().AsNoTracking().Where(o => (kind == null || o.Kind == kind) && (offerId == null || o.Id == offerId)).ToListAsync(ct);
        var offerOf = selected.SelectMany(o => BillOffers.LineIdsOf(o).Select(id => (id, o))).ToDictionary(x => x.id, x => x.o);

        var query = bills.Query().Where(b => (from == null || b.Date >= from) && (to == null || b.Date <= to) && (customerId == null || b.CustomerId == customerId))
            .Where(b => !billTypes.Query().Any(t => t.Id == b.BillTypeId && (t.Group == BillTypeGroup.SalesOrder || t.Group == BillTypeGroup.PurchaseOrder)));
        if (accountId is { } account)
        {
            var accountIds = (await scope.OfAccountAsync(account, ct)).ConvertAll(a => a.Id);
            query = query.Where(b => accountIds.Contains(b.CustomerAccountId));
        }
        if (customerConditionId is not null)
        {
            var matched = (await conditions.ApplyAsync(customers.Query(), customerConditionId, ct)).Select(c => c.Id);
            query = query.Where(b => matched.Contains(b.CustomerId));
        }
        var lines = BillLine.Of(query);
        var used = await lines.Where(l => l.Item.SpecialOfferId != Guid.Empty)
            .Select(l => new { l.Bill, l.Item, LineId = l.Item.SpecialOfferId, Discount = l.Item.Discount }).AsNoTracking().ToListAsync(ct);
        used.AddRange(await (
            from l in lines
            join c in contractItems.Query() on l.Item.Id equals c.BillItemId
            select new { l.Bill, l.Item, LineId = c.ContractItemId, c.Discount }).AsNoTracking().ToListAsync(ct));

        var found = used.Where(u => offerOf.ContainsKey(u.LineId)).ToList();
        var materialIds = found.Select(u => u.Item.MaterialId).Distinct().ToList();
        var cards = await materials.Query().AsNoTracking().Where(m => materialIds.Contains(m.Id)).ToDictionaryAsync(m => m.Id, ct);
        return [.. found.GroupBy(u => (Offer: offerOf[u.LineId].Id, Bill: u.Bill.Id)).Select(g =>
        {
            var (o, b) = (offerOf[g.First().LineId], g.First().Bill);
            var gifts = o.Kind == SpecialOfferKind.Contract
                ? g.Sum(u => u.Item.BonusQuantity)
                : g.Where(u => o.Gifts.Any(x => x.Id == u.LineId)).Sum(u => u.Item.Quantity + u.Item.BonusQuantity);
            return new OfferUsageRow(o.Id, o.Code, LocalName.Of(o.Name, o.LatinName), o.Kind, b.Id, b.Number, b.Date, b.BillTypeId, b.CustomerId, b.CustomerName,
                b.Total, o.CountOf([.. g.Select(u => (u.LineId, cards[u.Item.MaterialId], u.Item.Quantity))]), g.Sum(u => u.Discount), gifts);
        }).OrderBy(r => r.Date).ThenBy(r => r.BillNumber).ThenBy(r => r.OfferCode)];
    }

    // المصدر: PrcTotalSpecialOfferReport
    public async Task<IReadOnlyList<OfferTotalRow>> GetTotalsAsync(
        DateTime? from = null, DateTime? to = null, SpecialOfferKind? kind = null, CancellationToken ct = default) =>
        [.. (await GetUsageAsync(from, to, kind, ct: ct)).GroupBy(r => r.OfferId).Select(g =>
        {
            var first = g.First();
            return new OfferTotalRow(first.OfferId, first.OfferCode, first.OfferName, first.Kind, g.Count(), g.Sum(r => r.Count), g.Sum(r => r.Discount),
                g.Sum(r => r.GiftQuantity));
        }).OrderBy(r => r.Kind).ThenBy(r => r.OfferCode)];

    // ── العروض القديمة ───────────────────────────────────────────────────────

    // المصدر: prcSO_UpgradeFromOldSystem
    public Task<int> UpgradeOldAsync(CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var moved = offers.Query().Select(o => o.Id);
            var old = await oldOffers.Query().AsNoTracking().Where(o => !moved.Contains(o.Id)).OrderBy(o => o.Number).ToListAsync(ct);
            var upgraded = old.ConvertAll(SpecialOffer.FromLegacy).ToDictionary(o => o.Id);
            await offers.AddRangeAsync(upgraded.Values, ct);

            var ids = upgraded.Keys.ToList();
            foreach (var bill in await bills.Query().Where(b => b.Items.Any(i => ids.Contains(i.SpecialOfferId))).ToListAsync(ct))
                bill.RelinkOffers(i => upgraded.TryGetValue(i.SpecialOfferId, out var offer)
                    ? offer.FindLineFor(i.MaterialId, i.SpecialOfferType != BillOffers.ItemOfOffer)
                    : null);
            return upgraded.Count;
        }, ct);
}
