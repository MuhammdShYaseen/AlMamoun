namespace AlMamoun.Domain.Inventory.Costing;

/// <summary>كلفة ما خرج من مستودع، حسب الوارد أولاً صادر أولاً.</summary>
/// <param name="Shortage">كمية خرجت قبل أن تدخل، وقُدّرت بآخر كلفة معروفة.</param>
public sealed record StockIssue(StockMovement Movement, decimal TotalCost, decimal Shortage)
{
    public decimal UnitCost => Movement.Moved == 0 ? 0 : TotalCost / Movement.Moved;
}

/// <summary>الوارد أولاً صادر أولاً. المصدر: repFirstInFirstOut و prcGetFirstInFirstOutPrise.</summary>
public sealed class FifoCost
{
    private readonly LinkedList<(decimal Quantity, decimal Cost)> _layers = [];
    private decimal _owed, _lastCost;

    /// <summary>كلفة كل خروج، ولكل مستودع طبقاته. ما يدخل بمناقلة يدخل بالكلفة التي خرج بها.</summary>
    /// <param name="movements">حركات مادة واحدة مرتبة.</param>
    public static List<StockIssue> Issues(IEnumerable<StockMovement> movements)
    {
        var stores = new Dictionary<Guid, FifoCost>();
        var issues = new Dictionary<Guid, StockIssue>();
        foreach (var m in movements)
        {
            if (!stores.TryGetValue(m.StoreId, out var store))
                stores[m.StoreId] = store = new FifoCost();
            if (!m.IsInput)
                issues[m.ItemId] = store.Issue(m);
            else if (issues.TryGetValue(m.TransferredFrom, out var source))
                store.Receive(m.Moved, source.UnitCost);
            else
                store.Receive(m);
        }
        return [.. issues.Values];
    }

    /// <summary>متوسط كلفة الباقي في كل المستودعات. المناقلات لا تغيّره.</summary>
    /// <param name="movements">حركات مادة واحدة مرتبة.</param>
    public static decimal OfRemaining(IEnumerable<StockMovement> movements)
    {
        var all = new FifoCost();
        foreach (var m in movements.Where(m => !m.IsTransfer))
            if (m.IsInput)
                all.Receive(m);
            else
                all.Issue(m);
        var quantity = all._layers.Sum(l => l.Quantity);
        return quantity == 0 ? 0 : all._layers.Sum(l => l.Quantity * l.Cost) / quantity;
    }

    /// <summary>ما لا يؤثر على الكلفة، مثل مرتجع المبيعات، يدخل بآخر كلفة معروفة لا بسعره.</summary>
    private void Receive(StockMovement m) =>
        Receive(m.Moved, m.AffectsCost ? (m.Moved == 0 ? 0 : m.UnitCost * m.Quantity / m.Moved) : _lastCost != 0 ? _lastCost : m.UnitPrice);

    private void Receive(decimal quantity, decimal cost)
    {
        _lastCost = cost;
        var covered = Math.Min(_owed, quantity);
        _owed -= covered;
        if (quantity > covered)
            _layers.AddLast((quantity - covered, cost));
    }

    private StockIssue Issue(StockMovement m)
    {
        var (left, total) = (m.Moved, 0m);
        while (left > 0 && _layers.First is { } layer)
        {
            var taken = Math.Min(left, layer.Value.Quantity);
            total += taken * layer.Value.Cost;
            left -= taken;
            _layers.RemoveFirst();
            if (layer.Value.Quantity > taken)
                _layers.AddFirst((layer.Value.Quantity - taken, layer.Value.Cost));
        }
        _owed += left;
        return new StockIssue(m, total + left * _lastCost, left);
    }
}
