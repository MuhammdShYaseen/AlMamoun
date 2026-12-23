namespace AlMamoun.Domain.Hospital.Rooms;

/// <summary>نوع غرف. الجدول: hosSiteType000</summary>
public class RoomType : CardEntity
{
    public string ReservationPer { get; private set; } = string.Empty;  // ResPer
    public decimal Price { get; private set; }
    public string Notes { get; private set; } = string.Empty;
    public int MultiPatient { get; private set; }  // bMultiPatient
    public int PricePolicy { get; private set; }

    private RoomType() { }

    public RoomType(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        string? reservationPer = null, decimal? price = null, string? notes = null, int? multiPatient = null,
        int? pricePolicy = null)
    {
        SetCard(code, name, latinName, number, security);
        ReservationPer = Limit(reservationPer, ReservationPer, 250);
        Price = price ?? Price;
        Notes = Limit(notes, Notes, 250);
        MultiPatient = multiPatient ?? MultiPatient;
        PricePolicy = pricePolicy ?? PricePolicy;
    }
}
