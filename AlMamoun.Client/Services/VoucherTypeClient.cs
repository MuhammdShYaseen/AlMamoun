using AlMamoun.Contracts.DTOs.Vouchers;

namespace AlMamoun.Client.Services;

internal sealed class VoucherTypeClient(AlMamounConnection api) : IVoucherTypeService
{
    public Task<IReadOnlyList<VoucherTypeResponse>> GetAllAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<VoucherTypeResponse>>("api/voucher-types", ct);

    public Task<VoucherTypeDetails> GetAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<VoucherTypeDetails>($"api/voucher-types/{id}", ct);

    public Task<Guid> CreateAsync(VoucherTypeRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/voucher-types", ct, request);

    public Task UpdateAsync(Guid id, VoucherTypeRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/voucher-types/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/voucher-types/{id}", ct);
}
