namespace AlMamoun.Domain.Exchange.Transfers;

/// <summary>تسليم حوالة عبر وكيل. الجدول: TrnAgentVoucherPay000</summary>
public class AgentTransferPayment : AggregateRoot
{
    public Guid VoucherId { get; private set; }  // VoucherGuid
    public string AgentName { get; private set; } = string.Empty;
    public decimal Wages { get; private set; }
    public Guid CurrencyId { get; private set; }  // CurrencyGuid
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public string Destination { get; private set; } = string.Empty;
    public string AgentVoucherCode { get; private set; } = string.Empty;
    public DateTime Date { get; private set; } = NoDate;
    public string Notes { get; private set; } = string.Empty;

    private AgentTransferPayment() { }

    public AgentTransferPayment(Guid voucherId)
    {
        VoucherId = NotEmpty(voucherId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? agentName = null, decimal? wages = null, Guid? currencyId = null, decimal? currencyRate = null,
        string? destination = null, string? agentVoucherCode = null, DateTime? date = null, string? notes = null)
    {
        AgentName = Limit(agentName, AgentName, 250);
        Wages = wages ?? Wages;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        Destination = Limit(destination, Destination, 250);
        AgentVoucherCode = Limit(agentVoucherCode, AgentVoucherCode, 250);
        Date = date ?? Date;
        Notes = Limit(notes, Notes, 250);
    }
}
