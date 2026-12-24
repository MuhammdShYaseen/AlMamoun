using AlMamoun.Contracts.DTOs.JournalEntries;

namespace AlMamoun.Contracts.DTOs.Vouchers;

/// <summary>سند قبض أو دفع أو يومية.</summary>
public sealed record VoucherRequest
{
    public required Guid TypeId { get; init; }
    public required DateTime Date { get; init; }
    /// <summary>الأسطر دون الحساب الرئيسي، لأن سطوره تُضاف آلياً. المقبوض من زبون دائن، والمدفوع لمورد مدين.</summary>
    public required IReadOnlyList<EntryLineRequest> Lines { get; init; }
    /// <summary>الحساب الرئيسي، مثل الصندوق. إذا لم يُرسل يؤخذ حساب النمط الافتراضي.</summary>
    public Guid? AccountId { get; init; }
    public string? Notes { get; init; }
    public Guid? CurrencyId { get; init; }
    public decimal? CurrencyRate { get; init; }
    public Guid? BranchId { get; init; }
}

/// <summary>المبالغ في قيد السند: IJournalEntryService.GetByDocumentAsync.</summary>
public sealed record VoucherResponse(
    Guid Id, int Number, DateTime Date, Guid TypeId, string TypeName, Guid AccountId, string Notes,
    Guid CurrencyId, decimal CurrencyRate);
