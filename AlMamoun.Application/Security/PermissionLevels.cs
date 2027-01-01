using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Security;

namespace AlMamoun.Application.Security;

/// <summary>سطر من ui000.</summary>
/// <param name="IsOwn">للمستخدم نفسه، لا لأحد أدواره.</param>
public readonly record struct PermissionEntry(long Subject, Guid SubId, int Operation, int Level, bool IsOwn);

/// <summary>
/// درجة المستخدم في كل عملية. المدير له الأعلى دائماً، وما لا سطر له فهو 0.
/// المصدر: prcUser_RebuildSecurityTable و fnGetUserSec، ويُحسب هنا عند الطلب بدل الجدول uix.
/// </summary>
public sealed class PermissionLevels
{
    private readonly Dictionary<(long Subject, Guid SubId, int Operation), int> _levels = [];

    /// <summary>نمط إخراج المناقلة لكل نمط إدخال.</summary>
    private Dictionary<Guid, Guid> _outOf = [];

    private PermissionLevels(bool hasAll) => HasAll = hasAll;

    /// <summary>مدير، أو عملية بلا مستخدم.</summary>
    public bool HasAll { get; }

    public static PermissionLevels All { get; } = new(hasAll: true);

    /// <summary>فروع المستخدم، أو null إذا كان يصل إليها كلها.</summary>
    public BranchReach? Branches { get; private set; }

    /// <summary>رقم المستخدم إذا كان حجب البطاقات بعينها مفعّلاً. انظر CardPermission.</summary>
    public int? CardUser { get; private set; }

    /// <summary>ما يقيّد المستخدم الحالي فوق درجاته. المدير لا يقيّده شيء.</summary>
    internal PermissionLevels Limit(BranchReach? branches, int? cardUser)
    {
        if (!HasAll)
            (Branches, CardUser) = (branches, cardUser);
        return this;
    }

    /// <param name="lowest">خيار التشدد: أدنى درجة بين المستخدم وأدواره بدل أعلاها.</param>
    /// <param name="transfers">نمط الإدخال في المناقلة يأخذ ما عُيّن للمستخدم نفسه على نمط إخراجها. ما يأتي من الأدوار لا يُنسخ، كالأصل.</param>
    public static PermissionLevels Of(IEnumerable<PermissionEntry> entries, bool lowest, IEnumerable<(Guid Out, Guid In)> transfers)
    {
        var result = new PermissionLevels(hasAll: false);
        var outOf = transfers.GroupBy(t => t.In).ToDictionary(g => g.Key, g => g.First().Out);
        result._outOf = outOf;
        var inOf = outOf.ToLookup(p => p.Value, p => p.Key);
        var all = entries.Where(e => !e.IsOwn || !outOf.ContainsKey(e.SubId)).ToList();
        all.AddRange(all.Where(e => e.IsOwn).SelectMany(e => inOf[e.SubId], (e, inId) => e with { SubId = inId }).ToList());
        foreach (var group in all.Where(e => e.Level != UserPermission.Inherited).GroupBy(e => (e.Subject, e.SubId, e.Operation)))
            result._levels[group.Key] = group.Any(e => e.Level == UserPermission.Denied) ? 0 : lowest ? group.Min(e => e.Level) : group.Max(e => e.Level);
        return result;
    }

    public int Of(PermissionSubject subject, PermissionOperation operation, Guid subId = default) =>
        HasAll ? UserPermission.MaxLevel : _levels.GetValueOrDefault(((int)subject, subId, (int)operation));

    /// <summary>أعلى سرية يصل إليها، لتُقارن بسرية السجل مباشرة ولو داخل استعلام: ‏record.Security &lt;= limit. من درجته 0 لا يصل إلى شيء.</summary>
    public int LimitOf(PermissionSubject subject, PermissionOperation operation, Guid subId = default) =>
        HasAll ? int.MaxValue : Of(subject, operation, subId) is > 0 and var level ? level : int.MinValue;

    /// <summary>درجته في فواتير نمط. المصدر: fnGetUserBillSec.</summary>
    public int Of(BillType type, PermissionOperation operation) => type.PermissionSubject switch
    {
        // فواتير بطاقة التكليف تتبع استعراض البطاقة في كل عملية
        PermissionSubject.MaterialCostCard => Of(PermissionSubject.MaterialCostCard, PermissionOperation.Browse),
        PermissionSubject.Manufacturing => Of(PermissionSubject.Manufacturing, operation),
        var subject => Of(subject, operation, type.Id)
    };

    /// <summary>
    /// أعلى سرية يصل إليها في مستندات نمط. فاتورتا المناقلة مستند واحد، فتتبعان معاً نمط الإخراج، ومنه ما يأتي من الأدوار.
    /// </summary>
    public int LimitOf(BillType type, PermissionOperation operation) => HasAll
        ? int.MaxValue
        : (_outOf.TryGetValue(type.Id, out var outId) ? Of(PermissionSubject.Bill, operation, outId) : Of(type, operation)) is > 0 and var level ? level : int.MinValue;
}
