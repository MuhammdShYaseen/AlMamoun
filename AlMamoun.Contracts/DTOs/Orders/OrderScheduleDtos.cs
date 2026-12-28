namespace AlMamoun.Contracts.DTOs.Orders;

/// <summary>مرحلة: متى تكون الطلبية في الحالة.</summary>
public sealed record OrderStageRequest
{
    public required Guid StateId { get; init; }
    public required DateTime StartDate { get; init; }
    /// <summary>آخر يوم. ما بقي في الحالة بعده يُعدّ متأخراً.</summary>
    public required DateTime EndDate { get; init; }
    /// <summary>أيام العطل بين التاريخين.</summary>
    public int VacationDays { get; init; }
}

public sealed record OrderStageResponse(
    int Order, Guid StateId, string StateName, DateTime StartDate, DateTime EndDate, int VacationDays, int WorkDays);

public sealed record OrderDelayRequest
{
    /// <summary>إذا لم يُرسل فهو اليوم.</summary>
    public DateTime? AsOf { get; init; }
    /// <summary>المواد التي تجاوز المرحلة جزء منها. إذا لم يُرسل فمن إعدادات تنبيه الطلبيات (desktop/order-alerts).</summary>
    public bool? PartiallyPassed { get; init; }
    /// <summary>المواد التي لم يتجاوز المرحلة شيء منها.</summary>
    public bool? NeverPassed { get; init; }
}

/// <summary>مادة تأخرت في مرحلة، أو طلبية تأخرت عن موعد التسليم المتفق عليه.</summary>
/// <param name="StateId">null إذا كان التأخر عن موعد التسليم.</param>
/// <param name="Quantity">بالوحدة الأولى.</param>
/// <param name="IsPartiallyPassed">تجاوز المرحلة جزء منها. للمراحل فقط.</param>
/// <param name="IsNew">لم يكن في الحساب السابق.</param>
public sealed record OrderDelayRow(
    Guid OrderId, int OrderNumber, string OrderTypeName, string CustomerName, Guid? StateId, string StateName, Guid? MaterialId, string MaterialName,
    int DelayDays, decimal Quantity, bool IsPartiallyPassed, bool IsNew);
