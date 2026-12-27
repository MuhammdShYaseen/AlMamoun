namespace AlMamoun.Domain.Orders;

/// <summary>حالات نمط طلبيات بترتيبها. الطلبية تبدأ في أولها، وتنتهي حين تصل كمياتها إلى آخرها.</summary>
public sealed class OrderStateFlow
{
    public sealed record Step(OrderState State, OrderTypeState Link);

    public IReadOnlyList<Step> Steps { get; }

    /// <summary>المصدر: fnGetInitialState</summary>
    public OrderState? Initial => Steps.Count > 0 ? Steps[0].State : null;

    /// <summary>المصدر: fnGetFinalState</summary>
    public OrderState? Final => Steps.OrderByDescending(s => s.Link.StateOrder).ThenByDescending(s => s.State.Sequence).FirstOrDefault()?.State;

    public OrderStateFlow(IEnumerable<OrderState> states, IEnumerable<OrderTypeState> links)
    {
        var stateOf = states.ToDictionary(s => s.Id);
        Steps = [.. links.Where(l => l.Selected && stateOf.ContainsKey(l.OrderStateId))
            .Select(l => new Step(stateOf[l.OrderStateId], l)).OrderBy(s => s.State.Sequence)];
    }

    /// <summary>حالة من حالات النمط.</summary>
    /// <param name="typeName">للرسالة.</param>
    public OrderState Require(Guid stateId, string typeName) => Steps.FirstOrDefault(s => s.State.Id == stateId)?.State
        ?? throw new DomainException("OrderState", Messages.OrderStateNotInType, typeName);

    /// <summary>
    /// يفحص اتجاه النقل. الكمية التي خرجت بفاتورة أو مناقلة لا تعود من هنا، لأن المستند يبقى، بل بحذفه.
    /// </summary>
    public void EnsureCanMove(OrderState from, OrderState to)
    {
        if (from.Id == to.Id)
            throw new DomainException("OrderState", Messages.OrderMoveSameState, from.Name);
        if (to.Operation == OrderStateOperation.Manufacturing)
            throw new DomainException("OrderManufacturing", Messages.OrderManufacturingNotSupported, to.Name);
        if (Steps.Select(s => s.State).FirstOrDefault(s =>
                s.Sequence > to.Sequence && s.Sequence <= from.Sequence && s.Operation != OrderStateOperation.None) is { } generated)
            throw new DomainException("OrderMoveBack", Messages.OrderMoveBackOverBill, generated.Name);
    }

    /// <summary>يكتب موقع كل حالة في النمط حسب ترتيب الحالات، حتى يتفق عليه كل من يقرؤه.</summary>
    public void Renumber()
    {
        foreach (var (step, index) in Steps.Select((s, i) => (s, i)))
            step.Link.MoveTo(index + 1);
    }
}
