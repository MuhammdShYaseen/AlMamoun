using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Billing.Discounts;
using AlMamoun.Domain.Security;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Security;

/// <summary>
/// سقوف المستخدم الحالي. السقف العام يؤخذ منه ومن أدواره: الأعلى، أو الأدنى مع خيار التشدد، كالصلاحيات.
/// وما عُيّن له في نمط بعينه يغلب. المصدر: prcUser_RebuildSecurityTable و fnGetMinPrice.
/// </summary>
public sealed class SellerAccess(
    IRepository<User> users, IRepository<UserDiscountLimit> limits, IRepository<Option> options, UserAccess access, UserCards cards, ICurrentUser currentUser)
{
    /// <returns>null إذا لم يقيّده شيء في هذا النمط.</returns>
    internal async Task<SellerLimits?> LoadAsync(BillType type, CancellationToken ct) => (await LoadAsync([type], ct)).GetValueOrDefault(type.Id);

    /// <summary>الأنماط المقيّدة وحدها: أنماط البيع بالسقف العام، وكل نمط عُيّن له سقف.</summary>
    internal async Task<Dictionary<Guid, SellerLimits>> LoadAsync(IReadOnlyCollection<BillType> types, CancellationToken ct)
    {
        if ((await access.LoadAsync(ct)).HasAll)
            return [];
        var userId = currentUser.UserId;
        var owners = (await cards.LoadAsync(ct)).AllRolesOf(userId).Append(userId).ToList();
        var general = await users.Query().Where(u => owners.Contains(u.Id)).Select(u => new { u.MaxDiscount, u.MinPrice }).ToListAsync(ct);
        var lowest = await options.IsOnAsync(OptionNames.LowestPermissionWins, ct);
        var maxDiscount = lowest ? general.Min(g => g.MaxDiscount) : general.Max(g => g.MaxDiscount);
        var minPrice = lowest ? general.Min(g => g.MinPrice) : general.Max(g => g.MinPrice);
        var own = (await limits.Query().AsNoTracking().Where(l => l.UserId == userId).ToListAsync(ct)).DistinctBy(l => l.BillTypeId).ToDictionary(l => l.BillTypeId);

        var result = new Dictionary<Guid, SellerLimits>();
        foreach (var type in types)
        {
            var row = own.GetValueOrDefault(type.Id);
            var isSale = type.Kind == BillKind.Sale;
            if (row is null && !isSale)
                continue;
            decimal? discount = row?.Discount > 0 ? row.Discount : isSale ? maxDiscount : null;
            var price = row is not null && row.MinPrice > (int)EntryPriceSource.None ? row.MinPrice : isSale ? minPrice : 0;
            result[type.Id] = new SellerLimits(discount, (EntryPriceSource)price);
        }
        return result;
    }
}
