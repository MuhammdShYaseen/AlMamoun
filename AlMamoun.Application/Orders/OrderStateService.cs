using AlMamoun.Contracts.DTOs.Orders;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Orders;

namespace AlMamoun.Application.Orders;

/// <summary>حالات الطلبيات وترتيبها.</summary>
public sealed class OrderStateService(
    IRepository<OrderState> states,
    IRepository<OrderTypeState> links,
    IRepository<OrderItemMovement> movements,
    IRepository<BillType> types,
    IUsageChecker usage,
    IUnitOfWork unitOfWork) : IOrderStateService
{
    public async Task<IReadOnlyList<OrderStateResponse>> GetAllAsync(OrderDirection? direction = null, CancellationToken ct = default) =>
        [.. (await states.Query().AsNoTracking().Where(s => direction == null || s.Direction == direction)
            .OrderBy(s => s.Direction).ThenBy(s => s.Sequence).ToListAsync(ct)).Select(ToResponse)];

    public async Task<OrderStateResponse> GetAsync(Guid id, CancellationToken ct = default) =>
        ToResponse(await states.GetRequiredAsync(id, ct));

    public Task<Guid> CreateAsync(OrderStateRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var last = states.Query().Where(s => s.Direction == request.Direction);
            var state = new OrderState(request.Direction, request.Name ?? "", await last.NextNumberAsync(s => s.Sequence, ct));
            await ApplyAsync(state, request, ct);
            await states.AddAsync(state, ct);
            return state.Id;
        }, ct);

    public Task UpdateAsync(Guid id, OrderStateRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var state = await states.GetRequiredAsync(id, ct);
            if (request.Operation is { } operation && operation != state.Operation && await movements.Query().AnyAsync(m => m.OrderStateId == id, ct))
                throw new DomainException("OrderStateInUse", Messages.OrderStateHasQuantities, state.Name);
            await ApplyAsync(state, request, ct);
            return true;
        }, ct);

    public Task SetSequenceAsync(OrderStateSequenceRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var all = await states.Query().Where(s => s.Direction == request.Direction).ToDictionaryAsync(s => s.Id, ct);
            if (request.StateIds.Count != all.Count || !all.Keys.ToHashSet().SetEquals(request.StateIds))
                throw new DomainException("OrderStateSequence", Messages.OrderStateSequenceInvalid);
            foreach (var (id, index) in request.StateIds.Select((id, i) => (id, i)))
                all[id].MoveTo(index + 1);

            var used = await links.Query().Where(l => request.StateIds.Contains(l.OrderStateId)).ToListAsync(ct);
            foreach (var type in used.GroupBy(l => l.OrderTypeId))
                new OrderStateFlow(all.Values, type).Renumber();
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var state = await states.GetRequiredAsync(id, ct);
            var stateLinks = await links.Query().Where(l => l.OrderStateId == id).ToListAsync(ct);
            if (stateLinks.Any(l => l.Selected) || await usage.IsUsedAsync<OrderState>(id, ct, typeof(OrderTypeState)))
                throw new DomainException("InUse", Messages.CardInUse, state.Name);
            links.RemoveRange(stateLinks);
            states.Remove(state);
            return true;
        }, ct);

    private async Task ApplyAsync(OrderState state, OrderStateRequest r, CancellationToken ct)
    {
        state.Update(r.Name, r.LatinName, r.CountsAsCompleted);
        if (r.Operation is null && r.GeneratedTypeId is null && r.IsGeneratedTypeFixed is null)
            return;
        var operation = r.Operation ?? state.Operation;
        // تغيير العملية وحدها يترك النمط السابق الذي لم يعد يناسبها
        var typeId = r.GeneratedTypeId ?? (operation == state.Operation ? state.GeneratedTypeId : Guid.Empty);
        var type = typeId == Guid.Empty ? null : await types.GetRequiredAsync(typeId, ct);
        state.SetOperation(operation, type, r.IsGeneratedTypeFixed ?? (state.IsGeneratedTypeFixed && type is not null));
    }

    internal static OrderStateResponse ToResponse(OrderState s) =>
        new(s.Id, s.Direction, s.Sequence, s.Name, s.LatinName, s.Operation, s.GeneratedTypeId, s.IsGeneratedTypeFixed, s.CountsAsCompleted);
}
