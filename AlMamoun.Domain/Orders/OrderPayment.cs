namespace AlMamoun.Domain.Orders;

/// <summary>دفعة مجدولة من طلبية. الجدول: OrderPayments000</summary>
public class OrderPayment : AggregateRoot
{
    public Guid OrderId { get; private set; }  // BillGuid
    public int Number { get; private set; }
    public DateTime PayDate { get; private set; } = NoDate;
    /// <summary>بالعملة الأساسية.</summary>
    public decimal Value { get; private set; }
    /// <summary>من صافي الطلبية.</summary>
    public decimal Percentage { get; private set; }

    private OrderPayment() { }

    public OrderPayment(Guid orderId, int number, DateTime payDate, decimal value, decimal percentage)
    {
        OrderId = NotEmpty(orderId);
        Number = number;
        PayDate = payDate.Date;
        Value = value;
        Percentage = percentage;
    }

    /// <summary>يوزّع صافي الطلبية على دفعاتها. فرق التقريب في الأخيرة.</summary>
    /// <param name="total">صافي الطلبية بالعملة الأساسية.</param>
    /// <param name="parts">كل دفعة: تاريخها، ونسبتها من الصافي أو قيمتها بالعملة الأساسية.</param>
    public static IReadOnlyList<OrderPayment> Plan(Guid orderId, decimal total, IEnumerable<(DateTime Date, decimal? Percentage, decimal? Value)> parts)
    {
        var sorted = parts.OrderBy(p => p.Date).ToList();
        Ensure(sorted.Count > 0 && total > 0 && sorted.All(p => p.Percentage is null != p.Value is null && (p.Percentage ?? p.Value) > 0),
            "OrderPayments", Messages.OrderInstallmentsInvalid);
        var values = sorted.ConvertAll(p => p.Value ?? decimal.Round(total * p.Percentage!.Value / 100, 4));
        var difference = total - values.Sum();
        Ensure(Math.Abs(difference) <= 0.01m, "OrderPaymentsTotal", Messages.OrderInstallmentsTotal, values.Sum(), total);
        values[^1] += difference;
        return [.. sorted.Select((p, i) => new OrderPayment(orderId, i + 1, p.Date, values[i], p.Percentage ?? values[i] / total * 100))];
    }

    /// <summary>بعد تعديل الطلبية تبقى حصة كل دفعة من صافيها.</summary>
    public static void Rescale(IReadOnlyList<OrderPayment> payments, decimal total)
    {
        var (old, left) = (payments.Sum(p => p.Value), total);
        foreach (var payment in payments.OrderBy(p => p.Number).SkipLast(1))
            left -= payment.Value = old == 0 ? 0 : decimal.Round(total * payment.Value / old, 4);
        payments.MaxBy(p => p.Number)!.Value = left;
    }
}
