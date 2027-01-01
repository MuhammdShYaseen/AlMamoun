using System.Linq.Expressions;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Accounting.Payments;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Cheques;
using AlMamoun.Domain.Security;

namespace AlMamoun.Application.Security;

/// <summary>
/// صلاحيات المستخدم الحالي على المستندات، لكل نمط على حدة: يصل إلى المستند إذا كانت سريته لا تزيد على درجته في نمطه.
/// المصدر: fnGetUserBillsSec2 و fnGetUserEntriesSec و fnGetUserNotesSec و prcCheckSecurity.
/// </summary>
public sealed class DocumentAccess(
    UserAccess access,
    IRepository<Bill> bills,
    IRepository<BillType> billTypes,
    IRepository<JournalEntryType> voucherTypes,
    IRepository<ChequeType> chequeTypes,
    IRepository<ReportCheck> checks)
{
    // ── الفواتير والطلبيات ───────────────────────────────────────────────────

    /// <summary>للمرحّل وغير المرحّل صلاحيتان في الاستعراض والتعديل والحذف.</summary>
    internal static PermissionOperation BrowseOf(Bill bill) => bill.IsPosted ? PermissionOperation.BrowsePosted : PermissionOperation.Browse;
    internal static PermissionOperation ModifyOf(Bill bill) => bill.IsPosted ? PermissionOperation.Modify : PermissionOperation.ModifyUnposted;
    internal static PermissionOperation DeleteOf(Bill bill) => bill.IsPosted ? PermissionOperation.Delete : PermissionOperation.DeleteUnposted;

    internal async Task<bool> CanAsync(BillType type, PermissionOperation operation, Bill bill, CancellationToken ct)
    {
        var levels = await access.LoadAsync(ct);
        return bill.Security <= levels.LimitOf(type, operation) && levels.Branches?.CanWrite(bill.BranchId) != false;
    }

    /// <param name="newSecurity">السرية المطلوبة: لا يرفعها فوق درجته.</param>
    internal async Task EnsureAsync(BillType type, PermissionOperation operation, Bill bill, CancellationToken ct, int newSecurity = 0)
    {
        await EnsureAsync(type, operation, Math.Max(bill.Security, newSecurity), ct);
        await EnsureBranchAsync(bill.BranchId, operation, ct);
    }

    internal async Task<bool> CanAsync(BillType type, PermissionOperation operation, int security, CancellationToken ct) =>
        security <= (await access.LoadAsync(ct)).LimitOf(type, operation);

    internal async Task EnsureAsync(BillType type, PermissionOperation operation, int security, CancellationToken ct)
    {
        if (!await CanAsync(type, operation, security, ct))
            throw CardAccess.Denied(type.PermissionSubject, operation, LocalName.Of(type.Name, type.LatinName));
    }

    internal async Task<IQueryable<Bill>> VisibleAsync(IQueryable<Bill> query, CancellationToken ct)
    {
        var levels = await access.LoadAsync(ct);
        if (levels.HasAll)
            return query;
        var types = await billTypes.Query().AsNoTracking().ToListAsync(ct);
        return InBranches(query, levels).Where(Predicates.Or(
            Predicates.And(b => b.IsPosted, Within<Bill>(b => b.BillTypeId, b => b.Security, types.ToDictionary(t => t.Id, t => levels.LimitOf(t, PermissionOperation.BrowsePosted)))),
            Predicates.And(b => !b.IsPosted, Within<Bill>(b => b.BillTypeId, b => b.Security, types.ToDictionary(t => t.Id, t => levels.LimitOf(t, PermissionOperation.Browse))))));
    }

    /// <summary>درجاته في كل أنماط الفواتير، لما يُفحص سطراً سطراً بعد التحميل.</summary>
    internal async Task<BillLimits> BillLimitsAsync(CancellationToken ct)
    {
        var levels = await access.LoadAsync(ct);
        return levels.HasAll ? BillLimits.All : new BillLimits((await billTypes.Query().AsNoTracking().ToListAsync(ct)).ToDictionary(t => t.Id, t => (
            levels.LimitOf(t, PermissionOperation.BrowsePosted), levels.LimitOf(t, PermissionOperation.Browse), levels.LimitOf(t, PermissionOperation.ReadPrice))), levels.Branches);
    }

    /// <summary>الفواتير التي لا يرى أسعارها، فتظهر مبالغها صفراً. المصدر: prcCheckSecurity_readPriceSec.</summary>
    internal async Task<HashSet<Guid>> WithoutPricesAsync(IEnumerable<Guid> billIds, CancellationToken ct)
    {
        var limits = await BillLimitsAsync(ct);
        if (limits.HasAll)
            return [];
        var ids = billIds.Distinct().ToList();
        return [.. (await bills.Query().IgnoreAutoIncludes().Where(b => ids.Contains(b.Id)).Select(b => new { b.Id, b.BillTypeId, b.Security }).ToListAsync(ct))
            .Where(b => !limits.SeesPrices(b.BillTypeId, b.Security)).Select(b => b.Id)];
    }

    // ── الفروع ───────────────────────────────────────────────────────────────

    /// <summary>مستندات الفروع التي يقرؤها المستخدم. المصدر: prcBranch_Optimize.</summary>
    internal async Task<IQueryable<T>> InBranchesAsync<T>(IQueryable<T> query, CancellationToken ct) where T : class, IBranchDocument =>
        InBranches(query, await access.LoadAsync(ct));

    private static IQueryable<T> InBranches<T>(IQueryable<T> query, PermissionLevels levels) where T : class, IBranchDocument
    {
        if (levels.Branches is not { } reach)
            return query;
        var readable = reach.Readable;
        return query.Where(d => d.BranchId == Guid.Empty || readable.Contains(d.BranchId));
    }

    /// <summary>الاستعراض يلزمه قراءة الفرع، وكل ما عداه يلزمه الكتابة فيه.</summary>
    internal async Task EnsureBranchAsync(Guid branchId, PermissionOperation operation, CancellationToken ct)
    {
        if ((await access.LoadAsync(ct)).Branches is not { } reach)
            return;
        if (operation is PermissionOperation.Browse or PermissionOperation.BrowsePosted or PermissionOperation.ReadPrice)
            reach.EnsureCanRead(branchId);
        else
            reach.EnsureCanWrite(branchId);
    }

    // ── السندات والأوراق المالية ─────────────────────────────────────────────

    internal async Task EnsureAsync(JournalEntryType type, PermissionOperation operation, PaymentVoucher voucher, CancellationToken ct, int newSecurity = 0)
    {
        await EnsureAsync(type, operation, Math.Max(voucher.Security, newSecurity), ct);
        await EnsureBranchAsync(voucher.BranchId, operation, ct);
    }

    internal async Task EnsureAsync(ChequeType type, PermissionOperation operation, Cheque cheque, CancellationToken ct, int newSecurity = 0)
    {
        await EnsureAsync(type, operation, Math.Max(cheque.Security, newSecurity), ct);
        await EnsureBranchAsync(cheque.BranchId, operation, ct);
    }

    internal Task EnsureAsync(JournalEntryType type, PermissionOperation operation, int security, CancellationToken ct) =>
        EnsureAsync(PermissionSubject.Voucher, operation, security, ct, type.Id, LocalName.Of(type.Name, type.LatinName));

    internal Task EnsureAsync(ChequeType type, PermissionOperation operation, int security, CancellationToken ct) =>
        EnsureAsync(PermissionSubject.Cheque, operation, security, ct, type.Id, LocalName.Of(type.Name, type.LatinName));

    internal async Task EnsureAsync(
        PermissionSubject subject, PermissionOperation operation, int security, CancellationToken ct, Guid typeId = default, string typeName = "")
    {
        if (security > await LimitAsync(subject, operation, ct, typeId))
            throw CardAccess.Denied(subject, operation, typeName);
    }

    internal async Task<int> LimitAsync(PermissionSubject subject, PermissionOperation operation, CancellationToken ct, Guid typeId = default) =>
        (await access.LoadAsync(ct)).LimitOf(subject, operation, typeId);

    internal async Task<IQueryable<PaymentVoucher>> VisibleAsync(IQueryable<PaymentVoucher> query, CancellationToken ct) =>
        await access.LoadAsync(ct) is { HasAll: false } levels
            ? InBranches(query, levels).Where(Within<PaymentVoucher>(v => v.TypeId, v => v.Security, await LimitsAsync(voucherTypes, PermissionSubject.Voucher, levels, ct)))
            : query;

    internal async Task<IQueryable<Cheque>> VisibleAsync(IQueryable<Cheque> query, CancellationToken ct) =>
        await access.LoadAsync(ct) is { HasAll: false } levels
            ? InBranches(query, levels).Where(Within<Cheque>(c => c.ChequeTypeId, c => c.Security, await LimitsAsync(chequeTypes, PermissionSubject.Cheque, levels, ct)))
            : query;

    private static async Task<Dictionary<Guid, int>> LimitsAsync<TType>(
        IRepository<TType> types, PermissionSubject subject, PermissionLevels levels, CancellationToken ct) where TType : AggregateRoot =>
        (await types.Query().Select(t => t.Id).ToListAsync(ct)).ToDictionary(id => id, id => levels.LimitOf(subject, PermissionOperation.Browse, id));

    // ── القيود ───────────────────────────────────────────────────────────────

    /// <summary>القيد المولّد من مستند يتبع صلاحيات نمط المستند، وغيره يتبع صلاحية سندات القيد. المصدر: prcGetEntriesTypesList مع prcGetBillsTypesList.</summary>
    internal async Task<IQueryable<JournalEntry>> VisibleAsync(IQueryable<JournalEntry> query, CancellationToken ct)
    {
        var levels = await access.LoadAsync(ct);
        if (levels.HasAll)
            return query;
        var limits = await LimitsAsync(voucherTypes, PermissionSubject.Voucher, levels, ct);
        foreach (var (id, limit) in await LimitsAsync(chequeTypes, PermissionSubject.Cheque, levels, ct))
            limits.TryAdd(id, limit);
        foreach (var type in await billTypes.Query().AsNoTracking().ToListAsync(ct))
            limits.TryAdd(type.Id, levels.LimitOf(type, PermissionOperation.BrowsePosted));
        var known = limits.Keys.ToList();
        var own = levels.LimitOf(PermissionSubject.JournalEntry, PermissionOperation.Browse);
        return InBranches(query, levels).Where(Predicates.Or(
            Within<JournalEntry>(e => e.JournalEntryTypeId, e => e.Security, limits), e => !known.Contains(e.JournalEntryTypeId) && e.Security <= own));
    }

    /// <param name="operation">استعراض أو تعديل أو ترحيل.</param>
    internal async Task EnsureAsync(JournalEntry entry, PermissionOperation operation, CancellationToken ct)
    {
        if ((await access.LoadAsync(ct)).HasAll)
            return;
        await EnsureBranchAsync(entry.BranchId, operation, ct);
        var typeId = entry.JournalEntryTypeId;
        if (typeId != Guid.Empty && await voucherTypes.GetByIdAsync(typeId, ct) is { } voucherType)
            await EnsureAsync(voucherType, operation, entry.Security, ct);
        else if (typeId != Guid.Empty && await billTypes.GetByIdAsync(typeId, ct) is { } billType)
            await EnsureAsync(billType, operation switch
            {
                PermissionOperation.Browse => PermissionOperation.BrowsePosted,
                PermissionOperation.Post => PermissionOperation.PostEntry,
                _ => operation
            }, entry.Security, ct);
        else if (typeId != Guid.Empty && await chequeTypes.GetByIdAsync(typeId, ct) is { } chequeType)
            // لا ترحيل في صلاحيات الأوراق المالية
            await EnsureAsync(chequeType, operation == PermissionOperation.Post ? PermissionOperation.Modify : operation, entry.Security, ct);
        else
            await EnsureAsync(PermissionSubject.JournalEntry, operation, entry.Security, ct);
    }

    /// <summary>ما عليه علامة مراجعة لا يُعدّل ولا يُحذف إلا بصلاحيته. المصدر: trg_en000_delete.</summary>
    internal async Task EnsureNotReviewedAsync(JournalEntry entry, CancellationToken ct)
    {
        if (await IsAllowedAsync(PermissionSubject.ChangeReviewed, ct))
            return;
        var lineIds = entry.Lines.Select(l => l.Id).ToList();
        if (await checks.Query().AnyAsync(c => lineIds.Contains(c.ObjectId), ct))
            throw new DomainException("MamE0066", Messages.EntryLinesReviewed);
    }

    /// <summary>المصدر: trg_ch000_useFlag.</summary>
    internal async Task EnsureNotReviewedAsync(Cheque cheque, CancellationToken ct)
    {
        var id = cheque.Id;
        if (!await IsAllowedAsync(PermissionSubject.ChangeReviewed, ct) && await checks.Query().AnyAsync(c => c.ObjectId == id, ct))
            throw new DomainException("MamE0166", Messages.ChequeReviewed);
    }

    /// <summary>صلاحية مفردة: مسموحة أو ممنوعة. المصدر: fnCurrentUser_CanDo.</summary>
    internal async Task<bool> IsAllowedAsync(PermissionSubject subject, CancellationToken ct) => await LimitAsync(subject, PermissionOperation.Enter, ct) > 0;

    // ── أدوات ────────────────────────────────────────────────────────────────

    /// <summary>شرط السرية على النمط، بشكل يترجمه EF: لكل درجة سرية قائمة الأنماط التي تصل درجة المستخدم فيها إليها.</summary>
    private static Expression<Func<T, bool>> Within<T>(
        Expression<Func<T, Guid>> typeOf, Expression<Func<T, int>> securityOf, IReadOnlyDictionary<Guid, int> limits)
    {
        List<Guid> Reaching(int security) => [.. limits.Where(l => l.Value >= security).Select(l => l.Key)];
        var (first, second, third) = (Reaching(1), Reaching(2), Reaching(3));
        return Predicates.Or(
            Predicates.And(securityOf.Then(s => s <= 1), typeOf.Then(id => first.Contains(id))), Predicates.Or(
            Predicates.And(securityOf.Then(s => s == 2), typeOf.Then(id => second.Contains(id))),
            Predicates.And(securityOf.Then(s => s >= 3), typeOf.Then(id => third.Contains(id)))));
    }
}

/// <summary>أعلى سرية يصل إليها المستخدم في كل نمط فواتير.</summary>
/// <param name="limits">null لمن له كل الصلاحيات.</param>
/// <param name="branches">null لمن يصل إلى كل الفروع.</param>
internal sealed class BillLimits(IReadOnlyDictionary<Guid, (int Posted, int Unposted, int Prices)>? limits, BranchReach? branches = null)
{
    public static BillLimits All { get; } = new(null);

    public bool HasAll => limits is null;

    public bool SeesBranch(Guid branchId) => branches?.CanRead(branchId) != false;

    public bool CanBrowse(Guid typeId, bool isPosted, int security, Guid branchId) =>
        limits is null || (SeesBranch(branchId) && limits.TryGetValue(typeId, out var limit) && security <= (isPosted ? limit.Posted : limit.Unposted));

    public bool SeesPrices(Guid typeId, int security) => limits is null || (limits.TryGetValue(typeId, out var limit) && security <= limit.Prices);
}
