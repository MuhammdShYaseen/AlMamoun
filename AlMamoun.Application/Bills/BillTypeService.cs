using AlMamoun.Application.JournalEntries;
using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Billing.Bills;

namespace AlMamoun.Application.Bills;

/// <summary>أنماط الفواتير: مبيعات، مشتريات، مرتجعات...</summary>
public sealed class BillTypeService(
    IRepository<BillType> types, IRepository<Bill> bills, DocumentDistributions distributions, IUnitOfWork unitOfWork) : IBillTypeService
{
    public async Task<IReadOnlyList<BillTypeResponse>> GetAllAsync(CancellationToken ct = default) =>
        await types.Query().AsNoTracking().OrderBy(t => t.SortNumber)
            .Select(t => new BillTypeResponse(t.Id, t.Name, t.LatinName, t.Kind, t.IsInput, t.VatSystem, t.DefaultStoreId,
                t.DefaultBillAccountId, t.DefaultCashAccountId, t.ContinuousInventory, t.AutoPost, t.AutoEntry, t.AutoEntryPost,
                t.NoPost, t.NoEntry))
            .ToListAsync(ct);

    public Task<Guid> CreateAsync(BillTypeRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = new BillType(request.Name ?? "");
            type.UseDefaultsOf(request.Kind);
            type.Update(sortNumber: await types.Query().NextNumberAsync(t => t.SortNumber, ct));
            type.SetDefaults(defaultCostPrice: (int)EntryPriceSource.Cost);
            Apply(type, request);
            await types.AddAsync(type, ct);
            return type.Id;
        }, ct);

    public Task UpdateAsync(Guid id, BillTypeRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            Apply(await types.GetRequiredAsync(id, ct), request);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = await types.GetRequiredAsync(id, ct);
            type.EnsureCanDelete(await bills.Query().AnyAsync(b => b.BillTypeId == id, ct));
            await distributions.DeleteAsync(id, ct);
            types.Remove(type);
            return true;
        }, ct);

    private static void Apply(BillType type, BillTypeRequest request)
    {
        type.Update(name: request.Name, latinName: request.LatinName);
        type.SetDefaults(defaultStoreId: request.StoreId, defaultBillAccountId: request.MaterialAccountId,
            defaultCashAccountId: request.CashAccountId, defaultDiscountAccountId: request.DiscountAccountId,
            defaultExtraAccountId: request.ExtraAccountId, defaultVatAccountId: request.VatAccountId,
            defaultCostAccountId: request.CostAccountId, defaultStockAccountId: request.StockAccountId,
            defaultBonusAccountId: request.BonusAccountId, defaultBonusContraAccountId: request.BonusContraAccountId);
        type.SetEffects(vatSystem: request.VatSystem, continuousInventory: request.ContinuousInventory,
            costToItems: request.CostToItems, costToCustomer: request.CostToCustomer);
        type.SetPosting(autoPost: request.AutoPost, autoEntry: request.AutoEntry, autoEntryPost: request.AutoEntryPost,
            noPost: request.NoPost, noEntry: request.NoEntry, shortEntry: request.ShortEntry);
    }
}
