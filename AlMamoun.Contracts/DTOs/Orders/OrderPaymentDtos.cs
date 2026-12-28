namespace AlMamoun.Contracts.DTOs.Orders;

public sealed record OrderPaymentPlanRequest
{
    public required OrderPaymentRule Rule { get; init; }
    /// <summary>الموعد الذي يُحسب منه الاستحقاق. إذا لم يُرسل يبقى كما هو، وهو التسليم المتفق عليه في الطلبية الجديدة.</summary>
    public OrderDateField? DateField { get; init; }
    /// <summary>مع DaysAfterOrderDate.</summary>
    public int? Days { get; init; }
    /// <summary>مع OnFixedDate.</summary>
    public DateTime? Date { get; init; }
    /// <summary>مع Installments: مجموعها صافي الطلبية.</summary>
    public IReadOnlyList<OrderInstallment>? Installments { get; init; }
}

/// <summary>دفعة بنسبة من صافي الطلبية، أو بقيمة. أرسل أحدهما.</summary>
public sealed record OrderInstallment
{
    public required DateTime Date { get; init; }
    public decimal? Percentage { get; init; }
    /// <summary>بعملة الطلبية.</summary>
    public decimal? Value { get; init; }
}

/// <summary>المبالغ بالعملة الأساسية. اقسمها على CurrencyRate لتحصل عليها بعملة الطلبية.</summary>
/// <param name="IsCredit">الطلبية النقدية لا دفعات مجدولة لها.</param>
public sealed record OrderPaymentPlan(
    OrderPaymentRule Rule, OrderDateField DateField, int Days, DateTime? Date, bool IsCredit, decimal NetTotal, decimal CurrencyRate,
    IReadOnlyList<OrderPaymentResponse> Payments);

/// <param name="Settled">ما رُبط بها من السندات والقيود.</param>
public sealed record OrderPaymentResponse(int Number, DateTime DueDate, decimal Percentage, decimal Value, decimal Settled, SettlementState State)
{
    public decimal Remaining => Value - Settled;
}

/// <summary>ربط دفعة قبضت أو صُرفت بدفعة طلبية.</summary>
public sealed record OrderSettlementRequest
{
    /// <summary>رقم دفعة الطلبية.</summary>
    public int PaymentNumber { get; init; } = 1;
    /// <summary>سطر قيد على حساب زبون الطلبية: دائن لطلبيات البيع، ومدين لطلبيات الشراء.</summary>
    public required Guid EntryLineId { get; init; }
    /// <summary>بعملة الحساب. إذا لم يُرسل فأكبر مبلغ ممكن.</summary>
    public decimal? Value { get; init; }
}

public sealed record OrderDueFilter
{
    /// <summary>تاريخ الاستحقاق.</summary>
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    public OrderDirection? Direction { get; init; }
    public Guid? OrderTypeId { get; init; }
    public Guid? CustomerId { get; init; }
    /// <summary>إذا لم تُرسل فما لم يُسدَّد كله: Open وPartial.</summary>
    public IReadOnlyList<SettlementState>? States { get; init; }
}

/// <param name="DaysLeft">الأيام الباقية حتى الاستحقاق، وسالب إذا تأخر.</param>
/// <param name="Value">بالعملة الأساسية.</param>
public sealed record OrderDueRow(
    Guid OrderId, int OrderNumber, Guid OrderTypeId, string OrderTypeName, OrderDirection Direction, Guid CustomerId, string CustomerName,
    int PaymentNumber, int PaymentCount, DateTime DueDate, int DaysLeft, decimal Value, decimal Settled, SettlementState State)
{
    public decimal Remaining => Value - Settled;
}
