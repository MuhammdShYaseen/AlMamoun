using AlMamoun.Contracts.DTOs.Security;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>سقف الحسم والسعر الأدنى وحسابات الفواتير لكل مستخدم.</summary>
public interface IUserLimitService
{
    /// <summary>سقوف المستخدم الحالي في كل نمط مقيّد، بعد أدواره. الأنماط التي لا ترد بلا سقف.</summary>
    Task<IReadOnlyList<EffectiveLimit>> GetMineAsync(CancellationToken ct = default);

    Task<UserLimits> GetAsync(Guid id, CancellationToken ct = default);

    Task SetAsync(Guid id, UserLimitsRequest request, CancellationToken ct = default);
}
