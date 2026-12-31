using AlMamoun.Application.Costing;
using AlMamoun.Contracts.DTOs.Costing;
using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Application.Reports;

/// <summary>قيمة البضاعة الموجودة في يوم، للقوائم المالية والحسابات الختامية. المصدر: prc_EPGoods و prcGetFinalAcc.</summary>
public sealed class GoodsValue(InventoryCostService inventory, IRepository<BillType> types, IRepository<MaterialAccounts> materialAccounts)
{
    /// <summary>رقما نمطي النظام: بضاعة أول المدة وآخرها.</summary>
    internal const int Opening = 1;
    internal const int Closing = 2;

    /// <summary>كل مادة وقيمتها بالعملة الأساسية، أو بعملة أخرى بسعرها في ذلك اليوم.</summary>
    internal async Task<IReadOnlyList<(Guid MaterialId, decimal Value)>> LoadAsync(
        DateTime date, InventoryPriceMethod method, Guid? storeId, Guid? costCenterId, Guid? currencyId, CancellationToken ct) =>
        [.. (await inventory.ValueAsync(new InventoryValuationFilter
            {
                To = date, Method = method, StoreId = NullIfEmpty(storeId), CostCenterId = NullIfEmpty(costCenterId), CurrencyId = NullIfEmpty(currencyId)
            }, ct)).Rows.Select(r => (r.MaterialId, r.Value))];

    /// <summary>القيمة كلها بالعملة الأساسية.</summary>
    internal async Task<decimal> TotalAsync(DateTime date, StatementFilter f, CancellationToken ct) =>
        (await LoadAsync(date, f.GoodsPrice, f.StoreId, f.CostCenterId, null, ct)).Sum(g => g.Value);

    /// <summary>حسابا البضاعة لكل مادة: حسابها الخاص في نمط النظام، وإلا فحساب النمط. Guid.Empty إذا لم يُحدد أي منهما.</summary>
    /// <param name="number">Opening أو Closing.</param>
    internal async Task<GoodsAccounts> AccountsAsync(int number, CancellationToken ct)
    {
        var type = await types.Query().AsNoTracking().FirstOrDefaultAsync(t => t.Group == BillTypeGroup.System && t.SortNumber == number, ct);
        if (type is null)
            return new GoodsAccounts(Guid.Empty, "", _ => Guid.Empty, _ => Guid.Empty);
        var own = (await materialAccounts.Query().AsNoTracking().Where(a => a.Type == MaterialAccountsOwner.Material && a.BillTypeId == type.Id).ToListAsync(ct))
            .DistinctBy(a => a.ObjectId).ToDictionary(a => a.ObjectId);
        return new GoodsAccounts(type.Id, LocalName.Of(type.Name, type.LatinName),
            id => own.GetValueOrDefault(id) is { } a && a.MaterialAccountId != Guid.Empty ? a.MaterialAccountId : type.DefaultBillAccountId,
            id => own.GetValueOrDefault(id) is { } a && a.DiscountAccountId != Guid.Empty ? a.DiscountAccountId : type.DefaultDiscountAccountId);
    }

    private static Guid? NullIfEmpty(Guid? id) => id == Guid.Empty ? null : id;
}

/// <param name="Stock">حساب المواد: لآخر المدة حساب المخزون في الميزانية، ولأولها حسابها في المتاجرة.</param>
/// <param name="Contra">حساب الحسميات في نمط آخر المدة: مقابل البضاعة في المتاجرة.</param>
internal sealed record GoodsAccounts(Guid TypeId, string TypeName, Func<Guid, Guid> Stock, Func<Guid, Guid> Contra);
