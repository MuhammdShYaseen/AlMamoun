namespace AlMamoun.Contracts.DTOs.JournalEntries;

/// <summary>سطر قيد أو سند. إما مدين أو دائن، بعملة المستند.</summary>
public sealed record EntryLineRequest
{
    public required Guid AccountId { get; init; }
    public decimal Debit { get; init; }
    public decimal Credit { get; init; }
    public string? Notes { get; init; }
    public Guid? CostCenterId { get; init; }
    /// <summary>الحساب المقابل. إذا لم يُرسل يُستنتج عند الترحيل حين يكون واضحاً.</summary>
    public Guid? ContraAccountId { get; init; }
}

/// <summary>قيد يومية يدوي.</summary>
public sealed record JournalEntryRequest
{
    public required DateTime Date { get; init; }
    public required IReadOnlyList<EntryLineRequest> Lines { get; init; }
    public string? Notes { get; init; }
    /// <summary>إذا لم تُرسل فهي العملة الأساسية.</summary>
    public Guid? CurrencyId { get; init; }
    /// <summary>إذا لم يُرسل يؤخذ سعر العملة بتاريخ القيد.</summary>
    public decimal? CurrencyRate { get; init; }
    public Guid? BranchId { get; init; }
    /// <summary>الترحيل يحدّث أرصدة الحسابات.</summary>
    public bool Post { get; init; } = true;
}

public sealed record EntryLineResponse(
    int Number, Guid AccountId, string AccountCode, string AccountName, decimal Debit, decimal Credit, string Notes,
    Guid CostCenterId, Guid ContraAccountId);

/// <summary>المبالغ بالعملة الأساسية. اقسمها على CurrencyRate لتحصل عليها بعملة القيد.</summary>
/// <param name="SourceId">المستند الذي ولّد القيد، أو Guid.Empty للقيد اليدوي.</param>
public sealed record JournalEntryResponse(
    Guid Id, int Number, DateTime Date, string Notes, decimal Debit, decimal Credit, bool IsPosted,
    Guid CurrencyId, decimal CurrencyRate, Guid SourceId, string SourceType, IReadOnlyList<EntryLineResponse> Lines);

public sealed record JournalEntrySummary(
    Guid Id, int Number, DateTime Date, string Notes, decimal Debit, decimal Credit, bool IsPosted);
