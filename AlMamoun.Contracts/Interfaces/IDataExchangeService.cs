using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>قيم منفردة لخلايا Excel: رصيد أو كمية أو سعر. للقراءة وحدها.</summary>
public interface IDataExchangeService
{
    Task<IReadOnlyList<DataFunctionInfo>> GetFunctionsAsync(CancellationToken ct = default);
    Task<DataValue> GetValueAsync(DataFunction function, DataValueRequest request, CancellationToken ct = default);
}
