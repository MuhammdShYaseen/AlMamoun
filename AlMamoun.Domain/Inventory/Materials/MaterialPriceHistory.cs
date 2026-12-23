namespace AlMamoun.Domain.Inventory.Materials;

/// <summary>سجل أسعار المادة. الجدول: MaterialPriceHistory000</summary>
/// <remarks>لا يوجد عمود GUID في هذا الجدول: المعرّف Id غير مخزّن فيه.</remarks>
public class MaterialPriceHistory : AggregateRoot
{
    public Guid MaterialId { get; private set; }  // MatGuid
    public DateTime Date { get; private set; } = NoDate;
    public decimal Whole { get; private set; }
    public decimal Half { get; private set; }
    public decimal Retail { get; private set; }
    public decimal EndUser { get; private set; }
    public decimal Export { get; private set; }
    public int Vendor { get; private set; }  // Vendor (float)
    public decimal Whole2 { get; private set; }
    public decimal Half2 { get; private set; }
    public decimal Retail2 { get; private set; }
    public decimal EndUser2 { get; private set; }
    public decimal Export2 { get; private set; }
    public decimal Vendor2 { get; private set; }
    public decimal Whole3 { get; private set; }
    public decimal Half3 { get; private set; }
    public decimal Retail3 { get; private set; }
    public decimal EndUser3 { get; private set; }
    public decimal Export3 { get; private set; }
    public decimal Vendor3 { get; private set; }

    private MaterialPriceHistory() { }

    public MaterialPriceHistory(Guid materialId, DateTime date)
    {
        MaterialId = NotEmpty(materialId);
        Date = date;
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        decimal? whole = null, decimal? half = null, decimal? retail = null, decimal? endUser = null,
        decimal? export = null, int? vendor = null, decimal? whole2 = null, decimal? half2 = null,
        decimal? retail2 = null, decimal? endUser2 = null, decimal? export2 = null, decimal? vendor2 = null,
        decimal? whole3 = null, decimal? half3 = null, decimal? retail3 = null, decimal? endUser3 = null,
        decimal? export3 = null, decimal? vendor3 = null)
    {
        Whole = whole ?? Whole;
        Half = half ?? Half;
        Retail = retail ?? Retail;
        EndUser = endUser ?? EndUser;
        Export = export ?? Export;
        Vendor = vendor ?? Vendor;
        Whole2 = whole2 ?? Whole2;
        Half2 = half2 ?? Half2;
        Retail2 = retail2 ?? Retail2;
        EndUser2 = endUser2 ?? EndUser2;
        Export2 = export2 ?? Export2;
        Vendor2 = vendor2 ?? Vendor2;
        Whole3 = whole3 ?? Whole3;
        Half3 = half3 ?? Half3;
        Retail3 = retail3 ?? Retail3;
        EndUser3 = endUser3 ?? EndUser3;
        Export3 = export3 ?? Export3;
        Vendor3 = vendor3 ?? Vendor3;
    }
}
