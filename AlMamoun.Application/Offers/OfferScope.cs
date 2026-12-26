using AlMamoun.Application.Settings;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Offers;
using AlMamoun.Domain.Settings.Conditions;

namespace AlMamoun.Application.Offers;

/// <summary>ما تشترك فيه خدمات العروض: أي المواد يشملها البند، وأي الفواتير يشملها العرض. المصدر: prcIsMatCondVerified و prcIsCustCondVerified.</summary>
public sealed class OfferScope(
    IRepository<Material> materials,
    IRepository<MaterialGroup> groups,
    IRepository<Customer> customers,
    IRepository<SavedCondition> savedConditions,
    ConditionFilter conditions,
    CardScope scope)
{
    /// <summary>هل يشمل البند المادة؟ البنود والمواد تُحمَّل مرة واحدة، ثم يُسأل عن أي زوج منها.</summary>
    internal async Task<Func<IOfferLine, Material, bool>> LoadMaterialTestAsync(
        IEnumerable<IOfferLine> lines, IReadOnlyCollection<Guid> materialIds, CancellationToken ct)
    {
        var used = lines.Where(l => l.ItemId != Guid.Empty).ToList();
        var byCondition = new Dictionary<Guid, HashSet<Guid>>();
        foreach (var id in used.Where(l => l.ItemType == OfferItemType.Condition).Select(l => l.ItemId).Distinct())
            byCondition[id] = [.. await (await conditions.ApplyAsync(materials.Query().Where(m => materialIds.Contains(m.Id)), id, ct))
                .Select(m => m.Id).ToListAsync(ct)];

        var withSubgroups = used.Where(l => l.ItemType == OfferItemType.MaterialGroup && l.IsIncludeGroups).Select(l => l.ItemId).Distinct().ToList();
        var children = withSubgroups.Count == 0 ? null : (await groups.Query().AsNoTracking()
            .Select(g => new CardParent(g.Id, g.ParentId)).ToListAsync(ct)).ToLookup(g => g.ParentId, g => g.Id);
        var below = withSubgroups.ToDictionary(id => id, id => Hierarchy.Expand([id], g => children![g]).Select(g => g.Id).ToHashSet());

        return (line, material) => line.ItemType switch
        {
            OfferItemType.Material => line.ItemId == material.Id,
            OfferItemType.MaterialGroup => line.IsIncludeGroups && below.TryGetValue(line.ItemId, out var ids)
                ? ids.Contains(material.GroupId)
                : line.ItemId == material.GroupId,
            _ => byCondition.TryGetValue(line.ItemId, out var matched) && matched.Contains(material.Id)
        };
    }

    /// <summary>هل يشمل العرض فاتورة بهذا الزبون ومركز الكلفة؟ لا يفحص التاريخ ولا النمط.</summary>
    internal async Task<Func<SpecialOffer, Customer?, Guid, bool>> LoadCustomerTestAsync(
        IReadOnlyCollection<SpecialOffer> offers, IReadOnlyCollection<Guid> customerIds, CancellationToken ct)
    {
        var accounts = new Dictionary<Guid, HashSet<Guid>>();
        foreach (var id in offers.Select(o => o.AccountId).Where(id => id != Guid.Empty).Distinct())
            accounts[id] = [.. (await scope.OfAccountAsync(id, ct)).Select(a => a.Id)];
        var centers = new Dictionary<Guid, HashSet<Guid>>();
        foreach (var id in offers.Select(o => o.CostCenterId).Where(id => id != Guid.Empty).Distinct())
            centers[id] = [.. await scope.OfCostCenterAsync(id, ct)];
        var matched = new Dictionary<Guid, HashSet<Guid>>();
        foreach (var id in offers.Select(o => o.CustomerConditionId).Where(id => id != Guid.Empty).Distinct())
            matched[id] = [.. await (await conditions.ApplyAsync(customers.Query().Where(c => customerIds.Contains(c.Id)), id, ct))
                .Select(c => c.Id).ToListAsync(ct)];

        return (offer, customer, costCenterId) =>
        {
            var hasCondition = offer.CustomerConditionId != Guid.Empty;
            // شرط الزبائن في العقد يحل محل الحساب، وفي بقية العروض يجتمعان
            var checksAccount = offer.AccountId != Guid.Empty && !(hasCondition && offer.Kind == SpecialOfferKind.Contract);
            return (customer is not null || offer.Kind != SpecialOfferKind.Contract)
                && (offer.CostCenterId == Guid.Empty || centers[offer.CostCenterId].Contains(costCenterId))
                && (!hasCondition || (customer is not null && matched[offer.CustomerConditionId].Contains(customer.Id)))
                && (!checksAccount || (customer is not null && accounts[offer.AccountId].Contains(customer.AccountId)));
        };
    }

    /// <summary>رمز ما تشير إليه البنود واسمه. ما حُذف في البرنامج الأصلي لا يرد.</summary>
    internal async Task<Dictionary<Guid, (string Code, string Name)>> LoadNamesAsync(IEnumerable<IOfferLine> lines, CancellationToken ct)
    {
        var ids = lines.Select(l => l.ItemId).Distinct().ToList();
        var cards = await materials.Query().Where(m => ids.Contains(m.Id)).Select(m => new { m.Id, m.Code, m.Name, m.LatinName })
            .Concat(groups.Query().Where(g => ids.Contains(g.Id)).Select(g => new { g.Id, g.Code, g.Name, g.LatinName })).ToListAsync(ct);
        var saved = await savedConditions.Query().Where(c => ids.Contains(c.Id)).Select(c => new { c.Id, c.Name }).ToListAsync(ct);
        return cards.Select(c => (c.Id, c.Code, Name: LocalName.Of(c.Name, c.LatinName))).Concat(saved.Select(c => (c.Id, Code: "", c.Name)))
            .ToDictionary(c => c.Id, c => (c.Code, c.Name));
    }

    /// <summary>البنود تشير إلى مواد ومجموعات وشروط موجودة.</summary>
    internal async Task EnsureLinesValidAsync(IReadOnlyCollection<(OfferItemType Type, Guid ItemId, OfferUnit Unit)> lines, CancellationToken ct)
    {
        var cards = await materials.LoadRequiredAsync(IdsOf(OfferItemType.Material), ct);
        foreach (var line in lines.Where(l => l is { Type: OfferItemType.Material, Unit: OfferUnit.Second or OfferUnit.Third }))
            cards[line.ItemId].EnsureHasUnit((MaterialUnit)line.Unit);
        foreach (var group in (await groups.LoadRequiredAsync(IdsOf(OfferItemType.MaterialGroup), ct)).Values)
            group.EnsureHoldsCards();
        foreach (var condition in (await savedConditions.LoadRequiredAsync(IdsOf(OfferItemType.Condition), ct)).Values)
            EnsureKind(condition, SavedConditionKind.Material);

        IEnumerable<Guid> IdsOf(OfferItemType type) => lines.Where(l => l.Type == type).Select(l => l.ItemId);
    }

    internal async Task EnsureCustomerConditionAsync(Guid? id, CancellationToken ct)
    {
        if (id is { } conditionId && conditionId != Guid.Empty)
            EnsureKind(await savedConditions.GetRequiredAsync(conditionId, ct), SavedConditionKind.Customer);
    }

    private static void EnsureKind(SavedCondition condition, SavedConditionKind kind)
    {
        if (condition.Kind != kind)
            throw new DomainException("ConditionKind", Messages.ConditionKindMismatch, condition);
    }
}
