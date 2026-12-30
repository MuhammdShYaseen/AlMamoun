using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>ضريبة الفواتير والسندات، والهدايا، والاعتمادات، ومطابقة قيود الفواتير.</summary>
public interface IBillReportService
{
    Task<VatReport> GetVatAsync(VatFilter filter, CancellationToken ct = default);

    /// <summary>أسطر السندات التي فُصلت منها ضريبة.</summary>
    /// <param name="accountId">الحساب وما تحته.</param>
    Task<VoucherTaxReport> GetVoucherTaxAsync(EntryReportFilter filter, Guid? accountId = null, CancellationToken ct = default);

    /// <summary>الأقلام التي فيها هدايا، وقيمتها بأي سعر.</summary>
    Task<BonusReport> GetBonusesAsync(BonusFilter filter, CancellationToken ct = default);

    /// <summary>كلف الاعتمادات المستندية لفواتير المدة وتوزيعها على أقلامها.</summary>
    Task<LetterCostReport> GetLetterCostsAsync(StockReportFilter filter, CancellationToken ct = default);

    /// <summary>الفواتير المرتبطة بغيرها، ومع كل منها ما ارتبط بها.</summary>
    Task<IReadOnlyList<RelatedBillsRow>> GetRelatedAsync(RelatedBillsFilter filter, CancellationToken ct = default);

    /// <summary>مطابقة قيد كل فاتورة مع أقلامها.</summary>
    Task<IReadOnlyList<BillEntryCheckRow>> CheckEntriesAsync(BillEntryCheckFilter filter, CancellationToken ct = default);
}
