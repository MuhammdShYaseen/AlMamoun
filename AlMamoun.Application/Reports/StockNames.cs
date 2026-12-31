using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Branches;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;

namespace AlMamoun.Application.Reports;

/// <summary>أسماء ما يرد في أقلام الفواتير، وأبعاد التجميع. تُقرأ البطاقات اللازمة وحدها.</summary>
public sealed class StockNames(
    IRepository<Store> stores,
    IRepository<CostCenter> costCenters,
    IRepository<Branch> branches,
    IRepository<BillType> billTypes,
    IRepository<Customer> customers,
    IRepository<Account> accounts,
    IRepository<MaterialGroup> groups,
    CardAccess access)
{
    internal sealed record Card(Guid Id, string Code, string Name, Guid ParentId);

    /// <summary>الأبعاد التي قيمتها من بطاقة الزبون.</summary>
    internal static readonly IReadOnlyDictionary<StockDimension, CustomerField> CustomerFields = new Dictionary<StockDimension, CustomerField>
    {
        [StockDimension.CustomerCountry] = CustomerField.Country, [StockDimension.CustomerCity] = CustomerField.City, [StockDimension.CustomerArea] = CustomerField.Area,
        [StockDimension.CustomerStreet] = CustomerField.Street, [StockDimension.CustomerAddress] = CustomerField.Address,
        [StockDimension.CustomerNationality] = CustomerField.Nationality, [StockDimension.CustomerJob] = CustomerField.Job,
        [StockDimension.CustomerJobCategory] = CustomerField.JobCategory, [StockDimension.CustomerDiscountRatio] = CustomerField.DiscountRatio,
        [StockDimension.CustomerNotes] = CustomerField.Notes
    };

    /// <summary>الأبعاد التي قيمتها من بطاقة المادة وحدها.</summary>
    internal static bool IsOfMaterial(StockDimension d) => d is StockDimension.Material or StockDimension.MaterialGroup or (>= StockDimension.MaterialName and <= StockDimension.Provenance);

    internal static bool IsTree(StockDimension d) =>
        d is StockDimension.MaterialGroup or StockDimension.Store or StockDimension.CostCenter or StockDimension.Branch or StockDimension.CustomerAccount;

    internal async Task<IReadOnlyDictionary<Guid, Card>> LoadAsync(StockDimension dimension, CancellationToken ct) => dimension switch
    {
        StockDimension.MaterialGroup => ById(await groups.Query().Select(g => new { g.Id, g.Code, g.Name, g.LatinName, g.ParentId }).ToListAsync(ct),
            g => new Card(g.Id, g.Code, LocalName.Of(g.Name, g.LatinName), g.ParentId)),
        StockDimension.Store => ById(await stores.Query().Select(s => new { s.Id, s.Code, s.Name, s.LatinName, s.ParentId }).ToListAsync(ct),
            s => new Card(s.Id, s.Code, LocalName.Of(s.Name, s.LatinName), s.ParentId)),
        StockDimension.CostCenter => ById(await costCenters.Query().Select(c => new { c.Id, c.Code, c.Name, c.LatinName, c.ParentId }).ToListAsync(ct),
            c => new Card(c.Id, c.Code, LocalName.Of(c.Name, c.LatinName), c.ParentId)),
        StockDimension.Branch => ById(await branches.Query().Select(b => new { b.Id, b.Code, b.Name, b.LatinName, b.ParentId }).ToListAsync(ct),
            b => new Card(b.Id, b.Code, LocalName.Of(b.Name, b.LatinName), b.ParentId)),
        StockDimension.BillType => ById(await billTypes.Query().Select(t => new { t.Id, t.Abbreviation, t.LatinAbbreviation, t.Name, t.LatinName }).ToListAsync(ct),
            t => new Card(t.Id, LocalName.Of(t.Abbreviation, t.LatinAbbreviation), LocalName.Of(t.Name, t.LatinName), Guid.Empty)),
        StockDimension.Customer => ById(await customers.Query().Select(c => new { c.Id, c.CustomerName, c.LatinName, c.AccountId }).ToListAsync(ct),
            c => new Card(c.Id, "", LocalName.Of(c.CustomerName, c.LatinName), c.AccountId)),
        StockDimension.CustomerAccount => ById(await accounts.Query().Select(a => new { a.Id, a.Code, a.Name, a.LatinName, a.ParentId }).ToListAsync(ct),
            a => new Card(a.Id, a.Code, LocalName.Of(a.Name, a.LatinName), a.ParentId)),
        _ => new Dictionary<Guid, Card>()
    };

    /// <summary>دون المراكز والمستودعات والمجموعات التي لا يستعرضها المستخدم، وما تحتها محجوب معها.</summary>
    internal async Task<IReadOnlyDictionary<Guid, Card>> LoadVisibleAsync(StockDimension dimension, CancellationToken ct)
    {
        var cards = await LoadAsync(dimension, ct);
        PermissionSubject? subject = dimension switch
        {
            StockDimension.Store => PermissionSubject.Store,
            StockDimension.CostCenter => PermissionSubject.CostCenter,
            StockDimension.MaterialGroup => PermissionSubject.MaterialGroup,
            _ => null
        };
        if (subject is null)
            return cards;
        var isShown = await access.TreeAsync(subject.Value, PermissionOperation.Browse, ct);
        return cards.Where(c => isShown(c.Key)).ToDictionary();
    }

    private static Dictionary<Guid, Card> ById<T>(List<T> rows, Func<T, Card> card) => rows.Select(card).ToDictionary(c => c.Id);

    /// <summary>دالة تعطي مفاتيح كل قلم. القيمة الواحدة لها كائن واحد دائماً، فتُقارن المفاتيح بمرجعها.</summary>
    internal async Task<StockKeys> KeysAsync(IReadOnlyList<StockDimension>? by, bool rollUp, CancellationToken ct)
    {
        List<StockDimension> dimensions = by is { Count: > 0 } ? [.. by.Distinct()] : [StockDimension.Material];
        var cards = new Dictionary<StockDimension, IReadOnlyDictionary<Guid, Card>>();
        foreach (var d in dimensions)
            cards[d] = await LoadVisibleAsync(d, ct);
        // اسم الفاتورة من نمطها
        if (cards.ContainsKey(StockDimension.Bill) && !cards.ContainsKey(StockDimension.BillType))
            cards[StockDimension.BillType] = await LoadAsync(StockDimension.BillType, ct);
        // حساب الزبون من بطاقته
        if (cards.ContainsKey(StockDimension.CustomerAccount) && !cards.ContainsKey(StockDimension.Customer))
            cards[StockDimension.Customer] = await LoadAsync(StockDimension.Customer, ct);
        var owners = dimensions.Exists(CustomerFields.ContainsKey) ? await customers.Query().AsNoTracking().ToDictionaryAsync(c => c.Id, ct) : [];
        return new StockKeys(dimensions, cards, owners, rollUp);
    }
}

