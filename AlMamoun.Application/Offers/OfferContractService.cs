using AlMamoun.Application.Currencies;
using AlMamoun.Application.JournalEntries;
using AlMamoun.Contracts.DTOs.Offers;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Offers;

namespace AlMamoun.Application.Offers;

/// <summary>
/// الحسم المشروط في عقود العروض.
/// المصدر: prcSOContractCondCusts و prcSOContractCondDiscounts_GenEntry و repSOCalcContractCondDisc و repSOAchievedContractCondDisc.
/// </summary>
public sealed class OfferContractService(
    IRepository<SpecialOffer> offers,
    IRepository<SpecialOfferPeriodEntry> periods,
    IRepository<Bill> bills,
    IRepository<BillType> billTypes,
    IRepository<Customer> customers,
    IRepository<Material> materials,
    IRepository<MaterialAccounts> materialAccounts,
    IRepository<JournalEntry> entries,
    OfferScope offerScope,
    CardScope scope,
    CurrencyService currencies,
    Ledger ledger,
    BranchAccess branches,
    IUnitOfWork unitOfWork) : IOfferContractService
{
    /// <summary>قلم مبيع أو مرتجع عليه حسم مشروط. القلم الذي يطابق أكثر من حسم يرد مع كل منها، كالأصل.</summary>
    /// <param name="Quantity">بوحدة الحسم، وسالبة للمرتجع.</param>
    /// <param name="Value">الصافي، وسالب للمرتجع.</param>
    private sealed record Purchase(
        Customer Customer, SpecialOffer Offer, SpecialOfferConditionalDiscount Discount, Material Material, BillType BillType, DateTime Date, decimal Quantity,
        decimal Value)
    {
        public (Guid CustomerId, Guid DiscountId) Key => (Customer.Id, Discount.Id);
    }

    // ── المشتريات ────────────────────────────────────────────────────────────

    private async Task<List<Purchase>> LoadAsync(DateTime from, DateTime to, Guid? accountId, Guid? customerId, Guid branchId, CancellationToken ct)
    {
        var (first, next) = (from.Date, to.Date.AddDays(1));
        var contracts = await offers.Query().AsNoTracking().Where(o => o.Kind == SpecialOfferKind.Contract && o.IsActive && o.ConditionalDiscounts.Any()
            && o.StartDate < next && o.EndDate >= first).ToListAsync(ct);
        if (contracts.Count == 0)
            return [];

        var sold = from b in bills.Query().AsNoTracking()
            join t in billTypes.Query() on b.BillTypeId equals t.Id
            where (t.Kind == BillKind.Sale || t.Kind == BillKind.SaleReturn) && t.Group != BillTypeGroup.SalesOrder && t.Group != BillTypeGroup.PurchaseOrder
                && b.CustomerId != Guid.Empty && b.Date >= first && b.Date < next && (customerId == null || b.CustomerId == customerId)
                && (branchId == Guid.Empty || b.BranchId == branchId)
            select b;
        if (accountId is { } account)
        {
            var accountIds = (await scope.OfAccountAsync(account, ct)).ConvertAll(a => a.Id);
            sold = sold.Where(b => accountIds.Contains(b.CustomerAccountId));
        }
        var found = await sold.OrderBy(b => b.Date).ThenBy(b => b.Number).ToListAsync(ct);
        var typeIds = found.Select(b => b.BillTypeId).Distinct().ToList();
        var types = await billTypes.Query().AsNoTracking().Where(t => typeIds.Contains(t.Id)).ToDictionaryAsync(t => t.Id, ct);
        var customerIds = found.Select(b => b.CustomerId).Distinct().ToList();
        var buyers = await customers.Query().AsNoTracking().Where(c => customerIds.Contains(c.Id)).ToDictionaryAsync(c => c.Id, ct);
        var materialIds = found.SelectMany(b => b.Items).Select(i => i.MaterialId).Distinct().ToList();
        var cards = await materials.Query().AsNoTracking().Where(m => materialIds.Contains(m.Id)).ToDictionaryAsync(m => m.Id, ct);
        var fits = await offerScope.LoadCustomerTestAsync(contracts, customerIds, ct);
        var accepts = await offerScope.LoadMaterialTestAsync(contracts.SelectMany(o => o.ConditionalDiscounts), materialIds, ct);

        var result = new List<Purchase>();
        foreach (var bill in found.Where(b => buyers.ContainsKey(b.CustomerId)))
        {
            var (customer, type) = (buyers[bill.CustomerId], types[bill.BillTypeId]);
            var sign = type.Kind == BillKind.Sale ? 1 : -1;
            var adjustments = bill.AdjustmentsExtra - bill.AdjustmentsDiscount - bill.BonusDiscount;
            foreach (var offer in contracts.Where(o => o.Covers(bill.Date) && o.IsFor(type.Id) && fits(o, customer, bill.CostCenterId)))
            // هدايا العروض لا تُحسب من المشتريات
            foreach (var item in bill.Items.Where(i => i.Price != 0 && i.SpecialOfferType != BillOffers.GiftOfOffer))
            {
                var material = cards[item.MaterialId];
                var gross = item.Price * item.QuantityInUnit(material);
                var net = gross - item.Discount + item.Extra + (bill.Total == 0 ? 0 : adjustments * gross / bill.Total);
                result.AddRange(offer.ConditionalDiscounts.Where(d => accepts(d, material)).Select(d =>
                    new Purchase(customer, offer, d, material, type, bill.Date, sign * d.QuantityOf(material, item.Quantity), sign * net)));
            }
        }
        return result;
    }

    private static bool IsAchieved(IEnumerable<Purchase> purchases)
    {
        var all = purchases.ToList();
        return all[0].Discount.IsAchieved(all.Sum(p => p.Quantity), all.Sum(p => p.Value));
    }

    // ── التقرير ──────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<ConditionalDiscountRow>> GetDiscountsAsync(
        DateTime from, DateTime to, Guid? accountId = null, Guid? customerId = null, Guid? branchId = null, bool byMonth = false,
        CancellationToken ct = default)
    {
        EnsureOrder(from, to);
        var purchases = await LoadAsync(from, to, accountId, customerId, branchId ?? Guid.Empty, ct);
        var names = await offerScope.LoadNamesAsync(purchases.Select(p => p.Discount).Distinct(), ct);
        var classes = purchases.Select(p => p.Discount.EntryClass).Distinct().ToList();
        var (first, next) = (from.Date, to.Date.AddDays(1));
        // السطر يُعرف زبونه من حسابه المقابل، كالأصل: الزبائن المشتركون في حساب واحد يظهر لكل منهم مجموعهم
        var recorded = await (
            from e in entries.Query()
            where e.Date >= first && e.Date < next && (branchId == null || e.BranchId == branchId)
            from l in e.Lines
            where classes.Contains(l.Class)
            select new { l.Class, l.ContraAccountId, e.Date, Amount = l.Debit - l.Credit }).ToListAsync(ct);

        var rows = new List<ConditionalDiscountRow>();
        foreach (var group in purchases.GroupBy(p => p.Key))
        {
            var (customer, offer, discount) = (group.First().Customer, group.First().Offer, group.First().Discount);
            var isAchieved = IsAchieved(group);
            foreach (var (start, end) in byMonth ? MonthsOf(from.Date, to.Date) : [(from.Date, to.Date)])
            {
                var inRange = group.Where(p => p.Date.Date >= start && p.Date.Date <= end).ToList();
                var amount = recorded.Where(x => x.Class == discount.EntryClass && x.ContraAccountId == customer.ConditionalContraDiscountAccountId
                    && x.Date.Date >= start && x.Date.Date <= end).Sum(x => x.Amount);
                if (inRange.Count == 0 && amount == 0)
                    continue;
                var value = inRange.Sum(p => p.Value);
                rows.Add(new ConditionalDiscountRow(customer.Id, LocalName.Of(customer.CustomerName, customer.LatinName), offer.Id,
                    LocalName.Of(offer.Name, offer.LatinName), discount.Id, names.GetValueOrDefault(discount.ItemId, ("", "")).Item2, start, end,
                    inRange.Sum(p => p.Quantity), value, discount.DiscountRatio, value * discount.DiscountRatio / 100, amount, discount.ThresholdKind,
                    discount.Value, isAchieved, ElapsedPercent(offer, start, end)));
            }
        }
        return [.. rows.OrderBy(r => r.CustomerName).ThenBy(r => r.From).ThenBy(r => r.OfferName).ThenBy(r => r.ItemName)];
    }

    private static decimal ElapsedPercent(SpecialOffer offer, DateTime from, DateTime to)
    {
        var (start, end) = (offer.StartDate.Date, offer.EndDate.Date);
        var covered = (to < end ? to : end) - (from > start ? from : start);
        return Math.Max(0, covered.Days + 1) * 100m / ((end - start).Days + 1);
    }

    private static IEnumerable<(DateTime From, DateTime To)> MonthsOf(DateTime from, DateTime to)
    {
        for (var start = from; start <= to;)
        {
            var end = new DateTime(start.Year, start.Month, 1).AddMonths(1).AddDays(-1);
            yield return (start, end < to ? end : to);
            start = end.AddDays(1);
        }
    }

    // ── الاحتساب ─────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<OfferPeriodResponse>> GetPeriodsAsync(int? year = null, Guid? branchId = null, CancellationToken ct = default) =>
        await ToResponsesAsync(await periods.Query().AsNoTracking().Where(p => (year == null || p.ToDate.Year == year) && (branchId == null || p.BranchId == branchId))
            .OrderBy(p => p.FromDate).ToListAsync(ct), ct);

    public Task<OfferPeriodResponse> CalculatePeriodAsync(OfferPeriodRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var period = new SpecialOfferPeriodEntry(request.From, request.To, await branches.ResolveAsync(request.BranchId, Guid.Empty, ct));
            var next = period.ToDate.AddDays(1);
            var overlapping = await periods.Query().Where(p => p.BranchId == period.BranchId && p.FromDate < next && p.ToDate >= period.FromDate).ToListAsync(ct);
            if (overlapping.Find(p => p.Kind == OfferPeriodKind.Yearly) is { } closed)
                throw new DomainException("OfferPeriodClosed", Messages.OfferPeriodClosed, Text(closed.FromDate), Text(closed.ToDate));
            foreach (var old in overlapping)
                await ledger.DeleteAsync(old.EntryId, ct);
            periods.RemoveRange(overlapping);
            // ضمن الـ transaction نفسها، لأن رقم القيد التالي يُقرأ من القاعدة
            await unitOfWork.SaveChangesAsync(ct);

            var purchases = await LoadAsync(period.FromDate, period.ToDate, null, null, period.BranchId, ct);
            var entry = await AddEntryAsync(purchases, period, null, Messages.NoteOfferMonthly, ct);
            period.SetEntry(OfferPeriodKind.Monthly, entry?.Id ?? Guid.Empty);
            await periods.AddAsync(period, ct);
            return ToResponse(period, entry);
        }, ct);

    public Task<IReadOnlyList<OfferPeriodResponse>> CloseYearAsync(int year, Guid? branchId = null, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync<IReadOnlyList<OfferPeriodResponse>>(async () =>
        {
            if (year is < 1980 or > 9998)
                throw new DomainException("PeriodOrder", Messages.PeriodEndBeforeStart);
            var branch = await branches.ResolveAsync(branchId, Guid.Empty, ct);
            var (first, next) = (new DateTime(year, 1, 1), new DateTime(year + 1, 1, 1));
            var all = await periods.Query().Where(p => p.BranchId == branch && p.FromDate >= first && p.ToDate < next).OrderBy(p => p.FromDate).ToListAsync(ct);
            if (SpecialOfferPeriodEntry.FindGap(year, all) is { } gap)
                throw new DomainException("OfferPeriodGap", Messages.OfferPeriodGap, Text(gap.From), Text(gap.To));

            var purchases = await LoadAsync(first, next.AddDays(-1), null, null, branch, ct);
            var achieved = purchases.GroupBy(p => p.Key).Where(IsAchieved).Select(g => g.Key).ToHashSet();
            var result = new List<OfferPeriodResponse>();
            foreach (var period in all)
            {
                var old = period.EntryId == Guid.Empty ? null : await entries.GetByIdAsync(period.EntryId, ct);
                if (old is not null)
                    await ledger.DeleteAsync(old, ct);
                await unitOfWork.SaveChangesAsync(ct);
                var entry = await AddEntryAsync(purchases.FindAll(p => achieved.Contains(p.Key) && p.Date.Date >= period.FromDate.Date && p.Date.Date <= period.ToDate.Date),
                    period, old?.Number, Messages.NoteOfferYearly, ct);
                period.SetEntry(OfferPeriodKind.Yearly, entry?.Id ?? Guid.Empty);
                await unitOfWork.SaveChangesAsync(ct);
                result.Add(ToResponse(period, entry));
            }
            return result;
        }, ct);

    public Task DeletePeriodAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var period = await periods.GetRequiredAsync(id, ct);
            await ledger.DeleteAsync(period.EntryId, ct);
            periods.Remove(period);
            return true;
        }, ct);

    /// <summary>
    /// قيد واحد للفترة: حساب الحسم مدين، والحساب المقابل في بطاقة كل زبون دائن بمجموع حسمه، والعكس إذا زادت المرتجعات.
    /// </summary>
    /// <returns>null إذا لم يكن هناك حسم.</returns>
    private async Task<JournalEntry?> AddEntryAsync(
        List<Purchase> purchases, SpecialOfferPeriodEntry period, int? number, string note, CancellationToken ct)
    {
        var missing = purchases.Select(p => p.Customer).Where(c => c.ConditionalContraDiscountAccountId == Guid.Empty).DistinctBy(c => c.Id)
            .Select(c => LocalName.Of(c.CustomerName, c.LatinName)).ToList();
        if (missing.Count > 0)
            throw new DomainException("OfferContraAccount", Messages.OfferContraAccountMissing, string.Join(", ", missing));

        var accountOf = await LoadDiscountAccountsAsync(purchases, ct);
        var details = purchases.GroupBy(p => (Account: accountOf(p), Contra: p.Customer.ConditionalContraDiscountAccountId, Class: p.Discount.EntryClass))
            .Select(g => (g.Key.Account, g.Key.Contra, g.Key.Class, Amount: g.Sum(p => p.Value * p.Discount.DiscountRatio / 100))).Where(d => d.Amount != 0).ToList();
        if (details.Count == 0)
            return null;

        var (currencyId, rate) = await currencies.ResolveAsync(null, null, period.ToDate, ct);
        var entry = new JournalEntry(period.ToDate);
        entry.Update(type: 1, number: number ?? await ledger.NextNumberAsync(period.BranchId, ct), notes: string.Format(note, Text(period.FromDate), Text(period.ToDate)),
            currencyRate: rate, security: 1, branchId: period.BranchId, currencyId: currencyId);
        var contraOf = new Dictionary<Guid, Guid>();
        foreach (var d in details)
            contraOf[AddLine(d.Account, d.Amount, d.Class, d.Contra).Id] = d.Contra;
        foreach (var customer in details.GroupBy(d => d.Contra).Where(g => g.Sum(d => d.Amount) != 0))
            AddLine(customer.Key, -customer.Sum(d => d.Amount), "", Guid.Empty);

        await entries.AddAsync(entry, ct);
        await ledger.PostAsync(entry, ct);
        foreach (var (lineId, contra) in contraOf)
            entry.ChangeLineContraAccount(lineId, contra);
        return entry;

        JournalEntryLine AddLine(Guid account, decimal amount, string className, Guid contra) => entry.AddLine(new JournalEntryLine(account,
            debit: Math.Max(amount, 0), credit: Math.Max(-amount, 0), currencyRate: rate, @class: className, currencyId: currencyId, contraAccountId: contra));
    }

    /// <summary>حساب الحسم: العقد، ثم المادة في نمط الفاتورة، ثم مجموعتها، ثم النمط.</summary>
    private async Task<Func<Purchase, Guid>> LoadDiscountAccountsAsync(List<Purchase> purchases, CancellationToken ct)
    {
        var typeIds = purchases.Select(p => p.BillType.Id).Distinct().ToList();
        var objectIds = purchases.SelectMany(p => new[] { p.Material.Id, p.Material.GroupId }).Distinct().ToList();
        var special = (await materialAccounts.Query().AsNoTracking().Where(a => typeIds.Contains(a.BillTypeId) && objectIds.Contains(a.ObjectId)).ToListAsync(ct))
            .DistinctBy(a => (a.BillTypeId, a.ObjectId)).ToDictionary(a => (a.BillTypeId, a.ObjectId), a => a.DiscountAccountId);
        return p =>
        {
            Guid[] candidates =
            [
                p.Offer.ItemsDiscountAccount, special.GetValueOrDefault((p.BillType.Id, p.Material.Id)),
                special.GetValueOrDefault((p.BillType.Id, p.Material.GroupId)), p.BillType.DefaultDiscountAccountId
            ];
            var account = Array.Find(candidates, id => id != Guid.Empty);
            return account != Guid.Empty
                ? account
                : throw new DomainException("OfferDiscountAccount", Messages.OfferDiscountAccountMissing, p.Offer.Name, p.BillType.Name);
        };
    }

    // ── أدوات ────────────────────────────────────────────────────────────────

    private async Task<IReadOnlyList<OfferPeriodResponse>> ToResponsesAsync(List<SpecialOfferPeriodEntry> list, CancellationToken ct)
    {
        var ids = list.Select(p => p.EntryId).ToList();
        var found = await entries.Query().AsNoTracking().IgnoreAutoIncludes().Where(e => ids.Contains(e.Id)).ToDictionaryAsync(e => e.Id, ct);
        return list.ConvertAll(p => ToResponse(p, found.GetValueOrDefault(p.EntryId)));
    }

    private static OfferPeriodResponse ToResponse(SpecialOfferPeriodEntry p, JournalEntry? entry) =>
        new(p.Id, p.FromDate, p.ToDate, p.Kind, p.BranchId, p.EntryId, entry?.Number, entry?.Debit ?? 0);

    private static void EnsureOrder(DateTime from, DateTime to)
    {
        if (to.Date < from.Date)
            throw new DomainException("PeriodOrder", Messages.PeriodEndBeforeStart);
    }

    private static string Text(DateTime date) => date.ToString("yyyy-MM-dd");
}
