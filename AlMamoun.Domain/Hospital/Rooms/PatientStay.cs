namespace AlMamoun.Domain.Hospital.Rooms;

/// <summary>إقامة مريض. الجدول: hosStay000</summary>
public class PatientStay : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid FileId { get; private set; }  // FileGUID
    public DateTime StartDate { get; private set; } = NoDate;
    public DateTime EndDate { get; private set; } = NoDate;
    public decimal Cost { get; private set; }
    public decimal OtherCost { get; private set; }
    public decimal Discount { get; private set; }
    public string Notes { get; private set; } = string.Empty;
    public int Security { get; private set; }
    public Guid SiteId { get; private set; }  // SiteGuid
    public Guid AccountId { get; private set; }  // AccGuid
    public bool IsAuto { get; private set; }
    public Guid BedId { get; private set; }  // BedGuid
    public Guid EntryId { get; private set; }  // EntryGuid
    public Guid CurrencyId { get; private set; }  // CurrencyGuid
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public int PersonCount { get; private set; }

    private PatientStay() { }

    public PatientStay(Guid fileId, Guid siteId)
    {
        FileId = NotEmpty(fileId);
        SiteId = NotEmpty(siteId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, DateTime? startDate = null, DateTime? endDate = null, decimal? cost = null,
        decimal? otherCost = null, decimal? discount = null, string? notes = null, int? security = null,
        Guid? accountId = null, bool? isAuto = null, Guid? bedId = null, Guid? entryId = null,
        Guid? currencyId = null, decimal? currencyRate = null, int? personCount = null)
    {
        Number = number ?? Number;
        StartDate = startDate ?? StartDate;
        EndDate = endDate ?? EndDate;
        Cost = cost ?? Cost;
        OtherCost = otherCost ?? OtherCost;
        Discount = discount ?? Discount;
        Notes = Limit(notes, Notes, 250);
        Security = security ?? Security;
        AccountId = accountId ?? AccountId;
        IsAuto = isAuto ?? IsAuto;
        BedId = bedId ?? BedId;
        EntryId = entryId ?? EntryId;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        PersonCount = personCount ?? PersonCount;
    }
}
