using System.Linq.Expressions;
using AlMamoun.Application.Currencies;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;

namespace AlMamoun.Application.Materials;

/// <summary>بطاقات المواد. الكمية والسعر الوسطي وآخر سعر يغيّرها ترحيل الفواتير فقط.</summary>
public sealed class MaterialService(
    IRepository<Material> materials,
    IRepository<MaterialGroup> groups,
    IRepository<MaterialAccounts> materialAccounts,
    IRepository<StoreBalance> balances,
    CurrencyService currencies,
    IUsageChecker usage,
    IUnitOfWork unitOfWork)
{
    public async Task<MaterialResponse> GetAsync(Guid id, CancellationToken ct = default) =>
        await materials.Query().AsNoTracking().Where(m => m.Id == id).Select(ToResponse).FirstOrDefaultAsync(ct)
            ?? throw RepositoryExtensions.NotFound<Material>();

    /// <param name="search">جزء من الرمز أو الاسم، أو الباركود كاملاً.</param>
    public Task<PagedResult<MaterialResponse>> GetListAsync(
        string? search = null, Guid? groupId = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        materials.Query().AsNoTracking()
            .Where(m => search == null || m.Code.Contains(search) || m.Name.Contains(search) || m.LatinName.Contains(search)
                || m.Barcode == search || m.Barcode2 == search || m.Barcode3 == search)
            .Where(m => groupId == null || m.GroupId == groupId)
            .OrderBy(m => m.Code)
            .Select(ToResponse)
            .ToPagedAsync(page, pageSize, ct);

    public Task<Guid> CreateAsync(MaterialRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await materials.EnsureCodeIsFreeAsync(request.Code, Guid.Empty, ct);
            var (currencyId, rate) = await currencies.ResolveAsync(null, null, DateTime.Today, ct);

            var material = new Material(request.Code ?? "", request.Name ?? "");
            material.Update(number: await materials.Query().NextNumberAsync(m => m.Number, ct), security: 1, createDate: DateTime.Today);
            material.SetUnits(defaultUnit: 1);
            material.SetPrices(currencyId: currencyId, currencyRate: rate);
            await ApplyAsync(material, request, ct);
            await materials.AddAsync(material, ct);
            return material.Id;
        }, ct);

    public Task UpdateAsync(Guid id, MaterialRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await materials.EnsureCodeIsFreeAsync(request.Code, id, ct);
            await ApplyAsync(await materials.GetRequiredAsync(id, ct), request, ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var material = await materials.GetRequiredAsync(id, ct);
            material.EnsureCanDelete(await usage.IsUsedAsync<Material>(id, ct, typeof(StoreBalance), typeof(CustomerMaterialPrice)));
            materialAccounts.RemoveRange(await materialAccounts.Query().Where(a => a.ObjectId == id).ToListAsync(ct));
            balances.RemoveRange(await balances.Query().Where(b => b.MaterialId == id).ToListAsync(ct));
            materials.Remove(material);
            return true;
        }, ct);

    private async Task ApplyAsync(Material material, MaterialRequest request, CancellationToken ct)
    {
        if (request.GroupId is { } groupId && groupId != Guid.Empty)
            await groups.GetRequiredAsync(groupId, ct);

        material.Update(code: request.Code, name: request.Name, latinName: request.LatinName, type: request.Type,
            groupId: request.GroupId, vat: request.VatRatio);
        material.SetUnits(barcode: request.Barcode, unit1: request.Unit1, unit2: request.Unit2, unit2Factor: request.Unit2Factor,
            unit3: request.Unit3, unit3Factor: request.Unit3Factor);
        material.SetTracking(highLimit: request.HighLimit, lowLimit: request.LowLimit, orderLimit: request.OrderLimit,
            hasSerialNumbers: request.HasSerialNumbers, forceSerialOnInput: request.HasSerialNumbers,
            forceSerialOnOutput: request.HasSerialNumbers, hasExpireDate: request.HasExpireDate,
            forceExpireOnInput: request.HasExpireDate, forceExpireOnOutput: request.HasExpireDate);

        var (second, third) = (material.Unit2Factor, material.Unit3Factor);
        material.SetPrices(
            whole: request.WholePrice, whole2: request.WholePrice * second, whole3: request.WholePrice * third,
            half: request.HalfPrice, half2: request.HalfPrice * second, half3: request.HalfPrice * third,
            export: request.ExportPrice, export2: request.ExportPrice * second, export3: request.ExportPrice * third,
            vendor: request.VendorPrice, vendor2: request.VendorPrice * second, vendor3: request.VendorPrice * third,
            retail: request.RetailPrice, retail2: request.RetailPrice * second, retail3: request.RetailPrice * third,
            endUser: request.EndUserPrice, endUser2: request.EndUserPrice * second, endUser3: request.EndUserPrice * third);
    }

    private static readonly Expression<Func<Material, MaterialResponse>> ToResponse = m => new MaterialResponse(
        m.Id, m.Code, m.Name, m.LatinName, m.GroupId, m.Type, m.Barcode, m.Unit1, m.Unit2, m.Unit2Factor, m.Unit3, m.Unit3Factor,
        m.Whole, m.Half, m.Export, m.Vendor, m.Retail, m.EndUser, m.Vat, m.Quantity, m.AveragePrice, m.LastPrice);
}
