using AlMamoun.Application.Settings;
using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Application.Materials;

/// <summary>يختار المواد حسب شروط القائمة والتعديل بالجملة. المصدر: prcGetMatsList و prcGetMaterialIdBySearchFieldValue.</summary>
public sealed class MaterialSelector(
    IRepository<Material> materials,
    IRepository<MaterialGroup> groups,
    IRepository<MaterialGroupItem> groupItems,
    IRepository<MaterialBarcode> barcodes,
    IRepository<Bill> bills,
    ConditionFilter conditions)
{
    internal async Task<IQueryable<Material>> SelectAsync(MaterialFilter? filter, CancellationToken ct)
    {
        var query = materials.Query();
        if (filter is not { } f)
            return query;

        if (f.GroupId is { } groupId && groupId != Guid.Empty)
        {
            if ((await groups.GetRequiredAsync(groupId, ct)).Kind == MaterialGroupKind.Collective)
            {
                var items = groupItems.Query().Where(i => i.GroupId == groupId);
                query = query.Where(m => items.Any(i => i.MaterialId == m.Id));
            }
            else
            {
                var groupIds = await GroupsUnderAsync(groupId, ct);
                query = query.Where(m => groupIds.Contains(m.GroupId));
            }
        }
        if (f.BillId is { } billId)
        {
            var billItems = bills.Query().Where(b => b.Id == billId).SelectMany(b => b.Items);
            query = query.Where(m => billItems.Any(i => i.MaterialId == m.Id));
        }
        if (f.MaterialIds is { } ids)
            query = query.Where(m => ids.Contains(m.Id));
        if (f.Type is { } type)
            query = query.Where(m => m.Type == type);
        if (f.IsHidden is { } isHidden)
            query = query.Where(m => m.Hide == isHidden);
        if (f.IsAssembled is { } isAssembled)
            query = query.Where(m => m.Assemble == isAssembled);
        if (f.HasFixedPrices is { } hasFixedPrices)
            query = query.Where(m => (m.PriceBasis == MaterialPriceBasis.Fixed) == hasFixedPrices);
        if (f.CodeFrom is { Length: > 0 } codeFrom)
            query = query.Where(m => string.Compare(m.Code, codeFrom) >= 0);
        if (f.CodeTo is { Length: > 0 } codeTo)
            query = query.Where(m => string.Compare(m.Code, codeTo) <= 0);
        if (f.Search is { Length: > 0 } search)
        {
            var extra = barcodes.Query().Where(b => b.Barcode == search);
            query = query.Where(m => m.Code.Contains(search) || m.Name.Contains(search) || m.LatinName.Contains(search)
                || m.Barcode == search || m.Barcode2 == search || m.Barcode3 == search || extra.Any(b => b.MaterialId == m.Id)
                || m.Dimensions == search || m.Origin == search || m.Position == search || m.Company == search
                || m.Color == search || m.Provenance == search || m.Quality == search || m.Model == search);
        }
        return await conditions.ApplyAsync(query, f.ConditionId, ct);
    }

    /// <summary>المجموعة وكل المجموعات تحتها. المصدر: fnGetGroupsList.</summary>
    internal async Task<List<Guid>> GroupsUnderAsync(Guid groupId, CancellationToken ct)
    {
        var children = (await groups.Query().AsNoTracking()
            .Select(g => new CardParent(g.Id, g.ParentId)).ToListAsync(ct)).ToLookup(g => g.ParentId, g => g.Id);
        return [.. Hierarchy.Expand([groupId], id => children[id]).Select(g => g.Id)];
    }
}
