using System.ComponentModel.DataAnnotations;

namespace AlMamoun.Contracts.DTOs.Closing;

/// <summary>ما لم يكتمل قبل تاريخ الإيقاف المقترح. بعد الإغلاق لا يمكن إكماله.</summary>
/// <param name="BillsWithoutEntry">فواتير يولّد نمطها قيداً ولم يولَّد.</param>
public sealed record ClosingCheck(DateTime StopDate, int UnpostedEntries, int UnpostedBills, int BillsWithoutEntry)
{
    public bool IsReady => UnpostedEntries + UnpostedBills + BillsWithoutEntry == 0;
}

/// <summary>ترحيل ما لم يُرحّل من قيود مدة، دفعة واحدة.</summary>
public sealed record PostEntriesRequest
{
    public required DateTime From { get; init; }
    public required DateTime To { get; init; }
    /// <summary>أنماط الفواتير والسندات والأوراق المالية التي تُرحّل قيودها. إذا لم تُرسل فكلها.</summary>
    public IReadOnlyList<Guid>? TypeIds { get; init; }
    /// <summary>قيود اليومية التي لا مستند لها.</summary>
    public bool IncludeManual { get; init; } = true;
}

public sealed record PostEntriesResult(int Posted, IReadOnlyList<DomainWarning> Warnings);

/// <summary>إقفال الحسابات التي تصب في حساب ختامي، مثل الأرباح والخسائر، في حساب واحد.</summary>
public sealed record ClosingEntryRequest
{
    /// <summary>تُقفل كل الحسابات التي تصب فيه أو في حساب ختامي تحته.</summary>
    [Required]
    public Guid FinalAccountId { get; init; }
    /// <summary>الحساب الذي ينتقل إليه الناتج. إذا لم يُرسل فهو ProfitAccountId في إعدادات الملف.</summary>
    public Guid? TargetAccountId { get; init; }
    /// <summary>أول الحركات. وتركه يعني كل ما قبل To.</summary>
    public DateTime? From { get; init; }
    /// <summary>آخر الحركات، وهو تاريخ القيد.</summary>
    public required DateTime To { get; init; }
    /// <summary>حركات فرع واحد، والقيد فيه. وتركه يعني كل الفروع، والقيد في الفرع الافتراضي.</summary>
    public Guid? BranchId { get; init; }
    /// <summary>نمط السند الذي يُسجّل فيه القيد. وتركه يعني قيد يومية مرحّلاً.</summary>
    public Guid? VoucherTypeId { get; init; }
    public string? Notes { get; init; }
}

/// <summary>سطر يصفّر رصيد حساب، بالعملة الأساسية.</summary>
public sealed record ClosingLine(
    Guid AccountId, string AccountCode, string AccountName, Guid CostCenterId, Guid CurrencyId, decimal CurrencyRate, decimal Debit, decimal Credit);

/// <param name="Result">ناتج الإقفال: موجب للربح وسالب للخسارة.</param>
public sealed record ClosingPreview(Guid TargetAccountId, IReadOnlyList<ClosingLine> Lines, decimal Result);
