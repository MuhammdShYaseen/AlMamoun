using AlMamoun.Contracts.DTOs.Payments;

namespace AlMamoun.Client.Services;

internal sealed class PaymentTermClient(AlMamounConnection api) : IPaymentTermService
{
    public Task<PaymentTermResponse> GetAsync(PaymentTermOwner owner, Guid ownerId, CancellationToken ct = default) =>
        api.GetAsync<PaymentTermResponse>($"api/payment-terms/{Query.Escape(owner)}/{ownerId}", ct);

    public Task SetAsync(PaymentTermOwner owner, Guid ownerId, PaymentTermRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/payment-terms/{Query.Escape(owner)}/{ownerId}", ct, request);

    public Task DeleteAsync(PaymentTermOwner owner, Guid ownerId, CancellationToken ct = default) =>
        api.DeleteAsync($"api/payment-terms/{Query.Escape(owner)}/{ownerId}", ct);
}
