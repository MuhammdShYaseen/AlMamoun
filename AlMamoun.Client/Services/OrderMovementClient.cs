using AlMamoun.Contracts.DTOs.Orders;

namespace AlMamoun.Client.Services;

internal sealed class OrderMovementClient(AlMamounConnection api) : IOrderMovementService
{
    public Task<IReadOnlyList<OrderMovementResponse>> GetListAsync(Guid orderId, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<OrderMovementResponse>>($"api/orders/{orderId}/movements", ct);

    public Task<OrderMoveResult> MoveAsync(Guid orderId, OrderMoveRequest request, CancellationToken ct = default) =>
        api.PostAsync<OrderMoveResult>($"api/orders/{orderId}/movements", ct, request);

    public Task<IReadOnlyList<OrderedMaterialRow>> GetMaterialAsync(Guid materialId, MaterialUnit? unit = null, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<OrderedMaterialRow>>($"api/orders/materials/{materialId}" + new Query().Add("unit", unit), ct);

    public Task<OrderRepairResult> RepairAsync(CancellationToken ct = default) => api.PostAsync<OrderRepairResult>("api/orders/repair", ct);
}
