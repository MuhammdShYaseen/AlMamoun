using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Client.Services;

internal sealed class DataExchangeClient(AlMamounConnection api) : IDataExchangeService
{
    public Task<IReadOnlyList<DataFunctionInfo>> GetFunctionsAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<DataFunctionInfo>>("api/data-exchange/functions", ct);

    public Task<DataValue> GetValueAsync(DataFunction function, DataValueRequest request, CancellationToken ct = default) =>
        api.GetAsync<DataValue>($"api/data-exchange/values/{Query.Escape(function)}" + new Query().Add(request), ct);
}
