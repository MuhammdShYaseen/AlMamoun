namespace AlMamoun.Contracts.DTOs.Reports;

/// <summary>الحسابات التي عملة بطاقتها أجنبية، ورصيدها كله حتى Until.</summary>
public record ExchangeDifferenceFilter
{
    /// <summary>إذا لم يُرسل فاليوم. السعر سعر هذا اليوم، وهو تاريخ القيد أيضاً.</summary>
    public DateTime? Until { get; init; }
    public Guid? AccountId { get; init; }
    /// <summary>حسابات هذه العملة وحدها.</summary>
    public Guid? CurrencyId { get; init; }
    /// <summary>المركز وما تحته. ويُسجّل القيد عليه.</summary>
    public Guid? CostCenterId { get; init; }
    /// <summary>فرق كل مركز كلفة وحده، ويُسجّل عليه.</summary>
    public bool PerCostCenter { get; init; }
    public Guid? BranchId { get; init; }
    public EntryPosting Posting { get; init; }
    /// <summary>الحسابات التي لا فرق عليها أيضاً.</summary>
    public bool ShowAll { get; init; }
    /// <summary>أسطر القيود وفرق كل منها.</summary>
    public bool WithLines { get; init; }
}

/// <param name="OwnAmount">بعملة الحساب: موجب للمدين.</param>
public sealed record ExchangeDifferenceLine(Guid EntryId, int EntryNumber, DateTime Date, decimal Debit, decimal Credit, decimal OwnAmount, decimal Difference);

/// <param name="Debit">بالعملة الأساسية.</param>
/// <param name="OwnBalance">بعملة الحساب.</param>
/// <param name="Rate">السعر في Until.</param>
/// <param name="Difference">OwnBalance بسعر اليوم ناقص الرصيد الأساسي: الموجب ربح.</param>
public sealed record ExchangeDifferenceRow(
    Guid AccountId, string Code, string Name, Guid CostCenterId, string CostCenterName, Guid CurrencyId, string CurrencyCode, decimal Debit, decimal Credit, decimal OwnBalance,
    decimal Rate, decimal Difference, IReadOnlyList<ExchangeDifferenceLine> Lines)
{
    public decimal Balance => Debit - Credit;
}

/// <summary>قيد يسجّل الفروق نفسها التي في التقرير، ولا يغيّر الأرصدة بعملات الحسابات.</summary>
public sealed record ExchangeDifferenceEntryRequest : ExchangeDifferenceFilter
{
    public required Guid ProfitAccountId { get; init; }
    public required Guid LossAccountId { get; init; }
    public string? Notes { get; init; }
    public bool Post { get; init; } = true;
}
