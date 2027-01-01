using AlMamoun.Contracts.DTOs.Security;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>الحسابات المفضلة للمستخدم الحالي.</summary>
[ApiController, Screen]
[Route("api/favorite-accounts")]
public sealed class FavoriteAccountsController(IFavoriteAccountService service) : ControllerBase
{
    /// <summary>القائمة بترتيبها. أرصدتها في account-reports/favorites.</summary>
    [HttpGet]
    public Task<IReadOnlyList<FavoriteAccountItem>> Get(CancellationToken ct) => service.GetAsync(ct);

    /// <summary>القائمة كلها بترتيبها، وتحل محل السابقة.</summary>
    [HttpPut]
    public Task Set(IReadOnlyList<FavoriteAccountItem> items, CancellationToken ct) => service.SetAsync(items, ct);
}
