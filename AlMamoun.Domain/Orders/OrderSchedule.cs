namespace AlMamoun.Domain.Orders;

/// <summary>الجدول الزمني لطلبية: متى تمر بكل حالة. الحالات التي ليست فيه لا تمر بها. الجدول: OrderTimeSchedule000</summary>
public class OrderSchedule : AggregateRoot
{
    public Guid OrderId { get; private set; }  // OrderGUID
    public Guid OrderTypeId { get; private set; }  // OrderTypeGUID
    /// <summary>لا يقرؤه أي إجراء في القاعدة الأصلية. يبقى كما جاء.</summary>
    public int CalculationOption { get; private set; }  // CalcOption

    private readonly List<OrderScheduleItem> _items = [];

    public IReadOnlyList<OrderScheduleItem> Items => _items;

    private OrderSchedule() { }

    public OrderSchedule(Guid orderId, Guid orderTypeId)
    {
        OrderId = NotEmpty(orderId);
        OrderTypeId = NotEmpty(orderTypeId);
    }

    /// <summary>يستبدل المراحل كلها.</summary>
    /// <param name="flow">حالات نمط الطلبية كلها.</param>
    /// <param name="holdsQuantity">هل في الحالة كميات من الطلبية؟</param>
    public void SetStages(
        OrderStateFlow flow, DateTime orderDate, IReadOnlyCollection<(Guid StateId, DateTime Start, DateTime End, int VacationDays)> stages, Func<Guid, bool> holdsQuantity)
    {
        var stageOf = stages.DistinctBy(s => s.StateId).ToDictionary(s => s.StateId);
        var steps = flow.Steps.Where(s => stageOf.ContainsKey(s.State.Id)).ToList();
        Ensure(stages.Count > 0 && steps.Count == stages.Count, "OrderSchedule", Messages.OrderScheduleStatesInvalid);
        var missing = flow.Steps.Select(s => s.State).FirstOrDefault(s => !stageOf.ContainsKey(s.Id)
            && (s == flow.Initial || s == flow.Final || holdsQuantity(s.Id)));
        Ensure(missing is null, "OrderScheduleState", Messages.OrderScheduleStateRequired, missing?.Name ?? "");

        _items.Clear();
        var earliest = orderDate.Date;
        foreach (var (step, index) in steps.Select((s, i) => (s, i)))
        {
            var (_, start, end, vacation) = stageOf[step.State.Id];
            Ensure(start.Date >= earliest && end.Date >= start.Date && vacation >= 0 && vacation <= (end.Date - start.Date).Days,
                "OrderScheduleDates", Messages.OrderScheduleDatesInvalid, step.State.Name);
            _items.Add(new OrderScheduleItem(Id, index + 1, step.State.Id, start.Date, end.Date, vacation));
            earliest = start.Date;
        }
    }
}
