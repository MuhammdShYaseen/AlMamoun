using AlMamoun.Contracts.DTOs.Branches;
using AlMamoun.Domain.Branches;
using AlMamoun.Domain.Security;

namespace AlMamoun.Application.Branches;

/// <summary>الفروع. المصدر: trg_br000_general و trg_br000_delete و prcBranch_Tree و prcBranch_Fix.</summary>
public sealed class BranchService(
    IRepository<Branch> branches,
    BranchCards cards,
    BranchAccess access,
    IBranchLinks links,
    IUsageChecker usage,
    IUnitOfWork unitOfWork) : IBranchService
{
    public async Task<IReadOnlyList<BranchResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var all = await branches.Query().AsNoTracking().OrderBy(b => b.Code).ThenBy(b => b.Number).ToListAsync(ct);
        return all.ConvertAll(b => new BranchResponse(b.Id, b.Number, b.Code, b.Name, b.LatinName, b.ParentId, b.IsMainIn(all)));
    }

    public async Task<BranchDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var b = await branches.GetRequiredAsync(id, ct);
        return new BranchDetails(b.Id, b.Number, b.Code, b.Name, b.LatinName, b.ParentId, await HasChildrenAsync(id, ct),
            b.Phone1, b.Phone2, b.Address, b.Notes, b.Prefix, b.Security);
    }

    public Task<Guid> CreateAsync(BranchRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await branches.EnsureCodeIsFreeAsync(request.Code, Guid.Empty, ct);
            var used = await branches.Query().Select(b => b.Number).ToListAsync(ct);
            var branch = new Branch(request.Code ?? "", request.Name ?? "");
            branch.TakeFreeNumber(used);
            branch.Update(security: 1);
            Apply(branch, request);
            if (request.ParentId is { } parentId)
                await MoveAsync(branch, parentId, ct);
            await branches.AddAsync(branch, ct);
            await unitOfWork.SaveChangesAsync(ct);
            // الفروع تبدأ العمل مع الفرع الثاني، فلا يبقى شيء بلا فرع. المصدر: prcBranch_Optimize
            if (used.Count == 1)
                await FillMissingAsync(ct);
            return branch.Id;
        }, ct);

    public Task UpdateAsync(Guid id, BranchRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await branches.EnsureCodeIsFreeAsync(request.Code, id, ct);
            Apply(await branches.GetRequiredAsync(id, ct), request);
            return true;
        }, ct);

    public Task MoveAsync(Guid id, Guid newParentId, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await MoveAsync(await branches.GetRequiredAsync(id, ct), newParentId, ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var branch = await branches.GetRequiredAsync(id, ct);
            branch.EnsureCanDelete(await HasChildrenAsync(id, ct), await IsUsedAsync(id, ct));

            var freed = branch.Mask;
            if (branch.ParentId != Guid.Empty && !await HasChildrenAsync(branch.ParentId, ct, except: id)
                && await branches.GetByIdAsync(branch.ParentId, ct) is { } parent)
            {
                freed = parent.Mask;
                parent.TakeNumberOf(branch);
            }
            branches.Remove(branch);
            // البطاقات بعد حذف الفرع من القاعدة، حتى لا يصبح هو الفرع الافتراضي لها
            await unitOfWork.SaveChangesAsync(ct);
            // رقم الفرع المحذوف يأخذه فرع جديد لاحقاً، فلا يجوز أن تبقى البطاقات مربوطة به
            if (freed != 0)
                await links.UnlinkCardsAsync(freed, ct);
            return true;
        }, ct);

    // ── البطاقات ─────────────────────────────────────────────────────────────

    public async Task<PagedResult<BranchCardResponse>> GetCardsAsync(
        Guid id, BranchCardKind kind, bool? linked = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
    {
        var mask = (await branches.GetRequiredAsync(id, ct)).Mask;
        var query = cards.Query(kind);
        if (linked is { } wanted)
            query = query.Where(c => ((c.BranchMask & mask) != 0) == wanted);
        var rows = await query.ToPagedAsync(page, pageSize, ct);
        return new PagedResult<BranchCardResponse>(
            [.. rows.Items.Select(c => new BranchCardResponse(c.Id, c.ParentId, c.Code, LocalName.Of(c.Name, c.LatinName), (c.BranchMask & mask) != 0))],
            rows.TotalCount, rows.Page, rows.PageSize);
    }

    public Task UpdateCardsAsync(Guid id, BranchCardsRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await access.EnsureUsableAsync(id, ct);
            var mask = (await branches.GetRequiredAsync(id, ct)).Mask;
            var loaded = await cards.LoadAsync(request.Kind, request.Added.Concat(request.Removed), ct);
            foreach (var cardId in request.Removed)
                SetMask(loaded[cardId], loaded[cardId].BranchMask & ~mask);
            foreach (var cardId in request.Added)
                loaded[cardId].SetBranches(loaded[cardId].BranchMask | mask);
            return true;
        }, ct);

    public async Task<IReadOnlyList<Guid>> GetCardBranchesAsync(BranchCardKind kind, Guid cardId, CancellationToken ct = default)
    {
        var card = (await cards.LoadAsync(kind, [cardId], ct))[cardId];
        var all = await branches.Query().AsNoTracking().OrderBy(b => b.Number).ToListAsync(ct);
        return [.. all.Where(b => (card.BranchMask & b.Mask) != 0).Select(b => b.Id)];
    }

    public Task SetCardBranchesAsync(BranchCardKind kind, Guid cardId, IReadOnlyList<Guid> branchIds, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            foreach (var branchId in branchIds)
                await access.EnsureUsableAsync(branchId, ct);
            var wanted = await branches.LoadRequiredAsync(branchIds, ct);
            SetMask((await cards.LoadAsync(kind, [cardId], ct))[cardId], wanted.Values.Aggregate(0L, (mask, b) => mask | b.Mask));
            return true;
        }, ct);

    public Task<int> RepairAsync(CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(() => FillMissingAsync(ct), ct);

    // ── أدوات ────────────────────────────────────────────────────────────────

    /// <summary>بطاقة بلا فرع لا يراها أحد عندما تعمل الفروع.</summary>
    private static void SetMask(IBranchCard card, long mask)
    {
        if (mask == 0 && card.BranchMask != 0)
            throw new DomainException("BranchRequired", Messages.CardNeedsBranch, card);
        card.SetBranches(mask);
    }

    private async Task<int> FillMissingAsync(CancellationToken ct)
    {
        var all = await branches.Query().AsNoTracking().ToListAsync(ct);
        return Branch.DefaultOf(all) is { } branch
            ? await links.FillMissingAsync(branch.Id, branch.Mask, [.. all.Select(b => b.Id)], ct)
            : 0;
    }

    private async Task MoveAsync(Branch branch, Guid newParentId, CancellationToken ct)
    {
        branch.MoveTo(newParentId, await branches.LoadParentsAsync(b => new CardParent(b.Id, b.ParentId), ct));
        if (newParentId == Guid.Empty || await HasChildrenAsync(newParentId, ct))
            return;
        var parent = await branches.GetRequiredAsync(newParentId, ct);
        parent.EnsureCanBecomeMain(await IsUsedAsync(newParentId, ct) || await links.HasCardsAsync(parent.Mask, ct));
    }

    private Task<bool> HasChildrenAsync(Guid id, CancellationToken ct, Guid except = default) =>
        branches.Query().AnyAsync(b => b.ParentId == id && b.Id != except, ct);

    /// <summary>سجل المستخدمين يذكر الفرع، ولا يمنع حذفه.</summary>
    private Task<bool> IsUsedAsync(Guid id, CancellationToken ct) => usage.IsUsedAsync<Branch>(id, ct, typeof(UserLog));

    private static void Apply(Branch branch, BranchRequest r) =>
        branch.Update(code: r.Code, name: r.Name, latinName: r.LatinName, security: r.Security, phone1: r.Phone1, phone2: r.Phone2,
            address: r.Address, notes: r.Notes, prefix: r.Prefix);
}
