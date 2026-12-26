namespace AlMamoun.Domain.Inventory.Costing;

/// <summary>كمية دخلت بتاريخ صلاحية، وما بقي منها.</summary>
/// <param name="Source">حركة الدخول، أو حركة الخروج إذا كان الباقي سالباً: كمية خرجت ولم تدخل.</param>
public sealed record ExpiryBatch(StockMovement Source, decimal Remaining)
{
    public DateTime ExpireDate => Source.ExpireDate;
}

/// <summary>ما أُخذ من دفعة لقلم إخراج.</summary>
public sealed record ExpiryIssue(StockMovement Movement, DateTime ExpireDate, decimal Quantity);

/// <summary>
/// يوزّع ما خرج على ما دخل: القلم الذي له تاريخ يأخذ من دفعات تاريخه، والذي بلا تاريخ يأخذ من الأقرب انتهاءً بين ما دخل قبله.
/// المصدر: repMatExpireDate2 و prcMatExpireNotification.
/// </summary>
public static class ExpiryStock
{
    /// <param name="movements">حركات مادة واحدة في مستودع واحد، مرتبة.</param>
    public static (List<ExpiryBatch> Batches, List<ExpiryIssue> Issues) Allocate(IEnumerable<StockMovement> movements)
    {
        var all = movements.ToList();
        var inputs = all.FindAll(m => m.IsInput && m.Moved > 0);
        var remaining = inputs.ConvertAll(m => m.Moved);
        var nearest = Enumerable.Range(0, inputs.Count).OrderBy(i => inputs[i].ExpireDate).ToList();
        var issues = new List<ExpiryIssue>();
        var missing = new List<ExpiryBatch>();

        // ما له تاريخ يحجز دفعاته أولاً، حتى لا يأخذها ما ليس له تاريخ
        foreach (var output in all.Where(m => !m.IsInput).OrderBy(m => m.ExpireDate == Entity.NoDate))
        {
            var left = output.Moved;
            foreach (var i in nearest)
            {
                if (left <= 0)
                    break;
                if (remaining[i] <= 0 || inputs[i].Date.Date > output.Date.Date
                    || (output.ExpireDate != Entity.NoDate && inputs[i].ExpireDate != output.ExpireDate))
                    continue;
                var taken = Math.Min(left, remaining[i]);
                remaining[i] -= taken;
                left -= taken;
                issues.Add(new ExpiryIssue(output, inputs[i].ExpireDate, taken));
            }
            if (left > Tolerance.Quantity)
                missing.Add(new ExpiryBatch(output, -left));
        }
        return ([.. inputs.Select((m, i) => new ExpiryBatch(m, remaining[i])).Where(b => b.Remaining > Tolerance.Quantity), .. missing], issues);
    }
}
