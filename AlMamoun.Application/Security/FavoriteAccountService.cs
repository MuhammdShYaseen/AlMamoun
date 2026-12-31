using AlMamoun.Contracts.DTOs.Security;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.CostCenters;

namespace AlMamoun.Application.Security;

/// <summary>الحسابات المفضلة لكل مستخدم. الجدول: FavAcc000. أرصدتها في AccountReportService.</summary>
public sealed class FavoriteAccountService(
    IRepository<FavoriteAccount> favorites,
    IRepository<Account> accounts,
    IRepository<CostCenter> costCenters,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IFavoriteAccountService
{
    public async Task<IReadOnlyList<FavoriteAccountItem>> GetAsync(CancellationToken ct = default)
    {
        var userId = currentUser.UserId;
        return await favorites.Query().Where(f => f.UserId == userId).OrderBy(f => f.Number)
            .Select(f => new FavoriteAccountItem { AccountId = f.AccountId, CostCenterId = f.CostCenterId }).ToListAsync(ct);
    }

    public Task SetAsync(IReadOnlyList<FavoriteAccountItem> items, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var userId = currentUser.UserId;
            var wanted = items.Distinct().ToList();
            await accounts.LoadRequiredAsync([.. wanted.Select(i => i.AccountId).Where(id => id != Guid.Empty).Distinct()], ct);
            await costCenters.LoadRequiredAsync([.. wanted.Select(i => i.CostCenterId).Where(id => id != Guid.Empty).Distinct()], ct);
            favorites.RemoveRange(await favorites.Query().Where(f => f.UserId == userId).ToListAsync(ct));
            await favorites.AddRangeAsync(wanted.Select((item, i) =>
            {
                var favorite = new FavoriteAccount(item.AccountId, userId, item.CostCenterId);
                favorite.Update(number: i + 1);
                return favorite;
            }), ct);
            return true;
        }, ct);
}
