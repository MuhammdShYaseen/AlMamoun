using AlMamoun.Contracts.DTOs.Security;
using AlMamoun.Contracts.DTOs.Vouchers;

namespace AlMamoun.Client.Services;

internal sealed class VoucherClient(AlMamounConnection api) : IVoucherService
{
    public Task<VoucherResponse> GetAsync(Guid id, CancellationToken ct = default) => api.GetAsync<VoucherResponse>($"api/vouchers/{id}", ct);

    public Task<PagedResult<VoucherResponse>> GetListAsync(
        VoucherFilter? filter = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        api.GetAsync<PagedResult<VoucherResponse>>("api/vouchers" + new Query().Add(filter).Add("page", page).Add("pageSize", pageSize), ct);

    public Task<SaveResult> CreateAsync(VoucherRequest request, CancellationToken ct = default) =>
        api.PostAsync<SaveResult>("api/vouchers", ct, request);

    public Task<SaveResult> UpdateAsync(Guid id, VoucherRequest request, CancellationToken ct = default) =>
        api.PutAsync<SaveResult>($"api/vouchers/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/vouchers/{id}", ct);

    public Task<int> SetSecurityAsync(DocumentSecurityRequest request, CancellationToken ct = default) =>
        api.PutAsync<int>("api/vouchers/security", ct, request);
}
