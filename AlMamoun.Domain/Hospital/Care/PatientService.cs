namespace AlMamoun.Domain.Hospital.Care;

/// <summary>خدمة مقدمة لمريض. الجدول: hosGeneralTest000</summary>
public class PatientService : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid FileId { get; private set; }  // FileGUID
    public DateTime Date { get; private set; } = NoDate;
    public Guid OperationId { get; private set; }  // OperationGUID
    public decimal Cost { get; private set; }
    public string Notes { get; private set; } = string.Empty;
    public int Security { get; private set; }
    public decimal Discount { get; private set; }
    public int Type { get; private set; }
    public string Result { get; private set; } = string.Empty;
    public Guid AccountId { get; private set; }  // AccGUID
    public Guid EntryId { get; private set; }  // EntryGUID
    public Guid WorkerId { get; private set; }  // WorkerGuid
    public decimal WorkerFee { get; private set; }
    public Guid CurrencyId { get; private set; }  // CurrencyGuid
    public decimal CurrencyRate { get; private set; }  // CurrencyVal

    private PatientService() { }

    public PatientService(Guid fileId)
    {
        FileId = NotEmpty(fileId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, DateTime? date = null, Guid? operationId = null, decimal? cost = null,
        string? notes = null, int? security = null, decimal? discount = null, int? type = null, string? result = null,
        Guid? accountId = null, Guid? entryId = null, Guid? workerId = null, decimal? workerFee = null,
        Guid? currencyId = null, decimal? currencyRate = null)
    {
        Number = number ?? Number;
        Date = date ?? Date;
        OperationId = operationId ?? OperationId;
        Cost = cost ?? Cost;
        Notes = Limit(notes, Notes, 250);
        Security = security ?? Security;
        Discount = discount ?? Discount;
        Type = type ?? Type;
        Result = Limit(result, Result, 250);
        AccountId = accountId ?? AccountId;
        EntryId = entryId ?? EntryId;
        WorkerId = workerId ?? WorkerId;
        WorkerFee = workerFee ?? WorkerFee;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
    }
}
