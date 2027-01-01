using AlMamoun.Domain.Inventory.Costing;
using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Application.Security;

/// <summary>
/// صلاحيات المستخدم الحالي على كميات المواد وأسعارها.
/// المصدر: fnGetUserMaterialSec_Balance و fnGetReadMatLastPrice و prcGetAvgPrice و prcCallPricesProcs2.
/// </summary>
public sealed class StockAccess(CardAccess cards, DocumentAccess documents)
{
    internal async Task<StockRights> LoadAsync(CancellationToken ct) => new(
        await documents.BillLimitsAsync(ct), await LimitAsync(PermissionSubject.MaterialBalance, ct), await LimitAsync(PermissionSubject.MaterialLastPrice, ct),
        await LimitAsync(PermissionSubject.AveragePrice, ct));

    /// <summary>تقرير الأرصدة لا يُفتح لمن لا يرى أي رصيد، حتى لا يظن المستودع فارغاً.</summary>
    internal async Task EnsureBalanceAsync(CancellationToken ct)
    {
        if (await LimitAsync(PermissionSubject.MaterialBalance, ct) == int.MinValue)
            throw CardAccess.Denied(PermissionSubject.MaterialBalance, PermissionOperation.Enter);
    }

    private Task<int> LimitAsync(PermissionSubject subject, CancellationToken ct) => cards.LimitAsync(subject, PermissionOperation.Enter, ct);
}

/// <param name="Quantity">أعلى سرية مادة يرى كميتها. ومثلها آخر سعر والوسطي.</param>
internal sealed record StockRights(BillLimits Bills, int Quantity, int LastPrice, int Average)
{
    public decimal QuantityOf(Material card, decimal quantity) => card.Security <= Quantity ? quantity : 0;
    public decimal LastPriceOf(Material card, decimal price) => card.Security <= LastPrice ? price : 0;
    public decimal AverageOf(Material card, decimal price) => card.Security <= Average ? price : 0;

    public bool CanBrowse(StockMovement m) => Bills.CanBrowse(m.BillTypeId, m.IsPosted, m.Security, m.BranchId);

    /// <summary>الأرصدة تعدّ كل فواتير فروعه، ولو لم يستعرضها.</summary>
    public bool SeesBranch(StockMovement m) => Bills.SeesBranch(m.BranchId);

    /// <summary>الحركات التي تُحسب منها الأسعار: تسقط الفاتورة المحجوبة، وما لا يرى سعره يدخل بسعر صفر كالأصل.</summary>
    public List<StockMovement> Priced(IEnumerable<StockMovement> movements) => Bills.HasAll
        ? [.. movements]
        : [.. movements.Where(CanBrowse).Select(m => Bills.SeesPrices(m.BillTypeId, m.Security) ? m : m.WithoutPrices())];
}
