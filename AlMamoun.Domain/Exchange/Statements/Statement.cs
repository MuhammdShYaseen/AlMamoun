namespace AlMamoun.Domain.Exchange.Statements;

/// <summary>كشف حوالات. الجدول: TrnStatement000</summary>
public class Statement : AggregateRoot, IBranchCard
{
    public int Number { get; private set; }
    public Guid TypeId { get; private set; }  // TypeGUID
    public string Code { get; private set; } = string.Empty;
    public string IncomingStatement { get; private set; } = string.Empty;
    public string FaxNo { get; private set; } = string.Empty;
    public string SignerName { get; private set; } = string.Empty;
    public decimal Total { get; private set; }
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public Guid CurrencyId2 { get; private set; }  // CurrencyGUID2
    public decimal CurrencyRate2 { get; private set; }  // CurrencyVal2
    public DateTime Date { get; private set; } = NoDate;
    public Guid CustomerId { get; private set; }  // CustomerGuid
    public DateTime DueDate { get; private set; } = NoDate;
    public string Notes { get; private set; } = string.Empty;
    public long BranchMask { get; private set; }  // branchMask
    public int Security { get; private set; }
    public decimal TotalInCurrency2 { get; private set; }  // TotalInCur2
    public Guid Branch { get; private set; }
    public int IsGenerated { get; private set; }  // IsGeneratd
    public Guid SourceAccount { get; private set; }  // SourceAcc
    public Guid DestinationAccount { get; private set; }  // DestAcc
    public string CheckKey { get; private set; } = string.Empty;
    public Guid OfficeId { get; private set; }  // OfficeGuid
    public Guid ReceiverOffice { get; private set; }  // RecieverOffice
    public Guid OutStatementType { get; private set; }
    public int OutStatementNumber { get; private set; }
    public Guid TransferCurrencyId { get; private set; }  // TransferCurrencyGuid
    public decimal TransferCurrencyRate { get; private set; }  // TransferCurrencyVal

    private Statement() { }

    public Statement(Guid typeId)
    {
        TypeId = NotEmpty(typeId);
    }

    public void SetBranches(long mask) => BranchMask = mask;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? code = null, string? incomingStatement = null, string? faxNo = null,
        string? signerName = null, decimal? total = null, Guid? currencyId = null, decimal? currencyRate = null,
        Guid? currencyId2 = null, decimal? currencyRate2 = null, DateTime? date = null, Guid? customerId = null,
        DateTime? dueDate = null, string? notes = null, long? branchMask = null, int? security = null,
        decimal? totalInCurrency2 = null, Guid? branch = null, int? isGenerated = null, Guid? sourceAccount = null,
        Guid? destinationAccount = null, string? checkKey = null, Guid? officeId = null, Guid? receiverOffice = null,
        Guid? outStatementType = null, int? outStatementNumber = null, Guid? transferCurrencyId = null,
        decimal? transferCurrencyRate = null)
    {
        Number = number ?? Number;
        Code = Limit(code, Code, 100);
        IncomingStatement = Limit(incomingStatement, IncomingStatement, 100);
        FaxNo = Limit(faxNo, FaxNo, 100);
        SignerName = Limit(signerName, SignerName, 100);
        Total = total ?? Total;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        CurrencyId2 = currencyId2 ?? CurrencyId2;
        CurrencyRate2 = currencyRate2 ?? CurrencyRate2;
        Date = date ?? Date;
        CustomerId = customerId ?? CustomerId;
        DueDate = dueDate ?? DueDate;
        Notes = Limit(notes, Notes, 100);
        BranchMask = branchMask ?? BranchMask;
        Security = security ?? Security;
        TotalInCurrency2 = totalInCurrency2 ?? TotalInCurrency2;
        Branch = branch ?? Branch;
        IsGenerated = isGenerated ?? IsGenerated;
        SourceAccount = sourceAccount ?? SourceAccount;
        DestinationAccount = destinationAccount ?? DestinationAccount;
        CheckKey = Limit(checkKey, CheckKey, 250);
        OfficeId = officeId ?? OfficeId;
        ReceiverOffice = receiverOffice ?? ReceiverOffice;
        OutStatementType = outStatementType ?? OutStatementType;
        OutStatementNumber = outStatementNumber ?? OutStatementNumber;
        TransferCurrencyId = transferCurrencyId ?? TransferCurrencyId;
        TransferCurrencyRate = transferCurrencyRate ?? TransferCurrencyRate;
    }

    private readonly List<StatementItem> _items = [];

    public IReadOnlyList<StatementItem> Items => _items;

    public void AddItem(StatementItem item)
    {
        item.AttachTo(Id, _items.Count == 0 ? 1 : _items.Max(x => x.Number) + 1);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);
}
