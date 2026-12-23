namespace AlMamoun.Domain.Cheques;

/// <summary>حدث في سجل الشيك. الجدول: ChequeHistory000</summary>
public class ChequeHistoryEntry : Entity
{
    public int Number { get; private set; }
    public Guid ChequeId { get; private set; }  // ChequeGUID
    public DateTime Date { get; private set; } = NoDate;
    public ChequeState State { get; private set; }
    public ChequeEvent EventNumber { get; private set; }
    public int EntryNumber { get; private set; }
    public Guid DebitAccount { get; private set; }
    public Guid CreditAccount { get; private set; }
    public decimal EventValue { get; private set; }  // EventVal
    public int EntryRelationType { get; private set; }  // EntryRelType
    public Guid EntryId { get; private set; }  // EntryGUID
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public Guid ChequeCollectionId { get; private set; }  // ColChGuid
    public decimal ExchangeRatesValue { get; private set; }
    public Guid CostDebit { get; private set; }
    public Guid CostCredit { get; private set; }

    private ChequeHistoryEntry() { }

    public ChequeHistoryEntry(
        ChequeEvent eventNumber, ChequeState state, DateTime date, int? entryNumber = null, Guid? debitAccount = null,
        Guid? creditAccount = null, decimal? eventValue = null, int? entryRelationType = null, Guid? entryId = null,
        Guid? currencyId = null, decimal? currencyRate = null, Guid? chequeCollectionId = null,
        decimal? exchangeRatesValue = null, Guid? costDebit = null, Guid? costCredit = null)
    {
        EventNumber = eventNumber;
        State = state;
        Date = date;
        EntryNumber = entryNumber ?? EntryNumber;
        DebitAccount = debitAccount ?? DebitAccount;
        CreditAccount = creditAccount ?? CreditAccount;
        EventValue = eventValue ?? EventValue;
        EntryRelationType = entryRelationType ?? EntryRelationType;
        EntryId = entryId ?? EntryId;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        ChequeCollectionId = chequeCollectionId ?? ChequeCollectionId;
        ExchangeRatesValue = exchangeRatesValue ?? ExchangeRatesValue;
        CostDebit = costDebit ?? CostDebit;
        CostCredit = costCredit ?? CostCredit;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ChequeId = parentId;
        Number = number;
    }
}
