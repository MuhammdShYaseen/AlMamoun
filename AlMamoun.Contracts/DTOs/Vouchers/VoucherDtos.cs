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

/// <summary>نمط السند. في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record VoucherTypeRequest
{
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    /// <summary>الحساب الرئيسي الافتراضي، مثل الصندوق.</summary>
    public Guid? DefaultAccountId { get; init; }
    /// <summary>true: لكل سطر سطر مقابل على الحساب الرئيسي. false: سطر واحد بالمجموع.</summary>
    public bool? Detailed { get; init; }
    public bool? AutoPost { get; init; }
    public bool? ForceCostCenter { get; init; }
    /// <summary>هل يُكتب مركز الكلفة على سطر الحساب الرئيسي أيضاً؟</summary>
    public bool? CostForBothAccounts { get; init; }
    /// <summary>هل تُفصل الضريبة من المبلغ للحسابات التي لها ضريبة؟</summary>
    public bool? UsesVat { get; init; }
}

public sealed record VoucherTypeResponse(
    Guid Id, string Name, string LatinName, Guid DefaultAccountId, bool Detailed, bool AutoPost, bool ForceCostCenter, bool UsesVat);
