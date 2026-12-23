namespace AlMamoun.Domain.Hospital.Rooms;

/// <summary>غرفة في الحجز. الجدول: HosReservationDetails000</summary>
public class ReservationItem : AggregateRoot
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid SiteId { get; private set; }  // SiteGuid
    public Guid PatientId { get; private set; }  // PatientGuid
    public DateTime FromDate { get; private set; } = NoDate;
    public DateTime ToDate { get; private set; } = NoDate;
    public decimal Pay { get; private set; }
    public decimal Discount { get; private set; }
    public string Notes { get; private set; } = string.Empty;
    public Guid FileId { get; private set; }  // FileGuid
    public Guid PayId { get; private set; }  // PayGuid
    public Guid CurrencyId { get; private set; }  // CurrencyGuid
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public int IsConfirm { get; private set; }
    public DateTime CancelDate { get; private set; } = NoDate;  // CancleDate

    private ReservationItem() { }

    public ReservationItem(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? siteId = null, Guid? patientId = null, DateTime? fromDate = null, DateTime? toDate = null,
        decimal? pay = null, decimal? discount = null, string? notes = null, Guid? fileId = null, Guid? payId = null,
        Guid? currencyId = null, decimal? currencyRate = null, int? isConfirm = null, DateTime? cancelDate = null)
    {
        SiteId = siteId ?? SiteId;
        PatientId = patientId ?? PatientId;
        FromDate = fromDate ?? FromDate;
        ToDate = toDate ?? ToDate;
        Pay = pay ?? Pay;
        Discount = discount ?? Discount;
        Notes = Limit(notes, Notes, 100);
        FileId = fileId ?? FileId;
        PayId = payId ?? PayId;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        IsConfirm = isConfirm ?? IsConfirm;
        CancelDate = cancelDate ?? CancelDate;
    }
}
