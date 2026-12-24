using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.FixedAssets.Assets;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Domain.Manufacturing.Operations;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Materials;

/// <summary>ما يتبع بطاقة المادة في جداول أخرى: الباركودات، والمكوّنات، وبطاقة الأصل الثابت، وما يُحذف معها.</summary>
public sealed class MaterialParts(
    IRepository<Material> materials,
    IRepository<MaterialBarcode> barcodes,
    IRepository<MaterialComponent> components,
    IRepository<MaterialGroupItem> groupItems,
    IRepository<AlternativeMaterialItem> alternatives,
    IRepository<MaterialTarget> targets,
    IRepository<MaterialPriceHistory> priceHistory,
    IRepository<StoreBalance> balances,
    IRepository<CustomerMaterialPrice> customerPrices,
    IRepository<Asset> assets,
    IRepository<AssetItem> assetItems,
    IRepository<Bill> bills,
    IRepository<ManufacturingOperation> operations,
    IRepository<Option> options,
    IUsageChecker usage)
{
    // ── الباركود ─────────────────────────────────────────────────────────────

    internal async Task<IReadOnlyList<MaterialBarcodeItem>> GetExtraBarcodesAsync(Guid materialId, CancellationToken ct) =>
        await barcodes.Query().AsNoTracking().Where(b => b.MaterialId == materialId && !b.IsDefault).OrderBy(b => b.Number)
            .Select(b => new MaterialBarcodeItem { Barcode = b.Barcode, Unit = b.MaterialUnit }).ToListAsync(ct);

    /// <summary>يجعل جدول الباركودات مطابقاً للبطاقة والقائمة المرسلة. المصدر: prcInsertMainBarcodeIntoExtended.</summary>
    /// <param name="extra">null تُبقي الباركودات الإضافية الحالية.</param>
    internal async Task SetBarcodesAsync(Material material, IReadOnlyList<MaterialBarcodeItem>? extra, CancellationToken ct)
    {
        var current = await barcodes.Query().Where(b => b.MaterialId == material.Id).ToListAsync(ct);
        extra ??= [.. current.Where(b => !b.IsDefault).Select(b => new MaterialBarcodeItem { Barcode = b.Barcode, Unit = b.MaterialUnit })];
        foreach (var item in extra)
            material.EnsureHasUnit(item.Unit);

        (string Barcode, MaterialUnit Unit, bool IsDefault)[] all =
        [
            .. new[]
            {
                (material.Barcode, MaterialUnit.First, true), (material.Barcode2, MaterialUnit.Second, true),
                (material.Barcode3, MaterialUnit.Third, true)
            }.Where(b => b.Item1.Length > 0),
            .. extra.Select(b => (b.Barcode, b.Unit, false))
        ];
        // الجدول لا يقبل الباركود نفسه مرتين للمادة الواحدة
        var wanted = all.DistinctBy(b => b.Barcode, StringComparer.OrdinalIgnoreCase).ToList();
        await EnsureUniqueAsync(material, [.. wanted.Select(b => b.Barcode)], all.Length, ct);

        barcodes.RemoveRange(current.Where(b => !wanted.Exists(w => Same(w.Barcode, b.Barcode))));
        foreach (var (barcode, unit, isDefault) in wanted)
            if (current.Find(b => Same(b.Barcode, barcode)) is { } row)
                row.SetUnit(unit, isDefault);
            else
                await barcodes.AddAsync(new MaterialBarcode(material.Id, barcode, unit, isDefault), ct);

        static bool Same(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
    }

    // المصدر: TRG_MT000_UPDATE_BARCODE
    private async Task EnsureUniqueAsync(Material material, List<string> wanted, int count, CancellationToken ct)
    {
        if (count == 0 || !await options.IsOnAsync(OptionNames.MaterialBarcodeIsUnique, ct))
            return;
        var other = await materials.Query().AsNoTracking().FirstOrDefaultAsync(m => m.Id != material.Id
            && (wanted.Contains(m.Barcode) || wanted.Contains(m.Barcode2) || wanted.Contains(m.Barcode3)), ct);
        if (other is null && await barcodes.Query().AsNoTracking()
                .FirstOrDefaultAsync(b => b.MaterialId != material.Id && wanted.Contains(b.Barcode), ct) is { } extra)
            other = await materials.GetByIdAsync(extra.MaterialId, ct);
        if (other is not null || wanted.Count != count)
            throw new DomainException("MamW0855", Messages.MaterialBarcodeUsed, other ?? material);
    }

    // ── المكوّنات ────────────────────────────────────────────────────────────

    internal async Task<List<(MaterialComponent Row, Material Material)>> GetComponentsAsync(Guid materialId, CancellationToken ct) =>
        [.. (await (
            from c in components.Query().AsNoTracking()
            join m in materials.Query().AsNoTracking() on c.MaterialId equals m.Id
            where c.ParentId == materialId
            orderby c.Number
            select new { c, m }).ToListAsync(ct)).Select(x => (x.c, x.m))];

    /// <summary>سعر البيع الفعلي. المادة المجمّعة التي يُحسب سعرها من مكوّناتها سعرها مجموع أسعارهم.</summary>
    internal static decimal SellingPrice(
        Material material, List<(MaterialComponent Row, Material Material)> components, MaterialPriceType type, MaterialUnit unit) =>
        material.CalculatePriceFromComponents && components.Count > 0
            ? components.Sum(c => c.Material.SellingPrice(type, c.Row.Unit) * c.Row.Quantity) * material.UnitFactor(unit)
            : material.SellingPrice(type, unit);

    /// <param name="requested">null تُبقي المكوّنات الحالية.</param>
    internal async Task SetComponentsAsync(Material material, IReadOnlyList<MaterialComponentRequest>? requested, CancellationToken ct)
    {
        if (requested is null)
            return;

        var cards = await materials.LoadRequiredAsync(requested.Select(r => r.MaterialId).Where(id => id != material.Id), ct);
        var below = (await components.Query().AsNoTracking().Where(c => c.ParentId != material.Id)
            .Select(c => new CardParent(c.MaterialId, c.ParentId)).ToListAsync(ct)).ToLookup(c => c.ParentId, c => c.Id);
        MaterialComponent.EnsureNoCycle(material, requested.Select(r => r.MaterialId), id => below[id]);

        components.RemoveRange(await components.Query().Where(c => c.ParentId == material.Id).ToListAsync(ct));
        await components.AddRangeAsync(requested.Select((r, i) => new MaterialComponent(material.Id, cards[r.MaterialId], i + 1, r.Quantity,
            r.Unit, r.IsFlexible, r.IsRequired, r.PrintInBill, r.PrintPriceInBill, r.SharedField, r.BonusValue)), ct);
        material.Update(assemble: requested.Count > 0);
    }

    // ── الاستعمال والحذف ─────────────────────────────────────────────────────

    // المصدر: prc_Used_Mat
    internal async Task<bool> IsUnitUsedAsync(Guid materialId, MaterialUnit unit, CancellationToken ct) =>
        await bills.Query().AnyAsync(b => b.Items.Any(i => i.MaterialId == materialId && i.Unit == unit), ct)
        || await operations.Query().AnyAsync(o => o.Items.Any(i => i.MaterialId == materialId && i.Unit == (int)unit), ct);

    /// <summary>المادة من نوع أصل ثابت لها بطاقة أصل، وغيرها ليست لها. المصدر: trg_mt000_Assets.</summary>
    internal async Task SyncAssetAsync(Material material, CancellationToken ct)
    {
        var asset = await assets.Query().FirstOrDefaultAsync(a => a.ParentId == material.Id, ct);
        if (material.Type != MaterialType.Asset)
            await DeleteAssetAsync(asset, ct);
        else if (asset is null)
        {
            asset = new Asset(material.Code, material.Name);
            asset.Update(latinName: material.LatinName, number: await assets.Query().NextNumberAsync(a => a.Number, ct),
                security: material.Security, parentId: material.Id);
            await assets.AddAsync(asset, ct);
        }
    }

    // المصدر: trg_mt000_delete
    internal async Task DeleteAsync(Material material, CancellationToken ct)
    {
        var id = material.Id;
        await DeleteAssetAsync(await assets.Query().FirstOrDefaultAsync(a => a.ParentId == id, ct), ct);
        barcodes.RemoveRange(await barcodes.Query().Where(b => b.MaterialId == id).ToListAsync(ct));
        components.RemoveRange(await components.Query().Where(c => c.ParentId == id).ToListAsync(ct));
        groupItems.RemoveRange(await groupItems.Query().Where(i => i.MaterialId == id).ToListAsync(ct));
        alternatives.RemoveRange(await alternatives.Query().Where(i => i.MaterialId == id).ToListAsync(ct));
        targets.RemoveRange(await targets.Query().Where(t => t.MaterialId == id).ToListAsync(ct));
        priceHistory.RemoveRange(await priceHistory.Query().Where(h => h.MaterialId == id).ToListAsync(ct));
        balances.RemoveRange(await balances.Query().Where(b => b.MaterialId == id).ToListAsync(ct));
        customerPrices.RemoveRange(await customerPrices.Query().Where(p => p.MaterialId == id).ToListAsync(ct));
    }

    /// <summary>هذه كلها تُحذف مع المادة، فلا تمنع حذفها.</summary>
    internal static readonly Type[] OwnedTypes =
    [
        typeof(MaterialBarcode), typeof(MaterialGroupItem), typeof(AlternativeMaterialItem), typeof(MaterialTarget),
        typeof(MaterialPriceHistory), typeof(StoreBalance), typeof(CustomerMaterialPrice)
    ];

    // المصدر: trg_as000_CheckConstraints
    private async Task DeleteAssetAsync(Asset? asset, CancellationToken ct)
    {
        if (asset is null)
            return;
        var pieces = await assetItems.Query().Where(i => i.ParentId == asset.Id).ToListAsync(ct);
        foreach (var piece in pieces)
            asset.EnsureCanDelete(await usage.IsUsedAsync<AssetItem>(piece.Id, ct));
        assetItems.RemoveRange(pieces);
        assets.Remove(asset);
    }
}
