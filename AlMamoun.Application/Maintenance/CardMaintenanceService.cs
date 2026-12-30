using AlMamoun.Application.Files;
using AlMamoun.Contracts.DTOs.Maintenance;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Maintenance;

/// <summary>ترميز البطاقات وحذف غير المستعمل. المصدر: PrcReorderAccountsCodes و PrcReorderMatsCodes و prcDelZeroCards.</summary>
public sealed class CardMaintenanceService(
    IRepository<Account> accounts,
    IRepository<Material> materials,
    IRepository<MaterialGroup> groups,
    IRepository<Customer> customers,
    IRepository<LinkedFile> linkedFiles,
    IRepository<MaintenanceLog> logs,
    CardUsage usage,
    IFileDatabases databases,
    IAccountService accountService,
    ICustomerService customerService,
    IMaterialService materialService,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : ICardMaintenanceService
{
    // ── رموز الحسابات ────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<CodeChange>> PreviewAccountCodesAsync(AccountCodesRequest request, CancellationToken ct = default) =>
        Plan(request, await accounts.Query().AsNoTracking().ToListAsync(ct));

    public Task<IReadOnlyList<CodeChange>> ChangeAccountCodesAsync(AccountCodesRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var started = DateTime.Now;
            var all = await accounts.Query().ToListAsync(ct);
            var changes = Plan(request, all);
            var byId = all.ToDictionary(a => a.Id);
            foreach (var change in changes)
                byId[change.Id].Update(code: change.NewCode);
            await LogCodesAsync(started, changes, ct);
            return changes;
        }, ct);

    private static IReadOnlyList<CodeChange> Plan(AccountCodesRequest request, List<Account> all)
    {
        var root = all.Find(a => a.Id == request.AccountId) ?? throw RepositoryExtensions.NotFound<Account>();
        var children = all.Where(a => a.ParentId != Guid.Empty).ToLookup(a => a.ParentId);
        var codes = new List<(Account Card, string Code)>();
        var seen = new HashSet<Guid> { root.Id };
        var next = new Queue<(Guid Id, string Code)>([(root.Id, root.Code)]);
        while (next.TryDequeue(out var parent))
        {
            var own = InCodeOrder(children[parent.Id].Where(a => seen.Add(a.Id)));
            var width = Digits(own.Count);
            foreach (var (card, index) in own.Select((c, i) => (c, i + 1)))
            {
                var code = parent.Code + index.ToString($"D{width}");
                codes.Add((card, code));
                next.Enqueue((card.Id, code));
            }
        }
        return ToChanges(codes, all, isGroup: false);
    }

    /// <summary>الترتيب الحالي. الرموز الرقمية تُرتّب أعداداً، فيأتي 10 بعد 9.</summary>
    private static List<Account> InCodeOrder(IEnumerable<Account> cards)
    {
        var own = cards.ToList();
        return own.TrueForAll(c => c.Code.All(char.IsAsciiDigit))
            ? [.. own.OrderBy(c => c.Code.TrimStart('0').Length).ThenBy(c => c.Code.TrimStart('0'), StringComparer.Ordinal).ThenBy(c => c.Number)]
            : [.. own.OrderBy(c => c.Code, StringComparer.CurrentCultureIgnoreCase).ThenBy(c => c.Number)];
    }

    // ── رموز المواد ──────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<CodeChange>> PreviewMaterialCodesAsync(MaterialCodesRequest request, CancellationToken ct = default) =>
        Plan(request, await groups.Query().AsNoTracking().ToListAsync(ct), await materials.Query().AsNoTracking().ToListAsync(ct));

    public Task<IReadOnlyList<CodeChange>> ChangeMaterialCodesAsync(MaterialCodesRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var started = DateTime.Now;
            var allGroups = await groups.Query().ToDictionaryAsync(g => g.Id, ct);
            var allMaterials = await materials.Query().ToDictionaryAsync(m => m.Id, ct);
            var changes = Plan(request, [.. allGroups.Values], [.. allMaterials.Values]);
            foreach (var change in changes)
                if (change.IsGroup)
                    allGroups[change.Id].Update(code: change.NewCode);
                else
                    allMaterials[change.Id].Update(code: change.NewCode);
            await LogCodesAsync(started, changes, ct);
            return changes;
        }, ct);

    /// <summary>المواد أولاً ثم المجموعات الفرعية في تسلسل واحد بعرض واحد، فلا يبدأ رمز بطاقة برمز أخرى. والأصل يفعل ذلك في المستوى الأول وحده فتتكرر الرموز.</summary>
    private static IReadOnlyList<CodeChange> Plan(MaterialCodesRequest request, List<MaterialGroup> allGroups, List<Material> allMaterials)
    {
        var root = allGroups.Find(g => g.Id == request.GroupId) ?? throw RepositoryExtensions.NotFound<MaterialGroup>();
        var subgroups = allGroups.Where(g => g.ParentId != Guid.Empty).ToLookup(g => g.ParentId);
        var items = allMaterials.ToLookup(m => m.GroupId);
        var materialCodes = new List<(Material, string)>();
        var groupCodes = new List<(MaterialGroup, string)>();
        var seen = new HashSet<Guid> { root.Id };
        var next = new Queue<(Guid Id, string Code)>([(root.Id, string.IsNullOrEmpty(request.Prefix) ? root.Code : request.Prefix)]);
        while (next.TryDequeue(out var parent))
        {
            var cards = InOrder(items[parent.Id]);
            var children = request.IncludesSubgroups ? InOrder(subgroups[parent.Id].Where(g => seen.Add(g.Id))) : [];
            var width = Math.Max(Math.Clamp(request.MinDigits, 0, 9), Digits(cards.Count + children.Count));
            var index = 0;
            foreach (var card in cards)
                materialCodes.Add((card, Next()));
            foreach (var child in children)
            {
                var code = Next();
                groupCodes.Add((child, code));
                next.Enqueue((child.Id, code));
            }

            string Next() => parent.Code + (++index).ToString($"D{width}");
        }
        return [.. ToChanges(groupCodes, allGroups, isGroup: true), .. ToChanges(materialCodes, allMaterials, isGroup: false)];

        List<TCard> InOrder<TCard>(IEnumerable<TCard> cards) where TCard : CardEntity => request.OrdersByName
            ? [.. cards.OrderBy(c => c.Name, StringComparer.CurrentCultureIgnoreCase).ThenBy(c => c.Number)]
            : [.. cards.OrderBy(c => c.Number).ThenBy(c => c.Code, StringComparer.Ordinal)];
    }

    // ── أدوات الترميز ────────────────────────────────────────────────────────

    private static int Digits(int count) => count.ToString().Length;

    /// <summary>الرمز المستعمل في بطاقة خارج الترميز تُضاف إليه *.</summary>
    private static List<CodeChange> ToChanges<TCard>(List<(TCard Card, string Code)> codes, List<TCard> all, bool isGroup) where TCard : CardEntity
    {
        var recoded = codes.Select(c => c.Card.Id).ToHashSet();
        var taken = all.Where(c => !recoded.Contains(c.Id)).Select(c => c.Code).ToHashSet(StringComparer.CurrentCultureIgnoreCase);
        var result = new List<CodeChange>();
        foreach (var (card, wanted) in codes)
        {
            var code = wanted;
            while (!taken.Add(code))
                code += "*";
            if (code != card.Code)
                result.Add(new CodeChange(card.Id, isGroup, LocalName.Of(card.Name, card.LatinName), card.Code, code));
        }
        return result;
    }

    private async Task LogCodesAsync(DateTime started, IReadOnlyList<CodeChange> changes, CancellationToken ct)
    {
        if (changes.Count == 0)
            return;
        var log = MaintenanceLogs.Create(MaintenanceOperation.ChangeCodes, started, currentUser.UserId);
        foreach (var change in changes)
            log.Add(MaintenanceSeverity.Changed, change.Id, 0, $"{change.Name}: {change.OldCode} -> {change.NewCode}");
        await logs.AddAsync(log, ct);
    }

    // ── البطاقات غير المستعملة ───────────────────────────────────────────────

    public async Task<IReadOnlyList<UnusedCard>> GetUnusedAsync(UnusedCardsFilter filter, CancellationToken ct = default)
    {
        if (filter.Kinds is not { Count: > 0 })
            throw new DomainException("CardKinds", Messages.CardKindsRequired);
        var previous = filter.PreviousFileId is { } fileId ? await FindFileAsync(fileId, ct) : null;
        var result = new List<UnusedCard>();
        foreach (var kind in filter.Kinds.Distinct().Order())
        {
            var cards = await LoadAsync(kind, ct);
            var used = await usage.FindUsedAsync(kind, cards.ConvertAll(c => c.Id), ct);
            cards.RemoveAll(c => used.Contains(c.Id));
            if (previous is not null && cards.Count > 0)
            {
                var before = (await databases.FindUsedCardsAsync(previous, kind, cards.ConvertAll(c => c.Id), ct)).ToHashSet();
                cards.RemoveAll(c => before.Contains(c.Id));
            }
            result.AddRange(cards);
        }
        return result;
    }

    public async Task<DeleteUnusedCardsResult> DeleteUnusedAsync(DeleteUnusedCardsRequest request, CancellationToken ct = default)
    {
        var started = DateTime.Now;
        var unused = await GetUnusedAsync(request, ct);
        var wanted = request.Ids?.ToHashSet();
        var (deleted, kept) = (new List<UnusedCard>(), new List<KeptCard>());
        foreach (var card in unused.Where(c => wanted is null || wanted.Contains(c.Id)))
            try
            {
                await (card.Kind switch
                {
                    UnusedCardKind.Customer => customerService.DeleteAsync(card.Id, withAccount: await customers.Query().AnyAsync(c => c.Id == card.Id && c.AccountId != Guid.Empty, ct), ct),
                    UnusedCardKind.Account => accountService.DeleteAsync(card.Id, ct),
                    _ => materialService.DeleteAsync(card.Id, ct)
                });
                deleted.Add(card);
            }
            catch (DomainException e) when (e.Code is not ("Busy" or "DatabaseNotPrepared"))
            {
                kept.Add(new KeptCard(card.Kind, card.Id, card.Code, card.Name, e.Message));
            }

        // ما طُلب وليس في القائمة: استُعمل بعد عرضها
        if (wanted is not null && wanted.Except(unused.Select(c => c.Id)).ToHashSet() is { Count: > 0 } others)
            foreach (var kind in request.Kinds.Distinct().Order())
                kept.AddRange((await LoadAsync(kind, ct)).Where(c => others.Contains(c.Id)).Select(c => new KeptCard(kind, c.Id, c.Code, c.Name, Messages.CardNoLongerUnused)));

        if (deleted.Count > 0)
            await unitOfWork.ExecuteAsync(async () =>
            {
                var log = MaintenanceLogs.Create(MaintenanceOperation.DeleteCards, started, currentUser.UserId, string.Join(", ", request.Kinds.Distinct()));
                foreach (var card in deleted)
                    log.Add(MaintenanceSeverity.Changed, card.Id, 0, $"{card.Kind}: {card.Code} - {card.Name}");
                await logs.AddAsync(log, ct);
                return true;
            }, ct);
        return new DeleteUnusedCardsResult(deleted, kept);
    }

    private async Task<List<UnusedCard>> LoadAsync(UnusedCardKind kind, CancellationToken ct) => kind switch
    {
        UnusedCardKind.Customer => (await customers.Query().Select(c => new { c.Id, c.CustomerName, c.LatinName }).ToListAsync(ct))
            .Select(c => new UnusedCard(kind, c.Id, "", LocalName.Of(c.CustomerName, c.LatinName))).OrderBy(c => c.Name, StringComparer.CurrentCulture).ToList(),
        UnusedCardKind.Account => (await accounts.Query().Select(a => new { a.Id, a.Code, a.Name, a.LatinName }).ToListAsync(ct))
            .Select(a => new UnusedCard(kind, a.Id, a.Code, LocalName.Of(a.Name, a.LatinName))).OrderBy(c => c.Code, StringComparer.Ordinal).ToList(),
        _ => (await materials.Query().Where(m => m.Type == MaterialType.Service == (kind == UnusedCardKind.Service)).Select(m => new { m.Id, m.Code, m.Name, m.LatinName }).ToListAsync(ct))
            .Select(m => new UnusedCard(kind, m.Id, m.Code, LocalName.Of(m.Name, m.LatinName))).OrderBy(c => c.Code, StringComparer.Ordinal).ToList()
    };

    private async Task<string> FindFileAsync(int id, CancellationToken ct)
    {
        var file = await linkedFiles.Query().AsNoTracking().FirstOrDefaultAsync(f => f.DatabaseId == id, ct) ?? throw RepositoryExtensions.NotFound<LinkedFile>();
        var database = await databases.FindAsync(file.DbName, ct) ?? throw new DomainException("DatabaseNotFound", Messages.FileDatabaseNotFound, file.DbName);
        return database.State != LinkedFileState.Incompatible ? database.Name
            : throw new DomainException("DatabaseIncompatible", Messages.FileDatabaseIncompatible, database.Name);
    }
}
