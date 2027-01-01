using AlMamoun.Application.Security;
using AlMamoun.Domain.Accounting.Accounts;

namespace AlMamoun.Application.Reports;

/// <summary>ما يلزم التقارير من بطاقة الحساب.</summary>
/// <param name="IsHidden">سريته أعلى من درجة المستخدم.</param>
internal sealed record AccountCard(
    Guid Id, string Code, string Name, Guid ParentId, AccountType Type, int ChildrenCount, Guid CurrencyId, decimal CurrencyRate, Guid FinalAccountId, string Notes,
    bool UsesVat, bool IsSync, decimal Limit, BalanceLimitSide LimitSide, int IncomeType, CashFlowActivity Activity, Guid SectionId, int Security, bool IsHidden)
{
    public override string ToString() => $"{Code} - {Name}";
}

/// <summary>حساب داخل تقرير.</summary>
/// <param name="ParentId">من يجمعه داخل التقرير: أبوه، أو الحساب التجميعي، أو Guid.Empty.</param>
internal sealed record AccountPlace(AccountCard Card, Guid ParentId, int Level, bool IsLeaf);

/// <summary>
/// الحسابات بترتيب العرض: كل حساب وبعده ما تحته، والإخوة حسب الرمز. المحجوب لا يظهر، وما تحته ينتقل إلى أبيه.
/// المصدر: fnGetAccountsList و repCurBal.
/// </summary>
internal sealed class AccountTree(IReadOnlyDictionary<Guid, AccountCard> cards, ILookup<Guid, Guid> items)
{
    private readonly ILookup<Guid, AccountCard> _children = cards.Values.OrderBy(c => c.Code, StringComparer.Ordinal)
        .ToLookup(c => cards.ContainsKey(c.ParentId) ? c.ParentId : Guid.Empty);

    public IReadOnlyDictionary<Guid, AccountCard> Cards => cards;

    public string NameOf(Guid id) => cards.TryGetValue(id, out var card) ? card.Name : "";

    /// <summary>أقرب أب ظاهر، أو Guid.Empty.</summary>
    public Guid ParentOf(AccountCard card)
    {
        var visited = new HashSet<Guid>();
        var id = card.ParentId;
        while (cards.TryGetValue(id, out var parent) && parent.IsHidden && visited.Add(id))
            id = parent.ParentId;
        return id;
    }

    private static AccountCard Shown(AccountCard card) =>
        card.IsHidden ? throw CardAccess.Denied(PermissionSubject.Account, PermissionOperation.Browse) : card;

    /// <summary>الحساب وما تحته، أو كل الحسابات العادية إذا لم يُحدد.</summary>
    public List<AccountPlace> Walk(Guid? root)
    {
        var result = new List<AccountPlace>();
        var visited = new HashSet<Guid>();
        if (root is not { } id || id == Guid.Empty)
        {
            foreach (var card in _children[Guid.Empty].Where(c => c.Type == AccountType.Normal))
                Add(card, Guid.Empty, 0);
            return result;
        }
        Add(Shown(cards.GetValueOrDefault(id) ?? throw RepositoryExtensions.NotFound<Account>()), Guid.Empty, 0);
        return result;

        void Add(AccountCard card, Guid parentId, int level)
        {
            if (!visited.Add(card.Id))
                return;
            var below = Below(card);
            if (!card.IsHidden)
                result.Add(new AccountPlace(card, parentId, level, below.Count == 0));
            foreach (var child in below)
                Add(child, card.IsHidden ? parentId : card.Id, card.IsHidden ? level : level + 1);
        }
    }

    /// <summary>التجميعي يجمع فروعه، وغيره أبناءه العاديين. التجميعي تحت حساب عادي لا يدخل فيه، حتى لا يُحسب المبلغ مرتين.</summary>
    private List<AccountCard> Below(AccountCard card) => card.Type == AccountType.Composite
        ? [.. items[card.Id].Where(cards.ContainsKey).Select(i => cards[i]).Where(c => c.Type is AccountType.Normal or AccountType.Composite)]
        : [.. _children[card.Id].Where(c => c.Type == AccountType.Normal)];

    /// <summary>القائمة التي يمثلها الحساب الختامي للحساب، أو null إذا لم يكن له حساب ختامي.</summary>
    public FinancialStatement? StatementOf(AccountCard card) =>
        cards.GetValueOrDefault(card.FinalAccountId) is not { Type: AccountType.Final } final ? null
        : Enum.IsDefined((FinancialStatement)final.IncomeType) ? (FinancialStatement)final.IncomeType : FinancialStatement.None;

    /// <summary>الحساب الختامي وما تحته من ختامية، بترتيب العرض.</summary>
    public List<AccountPlace> WalkFinals(AccountCard root)
    {
        var result = new List<AccountPlace>();
        var visited = new HashSet<Guid>();
        Add(Shown(root), Guid.Empty, 0);
        return result;

        void Add(AccountCard card, Guid parentId, int level)
        {
            if (!visited.Add(card.Id))
                return;
            var below = _children[card.Id].Where(c => c.Type == AccountType.Final).ToList();
            if (!card.IsHidden)
                result.Add(new AccountPlace(card, parentId, level, below.Count == 0));
            foreach (var child in below)
                Add(child, card.IsHidden ? parentId : card.Id, card.IsHidden ? level : level + 1);
        }
    }

    /// <summary>الحسابات التجميعية كلها.</summary>
    public IEnumerable<AccountCard> Composites => cards.Values.Where(c => c.Type == AccountType.Composite && !c.IsHidden).OrderBy(c => c.Code, StringComparer.Ordinal);
}

/// <summary>يحمّل شجرة الحسابات للتقارير.</summary>
public sealed class AccountTrees(IRepository<Account> accounts, IRepository<CompositeAccountItem> items, CardAccess access)
{
    /// <param name="everything">كل الحسابات مهما كانت صلاحية المستخدم، لما يولّد قيداً أو يطابق حسابات.</param>
    internal async Task<AccountTree> LoadAsync(CancellationToken ct, bool everything = false)
    {
        var shown = everything ? null : (await (await access.AccountsAsync(accounts.Query(), ct)).Select(a => a.Id).ToListAsync(ct)).ToHashSet();
        var cards = (await accounts.Query().AsNoTracking().Select(a => new
        {
            a.Id, a.Code, a.Name, a.LatinName, a.ParentId, a.Type, a.ChildrenCount, a.CurrencyId, a.CurrencyRate, a.FinalAccountId, a.Notes, a.IsUsingAddedValue, a.IsSync,
            a.BalanceLimit, a.BalanceLimitSide, a.IncomeType, a.CashFlowActivity, a.BalanceSheetSectionId, a.Security
        }).ToListAsync(ct)).ToDictionary(a => a.Id, a => new AccountCard(a.Id, a.Code, LocalName.Of(a.Name, a.LatinName), a.ParentId, a.Type, a.ChildrenCount, a.CurrencyId,
            a.CurrencyRate, a.FinalAccountId, a.Notes, a.IsUsingAddedValue, a.IsSync, a.BalanceLimit, a.BalanceLimitSide, a.IncomeType, a.CashFlowActivity, a.BalanceSheetSectionId, a.Security, shown?.Contains(a.Id) == false));
        var links = (await items.Query().AsNoTracking().OrderBy(i => i.Item).Select(i => new CardParent(i.ItemAccountId, i.ParentId)).ToListAsync(ct))
            .ToLookup(i => i.ParentId, i => i.Id);
        return new AccountTree(cards, links);
    }
}
