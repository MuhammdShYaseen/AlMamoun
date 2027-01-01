using AlMamoun.Application.Currencies;
using AlMamoun.Application.Materials;
using AlMamoun.Application.Orders;
using AlMamoun.Application.Security;
using AlMamoun.Application.Settings;
using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Orders;

namespace AlMamoun.Application.Reports;

/// <summary>قلم طلبية وأين وصل. كميات Stock بالوحدة الأولى ومبالغه بعملة التقرير.</summary>
/// <param name="Stock">القلم بشكل قلم فاتورة، ليُجمع بأبعاد تقارير المواد نفسها.</param>
/// <param name="Factor">كم وحدة أولى في وحدة التقرير.</param>
internal sealed record OrderLine(OrderTracker.Tracked Tracked, OrderProgress.Line Line, StockLine Stock, decimal Factor)
{
    public decimal Quantity => Line.Item.Quantity / Factor;
    public decimal Fulfilled => Tracked.Progress.Fulfilled(Line) / Factor;
    public decimal Divided => Line.Divided / Factor;
    /// <summary>ما بقي على الطلبية نفسها بعد ما انتقل إلى طلبيات مقسّمة، كي لا يُعدّ المقسوم مرتين في المجاميع.</summary>
    public decimal Own => Quantity - Divided;
    public decimal Remaining => Tracked.Progress.Remaining(Line) / Factor;
    /// <summary>ما في الحالة الآن، دون المقسوم الذي يبقى مسجلاً في الحالة الأولى.</summary>
    public decimal InState(Guid stateId) => Tracked.Progress.AvailableIn(Line, stateId) / Factor;
    public decimal Net => Stock.Value - Stock.Discount + Stock.Extra + Stock.Vat;
    /// <summary>قيمة جزء من الكمية، بوحدة التقرير.</summary>
    public decimal ValueOf(decimal quantity) => Quantity == 0 ? 0 : Net * quantity / Quantity;
}

