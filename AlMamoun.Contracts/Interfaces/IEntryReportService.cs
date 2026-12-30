using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>أرصدة القيود ودفاترها حسب مركز الكلفة أو الفرع أو العملة أو غيرها. ما يخص الحسابات وحدها في IAccountReportService.</summary>
public interface IEntryReportService
{
    /// <summary>الأرصدة والحركة حسب أي أبعاد، وعلى فترات إذا طُلبت.</summary>
    Task<EntryBalancesReport> GetBalancesAsync(EntryBalancesFilter filter, CancellationToken ct = default);

    /// <summary>أسطر كل مركز كلفة، أو كل عملة أو فرع، مع رصيدها المتراكم.</summary>
    Task<IReadOnlyList<EntryLedgerGroup>> GetLedgerAsync(EntryLedgerFilter filter, CancellationToken ct = default);
}
