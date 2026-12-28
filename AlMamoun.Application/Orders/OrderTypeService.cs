using AlMamoun.Application.Bills;
using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Contracts.DTOs.Orders;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Orders;
using AlMamoun.Domain.Security;

namespace AlMamoun.Application.Orders;

/// <summary>أنماط الطلبيات: نمط الفاتورة، مع الحالات والوثائق ومتلقي الرسائل.</summary>
public sealed class OrderTypeService(
    IRepository<BillType> types,
    IRepository<OrderState> states,
    IRepository<OrderTypeState> typeStates,
    IRepository<OrderDocument> documents,
    IRepository<OrderTypeDocument> typeDocuments,
    IRepository<OrderDocumentAchievement> achievements,
    IRepository<OrderTypeMessageRecipient> recipients,
    IRepository<OrderTypeApprover> approvers,
    IRepository<BillTypeOrderState> legacyStates,
    IRepository<OrderItemMovement> movements,
    IRepository<Bill> bills,
    IRepository<User> users,
    BillTypeService billTypes,
    IUnitOfWork unitOfWork) : IOrderTypeService
{
    /// <summary>ما يُحذف مع النمط، فلا يمنع وجوده حذفه.</summary>
    private static readonly Type[] Owned =
        [typeof(OrderTypeState), typeof(OrderTypeDocument), typeof(OrderTypeMessageRecipient), typeof(OrderTypeApprover), typeof(BillTypeOrderState)];

    public async Task<IReadOnlyList<OrderTypeResponse>> GetAllAsync(OrderDirection? direction = null, CancellationToken ct = default)
    {
        var counts = await typeStates.Query().Where(s => s.Selected).GroupBy(s => s.OrderTypeId)
            .Select(g => new { g.Key, Count = g.Count() }).ToDictionaryAsync(g => g.Key, g => g.Count, ct);
        return [.. (await types.Query().AsNoTracking()
                .Where(t => (t.Group == BillTypeGroup.SalesOrder && direction != OrderDirection.Purchase)
                    || (t.Group == BillTypeGroup.PurchaseOrder && direction != OrderDirection.Sales))
                .OrderBy(t => t.Group).ThenBy(t => t.SortNumber).ToListAsync(ct))
            .Select(t => new OrderTypeResponse(t.Id, t.OrderDirection, t.Name, t.LatinName, t.Abbreviation, t.SortNumber, t.DefaultDeliveryDays,
                t.IsTimeScheduleEnabled, counts.GetValueOrDefault(t.Id)))];
    }

    // المصدر: GetOrderStates. حالات الجدولة الزمنية لطلبية بعينها مع م6.4
    public async Task<OrderTypeDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var type = await GetOrderTypeAsync(id, ct);
        var links = await typeStates.Query().AsNoTracking().Where(s => s.OrderTypeId == id).ToListAsync(ct);
        var flow = new OrderStateFlow(await states.Query().AsNoTracking().Where(s => s.Direction == type.OrderDirection).ToListAsync(ct), links);
        var required = await (
            from l in typeDocuments.Query()
            join d in documents.Query() on l.DocumentId equals d.Id
            where l.TypeId == id && l.Selected != 0
            orderby d.Number
            select new OrderDocumentResponse(d.Id, d.Number, d.Name, d.LatinName)).ToListAsync(ct);
        var receivers = await (
            from r in recipients.Query()
            join u in users.Query() on r.ReceiverId equals u.Id
            where r.OrderTypeId == id
            orderby u.LoginName
            select new OrderUserName(u.Id, u.LoginName)).ToListAsync(ct);
        var signers = await (
            from a in approvers.Query()
            join u in users.Query() on a.UserId equals u.Id
            where a.OrderTypeId == id
            orderby a.Order
            select new OrderUserName(u.Id, u.LoginName)).ToListAsync(ct);

        return new OrderTypeDetails(id, type.OrderDirection, await billTypes.GetAsync(id, ct), type.DefaultDeliveryDays, !type.NoPrepareCmd,
            !type.NoGenerateCmd, !type.NoPostCmd, !type.NoDivideOrder, type.IsTimeScheduleEnabled,
            [.. flow.Steps.Select(s => new OrderTypeStateResponse(
                OrderStateService.ToResponse(s.State), s.Link.Note, s.State == flow.Initial, s.State == flow.Final))],
            required, signers, receivers);
    }

    public Task<Guid> CreateAsync(OrderTypeRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = new BillType(request.Options?.Name ?? "");
            type.UseOrderDefaultsOf(request.Direction);
            type.Update(sortNumber: await types.Query().Where(t => t.Group == type.Group).NextNumberAsync(t => t.SortNumber, ct));
            await ApplyAsync(type, request, ct);
            if (request.States is null)
                await SetStatesAsync(type, [.. (await states.Query().Where(s => s.Direction == request.Direction).Select(s => s.Id).ToListAsync(ct))
                    .Select(s => new OrderTypeStateItem { StateId = s })], ct);
            await types.AddAsync(type, ct);
            return type.Id;
        }, ct);

    public Task UpdateAsync(Guid id, OrderTypeRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await ApplyAsync(await GetOrderTypeAsync(id, ct), request, ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await billTypes.RemoveAsync(await GetOrderTypeAsync(id, ct), ct, Owned);
            typeStates.RemoveRange(await typeStates.Query().Where(s => s.OrderTypeId == id).ToListAsync(ct));
            typeDocuments.RemoveRange(await typeDocuments.Query().Where(d => d.TypeId == id).ToListAsync(ct));
            recipients.RemoveRange(await recipients.Query().Where(r => r.OrderTypeId == id).ToListAsync(ct));
            approvers.RemoveRange(await approvers.Query().Where(a => a.OrderTypeId == id).ToListAsync(ct));
            legacyStates.RemoveRange(await legacyStates.Query().Where(s => s.BillTypeId == id).ToListAsync(ct));
            return true;
        }, ct);

    private async Task<BillType> GetOrderTypeAsync(Guid id, CancellationToken ct)
    {
        var type = await types.GetRequiredAsync(id, ct);
        type.EnsureIsOrder();
        return type;
    }

    private async Task ApplyAsync(BillType type, OrderTypeRequest r, CancellationToken ct)
    {
        await billTypes.ApplyAsync(type, r.Options ?? new BillTypeRequest(), ct);
        type.SetOrderOptions(r.DeliveryDays, r.CanPrepare, r.CanGenerateBills, r.CanPost, r.CanDivide, r.UsesTimeSchedule);
        if (r.States is not null)
            await SetStatesAsync(type, r.States, ct);
        if (r.DocumentIds is not null)
            await SetDocumentsAsync(type.Id, r.DocumentIds.ToHashSet(), ct);
        if (r.ApproverIds is not null)
            await SetApproversAsync(type.Id, [.. r.ApproverIds.Distinct()], ct);
        if (r.MessageRecipientIds is not null)
            await SetRecipientsAsync(type.Id, r.MessageRecipientIds.ToHashSet(), ct);
    }

    private async Task SetStatesAsync(BillType type, IReadOnlyList<OrderTypeStateItem> requested, CancellationToken ct)
    {
        if (requested.Count == 0 || requested.DistinctBy(s => s.StateId).Count() != requested.Count)
            throw new DomainException("OrderTypeStates", Messages.OrderTypeStatesInvalid, type.Name);
        var wanted = await states.LoadRequiredAsync(requested.Select(s => s.StateId), ct);
        var links = await typeStates.Query().Where(s => s.OrderTypeId == type.Id).ToListAsync(ct);

        var removed = links.Where(l => !wanted.ContainsKey(l.OrderStateId)).ToList();
        var removedIds = removed.Select(l => l.OrderStateId).ToList();
        var used = await (
            from m in movements.Query()
            join b in bills.Query() on m.OrderId equals b.Id
            join s in states.Query() on m.OrderStateId equals s.Id
            where b.BillTypeId == type.Id && removedIds.Contains(s.Id)
            select s.Name).FirstOrDefaultAsync(ct);
        if (used is not null)
            throw new DomainException("OrderStateInUse", Messages.OrderStateHasQuantities, used);
        typeStates.RemoveRange(removed);

        var kept = links.Except(removed).ToList();
        foreach (var item in requested)
        {
            var link = kept.Find(l => l.OrderStateId == item.StateId);
            if (link is null)
            {
                kept.Add(link = new OrderTypeState(type, wanted[item.StateId]));
                await typeStates.AddAsync(link, ct);
            }
            link.Select(type, wanted[item.StateId]);
            link.SetNote(item.Note);
        }
        new OrderStateFlow(wanted.Values, kept).Renumber();
    }

    private async Task SetDocumentsAsync(Guid typeId, HashSet<Guid> requested, CancellationToken ct)
    {
        await documents.LoadRequiredAsync(requested, ct);
        var links = await typeDocuments.Query().Where(d => d.TypeId == typeId).ToListAsync(ct);
        var achieved = await achievements.Query().Where(a => a.TypeId == typeId).Select(a => a.DocumentId).Distinct().ToListAsync(ct);
        foreach (var link in links)
        {
            link.Select(requested.Contains(link.DocumentId));
            if (link.Selected == 0 && !achieved.Contains(link.DocumentId))
                typeDocuments.Remove(link);
        }
        await typeDocuments.AddRangeAsync(requested.Except(links.Select(l => l.DocumentId)).Select(d => new OrderTypeDocument(typeId, d)), ct);
    }

    /// <summary>ترتيبهم في القائمة هو ترتيبهم في النمط، من 1. الطلبيات القائمة تتبعهم بالمزامنة فقط.</summary>
    private async Task SetApproversAsync(Guid typeId, List<Guid> requested, CancellationToken ct)
    {
        await users.LoadRequiredAsync(requested, ct);
        var current = await approvers.Query().Where(a => a.OrderTypeId == typeId).ToListAsync(ct);
        approvers.RemoveRange(current.Where(a => !requested.Contains(a.UserId)));
        foreach (var (userId, index) in requested.Select((id, i) => (id, i)))
            if (current.Find(a => a.UserId == userId) is { } kept)
                kept.MoveTo(index + 1);
            else
                await approvers.AddAsync(new OrderTypeApprover(typeId, userId, index + 1), ct);
    }

    private async Task SetRecipientsAsync(Guid typeId, HashSet<Guid> requested, CancellationToken ct)
    {
        await users.LoadRequiredAsync(requested, ct);
        var current = await recipients.Query().Where(r => r.OrderTypeId == typeId).ToListAsync(ct);
        recipients.RemoveRange(current.Where(r => !requested.Contains(r.ReceiverId)));
        await recipients.AddRangeAsync(requested.Except(current.Select(r => r.ReceiverId)).Select(u => new OrderTypeMessageRecipient(typeId, u)), ct);
    }
}
