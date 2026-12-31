using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Orders;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Orders;
using AlMamoun.Domain.Settings.Customization;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Orders;

/// <summary>الجدول الزمني للطلبيات، وما تأخر منها. المصدر: CalculateOrdersDelays.</summary>
public sealed class OrderScheduleService(
    IRepository<Bill> bills,
    IRepository<BillType> types,
    IRepository<OrderInfo> infos,
    IRepository<OrderSchedule> schedules,
    IRepository<OrderState> states,
    IRepository<OrderStateDelay> delays,
    IRepository<OrderAlertSettings> settings,
    IRepository<Material> materials,
    OrderTracker tracker,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IOrderScheduleService
{
    public async Task<IReadOnlyList<OrderStageResponse>> GetAsync(Guid orderId, CancellationToken ct = default)
    {
        var schedule = (await tracker.GetAsync(orderId, ct, DocumentAccess.BrowseOf)).Schedule;
        var nameOf = await states.Query().Select(s => new { s.Id, s.Name, s.LatinName }).ToDictionaryAsync(s => s.Id, s => LocalName.Of(s.Name, s.LatinName), ct);
        return [.. (schedule?.Items ?? []).OrderBy(i => i.Order).Select(i => new OrderStageResponse(
            i.Order, i.StateId, nameOf.GetValueOrDefault(i.StateId, ""), i.StartDate, i.EndDate, i.VacationDays, i.WorkDays))];
    }

    public Task SetAsync(Guid orderId, IReadOnlyList<OrderStageRequest> stages, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var t = await tracker.GetAsync(orderId, ct, DocumentAccess.ModifyOf);
            t.Info.EnsureActive();
            if (!t.Type.IsTimeScheduleEnabled)
                throw new DomainException("OrderCommand", Messages.OrderCommandNotAllowed, t.Type.Name);
            if (stages.Count == 0)
            {
                schedules.RemoveRange(await schedules.Query().Where(s => s.OrderId == orderId).ToListAsync(ct));
                return true;
            }
            var schedule = t.Schedule;
            if (schedule is null)
                await schedules.AddAsync(schedule = new OrderSchedule(orderId, t.Type.Id), ct);
            schedule.SetStages(t.TypeFlow, t.Order.Date, [.. stages.Select(s => (s.StateId, s.StartDate, s.EndDate, s.VacationDays))],
                stateId => t.Progress.Lines.Any(l => l.InState(stateId) > Tolerance.Quantity));
            return true;
        }, ct);

    // ── التأخير ──────────────────────────────────────────────────────────────

    public Task<IReadOnlyList<OrderDelayRow>> CalculateDelaysAsync(OrderDelayRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var userId = currentUser.UserId;
            var asOf = request.AsOf ?? DateTime.Today;
            // من لم يضبط إعداداته يرى الكل، والأصل لا يعطيه مراحل متأخرة
            var saved = await settings.Query().AsNoTracking().FirstOrDefaultAsync(s => s.UserId == userId, ct);
            var (partly, never) = (request.PartiallyPassed ?? saved?.PartiallyPosted ?? true, request.NeverPassed ?? saved?.NeverPosted ?? true);

            var open = infos.Query().Where(i => i.Finished == 0 && (i.CancelledFlag == "" || i.CancelledFlag == "0")).Select(i => i.OrderId);
            var orderTypes = types.Query().Where(t => t.Group == BillTypeGroup.SalesOrder || t.Group == BillTypeGroup.PurchaseOrder).Select(t => t.Id);
            var orders = await bills.Query().Where(b => orderTypes.Contains(b.BillTypeId) && open.Contains(b.Id)).ToListAsync(ct);
            var stateOf = await states.Query().AsNoTracking().ToDictionaryAsync(s => s.Id, ct);
            var found = new List<OrderDelay>();
            foreach (var t in await tracker.LoadAsync(orders, ct))
            {
                if (t.Type.IsTimeScheduleEnabled && t.Schedule is { } schedule)
                    found.AddRange(OrderDelay.OfStages(t.Order, schedule, t.Flow, t.Progress, t.Movements, stateOf.GetValueOrDefault, asOf)
                        .Where(d => d.IsPartiallyPassed ? partly : never));
                if (OrderDelay.OfDelivery(t.Order, t.Info, t.Progress, asOf) is { } late)
                    found.Add(late);
            }

            var previous = await delays.Query().Where(d => d.UserId == userId).ToListAsync(ct);
            delays.RemoveRange(previous);
            var rows = found.ConvertAll(d => new OrderStateDelay(d, userId, previous.Any(p => p.IsSameAs(d)), DateTime.Now));
            await delays.AddRangeAsync(rows, ct);
            return await ToRowsAsync(rows, ct);
        }, ct);

    public async Task<IReadOnlyList<OrderDelayRow>> GetDelaysAsync(CancellationToken ct = default)
    {
        var userId = currentUser.UserId;
        return await ToRowsAsync(await delays.Query().AsNoTracking().Where(d => d.UserId == userId).ToListAsync(ct), ct);
    }

    private async Task<IReadOnlyList<OrderDelayRow>> ToRowsAsync(List<OrderStateDelay> rows, CancellationToken ct)
    {
        var orderIds = rows.Select(r => r.OrderId).Distinct().ToList();
        var orderOf = await (
            from b in bills.Query()
            join t in types.Query() on b.BillTypeId equals t.Id
            where orderIds.Contains(b.Id)
            select new { b.Id, b.Number, b.CustomerName, t.Name, t.LatinName }).ToDictionaryAsync(b => b.Id, ct);
        var stateOf = await states.Query().Select(s => new { s.Id, s.Name, s.LatinName }).ToDictionaryAsync(s => s.Id, s => LocalName.Of(s.Name, s.LatinName), ct);
        var materialIds = rows.Select(r => r.MaterialId).Distinct().ToList();
        var materialOf = await materials.Query().Where(m => materialIds.Contains(m.Id)).Select(m => new { m.Id, m.Name, m.LatinName })
            .ToDictionaryAsync(m => m.Id, m => LocalName.Of(m.Name, m.LatinName), ct);
        return [.. rows.Where(r => orderOf.ContainsKey(r.OrderId)).Select(r =>
        {
            var order = orderOf[r.OrderId];
            return new OrderDelayRow(r.OrderId, order.Number, LocalName.Of(order.Name, order.LatinName), order.CustomerName,
                r.StateId == Guid.Empty ? null : r.StateId, stateOf.GetValueOrDefault(r.StateId, ""), r.MaterialId == Guid.Empty ? null : r.MaterialId,
                materialOf.GetValueOrDefault(r.MaterialId, ""), r.DelayDays, r.DelayQuantity, r.IsPartiallyPassed, !r.WasKnown);
        }).OrderByDescending(r => r.DelayDays).ThenBy(r => r.OrderNumber).ThenBy(r => r.StateName)];
    }
}
