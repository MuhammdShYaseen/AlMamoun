using AlMamoun.Application.Materials;
using AlMamoun.Contracts.DTOs.Offers;
using AlMamoun.Domain.Accounting.Budgets;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Offers;

namespace AlMamoun.Application.Offers;

/// <summary>
/// العروض التي تناسب فاتورة لم تُحفظ بعد. يحمّل ما يلزم، والحساب نفسه في OfferMatcher.
/// المصدر: prcSO_CheckBillBonusSales و prcSO_GetBillContracts و prcSO_GetBillMultiItems و prcGetProposedSpeicalOffer_EstimatedBudget.
/// </summary>
public sealed class OfferProposer(
    IRepository<SpecialOffer> offers,
    IRepository<BudgetPeriod> periods,
    IRepository<Bill> bills,
    IRepository<BillType> billTypes,
    IRepository<Customer> customers,
    IRepository<Material> materials,
    BillOffers billOffers,
    OfferScope scope,
    MaterialParts parts,
    BranchAccess branches)
{
    internal async Task<IReadOnlyList<OfferProposal>> ProposeAsync(OfferProposalRequest r, CancellationToken ct)
    {
        var type = await billTypes.GetRequiredAsync(r.BillTypeId, ct);
        var customer = r.CustomerId is { } customerId && customerId != Guid.Empty ? await customers.GetRequiredAsync(customerId, ct) : null;
        var cards = await materials.LoadRequiredAsync(r.Items.Select(i => i.MaterialId), ct);
        var lines = r.Items.Select((i, index) =>
        {
            var material = cards[i.MaterialId];
            material.EnsureFactorAllowed(i.Unit, i.UnitFactor);
            material.EnsureQuantity(i.Quantity);
            var factor = i.UnitFactor ?? material.UnitFactor(i.Unit);
            return new OfferBillLine(index, material, i.Quantity * factor, i.Unit, factor, i.Price);
        }).ToList();

        var (day, next) = (r.Date.Date, r.Date.Date.AddDays(1));
        var periodIds = await periods.Query().Where(p => p.StartDate < next && p.EndDate >= day).Select(p => p.Id).ToListAsync(ct);
        var running = await offers.Query().AsNoTracking()
            .Where(o => o.IsActive && (o.IsAllBillTypes || o.BillTypes.Any(t => t.BillTypeId == type.Id)))
            .Where(o => o.Kind == SpecialOfferKind.PeriodBudget
                ? o.Budgets.Any(b => periodIds.Contains(b.PeriodId))
                : o.StartDate < next && o.EndDate >= day).ToListAsync(ct);
        running = await branches.WhereAllowedAsync(await branches.ResolveAsync(r.BranchId, type.DefaultBranchId, ct), running, ct);
        var fits = await scope.LoadCustomerTestAsync(running, customer is null ? [] : [customer.Id], ct);
        running = running.FindAll(o => fits(o, customer, r.CostCenterId ?? type.DefaultCostCenterId));

        var accepts = await scope.LoadMaterialTestAsync(running.SelectMany(o => o.Items.Concat<IOfferLine>(o.Gifts)), cards.Keys, ct);
        var giftIds = running.Where(o => o.Kind == SpecialOfferKind.Gift).SelectMany(o => o.Gifts)
            .Where(g => g.ItemType == OfferItemType.Material && g.ItemId != Guid.Empty && !cards.ContainsKey(g.ItemId)).Select(g => g.ItemId);
        foreach (var (id, material) in await materials.LoadRequiredAsync(giftIds, ct))
            cards[id] = material;
        var matcher = new OfferMatcher(accepts, await LoadPricesAsync(type, customer, cards.Values, ct), id => cards[id]);
        var contracts = await billOffers.LoadAsync(r.Items.Select(i => i.ContractItemId ?? Guid.Empty), ct);
        var applied = await GetAppliedAsync(running.SelectMany(o => o.Budgets).Select(b => b.Id), ct);

        var proposals = new List<OfferProposal>();
        foreach (var o in running.OrderBy(o => o.Kind).ThenByDescending(o => o.Items.Select(i => i.Quantity).DefaultIfEmpty().Max()).ThenByDescending(o => o.Number))
        {
            var name = LocalName.Of(o.Name, o.LatinName);
            if (o.Kind == SpecialOfferKind.PeriodBudget)
                proposals.AddRange(o.Budgets.Where(b => periodIds.Contains(b.PeriodId)).OrderBy(b => b.Number).Select(b => new OfferProposal(o.Id, o.Code, name,
                    o.Kind, 1, [], [], new OfferProposalBudget(b.Id, b.PeriodId, b.Budget, applied.GetValueOrDefault(b.Id)))));
            else if (matcher.Match(o, lines.FindAll(l => IsFree(r.Items[l.Index], o))) is { } match)
                proposals.Add(new OfferProposal(o.Id, o.Code, name, o.Kind, match.Count,
                    [.. match.Changes.Select(c => new OfferProposalChange(c.Index, c.LineId, c.Group, c.Quantity / lines[c.Index].UnitFactor, c.Price,
                        c.Bonus / lines[c.Index].UnitFactor, c.Discount, c.IsGift, c.IsBonus))],
                    [.. match.NewLines.Select(g => new OfferProposalGift(g.ForIndex, g.LineId, g.Material.Id, g.Material.Code,
                        LocalName.Of(g.Material.Name, g.Material.LatinName), g.Unit, g.Quantity, g.Price, g.Discount, g.IsBonus))], null));
        }
        return proposals;

        // لكل قلم عرض واحد وعقد واحد، ولا يجتمعان إلا إذا سمح العقد
        bool IsFree(OfferProposalItem item, SpecialOffer offer)
        {
            var (hasOffer, contract) = (item.SpecialOfferLineId is { } line && line != Guid.Empty, contracts.GetValueOrDefault(item.ContractItemId ?? Guid.Empty));
            return offer.Kind == SpecialOfferKind.Contract
                ? contract is null && (!hasOffer || offer.IsApplicableToCombine)
                : !hasOffer && contract is not { IsApplicableToCombine: false };
        }
    }

    /// <summary>ما مُنح من كل ميزانية.</summary>
    internal async Task<Dictionary<Guid, decimal>> GetAppliedAsync(IEnumerable<Guid> budgetIds, CancellationToken ct)
    {
        var ids = budgetIds.ToList();
        return ids.Count == 0
            ? []
            : await bills.Query().IgnoreAutoIncludes()
                // عرض الطلبية يُحسب في فاتورتها
                .Where(b => !billTypes.Query().Any(t => t.Id == b.BillTypeId && (t.Group == BillTypeGroup.SalesOrder || t.Group == BillTypeGroup.PurchaseOrder)))
                .SelectMany(b => b.Items).Where(i => ids.Contains(i.SpecialOfferId)).GroupBy(i => i.SpecialOfferId)
                .Select(g => new { g.Key, Total = g.Sum(i => i.Discount) }).ToDictionaryAsync(x => x.Key, x => x.Total, ct);
    }

    private async Task<Func<Material, EntryPriceSource, MaterialUnit, decimal?>> LoadPricesAsync(
        BillType type, Customer? customer, IEnumerable<Material> cards, CancellationToken ct)
    {
        var components = new Dictionary<Guid, List<(MaterialComponent Row, Material Material)>>();
        foreach (var material in cards.Where(m => m.CalculatePriceFromComponents))
            components[material.Id] = await parts.GetComponentsAsync(material.Id, ct);
        return (material, source, unit) =>
            type.SuggestPrice(customer, t => MaterialParts.SellingPrice(material, components.GetValueOrDefault(material.Id) ?? [], t, unit), source);
    }
}