/// <summary>مفاتيح أقلام في تقرير واحد.</summary>
internal sealed class StockKeys(
    List<StockDimension> dimensions, IReadOnlyDictionary<StockDimension, IReadOnlyDictionary<Guid, StockNames.Card>> cards, IReadOnlyDictionary<Guid, Customer> owners,
    bool rollUp)
{
    private readonly Dictionary<(StockDimension, Guid, string), StockKey> _known = [];

    public bool HasMaterial => dimensions.Contains(StockDimension.Material);
    public bool AreOfMaterial => dimensions.TrueForAll(StockNames.IsOfMaterial);

    /// <summary>مفاتيح القلم. مع rollUp يعود القلم مرة لكل أب من آبائه أيضاً.</summary>
    public IEnumerable<StockKey[]> Of(StockLine line)
    {
        IEnumerable<StockKey[]> result = [new StockKey[dimensions.Count]];
        for (var i = 0; i < dimensions.Count; i++)
        {
            var index = i;
            var keys = KeysOf(dimensions[i], line);
            result = keys.Count == 1
                ? result.Select(r => With(r, index, keys[0]))
                : result.SelectMany(r => keys.Select(k => With([.. r], index, k)));
        }
        return result;

        static StockKey[] With(StockKey[] row, int index, StockKey key)
        {
            row[index] = key;
            return row;
        }
    }

    private List<StockKey> KeysOf(StockDimension d, StockLine l)
    {
        if (!rollUp || !StockNames.IsTree(d))
            return [KeyOf(d, l)];
        var result = new List<StockKey>();
        for (var key = KeyOf(d, l); !result.Contains(key); key = CardKey(d, key.ParentId))
        {
            result.Add(key);
            if (!cards[d].ContainsKey(key.ParentId))
                break;
        }
        return result;
    }

    private StockKey KeyOf(StockDimension d, StockLine l) => d switch
    {
        StockDimension.Material => Known(d, l.Card.Id, "", () => new StockKey(d, l.Card.Id, l.Card.Code, NameOf(l.Card), l.Card.GroupId, 0)),
        StockDimension.MaterialGroup => CardKey(d, l.Card.GroupId),
        StockDimension.Store => CardKey(d, l.StoreId),
        StockDimension.CostCenter => CardKey(d, l.CostCenterId),
        StockDimension.Branch => CardKey(d, l.BranchId),
        StockDimension.BillType => CardKey(d, l.TypeId),
        StockDimension.Customer => l.CustomerId == Guid.Empty ? Text(d, l.CustomerName) : CardKey(d, l.CustomerId),
        StockDimension.CustomerAccount => CardKey(d, cards[StockDimension.Customer].GetValueOrDefault(l.CustomerId)?.ParentId ?? Guid.Empty),
        StockDimension.Day => Text(d, l.Date.ToString("yyyy-MM-dd")),
        StockDimension.Month => Text(d, l.Date.ToString("yyyy-MM")),
        StockDimension.Bill => Known(d, l.BillId, "", () =>
            new StockKey(d, l.BillId, l.BillNumber.ToString(), $"{cards[StockDimension.BillType].GetValueOrDefault(l.TypeId)?.Name}: {l.BillNumber}", l.TypeId, 0)),
        StockDimension.BillKind => l.IsTransfer ? Value(d, l.Group) : Value(d, l.Kind),
        StockDimension.PaymentMethod => Value(d, l.PaymentMethod),
        StockDimension.Posting => Value(d, l.IsPosted ? EntryPosting.Posted : EntryPosting.Unposted),
        StockDimension.Salesman => Number(d, l.SalesmanNumber),
        StockDimension.Vendor => Number(d, l.VendorNumber),
        StockDimension.Class => Text(d, l.Item?.ClassName),
        StockDimension.ExpireDate => Text(d, l.ExpireDate == Entity.NoDate ? "" : l.ExpireDate.ToString("yyyy-MM-dd")),
        StockDimension.BilledUnit => Text(d, l.Card.UnitName(l.Item?.Unit ?? MaterialUnit.First)),
        StockDimension.MaterialName => Text(d, l.Card.Name),
        StockDimension.MaterialLatinName => Text(d, l.Card.LatinName),
        StockDimension.Specification => Text(d, l.Card.Specification),
        StockDimension.Dimensions => Text(d, l.Card.Dimensions),
        StockDimension.Position => Text(d, l.Card.Position),
        StockDimension.Origin => Text(d, l.Card.Origin),
        StockDimension.Company => Text(d, l.Card.Company),
        StockDimension.Color => Text(d, l.Card.Color),
        StockDimension.Model => Text(d, l.Card.Model),
        StockDimension.Quality => Text(d, l.Card.Quality),
        StockDimension.Provenance => Text(d, l.Card.Provenance),
        _ => Text(d, owners.GetValueOrDefault(l.CustomerId)?.TextOf(StockNames.CustomerFields[d]))
    };

    /// <summary>وحدة السطر، إذا كانت لكل أقلامه وحدة واحدة.</summary>
    public string UnitName(ReportUnit unit, StockLine first) => !HasMaterial || unit == ReportUnit.Billed ? "" : first.Card.UnitName(StockLines.UnitOf(unit, first.Card));

    internal static string NameOf(Material card) => LocalName.Of(card.Name, card.LatinName);

    private StockKey CardKey(StockDimension d, Guid id) => Known(d, id, "", () =>
    {
        if (!cards[d].TryGetValue(id, out var card))
            return new StockKey(d, id, "", "", Guid.Empty, 0);
        var level = 0;
        for (var parent = card; cards[d].TryGetValue(parent.ParentId, out var above) && level < cards[d].Count; parent = above)
            level++;
        return new StockKey(d, id, card.Code, card.Name, card.ParentId, level);
    });

    /// <summary>القيم النصية تتساوى دون اعتبار حالة الأحرف والفراغات حولها، كالقاعدة.</summary>
    private StockKey Text(StockDimension d, string? value)
    {
        var text = value?.Trim() ?? "";
        return Known(d, Guid.Empty, text.ToUpperInvariant(), () => new StockKey(d, Guid.Empty, text, text, Guid.Empty, 0));
    }

    private StockKey Number(StockDimension d, long number) => Text(d, number == 0 ? "" : number.ToString());

    private StockKey Value(StockDimension d, Enum value) => Known(d, Guid.Empty, value.ToString(), () => new StockKey(d, Guid.Empty, value.ToString(), value.ToText(), Guid.Empty, 0));

    private StockKey Known(StockDimension d, Guid id, string text, Func<StockKey> create) =>
        _known.TryGetValue((d, id, text), out var key) ? key : _known[(d, id, text)] = create();

    /// <summary>ترتيب الأسطر: الشجرة بترتيب عرضها إذا طُلبت، وغيرها حسب الرمز ثم الاسم.</summary>
    public IEnumerable<T> InOrder<T>(IEnumerable<T> rows, Func<T, StockKey[]> keysOf)
    {
        var ordered = rows.OrderBy(_ => 0);
        for (var i = 0; i < dimensions.Count; i++)
        {
            var index = i;
            ordered = rollUp && StockNames.IsTree(dimensions[i])
                ? ordered.ThenBy(r => PathOf(keysOf(r)[index]), StringComparer.Ordinal)
                : ordered.ThenBy(r => OrderOf(keysOf(r)[index]), StringComparer.Ordinal).ThenBy(r => keysOf(r)[index].Name, StringComparer.Ordinal);
        }
        return ordered;
    }

    /// <summary>أرقام الفواتير تُرتّب أعداداً لا نصوصاً.</summary>
    private static string OrderOf(StockKey key) => key.Dimension == StockDimension.Bill ? key.Code.PadLeft(10) : key.Code;

    private string PathOf(StockKey key)
    {
        var path = key.Code;
        for (var (id, depth) = (key.ParentId, 0); cards[key.Dimension].TryGetValue(id, out var above) && depth < key.Level; id = above.ParentId, depth++)
            path = above.Code + "\u0001" + path;
        return path;
    }

    /// <summary>مفاتيح بمرجعها.</summary>
    public sealed class Comparer : IEqualityComparer<StockKey[]>
    {
        public static readonly Comparer Instance = new();

        public bool Equals(StockKey[]? x, StockKey[]? y) => x!.AsSpan().SequenceEqual(y);

        public int GetHashCode(StockKey[] keys)
        {
            var hash = new HashCode();
            foreach (var key in keys)
                hash.Add(System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(key));
            return hash.ToHashCode();
        }
    }
}
