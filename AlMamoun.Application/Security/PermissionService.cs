using AlMamoun.Contracts.DTOs.Security;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Branches;
using AlMamoun.Domain.Cheques;
using AlMamoun.Domain.Security;
using static AlMamoun.Kernel.Enums.PermissionOperation;

namespace AlMamoun.Application.Security;

/// <summary>
/// عرض الصلاحيات وتعيينها في ui000، بأرقام القاعدة الأصلية. المصدر: prcUserItem_Add و prcGetBillsTypesList و prcGetEntriesTypesList
/// و prcGetNotesTypesList. الأسطر التي أرقامها غير معروفة هنا (شاشات البرنامج القديم) لا تُعرض ولا تُحذف.
/// </summary>
public sealed class PermissionService(
    IRepository<User> users,
    IRepository<UserPermission> permissions,
    IRepository<BillType> billTypes,
    IRepository<JournalEntryType> voucherTypes,
    IRepository<ChequeType> chequeTypes,
    IRepository<Branch> branches,
    UserCards cards,
    UserAccess access,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IPermissionService, IScreenAccess
{
    private const int Yes = 1;
    private const int BranchWrite = 2;

    private static readonly PermissionOperation[] Card = [Enter, Browse, Modify, PermissionOperation.Delete];
    private static readonly PermissionOperation[] Entry = [.. Card, Post];
    private static readonly PermissionOperation[] BillOperations =
        [Enter, Browse, BrowsePosted, ModifyUnposted, Modify, DeleteUnposted, PermissionOperation.Delete, Post, GenerateEntry, PostEntry, ChangePrice, ReadPrice];

    /// <summary>صلاحية تُعيَّن، وعملياتها.</summary>
    private sealed record Item(PermissionSubject Subject, Guid SubId, string SubName, PermissionOperation[] Operations, int MaxLevel = UserPermission.MaxLevel);

    public async Task EnsureScreenAsync(PermissionSubject screen, PermissionOperation operation, CancellationToken ct = default)
    {
        if (Screens.All[screen].Contains(operation) && (await access.LoadAsync(ct)).Of(screen, operation) < Yes)
            throw CardAccess.Denied(screen, operation);
    }

    public async Task<MyPermissions> GetMineAsync(CancellationToken ct = default)
    {
        if (currentUser.UserId == Guid.Empty)
            throw new DomainException("LoginRequired", Messages.LoginRequired);
        var levels = await access.LoadAsync(ct);
        return new MyPermissions(levels.HasAll, levels.HasAll ? [] : [.. (await LoadItemsAsync(ct))
            .SelectMany(i => i.Operations, (i, o) => new PermissionItem { Subject = i.Subject, SubId = i.SubId, Operation = o, Level = levels.Of(i.Subject, o, i.SubId) })
            .Where(i => i.Level > 0)]);
    }

    public async Task<UserPermissions> GetAsync(Guid id, CancellationToken ct = default)
    {
        var tree = await cards.LoadAsync(ct);
        var card = tree.Find(id) ?? throw RepositoryExtensions.NotFound<User>();
        var own = (await OwnAsync(id).AsNoTracking().ToListAsync(ct)).GroupBy(KeyOf).ToDictionary(g => g.Key, g => g.First().Permission);
        var levels = await access.LoadAsync(id, tree, ct);
        return new UserPermissions(id, card.Name, tree.IsAdmin(id), [.. (await LoadItemsAsync(ct)).Select(i =>
            new PermissionRow(i.Subject, i.Subject.ToText(), i.SubId, i.SubName, [.. i.Operations.Select(o => new PermissionCell(o, PermissionNames.Of(i.Subject, o),
                own.TryGetValue((i.Subject, i.SubId, o), out var level) ? level : null, levels.Of(i.Subject, o, i.SubId), i.MaxLevel))]))]);
    }

    public Task SetAsync(Guid id, IReadOnlyList<PermissionItem> items, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var user = await users.GetRequiredAsync(id, ct);
            var known = (await LoadItemsAsync(ct)).ToDictionary(i => (i.Subject, i.SubId));
            var own = (await OwnAsync(id).ToListAsync(ct)).ToLookup(KeyOf);
            // آخر درجة أُرسلت هي المعتمدة إذا تكررت الصلاحية
            foreach (var item in items.GroupBy(i => (i.Subject, i.SubId, i.Operation)).Select(g => g.Last()))
            {
                var name = item.Subject.ToText();
                if (!known.TryGetValue((item.Subject, item.SubId), out var target) || !target.Operations.Contains(item.Operation))
                    throw new DomainException("PermissionUnknown", Messages.PermissionUnknown, name, item.Operation.ToText());
                if (item.Level < UserPermission.Denied || item.Level > target.MaxLevel)
                    throw new DomainException("PermissionLevel", Messages.PermissionLevelInvalid, name, PermissionNames.Of(item.Subject, item.Operation), target.MaxLevel);

                var rows = own[(item.Subject, item.SubId, item.Operation)].ToList();
                var row = rows.FirstOrDefault();
                if (row is null)
                    await permissions.AddAsync(row = new UserPermission(id, item.Subject, item.SubId, item.Operation), ct);
                row.Update(permission: item.Level);
                permissions.RemoveRange(rows.Skip(1));
            }
            await cards.MarkChangedAsync(user, await cards.LoadAsync(ct), ct);
            return true;
        }, ct);

    private IQueryable<UserPermission> OwnAsync(Guid id) => permissions.Query().Where(p => p.UserId == id && (p.System == UserPermission.MainSystem || p.System == UserPermission.OwnSystem));

    private static (PermissionSubject, Guid, PermissionOperation) KeyOf(UserPermission p) =>
        // أرقام القطاعات الأخرى أكبر من int، ولا تقابل شيئاً هنا
        (p.ReportId <= int.MaxValue ? (PermissionSubject)(int)p.ReportId : default, p.SubId, (PermissionOperation)p.PermType);

    /// <summary>كل ما يمكن تعيينه في هذا الملف: البطاقات، ثم المستندات بأنماطها، ثم الأرصدة والأسعار، ثم الصلاحيات المفردة والفروع، ثم الشاشات الخاصة بالمأمون.</summary>
    private async Task<List<Item>> LoadItemsAsync(CancellationToken ct)
    {
        var bills = await billTypes.Query().AsNoTracking().OrderBy(t => t.Group).ThenBy(t => t.SortNumber).ToListAsync(ct);
        var vouchers = await voucherTypes.Query().OrderBy(t => t.SortNumber).Select(t => new { t.Id, t.Name, t.LatinName }).ToListAsync(ct);
        var cheques = await chequeTypes.Query().OrderBy(t => t.SortNumber).Select(t => new { t.Id, t.Name, t.LatinName }).ToListAsync(ct);
        var allBranches = await branches.Query().OrderBy(b => b.Number).Select(b => new { b.Id, b.Name, b.LatinName }).ToListAsync(ct);
        return
        [
            .. new[]
            {
                PermissionSubject.Account, PermissionSubject.Customer, PermissionSubject.CostCenter, PermissionSubject.Material,
                PermissionSubject.MaterialGroup, PermissionSubject.Store, PermissionSubject.MaterialCostCard
            }.Select(s => new Item(s, Guid.Empty, "", Card)),
            // نمط إدخال المناقلة يتبع نمط إخراجها، فلا يُعيَّن وحده
            .. bills.Where(t => t.Group != BillTypeGroup.TransferInput && t.PermissionSubject is PermissionSubject.Bill or PermissionSubject.AssemblyBill)
                .Select(t => new Item(t.PermissionSubject, t.Id, LocalName.Of(t.Name, t.LatinName), BillOperations)),
            new Item(PermissionSubject.JournalEntry, Guid.Empty, "", Entry),
            .. vouchers.Select(t => new Item(PermissionSubject.Voucher, t.Id, LocalName.Of(t.Name, t.LatinName), Entry)),
            .. cheques.Select(t => new Item(PermissionSubject.Cheque, t.Id, LocalName.Of(t.Name, t.LatinName), Card)),
            .. new[] { PermissionSubject.AccountBalance, PermissionSubject.MaterialBalance, PermissionSubject.MaterialLastPrice, PermissionSubject.AveragePrice }
                .Select(s => new Item(s, Guid.Empty, "", [Enter])),
            .. new[]
            {
                PermissionSubject.ChangeReconciled, PermissionSubject.ChangeReviewed, PermissionSubject.ModifyApprovedOrder, PermissionSubject.DeleteApprovedOrder
            }.Select(s => new Item(s, Guid.Empty, "", [Enter], Yes)),
            .. allBranches.Select(b => new Item(PermissionSubject.Branch, b.Id, LocalName.Of(b.Name, b.LatinName), [Enter], BranchWrite)),
            .. Screens.All.Select(s => new Item(s.Key, Guid.Empty, "", s.Value, Yes))
        ];
    }
}
