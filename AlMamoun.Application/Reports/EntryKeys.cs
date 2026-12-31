using AlMamoun.Application.Settings;
using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Domain.Accounting.Currencies;

namespace AlMamoun.Application.Reports;

/// <summary>مفاتيح أسطر القيود في تقرير واحد، حسب أبعاده.</summary>
internal sealed class EntryKeys(List<EntryDimension> dimensions, IReadOnlyDictionary<EntryDimension, IReadOnlyDictionary<Guid, StockNames.Card>> cards, bool rollUp)
{
    private readonly Dictionary<(EntryDimension, Guid, string), EntryKey> _known = [];

    public static bool IsTree(EntryDimension d) => d is EntryDimension.Account or EntryDimension.CostCenter or EntryDimension.Branch;

    /// <summary>مفاتيح السطر. مع rollUp يعود مرة لكل أب من آبائه أيضاً.</summary>
    public IEnumerable<EntryKey[]> Of(Guid accountId, Guid costCenterId, Guid branchId, Guid currencyId, Guid typeId, string lineClass)
    {
        IEnumerable<EntryKey[]> result = [[]];
        foreach (var d in dimensions)
        {
            var own = d switch
            {
                EntryDimension.Account => CardKey(d, accountId),
                EntryDimension.CostCenter => CardKey(d, costCenterId),
                EntryDimension.Branch => CardKey(d, branchId),
                EntryDimension.Currency => CardKey(d, currencyId),
                EntryDimension.EntryType => CardKey(d, typeId),
                _ => TextKey(d, lineClass)
            };
            List<EntryKey> all = rollUp && IsTree(d) ? [.. WithParents(own)] : [own];
            result = result.SelectMany(r => all.Select(k => (EntryKey[])[.. r, k]));
        }
        return result;
    }

    public IEnumerable<EntryKey[]> Of(LineSum s) => Of(s.AccountId, s.CostCenterId, s.BranchId, s.CurrencyId, s.TypeId, s.Class);

    /// <summary>كل بطاقات البعد الأول.</summary>
    public IEnumerable<EntryKey> All => cards[dimensions[0]].Keys.Select(id => CardKey(dimensions[0], id));

    private IEnumerable<EntryKey> WithParents(EntryKey key)
    {
        yield return key;
        for (var level = key.Level; level > 0; level--)
            yield return key = CardKey(key.Dimension, key.ParentId);
    }

    private EntryKey CardKey(EntryDimension d, Guid id)
    {
        if (_known.TryGetValue((d, id, ""), out var known))
            return known;
        var (key, level) = (new EntryKey(d, id, "", "", Guid.Empty, 0), 0);
        if (cards[d].TryGetValue(id, out var card))
        {
            for (var parent = card; cards[d].TryGetValue(parent.ParentId, out var above) && level < cards[d].Count; parent = above)
                level++;
            key = new EntryKey(d, id, card.Code, card.Name, level == 0 ? Guid.Empty : card.ParentId, level);
        }
        return _known[(d, id, "")] = key;
    }

    private EntryKey TextKey(EntryDimension d, string value)
    {
        var text = value.Trim();
        return _known.TryGetValue((d, Guid.Empty, text.ToUpperInvariant()), out var known) ? known
            : _known[(d, Guid.Empty, text.ToUpperInvariant())] = new EntryKey(d, Guid.Empty, text, text, Guid.Empty, 0);
    }

    /// <summary>الشجرة بترتيب عرضها، وغيرها حسب الرمز ثم الاسم.</summary>
    public IEnumerable<T> InOrder<T>(IEnumerable<T> rows, Func<T, IReadOnlyList<EntryKey>> keysOf)
    {
        var ordered = rows.OrderBy(_ => 0);
        for (var i = 0; i < dimensions.Count; i++)
        {
            var index = i;
            ordered = ordered.ThenBy(r => string.Join('\u0001', WithParents(keysOf(r)[index]).Reverse().Select(k => k.Code)), StringComparer.Ordinal)
                .ThenBy(r => keysOf(r)[index].Name, StringComparer.Ordinal);
        }
        return ordered;
    }

    /// <summary>مفاتيح متساوية القيم.</summary>
    public sealed class Comparer : IEqualityComparer<EntryKey[]>
    {
        public static readonly Comparer Instance = new();

        public bool Equals(EntryKey[]? x, EntryKey[]? y) => x!.AsSpan().SequenceEqual(y);

        public int GetHashCode(EntryKey[] keys)
        {
            var hash = new HashCode();
            foreach (var key in keys)
                hash.Add((key.Id, key.Code));
            return hash.ToHashCode();
        }
    }
}

/// <summary>يحمّل بطاقات أبعاد القيود.</summary>
public sealed class EntryKeyCards(StockNames names, IRepository<Currency> currencies, ReportLines reportLines, CardScope scope)
{
    /// <param name="places">الحسابات المختارة. آباؤها خارج الاختيار لا يظهرون.</param>
    internal async Task<EntryKeys> LoadAsync(
        IReadOnlyList<EntryDimension>? by, bool rollUp, List<AccountPlace> places, Guid? costCenterId, CancellationToken ct)
    {
        List<EntryDimension> dimensions = by is { Count: > 0 } ? [.. by.Distinct()] : [EntryDimension.CostCenter];
        var cards = new Dictionary<EntryDimension, IReadOnlyDictionary<Guid, StockNames.Card>>();
        foreach (var d in dimensions)
            cards[d] = d switch
            {
                EntryDimension.Account => places.ToDictionary(p => p.Card.Id, p => new StockNames.Card(p.Card.Id, p.Card.Code, p.Card.Name, p.ParentId)),
                EntryDimension.CostCenter => await CentersAsync(costCenterId, ct),
                EntryDimension.Branch => await names.LoadAsync(StockDimension.Branch, ct),
                EntryDimension.Currency => (await currencies.Query().Select(c => new { c.Id, c.Code, c.Name, c.LatinName }).ToListAsync(ct))
                    .ToDictionary(c => c.Id, c => new StockNames.Card(c.Id, c.Code, LocalName.Of(c.Name, c.LatinName), Guid.Empty)),
                EntryDimension.EntryType => await TypesAsync(ct),
                _ => new Dictionary<Guid, StockNames.Card>()
            };
        return new EntryKeys(dimensions, cards, rollUp);
    }

    private async Task<IReadOnlyDictionary<Guid, StockNames.Card>> CentersAsync(Guid? rootId, CancellationToken ct)
    {
        var all = await names.LoadVisibleAsync(StockDimension.CostCenter, ct);
        if (rootId is not { } id || id == Guid.Empty)
            return all;
        var ids = await scope.OfCostCenterAsync(id, ct);
        return ids.Where(all.ContainsKey).ToDictionary(i => i, i => all[i]);
    }

    private async Task<IReadOnlyDictionary<Guid, StockNames.Card>> TypesAsync(CancellationToken ct)
    {
        var (documents, cheques) = await reportLines.TypeNamesAsync(ct);
        return documents.Concat(cheques).DistinctBy(t => t.Key).ToDictionary(t => t.Key, t => new StockNames.Card(t.Key, "", t.Value, Guid.Empty));
    }
}
