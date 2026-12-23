namespace AlMamoun.Domain.Orders;

/// <summary>مرحلة في جدولة الطلب. الجدول: OrderTimeScheduleItems000</summary>
public class OrderScheduleItem : Entity
{
    public Guid ScheduleId { get; private set; }  // OTSParent
    public int Order { get; private set; }
    public Guid StateId { get; private set; }  // StateGUID
    public DateTime StartDate { get; private set; } = NoDate;
    public DateTime EndDate { get; private set; } = NoDate;
    public int VacationDays { get; private set; }
    public int ResultDays { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? order = null, Guid? stateId = null, DateTime? startDate = null, DateTime? endDate = null,
        int? vacationDays = null, int? resultDays = null)
    {
        Order = order ?? Order;
        StateId = stateId ?? StateId;
        StartDate = startDate ?? StartDate;
        EndDate = endDate ?? EndDate;
        VacationDays = vacationDays ?? VacationDays;
        ResultDays = resultDays ?? ResultDays;
    }

    internal void AttachTo(Guid parentId)
    {
        ScheduleId = parentId;
    }
}
