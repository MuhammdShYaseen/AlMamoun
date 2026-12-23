namespace AlMamoun.Domain.Accounting.JournalEntries;

/// <summary>سطر قيد قبل اعتماده. المبلغ موجب للمدين وسالب للدائن.</summary>
internal sealed record EntryLineDraft(Guid AccountId, decimal Amount)
{
    /// <summary>ترتيب مجموعة الأسطر داخل القيد، ثم رقم القلم داخل المجموعة.</summary>
    public int Group { get; init; }
    public int Index { get; init; }

    public DateTime Date { get; init; } = Entity.NoDate;
    public string Notes { get; init; } = string.Empty;
    public Guid CurrencyId { get; init; }
    public decimal CurrencyRate { get; init; }
    public string Class { get; init; } = string.Empty;
    public int VendorNumber { get; init; }
    public int SalesmanNumber { get; init; }
    public Guid CostCenterId { get; init; }
    public Guid ContraAccountId { get; init; }
    public Guid BillItemId { get; init; }

    private const int NotesLength = 1000;

    public JournalEntryLine ToLine() => new(AccountId, Date,
        debit: Math.Max(Amount, 0), credit: Math.Max(-Amount, 0),
        notes: Notes.Length <= NotesLength ? Notes : Notes[..NotesLength],
        currencyRate: CurrencyRate, @class: Class, vendorNumber: VendorNumber, salesmanNumber: SalesmanNumber,
        currencyId: CurrencyId, costCenterId: CostCenterId, contraAccountId: ContraAccountId, billItemId: BillItemId);
}
