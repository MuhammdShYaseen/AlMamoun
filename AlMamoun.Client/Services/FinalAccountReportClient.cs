using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Client.Services;

internal sealed class FinalAccountReportClient(AlMamounConnection api) : IFinalAccountReportService
{
    public Task<FinalAccountReport> GetAsync(Guid finalAccountId, FinalAccountFilter filter, CancellationToken ct = default) =>
        api.GetAsync<FinalAccountReport>($"api/final-accounts/{finalAccountId}" + new Query().Add(filter), ct);
}
