using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Domain.Orders;

/// <summary>أين وصلت كميات طلبية: ما في كل حالة، وما خرج بفواتير، وما قُسّم إلى طلبيات أخرى. الكميات بالوحدة الأولى.</summary>
public sealed class OrderProgress
{
    /// <summary>قلم وما جرى له.</summary>
    public sealed class Line(BillItem item)
    {
        internal readonly Dictionary<Guid, decimal> Quantities = [];

        public BillItem Item => item;
        public IReadOnlyDictionary<Guid, decimal> ByState => Quantities;
        /// <summary>ما سُلّم أو استُلم بفواتير. المصدر: fnGetOrderedRemainder.</summary>
        public decimal Billed { get; internal set; }
        /// <summary>المصدر: prcGetBonusPostedQty.</summary>
        public decimal BonusPosted { get; internal set; }
        /// <summary>ما انتقل إلى طلبيات مقسّمة. يبقى في الحالة الأولى ولا يُنقل من هنا.</summary>
        public decimal Divided { get; internal set; }
        public decimal BonusDivided { get; internal set; }
        public int LastNumber { get; internal set; }

        public decimal InState(Guid stateId) => Quantities.GetValueOrDefault(stateId);
        public decimal BonusLeft => Math.Max(0, item.BonusQuantity - BonusPosted - BonusDivided);
        public decimal Unbilled => Math.Max(0, item.Quantity - Billed);
    }

    private readonly OrderStateFlow _flow;
    private readonly HashSet<Guid> _completing;

    public IReadOnlyList<Line> Lines { get; }

    /// <summary>كمية الطلبيات المقسّمة أكبر مما بقي لها في الحالة الأولى.</summary>
    public bool IsOverDivided { get; }

    /// <param name="stateOf">كل الحالات، ومنها ما أُزيل من النمط.</param>
    /// <param name="childItems">أقلام الطلبيات المقسّمة من هذه، دون الملغاة.</param>
    public OrderProgress(
        Bill order, OrderStateFlow flow, IEnumerable<OrderItemMovement> movements, Func<Guid, OrderState?> stateOf, IEnumerable<BillItem> childItems)
    {
        _flow = flow;
        _completing = [];
        Lines = [.. order.Items.OrderBy(i => i.Number).Select(i => new Line(i))];
        var lineOf = Lines.ToDictionary(l => l.Item.Id);
        foreach (var movement in movements)
        {
            if (!lineOf.TryGetValue(movement.OrderItemId, out var line))
                continue;
            line.Quantities[movement.OrderStateId] = line.InState(movement.OrderStateId) + movement.Quantity;
            if (stateOf(movement.OrderStateId) is { CountsAsCompleted: true } completing)
                _completing.Add(completing.Id);
            line.BonusPosted += movement.BonusPostedQuantity;
            line.LastNumber = Math.Max(line.LastNumber, movement.Number);
            if (movement.BillId != Guid.Empty && stateOf(movement.OrderStateId)?.Operation == OrderStateOperation.Bill)
                line.Billed += movement.Quantity;
        }

        // المصدر: GetRemainedQtyOfOrder. المقسّم يُعرف بالمادة وفئتها لا بالقلم
        foreach (var group in childItems.GroupBy(i => (i.MaterialId, i.ClassName)))
        {
            var (quantity, bonus) = (group.Sum(i => i.Quantity), group.Sum(i => i.BonusQuantity));
            foreach (var line in Lines.Where(l => l.Item.MaterialId == group.Key.MaterialId && l.Item.ClassName == group.Key.ClassName))
            {
                line.Divided = Math.Min(quantity, flow.Initial is { } initial ? Math.Max(0, line.InState(initial.Id)) : 0);
                line.BonusDivided = Math.Min(bonus, Math.Max(0, line.Item.BonusQuantity - line.BonusPosted));
                quantity -= line.Divided;
                bonus -= line.BonusDivided;
            }
            IsOverDivided |= quantity > Tolerance.Quantity || bonus > Tolerance.Quantity;
        }
    }

    /// <summary>ما يمكن نقله من القلم من هذه الحالة.</summary>
    public decimal AvailableIn(Line line, Guid stateId) =>
        Math.Max(0, line.InState(stateId) - (stateId == _flow.Initial?.Id ? line.Divided : 0));

    /// <summary>ما وصل من القلم إلى الحالة الأخيرة.</summary>
    public decimal Achieved(Line line) => _flow.Final is { } final ? line.InState(final.Id) : 0;

    /// <summary>
    /// ما أُنجز من القلم: الموجود في الحالة الأخيرة وفي كل حالة تُعدّ كميتها منجزة. تقارير الأصل تجمع ما دخل هذه الحالات، فتعدّ الكمية التي تمر باثنتين منها مرتين.
    /// </summary>
    public decimal Fulfilled(Line line) =>
        line.ByState.Where(s => IsCompleting(s.Key)).Sum(s => s.Value);

    /// <summary>ما بقي على هذه الطلبية نفسها، دون ما انتقل إلى طلبيات مقسّمة منها.</summary>
    public decimal Remaining(Line line) => Math.Max(0, line.Item.Quantity - line.Divided - Fulfilled(line));

    /// <summary>هل تُعدّ الكمية منجزة حين تصل إلى هذه الحالة؟ النمط ذو الحالة الواحدة لا تُنجز طلبياته من تلقاء نفسها.</summary>
    public bool IsCompleting(Guid stateId) => _completing.Contains(stateId) || (stateId == _flow.Final?.Id && stateId != _flow.Initial?.Id);

    /// <summary>هل نُقلت أي كمية من الحالة الأولى؟ المصدر: fnOrderIsAnyItemPosted.</summary>
    public bool IsMoved => Lines.Any(l => l.LastNumber > 0);

    /// <summary>وصلت كل الكميات إلى الحالة الأخيرة. المصدر: AutoFinishAchievedOrders، ويقارن المجموع كله.</summary>
    public bool IsComplete => Lines.Count > 0 && Lines.Sum(Achieved) >= Lines.Sum(l => l.Item.Quantity) - Tolerance.Quantity;
}
