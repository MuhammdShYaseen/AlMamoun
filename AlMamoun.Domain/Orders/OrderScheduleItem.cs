namespace AlMamoun.Domain.Orders;

/// <summary>مرحلة في الجدول الزمني لطلبية. الجدول: OrderTimeScheduleItems000</summary>
public class OrderScheduleItem : Entity
{
    public Guid ScheduleId { get; private set; }  // OTSParent
    public int Order { get; private set; }
    public Guid StateId { get; private set; }  // StateGUID
    public DateTime StartDate { get; private set; } = NoDate;
    /// <summary>آخر يوم تبقى فيه الكميات في هذه الحالة.</summary>
    public DateTime EndDate { get; private set; } = NoDate;
    /// <summary>أيام العطل بين التاريخين.</summary>
    public int VacationDays { get; private set; }
    /// <summary>أيام العمل: ما بين التاريخين دون العطل. مستنتج من الاسم.</summary>
    public int WorkDays { get; private set; }  // ResultDays

    private OrderScheduleItem() { }

    internal OrderScheduleItem(Guid scheduleId, int order, Guid stateId, DateTime start, DateTime end, int vacationDays)
    {
        ScheduleId = scheduleId;
        Order = order;
        StateId = stateId;
        StartDate = start;
        EndDate = end;
        VacationDays = vacationDays;
        WorkDays = (end - start).Days + 1 - vacationDays;
    }
}
