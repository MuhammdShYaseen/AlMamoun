using AlMamoun.Application.Materials;
using AlMamoun.Contracts.DTOs.Security;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Billing.Discounts;
using AlMamoun.Domain.Security;

namespace AlMamoun.Application.Security;

/// <summary>تعيين سقوف المستخدم وحسابات فواتيره. المصدر: us000 و UserMaxDiscounts000 و ma000.</summary>
public sealed class UserLimitService(
    IRepository<User> users,
    IRepository<UserDiscountLimit> limits,
    IRepository<BillType> billTypes,
    MaterialAccountsEditor accounts,
    SellerAccess seller,
    UserCards cards,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IUserLimitService
{
    private const int WholePercent = 100;

    public async Task<IReadOnlyList<EffectiveLimit>> GetMineAsync(CancellationToken ct = default)
    {
        if (currentUser.UserId == Guid.Empty)
            throw new DomainException("LoginRequired", Messages.LoginRequired);
        var types = await billTypes.Query().AsNoTracking().OrderBy(t => t.Group).ThenBy(t => t.SortNumber).ToListAsync(ct);
        var found = await seller.LoadAsync(types, ct);
        return [.. types.Where(t => found.ContainsKey(t.Id)).Select(t => new EffectiveLimit(t.Id, found[t.Id].MaxDiscount, Shown((int)found[t.Id].MinPrice)))];
    }

    public async Task<UserLimits> GetAsync(Guid id, CancellationToken ct = default)
    {
        var user = await users.GetRequiredAsync(id, ct);
        var rows = await limits.Query().AsNoTracking().Where(l => l.UserId == id).ToListAsync(ct);
        return new UserLimits(id, user.LoginName, (await cards.LoadAsync(ct)).IsAdmin(id), user.MaxDiscount, Shown(user.MinPrice),
            [.. rows.Select(l => new BillTypeLimit { BillTypeId = l.BillTypeId, MaxDiscount = l.Discount, MinPrice = Shown(l.MinPrice) })],
            await accounts.GetAsync(id, ct));
    }

    public Task SetAsync(Guid id, UserLimitsRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var user = await users.GetRequiredAsync(id, ct);
            if (user.Type == User.RoleType && request is not { Types: null, Accounts: null })
                throw new DomainException("RoleLimits", Messages.RoleLimitsGeneralOnly, user.LoginName);
            EnsureValid(request.MaxDiscount ?? 0, request.MinPrice ?? 0, ofType: false);
            user.Update(maxDiscount: request.MaxDiscount, minPrice: (int?)request.MinPrice);
            if (request.Types is { } wanted)
                await SetTypesAsync(id, wanted, ct);
            await accounts.SetAsync(MaterialAccountsOwner.User, id, request.Accounts, ct);
            await cards.MarkChangedAsync(user, await cards.LoadAsync(ct), ct);
            return true;
        }, ct);

    private async Task SetTypesAsync(Guid userId, IReadOnlyList<BillTypeLimit> wanted, CancellationToken ct)
    {
        if (wanted.DistinctBy(w => w.BillTypeId).Count() != wanted.Count)
            throw new DomainException("BillTypeAccounts", Messages.BillTypeRepeated);
        await billTypes.LoadRequiredAsync(wanted.Select(w => w.BillTypeId), ct);
        limits.RemoveRange(await limits.Query().Where(l => l.UserId == userId).ToListAsync(ct));
        foreach (var w in wanted)
        {
            EnsureValid(w.MaxDiscount, w.MinPrice, ofType: true);
            var row = new UserDiscountLimit(userId, w.BillTypeId);
            row.Update(w.MaxDiscount, (int)w.MinPrice);
            await limits.AddAsync(row, ct);
        }
    }

    private static void EnsureValid(decimal maxDiscount, EntryPriceSource minPrice, bool ofType)
    {
        if (maxDiscount is < 0 or > WholePercent)
            throw new DomainException("MaxDiscountRange", Messages.MaxDiscountRange);
        if (!SellerLimits.IsPriceFloor(minPrice, ofType))
            throw new DomainException("MinPriceKind", Messages.MinPriceKind, minPrice.ToText());
    }

    /// <summary>القاعدة تخزّن "بلا حد" صفراً أو واحداً.</summary>
    private static EntryPriceSource Shown(int minPrice) => minPrice == 0 ? EntryPriceSource.None : (EntryPriceSource)minPrice;
}
