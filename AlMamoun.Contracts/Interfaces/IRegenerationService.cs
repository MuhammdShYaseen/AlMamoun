using AlMamoun.Contracts.DTOs.Maintenance;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>
/// إعادة حساب ما يُشتق من المستندات: المخزون والأرباح من الفواتير، والقيود من مستنداتها. خذ نسخة احتياطية قبلها.
/// توليد القيود يعالج كل مستند وحده: ما يفشل يبقى كما كان ويرد في Skipped.
/// </summary>
public interface IRegenerationService
{
    /// <summary>ما سيغيّره RebuildStockAsync، دون تغييره.</summary>
    Task<StockRebuildResult> CheckStockAsync(bool resetsUnmovedPrices = false, CancellationToken ct = default);

    /// <summary>يعيد ترحيل كل الفواتير من أولها: كميات المواد والمستودعات والوسطي وآخر سعر وأعلى سعر وأرباح الفواتير وآخر أسعار الزبائن.</summary>
    /// <param name="resetsUnmovedPrices">يصفّر أسعار المواد التي لا فاتورة تعطيها سعراً، ولو أُدخلت يدوياً.</param>
    Task<StockRebuildResult> RebuildStockAsync(bool resetsUnmovedPrices = false, CancellationToken ct = default);

    /// <summary>يعيد توليد قيود الفواتير بأرقامها، ويولّد الناقص منها إذا كان نمطها يولّد القيد آلياً.</summary>
    Task<RegenerationResult> RegenerateBillEntriesAsync(DocumentSelection request, CancellationToken ct = default);

    /// <summary>يعيد توليد قيود السندات من أسطرها، بعد تغيير خيارات النمط أو ضريبة الحسابات.</summary>
    Task<RegenerationResult> RegenerateVoucherEntriesAsync(DocumentSelection request, CancellationToken ct = default);

    /// <summary>يعيد توليد قيود إصدار الأوراق المالية. قيود العمليات عليها لا تتغير.</summary>
    Task<RegenerationResult> RegenerateChequeEntriesAsync(DocumentSelection request, CancellationToken ct = default);

    /// <summary>يعيد تسعير فواتير، ثم يعيد حساب المخزون وتوليد قيودها. المناقلة تتغير فاتورتاها معاً.</summary>
    Task<BillRepricingResult> RepriceBillsAsync(BillRepricingRequest request, CancellationToken ct = default);
}
