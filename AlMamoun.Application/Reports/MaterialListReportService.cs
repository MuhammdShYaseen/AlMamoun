using AlMamoun.Application.Materials;
using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Application.Reports;

/// <summary>
/// قوائم من بطاقات المواد. المصدر: repMatTree و repMatTreeReport و repGetMatList و repGetNewMatrials و repGetAssembleMaterials و repAlternativeMaterials.
/// </summary>
public sealed class MaterialListReportService(
    IRepository<Material> materials,
    IRepository<MaterialGroup> groups,
    IRepository<MaterialComponent> components,
    IRepository<AlternativeMaterialGroup> alternatives,
    IRepository<AlternativeMaterialItem> alternativeItems,
    CardAccess access,
    StockAccess stock,
    MaterialSelector selector) : IMaterialListReportService
{
    private Task<IQueryable<Material>> VisibleAsync(CancellationToken ct) => access.MaterialsAsync(materials.Query(), PermissionOperation.Browse, ct);

    public async Task<IReadOnlyList<MaterialTreeRow>> GetTreeAsync(Guid? groupId = null, bool withMaterials = true, CancellationToken ct = default)
    {
        var cards = await groups.Query().Where(g => g.Kind == MaterialGroupKind.Normal).Select(g => new { g.Id, g.Code, g.Name, g.LatinName, g.ParentId }).ToListAsync(ct);
        var isShown = await access.TreeAsync(PermissionSubject.MaterialGroup, PermissionOperation.Browse, ct);
        cards = cards.FindAll(g => isShown(g.Id));
        var rights = await stock.LoadAsync(ct);
        var known = cards.Select(g => g.Id).ToHashSet();
        var children = cards.OrderBy(g => g.Code, StringComparer.Ordinal).ToLookup(g => known.Contains(g.ParentId) ? g.ParentId : Guid.Empty);
        var goods = (await (await VisibleAsync(ct)).AsNoTracking().Where(m => m.Type != MaterialType.Asset).ToListAsync(ct)).OrderBy(m => m.Code, StringComparer.Ordinal).ToLookup(m => m.GroupId);

        var rows = new List<MaterialTreeRow>();
        var visited = new HashSet<Guid>();
        var roots = groupId is { } id && id != Guid.Empty
            ? known.Contains(id) ? cards.FindAll(g => g.Id == id) : throw RepositoryExtensions.NotFound<MaterialGroup>()
            : [.. children[Guid.Empty]];
        foreach (var root in roots)
            Add(root.Id, root.Code, LocalName.Of(root.Name, root.LatinName), root.ParentId, 0);
        return rows;

        int Add(Guid groupId, string code, string name, Guid parentId, int level)
        {
            if (!visited.Add(groupId))
                return 0;
            var (index, count) = (rows.Count, goods[groupId].Count());
            rows.Add(null!);
            foreach (var child in children[groupId])
                count += Add(child.Id, child.Code, LocalName.Of(child.Name, child.LatinName), groupId, level + 1);
            if (withMaterials)
                rows.AddRange(goods[groupId].Select(m => new MaterialTreeRow(m.Id, groupId, false, m.Code, StockKeys.NameOf(m), level + 1, m.Unit1, rights.QuantityOf(m, m.Quantity))));
            rows[index] = new MaterialTreeRow(groupId, parentId, true, code, name, level, "", count);
            return count;
        }
    }

    public async Task<IReadOnlyList<NewMaterialRow>> GetNewAsync(DateTime from, DateTime to, CancellationToken ct = default)
    {
        if (from.Date > to.Date)
            throw new DomainException("Period", Messages.PeriodEndBeforeStart);
        var (start, end) = (from.Date, EntryLines.NextDay(to));
        var visible = await VisibleAsync(ct);
        var limit = (await stock.LoadAsync(ct)).Quantity;
        return [.. (await (
            from m in visible
            join g in groups.Query() on m.GroupId equals g.Id into owners
            from g in owners.DefaultIfEmpty()
            where m.CreateDate >= start && m.CreateDate < end
            orderby m.CreateDate, m.Code
            select new { m.Id, m.Code, m.Name, m.LatinName, m.GroupId, GroupName = g == null ? "" : g.Name, GroupLatinName = g == null ? "" : g.LatinName, m.CreateDate, m.Unit1, Quantity = m.Security <= limit ? m.Quantity : 0 })
            .ToListAsync(ct)).Select(m => new NewMaterialRow(m.Id, m.Code, LocalName.Of(m.Name, m.LatinName), m.GroupId, LocalName.Of(m.GroupName, m.GroupLatinName), m.CreateDate,
                m.Unit1, m.Quantity))];
    }

    public async Task<IReadOnlyList<AssembledMaterialRow>> GetAssembledAsync(
        Guid? materialId = null, Guid? groupId = null, Guid? conditionId = null, CancellationToken ct = default)
    {
        var selected = await selector.SelectAsync(new MaterialFilter
        {
            MaterialIds = materialId is { } id && id != Guid.Empty ? [id] : null, GroupId = groupId, ConditionId = conditionId, IsAssembled = true
        }, ct);
        selected = await access.MaterialsAsync(selected, PermissionOperation.Browse, ct);
        var rights = await stock.LoadAsync(ct);
        var ids = selected.Select(m => m.Id);
        var parts = (await components.Query().AsNoTracking().Where(c => ids.Contains(c.ParentId)).ToListAsync(ct)).ToLookup(c => c.ParentId);
        var partIds = parts.SelectMany(p => p).Select(c => c.MaterialId).Distinct().ToList();
        var cards = await (await VisibleAsync(ct)).AsNoTracking().Where(m => partIds.Contains(m.Id)).ToDictionaryAsync(m => m.Id, ct);
        return [.. (await selected.AsNoTracking().ToListAsync(ct)).OrderBy(m => m.Code, StringComparer.Ordinal).Select(m =>
        {
            var rows = parts[m.Id].Where(c => cards.ContainsKey(c.MaterialId)).OrderBy(c => c.Number).Select(c =>
            {
                var card = cards[c.MaterialId];
                return (Row: new AssembledPartRow(card.Id, card.Code, StockKeys.NameOf(card), card.UnitName(c.Unit), c.Quantity, rights.QuantityOf(card, card.Quantity) / card.UnitFactor(c.Unit), c.IsFlexible, c.IsRequired),
                    IsLimiting: !card.IsService && c.Quantity > 0);
            }).ToList();
            var enough = rows.Where(r => r.IsLimiting).Select(r => Math.Max(r.Row.Available, 0) / r.Row.Quantity).DefaultIfEmpty().Min();
            return new AssembledMaterialRow(m.Id, m.Code, StockKeys.NameOf(m), m.Unit1, rights.QuantityOf(m, m.Quantity), decimal.Truncate(enough), rows.ConvertAll(r => r.Row));
        })];
    }

    public async Task<IReadOnlyList<AlternativeMaterialsRow>> GetAlternativesAsync(Guid? materialId = null, bool byQuantity = false, CancellationToken ct = default)
    {
        var items = (await alternativeItems.Query().AsNoTracking().ToListAsync(ct)).ToLookup(i => i.AlternativeMaterialGroupId);
        var ids = items.SelectMany(g => g).Select(i => i.MaterialId).Distinct().ToList();
        var rights = await stock.LoadAsync(ct);
        var cards = await (await VisibleAsync(ct)).AsNoTracking().Where(m => ids.Contains(m.Id)).ToDictionaryAsync(m => m.Id, ct);
        return [.. (await alternatives.Query().AsNoTracking().OrderBy(c => c.Number).ToListAsync(ct))
            .Where(c => materialId is null || materialId == Guid.Empty || items[c.Id].Any(i => i.MaterialId == materialId))
            .Select(c => new AlternativeMaterialsRow(c.Id, c.Code, LocalName.Of(c.Name, c.LatinName), [.. InOrder(items[c.Id].Where(i => cards.ContainsKey(i.MaterialId)).Select(i =>
            {
                var (card, factor) = (cards[i.MaterialId], cards[i.MaterialId].UnitFactor(i.Unit));
                // الأصل يضرب الكمية بسعر الوحدة الأولى ولو كانت الكمية بالصندوق
                return new AlternativeMaterialRow(card.Id, card.Code, StockKeys.NameOf(card), card.UnitName(i.Unit), i.Quantity, i.Price, rights.LastPriceOf(card, card.LastPrice) * factor,
                    i.Quantity * rights.LastPriceOf(card, card.LastPrice) * factor, rights.QuantityOf(card, card.Quantity) / factor);
            }))]))];

        IEnumerable<AlternativeMaterialRow> InOrder(IEnumerable<AlternativeMaterialRow> rows) => byQuantity ? rows.OrderByDescending(r => r.Available) : rows.OrderBy(r => r.Value);
    }
}
