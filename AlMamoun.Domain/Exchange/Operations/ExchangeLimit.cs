namespace AlMamoun.Domain.Exchange.Operations;

/// <summary>حد عمليات صرافة. الجدول: ExchangeProcessConditions000</summary>
public class ExchangeLimit : AggregateRoot
{
    public int Number { get; private set; }
    public DateTime FromDate { get; private set; } = NoDate;
    public DateTime ToDate { get; private set; } = NoDate;
    public int ProcessCount { get; private set; }  // ProcessCnt
    public int LinkOption { get; private set; }
    public decimal TotalAllowedAmounts { get; private set; }
    public Guid MyId { get; private set; }  // MyGuid

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, DateTime? fromDate = null, DateTime? toDate = null, int? processCount = null,
        int? linkOption = null, decimal? totalAllowedAmounts = null, Guid? myId = null)
    {
        Number = number ?? Number;
        FromDate = fromDate ?? FromDate;
        ToDate = toDate ?? ToDate;
        ProcessCount = processCount ?? ProcessCount;
        LinkOption = linkOption ?? LinkOption;
        TotalAllowedAmounts = totalAllowedAmounts ?? TotalAllowedAmounts;
        MyId = myId ?? MyId;
    }
}
