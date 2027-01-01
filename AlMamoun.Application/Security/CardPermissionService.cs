using AlMamoun.Application.Branches;
using AlMamoun.Contracts.DTOs.Security;
using AlMamoun.Domain.Security;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Security;

/// <summary>
/// من يصل إلى كل بطاقة بعينها، في isx000. الصلاحية للمستخدم نفسه، ولا تأتي من أدواره.
/// المصدر: prcExtSec_Tree و prcItemSecurityExtended_InstallTable.
/// </summary>
public sealed class CardPermissionService(
    IRepository<CardPermission> permissions,
    IRepository<User> users,
    IRepository<Option> options,
    BranchCards cards,
    IUnitOfWork unitOfWork) : ICardPermissionService
{
    private static readonly BranchCardKind[] Kinds =
        [BranchCardKind.Account, BranchCardKind.CostCenter, BranchCardKind.MaterialGroup, BranchCardKind.Material, BranchCardKind.Store];

    public async Task<PagedResult<CardPermissionResponse>> GetAsync(
        Guid userId, BranchCardKind kind, bool? allowed = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
    {
        EnsureKind(kind);
        var number = await NumberOfAsync(userId, ct);
        var query =
            from c in cards.Query(kind)
            join p in permissions.Query() on c.Id equals p.ObjectId into rows
            from p in rows.DefaultIfEmpty()
            select new { Card = c, Mask1 = (long?)p.Mask1 ?? 0, Mask2 = (long?)p.Mask2 ?? 0, Mask3 = (long?)p.Mask3 ?? 0, Mask4 = (long?)p.Mask4 ?? 0 };
        var (mask, bit) = CardPermission.PlaceOf(number);
        var found = query.Select(r => new { r.Card.Id, r.Card.ParentId, r.Card.Code, r.Card.Name, r.Card.LatinName,
            IsAllowed = ((mask == 1 ? r.Mask1 : mask == 2 ? r.Mask2 : mask == 3 ? r.Mask3 : r.Mask4) & bit) != 0 });
        if (allowed is { } wanted)
            found = found.Where(r => r.IsAllowed == wanted);
        var paged = await found.OrderBy(r => r.Code).ThenBy(r => r.Id).ToPagedAsync(page, pageSize, ct);
        return new PagedResult<CardPermissionResponse>(
            [.. paged.Items.Select(r => new CardPermissionResponse(r.Id, r.ParentId, r.Code, LocalName.Of(r.Name, r.LatinName), r.IsAllowed))],
            paged.TotalCount, paged.Page, paged.PageSize);
    }

    public Task SetAsync(Guid userId, CardPermissionsRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            EnsureKind(request.Kind);
            if (!await options.IsOnAsync(OptionNames.CardPermissionsAreEnabled, ct))
                throw new DomainException("CardPermissionsOff", Messages.CardPermissionsOff);
            var number = await NumberOfAsync(userId, ct);
            var sent = request.Hidden.Concat(request.Allowed).ToHashSet();
            await cards.LoadAsync(request.Kind, sent, ct);

            var changes = new Dictionary<Guid, bool>();
            if (request.WithChildren)
            {
                var below = await ChildrenAsync(request.Kind, ct);
                foreach (var id in request.Allowed)
                    Include(id, true, below);
                foreach (var id in request.Hidden)
                    Include(id, false, below);
            }
            foreach (var id in sent)
                changes[id] = !request.Hidden.Contains(id);

            var ids = changes.Keys.ToList();
            var rows = await permissions.Query().Where(p => ids.Contains(p.ObjectId)).ToDictionaryAsync(p => p.ObjectId, ct);
            foreach (var (id, isAllowed) in changes)
            {
                if (!rows.TryGetValue(id, out var row))
                    await permissions.AddAsync(row = new CardPermission(id), ct);
                row.Set(number, isAllowed);
            }
            return true;

            void Include(Guid id, bool isAllowed, ILookup<Guid, Guid> below)
            {
                var (next, seen) = (new Stack<Guid>([id]), new HashSet<Guid> { id });
                while (next.TryPop(out var current))
                    foreach (var child in below[current].Where(seen.Add))
                    {
                        changes[child] = isAllowed;
                        next.Push(child);
                    }
            }
        }, ct);

    /// <summary>عند التفعيل: سطر لكل بطاقة ليس لها سطر، والمدراء يصلون إلى كل البطاقات.</summary>
    internal async Task InstallAsync(CancellationToken ct)
    {
        var rows = (await permissions.Query().ToListAsync(ct)).ToDictionary(p => p.ObjectId);
        foreach (var kind in Kinds)
            foreach (var id in await cards.Query(kind).Select(c => c.Id).ToListAsync(ct))
                if (!rows.ContainsKey(id))
                    await permissions.AddAsync(rows[id] = new CardPermission(id), ct);
        foreach (var number in await users.Query().Where(u => u.Admin && u.Type == User.UserType).Select(u => u.Number).ToListAsync(ct))
            foreach (var row in rows.Values)
                row.Set(number, true);
    }

    /// <summary>ما تحت كل بطاقة مباشرة. المجموعة تحتها مجموعات ومواد.</summary>
    private async Task<ILookup<Guid, Guid>> ChildrenAsync(BranchCardKind kind, CancellationToken ct)
    {
        var links = await cards.Query(kind).Select(c => new CardParent(c.Id, c.ParentId)).ToListAsync(ct);
        if (kind == BranchCardKind.MaterialGroup)
            links.AddRange(await cards.Query(BranchCardKind.Material).Select(c => new CardParent(c.Id, c.ParentId)).ToListAsync(ct));
        return links.ToLookup(l => l.ParentId, l => l.Id);
    }

    private static void EnsureKind(BranchCardKind kind)
    {
        if (!Kinds.Contains(kind))
            throw new DomainException("CardPermissionsKind", Messages.CardPermissionsKind);
    }

    private async Task<int> NumberOfAsync(Guid userId, CancellationToken ct)
    {
        var user = await users.GetRequiredAsync(userId, ct);
        return user.Type == User.UserType && user.Number is >= 1 and <= CardPermission.MaxUserNumber
            ? user.Number
            : throw new DomainException("CardPermissionsUser", Messages.CardPermissionsUser, user.LoginName, CardPermission.MaxUserNumber);
    }
}