/// <summary>طلبيات التقرير وأقلامها. المصدر: prcGetOrdersList و vwExtended_bi و ORADDINFO000.</summary>
public sealed class OrderLines(
    IRepository<Bill> bills,
    IRepository<BillType> types,
    IRepository<OrderInfo> infos,
    IRepository<OrderState> states,
    OrderTracker tracker,
    CardAccess access,
    DocumentAccess documents,
    MaterialSelector materials,
    ReportCustomers customers,
    ConditionFilter conditions,
    CardScope scope,
    CurrencyService currencies)
{
    /// <summary>أقلام الطلبيات بترتيب تاريخها ورقمها.</summary>
    internal async Task<List<OrderLine>> LoadAsync(OrderReportFilter f, CancellationToken ct)
    {
        var selected = await SelectAsync(f, ct);
        var limits = await documents.BillLimitsAsync(ct);
        var chosen = await access.MaterialsAsync(await materials.SelectAsync(new MaterialFilter
        {
            MaterialIds = f.MaterialId is { } materialId && materialId != Guid.Empty ? [materialId] : null, GroupId = f.GroupId, ConditionId = f.ConditionId
        }, ct), PermissionOperation.Browse, ct);
        var ids = chosen.Select(m => m.Id);
        var orders = await selected.Where(b => b.Items.Any(i => ids.Contains(i.MaterialId))).OrderBy(b => b.Date).ThenBy(b => b.Number).ToListAsync(ct);
        var used = orders.SelectMany(o => o.Items).Select(i => i.MaterialId).Distinct().ToList();
        var cards = await chosen.AsNoTracking().Where(m => used.Contains(m.Id)).ToDictionaryAsync(m => m.Id, ct);
        var storeIds = f.StoreId is { } storeId && storeId != Guid.Empty ? await scope.OfStoreAsync(storeId, ct) : null;
        var centerIds = f.CostCenterId is { } centerId && centerId != Guid.Empty ? await scope.OfCostCenterAsync(centerId, ct) : null;
        var convert = await currencies.ConverterAsync(f.CurrencyId, ct);

        return [.. (await tracker.LoadAsync(orders, ct)).SelectMany(t => t.Progress.Lines
            .Where(l => cards.ContainsKey(l.Item.MaterialId) && storeIds?.Contains(t.Order.StoreOf(l.Item)) != false && centerIds?.Contains(t.Order.CostCenterOf(l.Item)) != false)
            .Select(l => ToLine(t, l, cards[l.Item.MaterialId], f.Unit, PricesOf(t.Order, limits, convert))))];
    }

    /// <summary>الطلبيات نفسها، دون شروط الأقلام.</summary>
    internal async Task<IQueryable<Bill>> SelectAsync(OrderReportFilter f, CancellationToken ct)
    {
        if (f.From?.Date > f.To?.Date)
            throw new DomainException("Period", Messages.PeriodEndBeforeStart);
        var orderTypes = types.Query().Where(t => (t.Group == BillTypeGroup.SalesOrder && f.Direction != OrderDirection.Purchase)
            || (t.Group == BillTypeGroup.PurchaseOrder && f.Direction != OrderDirection.Sales)).Select(t => t.Id);
        var selected = (await documents.VisibleAsync(bills.Query(), ct)).Where(b => orderTypes.Contains(b.BillTypeId) && (f.Number == null || b.Number == f.Number) && (f.BranchId == null || b.BranchId == f.BranchId)
            && (f.PaymentMethod == null || b.PaymentMethod == f.PaymentMethod));
        if (f.RecordedById is { } recordedBy)
            selected = selected.Where(b => b.UserId == recordedBy);
        if (f.OrderTypeIds is { Count: > 0 } typeIds)
            selected = selected.Where(b => typeIds.Contains(b.BillTypeId));
        if (f.From?.Date is { } from)
            selected = selected.Where(b => b.Date >= from);
        if (f.To is { } to)
        {
            var end = EntryLines.NextDay(to);
            selected = selected.Where(b => b.Date < end);
        }
        if (f.CustomerId is { } customerId)
            selected = selected.Where(b => b.CustomerId == customerId);
        if (f.AccountId is not null || f.CustomerConditionId is not null)
        {
            var owners = (await customers.SelectAsync(null, f.AccountId, f.CustomerConditionId, ct)).Select(c => c.Id);
            selected = selected.Where(b => owners.Contains(b.CustomerId));
        }

        var statuses = f.Statuses is { Count: > 0 } sent ? sent : [OrderStatus.Active];
        var (cancelled, finished) = (statuses.Contains(OrderStatus.Cancelled), statuses.Where(s => s != OrderStatus.Cancelled).Select(s => (int)s).ToList());
        var wanted = infos.Query().Where(i => i.CancelledFlag != "" && i.CancelledFlag != "0" ? cancelled : finished.Contains(i.Finished)).Select(i => i.OrderId);
        return await conditions.ApplyAsync(selected.Where(b => wanted.Contains(b.Id)), f.OrderConditionId, ct, SavedConditionKind.Order);
    }

    /// <summary>من لا يرى أسعار الفاتورة تظهر له مبالغها صفراً.</summary>
    internal static Func<decimal, Guid, decimal, DateTime, decimal> PricesOf(Bill bill, BillLimits limits, Func<decimal, Guid, decimal, DateTime, decimal> convert) =>
        limits.SeesPrices(bill.BillTypeId, bill.Security) ? convert : (_, _, _, _) => 0;

    internal static OrderLine ToLine(OrderTracker.Tracked t, OrderProgress.Line line, Material card, ReportUnit unit, Func<decimal, Guid, decimal, DateTime, decimal> convert)
    {
        var (order, item) = (t.Order, line.Item);
        var stock = ToStock(order, t.Type, item, card, convert);
        return new OrderLine(t, line, stock, StockLines.FactorOf(unit, stock));
    }

    /// <summary>قلم طلبية أو فاتورة بمبالغه بعملة التقرير.</summary>
    internal static StockLine ToStock(Bill bill, BillType type, BillItem item, Material card, Func<decimal, Guid, decimal, DateTime, decimal> convert)
    {
        return new StockLine
        {
            Card = card, Item = item, BillId = bill.Id, BillNumber = bill.Number, Date = bill.Date, BillNotes = bill.Notes, IsPosted = bill.IsPosted, StoreId = bill.StoreOf(item),
            CostCenterId = bill.CostCenterOf(item), BranchId = bill.BranchId, CustomerId = bill.CustomerId, CustomerName = bill.CustomerName,
            CustomerAccountId = bill.CustomerAccountId, PaymentMethod = bill.PaymentMethod, SalesmanNumber = bill.SalesmanNumber, VendorNumber = bill.VendorNumber, TypeId = type.Id,
            Group = type.Group, Kind = type.Kind, IsInput = type.IsInput, ExpireDate = card.HasExpireDate ? item.ExpireDate : Entity.NoDate, Quantity = item.Quantity,
            Bonus = item.BonusQuantity, BilledFactor = item.UnitFactor(card) is var own && own != 0 ? own : card.UnitFactor(item.Unit), BasePrice = In(item.UnitPrice(card)),
            UnitPrice = In(item.UnitPrice(card)), Value = In(item.Quantity * item.UnitPrice(card)), Discount = In(item.Quantity * item.UnitDiscount(bill, card)),
            Extra = In(item.Quantity * item.UnitExtra(bill, card)), Vat = In(item.Vat)
        };

        decimal In(decimal amount) => convert(amount, bill.CurrencyId, bill.CurrencyRate, bill.Date);
    }

    /// <summary>الحالات التي مرت بها الأقلام أو يمكن أن تمر بها، بترتيبها.</summary>
    internal async Task<List<OrderReportState>> StatesAsync(IEnumerable<OrderLine> lines, CancellationToken ct)
    {
        var all = await states.Query().AsNoTracking().ToDictionaryAsync(s => s.Id, ct);
        var used = new Dictionary<Guid, bool>();
        foreach (var l in lines.DistinctBy(l => l.Tracked))
            foreach (var id in l.Tracked.TypeFlow.Steps.Select(s => s.State.Id).Concat(l.Tracked.Movements.Select(m => m.OrderStateId)))
                used[id] = used.GetValueOrDefault(id) || l.Tracked.Progress.IsCompleting(id) || all.GetValueOrDefault(id)?.CountsAsCompleted == true;
        return [.. used.Where(u => all.ContainsKey(u.Key)).Select(u => (State: all[u.Key], IsCompleting: u.Value)).OrderByDescending(x => x.State.Direction).ThenBy(x => x.State.Sequence)
            .Select(x => new OrderReportState(x.State.Id, LocalName.Of(x.State.Name, x.State.LatinName), x.State.Direction, x.State.Sequence, x.IsCompleting))];
    }

    internal static string TypeName(OrderTracker.Tracked t) => LocalName.Of(t.Type.Name, t.Type.LatinName);
}
