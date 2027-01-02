using AlMamoun.Contracts.DTOs.Costing;

namespace AlMamoun.Client.Services;

internal sealed class PeriodAverageClient(AlMamounConnection api) : IPeriodAverageService
{
    public Task<IReadOnlyList<PeriodAverageRow>> GetListAsync(DateTime? from = null, DateTime? to = null, Guid? materialId = null, Guid? groupId = null, Guid? conditionId = null, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<PeriodAverageRow>>("api/period-averages" + new Query().Add("from", from).Add("to", to).Add("materialId", materialId)
            .Add("groupId", groupId).Add("conditionId", conditionId), ct);

    public Task<IReadOnlyList<PeriodAverageDifference>> CheckAsync(PeriodAverageRequest request, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<PeriodAverageDifference>>("api/period-averages/check" + new Query().Add(request), ct);

    public Task<int> CalculateAsync(PeriodAverageRequest request, CancellationToken ct = default) =>
        api.PostAsync<int>("api/period-averages/calculate", ct, request);
}
