namespace AlMamoun.Contracts.DTOs.Orders;

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record OrderStateRequest
{
    /// <summary>للإضافة فقط.</summary>
    public OrderDirection Direction { get; init; } = OrderDirection.Sales;
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    /// <summary>ما يُولّد عند نقل كمية إلى الحالة. ثابت بعد أول كمية تصل إليها.</summary>
    public OrderStateOperation? Operation { get; init; }
    /// <summary>النمط المقترح لما يُولّد: نمط فاتورة، أو نمط إخراج المناقلة. Guid.Empty يلغيه.</summary>
    public Guid? GeneratedTypeId { get; init; }
    /// <summary>لا يُسمح بتغيير النمط عند التوليد.</summary>
    public bool? IsGeneratedTypeFixed { get; init; }
    /// <summary>الكمية التي تصل إلى الحالة تُعدّ منجزة من الطلبية.</summary>
    public bool? CountsAsCompleted { get; init; }
}

public sealed record OrderStateResponse(
    Guid Id, OrderDirection Direction, int Sequence, string Name, string LatinName, OrderStateOperation Operation,
    Guid GeneratedTypeId, bool IsGeneratedTypeFixed, bool CountsAsCompleted);

/// <summary>كل حالات الجهة، بترتيبها الجديد.</summary>
public sealed record OrderStateSequenceRequest(OrderDirection Direction, IReadOnlyList<Guid> StateIds);
