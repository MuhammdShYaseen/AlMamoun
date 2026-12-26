using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Billing.Discounts;
using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Application.Bills;

/// <summary>أنماط الحسم وحسابه. المصدر: prcGetOrderDiscount و prcRestOrderDiscountCard و fnGetDiscountMats و trgDiscountTypesOnDelete.</summary>
public sealed class DiscountTypeService(
    IRepository<DiscountType> types,
    IRepository<Account> accounts,
    IRepository<Material> materials,
    IRepository<MaterialGroup> groups,
    IUsageChecker usage,
    IUnitOfWork unitOfWork) : IDiscountTypeService
{
    public async Task<IReadOnlyList<DiscountTypeResponse>> GetAllAsync(CancellationToken ct = default) =>
        (await types.Query().AsNoTracking().IgnoreAutoIncludes().OrderBy(t => t.SortNumber).ThenBy(t => t.Name).ToListAsync(ct)).ConvertAll(ToResponse);

    public async Task<DiscountTypeDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var t = await types.GetRequiredAsync(id, ct);
        var ids = t.Items.Select(i => i.ItemId).ToList();
        var cards = await materials.Query().Where(m => ids.Contains(m.Id)).Select(m => new { m.Id, m.Code, m.Name, m.LatinName })
            .Concat(groups.Query().Where(g => ids.Contains(g.Id)).Select(g => new { g.Id, g.Code, g.Name, g.LatinName })).ToDictionaryAsync(c => c.Id, ct);
        return new DiscountTypeDetails(ToResponse(t), t.LatinAbbreviation,
            [.. t.Ranges.OrderBy(r => r.Number).Select(r => new DiscountRangeLine { From = r.From, To = r.To, Kind = r.Kind, Value = r.Value })],
            [.. t.Items.OrderBy(i => i.Number).Select(i =>
            {
                // المادة قد تُحذف في البرنامج الأصلي ويبقى بندها
                var card = cards.GetValueOrDefault(i.ItemId);
                var isMaterial = i.Target == DiscountTarget.Material;
                return new DiscountItemResponse(card?.Code ?? "", card is null ? "" : LocalName.Of(card.Name, card.LatinName), new DiscountItemLine
                {
                    MaterialId = isMaterial ? i.ItemId : null, MaterialGroupId = isMaterial ? null : i.ItemId, Kind = i.Kind, Value = i.Value
                });
            })]);
    }

    public Task<Guid> CreateAsync(DiscountTypeRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = new DiscountType(request.Name ?? "", await types.Query().NextNumberAsync(t => t.Number, ct));
            await ApplyAsync(type, request, ct);
            await types.AddAsync(type, ct);
            return type.Id;
        }, ct);

    public Task UpdateAsync(Guid id, DiscountTypeRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await ApplyAsync(await types.GetRequiredAsync(id, ct), request, ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = await types.GetRequiredAsync(id, ct);
            if (await usage.IsUsedAsync<DiscountType>(id, ct))
                throw new DomainException("InUse", Messages.CardInUse, type);
            types.Remove(type);
            return true;
        }, ct);

    public async Task<DiscountCalculation> CalculateAsync(Guid id, DiscountCalculationRequest request, CancellationToken ct = default) =>
        await CalculateAsync(await types.GetRequiredAsync(id, ct), request, null, ct);

    /// <param name="obstacle">مانع عُرف قبل الحساب، مثل بطاقة مقفلة.</param>
    internal async Task<DiscountCalculation> CalculateAsync(
        DiscountType type, DiscountCalculationRequest request, DomainWarning? obstacle, CancellationToken ct)
    {
        var cards = await materials.LoadRequiredAsync(request.Items.Select(i => i.MaterialId), ct);
        var total = request.Items.Sum(i => i.Price * i.Quantity);
        obstacle ??= type.FindObstacle(request.Date ?? DateTime.Today, total);
        return obstacle is not null
            ? new DiscountCalculation(type.Id, type.AccountId, total, 0, [.. request.Items.Select(_ => 0m)], obstacle)
            : new DiscountCalculation(type.Id, type.AccountId, total, type.OfTotal(total),
                [.. request.Items.Select(i => type.OfItem(cards[i.MaterialId], i.Price, i.Quantity))], null);
    }

    private async Task ApplyAsync(DiscountType type, DiscountTypeRequest r, CancellationToken ct)
    {
        await accounts.EnsureUsableAsDefaultAsync(ct, r.AccountId);
        type.Update(r.SortNumber, r.Name, r.LatinName, r.Abbreviation, r.LatinAbbreviation, r.MinimumTotal, r.BeginDate, r.EndDate, r.AccountId);
        type.SetValue(r.Kind, r.Value, r.IsDetailed);
        if (r.Ranges is not null)
            type.SetRanges([.. r.Ranges.Select(x => new DiscountRange(x.From, x.To, x.Kind, x.Value))]);
        if (r.Items is null)
            return;
        if (r.Items.Any(i => i.MaterialId is null == i.MaterialGroupId is null))
            throw new DomainException("DiscountItem", Messages.DiscountItemTarget);
        await materials.LoadRequiredAsync(r.Items.Select(i => i.MaterialId).OfType<Guid>(), ct);
        foreach (var group in (await groups.LoadRequiredAsync(r.Items.Select(i => i.MaterialGroupId).OfType<Guid>(), ct)).Values)
            group.EnsureHoldsCards();
        type.SetItems([.. r.Items.Select(i => new DiscountTypeItem(i.MaterialId is null ? DiscountTarget.MaterialGroup : DiscountTarget.Material,
            i.MaterialId ?? i.MaterialGroupId!.Value, i.Kind, i.Value))]);
    }

    private static DiscountTypeResponse ToResponse(DiscountType t) => new(t.Id, t.Number, t.SortNumber, t.Name, t.LatinName, t.Abbreviation, t.Kind,
        t.Value, t.IsDetailed, t.MinimumTotal, t.BeginDate == Entity.NoDate ? null : t.BeginDate, t.EndDate == Entity.NoDate ? null : t.EndDate, t.AccountId);
}
