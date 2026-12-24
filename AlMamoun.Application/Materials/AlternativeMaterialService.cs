using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Application.Materials;

/// <summary>بطاقات المواد البديلة.</summary>
public sealed class AlternativeMaterialService(
    IRepository<AlternativeMaterialGroup> cards,
    IRepository<AlternativeMaterialItem> items,
    IRepository<Material> materials,
    IUnitOfWork unitOfWork) : IAlternativeMaterialService
{
    public async Task<IReadOnlyList<AlternativeMaterialsResponse>> GetAllAsync(CancellationToken ct = default) =>
        await cards.Query().AsNoTracking().OrderBy(c => c.Code)
            .Select(c => new AlternativeMaterialsResponse(c.Id, c.Code, c.Name, c.LatinName, c.Notes)).ToListAsync(ct);

    public async Task<AlternativeMaterialsDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var c = await cards.GetRequiredAsync(id, ct);
        return new AlternativeMaterialsDetails(c.Id, c.Number, c.Code, c.Name, c.LatinName, c.Notes, c.Security, await GetItemsAsync(id, ct));
    }

    // المصدر: fnGetAltMats
    public async Task<IReadOnlyList<AlternativeMaterialResponse>> GetAlternativesAsync(Guid materialId, CancellationToken ct = default)
    {
        await materials.GetRequiredAsync(materialId, ct);
        var item = await items.Query().AsNoTracking().FirstOrDefaultAsync(i => i.MaterialId == materialId, ct);
        return item is null ? [] : [.. (await GetItemsAsync(item.AlternativeMaterialGroupId, ct)).Where(i => i.MaterialId != materialId)];
    }

    public Task<Guid> CreateAsync(AlternativeMaterialsRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await cards.EnsureCodeIsFreeAsync(request.Code, Guid.Empty, ct);
            var card = new AlternativeMaterialGroup(request.Code ?? "", request.Name ?? "");
            card.Update(number: await cards.Query().NextNumberAsync(c => c.Number, ct), security: 1);
            Apply(card, request);
            await cards.AddAsync(card, ct);
            await SetItemsAsync(card, request.Items, ct);
            return card.Id;
        }, ct);

    public Task UpdateAsync(Guid id, AlternativeMaterialsRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await cards.EnsureCodeIsFreeAsync(request.Code, id, ct);
            var card = await cards.GetRequiredAsync(id, ct);
            Apply(card, request);
            await SetItemsAsync(card, request.Items, ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var card = await cards.GetRequiredAsync(id, ct);
            items.RemoveRange(await items.Query().Where(i => i.AlternativeMaterialGroupId == id).ToListAsync(ct));
            cards.Remove(card);
            return true;
        }, ct);

    /// <param name="requested">null تُبقي المواد الحالية.</param>
    private async Task SetItemsAsync(AlternativeMaterialGroup card, IReadOnlyList<AlternativeMaterialRequest>? requested, CancellationToken ct)
    {
        if (requested is null)
            return;

        var cardsOfItems = await materials.LoadRequiredAsync(requested.Select(r => r.MaterialId), ct);
        var ids = cardsOfItems.Keys.ToList();
        var other = await items.Query().AsNoTracking()
            .FirstOrDefaultAsync(i => i.AlternativeMaterialGroupId != card.Id && ids.Contains(i.MaterialId), ct);
        var repeated = other?.MaterialId ?? requested.GroupBy(r => r.MaterialId).FirstOrDefault(g => g.Count() > 1)?.Key;
        if (repeated is { } materialId)
            throw new DomainException("CompositeItems", Messages.MaterialHasAlternatives, cardsOfItems[materialId]);

        items.RemoveRange(await items.Query().Where(i => i.AlternativeMaterialGroupId == card.Id).ToListAsync(ct));
        var number = await items.Query().NextNumberAsync(i => i.Number, ct);
        await items.AddRangeAsync(requested.Select((r, i) =>
            new AlternativeMaterialItem(card.Id, cardsOfItems[r.MaterialId], number + i, r.Quantity, r.Unit, r.Price)), ct);
    }

    private async Task<IReadOnlyList<AlternativeMaterialResponse>> GetItemsAsync(Guid cardId, CancellationToken ct) =>
        [.. (await (
            from i in items.Query().AsNoTracking()
            join m in materials.Query().AsNoTracking() on i.MaterialId equals m.Id
            where i.AlternativeMaterialGroupId == cardId
            orderby i.Number
            select new { Item = i, Material = m }).ToListAsync(ct))
        .Select(x => new AlternativeMaterialResponse(x.Material.Id, x.Material.Code, LocalName.Of(x.Material.Name, x.Material.LatinName),
            x.Item.Quantity, x.Item.Unit, x.Material.UnitName(x.Item.Unit), x.Item.Price))];

    private static void Apply(AlternativeMaterialGroup card, AlternativeMaterialsRequest request) =>
        card.Update(code: request.Code, name: request.Name, latinName: request.LatinName, notes: request.Notes, security: request.Security);
}
