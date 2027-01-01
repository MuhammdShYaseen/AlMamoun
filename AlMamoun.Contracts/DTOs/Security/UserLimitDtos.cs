using AlMamoun.Contracts.DTOs.Materials;

namespace AlMamoun.Contracts.DTOs.Security;

/// <summary>سقوف مستخدم أو دور كما عُيّنت له.</summary>
/// <param name="IsAdmin">المدير لا يقيّده شيء.</param>
/// <param name="MaxDiscount">أعلى نسبة حسم يمنحها في المبيعات. صفر: لا يمنح حسماً.</param>
/// <param name="MinPrice">لا يبيع بأقل من هذا السعر. None بلا حد.</param>
/// <param name="Types">ما يخالف السقف العام في أنماط بعينها.</param>
/// <param name="Accounts">الحسابات التي تُسجّل عليها فواتيره بدل حسابات المادة والنمط.</param>
public sealed record UserLimits(
    Guid Id, string Name, bool IsAdmin, decimal MaxDiscount, EntryPriceSource MinPrice, IReadOnlyList<BillTypeLimit> Types, IReadOnlyList<BillTypeAccounts> Accounts);

public sealed record BillTypeLimit
{
    public Guid BillTypeId { get; init; }
    /// <summary>من 0 إلى 100. صفر يأخذ السقف العام.</summary>
    public decimal MaxDiscount { get; init; }
    /// <summary>None يأخذ الحد العام. وهنا يُقبل أيضاً سعر بطاقة الزبون.</summary>
    public EntryPriceSource MinPrice { get; init; } = EntryPriceSource.None;
}

/// <summary>الحقل الذي لا يُرسل يبقى كما هو، والقائمة المرسلة تحل محل السابقة كلها.</summary>
public sealed record UserLimitsRequest
{
    public decimal? MaxDiscount { get; init; }
    public EntryPriceSource? MinPrice { get; init; }
    /// <summary>للمستخدم وحده، لا للدور.</summary>
    public IReadOnlyList<BillTypeLimit>? Types { get; init; }
    /// <summary>للمستخدم وحده، لا للدور.</summary>
    public IReadOnlyList<BillTypeAccounts>? Accounts { get; init; }
}

/// <summary>ما يعمل به المستخدم الحالي فعلاً في نمط.</summary>
/// <param name="MaxDiscount">null بلا سقف.</param>
public sealed record EffectiveLimit(Guid BillTypeId, decimal? MaxDiscount, EntryPriceSource MinPrice);
