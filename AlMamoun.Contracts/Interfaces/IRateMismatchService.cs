using AlMamoun.Contracts.DTOs.Currencies;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>مطابقة أسعار العملات في المستندات مع سجل الأسعار.</summary>
public interface IRateMismatchService
{
    Task<IReadOnlyList<RateMismatch>> GetAsync(RateMismatchFilter filter, CancellationToken ct = default);

    /// <summary>يصحح ما صح تصحيحه، كل مستند في عملية وحده، ويعيد ما حدث لكل منها.</summary>
    Task<IReadOnlyList<RateFixResult>> FixAsync(RateFixRequest request, CancellationToken ct = default);
}
