using AlMamoun.Contracts.DTOs.Cheques;

namespace AlMamoun.Client.Services;

internal sealed class ChequePortfolioClient(AlMamounConnection api) : IChequePortfolioService
{
    public Task<IReadOnlyList<ChequePortfolioResponse>> GetAllAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<ChequePortfolioResponse>>("api/cheque-portfolios", ct);

    public Task<ChequePortfolioResponse> GetAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<ChequePortfolioResponse>($"api/cheque-portfolios/{id}", ct);

    public Task<Guid> CreateAsync(ChequePortfolioRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/cheque-portfolios", ct, request);

    public Task UpdateAsync(Guid id, ChequePortfolioRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/cheque-portfolios/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/cheque-portfolios/{id}", ct);
}
