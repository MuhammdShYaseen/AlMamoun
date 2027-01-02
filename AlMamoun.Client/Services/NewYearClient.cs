using AlMamoun.Contracts.DTOs.Years;

namespace AlMamoun.Client.Services;

internal sealed class NewYearClient(AlMamounConnection api) : INewYearService
{
    public Task<NewYearPreview> PreviewAsync(NewYearRequest request, CancellationToken ct = default) =>
        api.PostAsync<NewYearPreview>("api/new-year/preview", ct, request);

    public Task<NewYearResult> CreateAsync(NewYearRequest request, CancellationToken ct = default) =>
        api.PostAsync<NewYearResult>("api/new-year", ct, request);

    public Task<YearUpdateResult> UpdateAsync(NewYearRequest request, CancellationToken ct = default) =>
        api.PostAsync<YearUpdateResult>("api/new-year/update", ct, request);
}
