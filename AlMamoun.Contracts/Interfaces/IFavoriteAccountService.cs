using AlMamoun.Contracts.DTOs.Security;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>الحسابات المفضلة للمستخدم الحالي. أرصدتها في تقارير الحسابات.</summary>
public interface IFavoriteAccountService
{
    Task<IReadOnlyList<FavoriteAccountItem>> GetAsync(CancellationToken ct = default);

    /// <summary>القائمة كلها بترتيبها، وتحل محل السابقة.</summary>
    Task SetAsync(IReadOnlyList<FavoriteAccountItem> items, CancellationToken ct = default);
}
