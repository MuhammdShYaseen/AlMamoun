using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Domain.Billing.Discounts;

/// <summary>سقوف المستخدم في نمط فواتير. المصدر: fnGetMinPrice و prcCheckBillLessMinPrice و prcUser_RebuildSecurityTable.</summary>
/// <param name="MaxDiscount">أعلى نسبة حسم يمنحها، أو null بلا سقف.</param>
/// <param name="MinPrice">نوع السعر الذي لا يبيع بأقل منه.</param>
public sealed record SellerLimits(decimal? MaxDiscount, EntryPriceSource MinPrice)
{
    private const int WholePercent = 100;

    /// <summary>أنواع الأسعار المقبولة حداً أدنى. سعر بطاقة الزبون للنمط وحده.</summary>
    public static bool IsPriceFloor(EntryPriceSource price, bool ofType) =>
        price == 0 || (price <= EntryPriceSource.EndUser && Enum.IsDefined(price)) || (ofType && price == EntryPriceSource.CustomerPrice);

    public bool HasPriceFloor => MinPrice is not (0 or EntryPriceSource.None);

    /// <summary>حسم القلم، أو حسومات الفاتورة معاً على صافي أقلامها.</summary>
    public void EnsureDiscount(decimal value, decimal discount)
    {
        if (MaxDiscount is not { } max || discount <= Tolerance.Price)
            return;
        // هامش التقريب على المبلغ لا على النسبة
        if (discount > value * max / WholePercent + Tolerance.Price)
            throw new DomainException("MaxDiscount", Messages.DiscountOverLimit, max);
    }

    /// <param name="floor">السعر الأدنى بوحدة القلم وعملة السعر. null إذا لم يُعرف، فلا يُفحص.</param>
    public void EnsurePrice(Material material, decimal price, decimal? floor)
    {
        if (floor is { } lowest && price < lowest - Tolerance.Price)
            throw new DomainException("MinPrice", Messages.PriceUnderLimit, material, MinPrice.ToText());
    }
}
