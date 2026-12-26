using AlMamoun.Contracts.DTOs.Stores;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>الأرقام التسلسلية. إدخالها وإخراجها من الفواتير نفسها.</summary>
public interface ISerialNumberService
{
    /// <summary>الأرقام الموجودة في المستودعات، وآخر فاتورة أدخلت كلاً منها.</summary>
    Task<IReadOnlyList<SerialNumberRow>> GetInStockAsync(SerialNumberFilter filter, CancellationToken ct = default);

    /// <summary>حركة الأرقام في الفواتير، لرقم واحد أو لكل الأرقام.</summary>
    Task<IReadOnlyList<SerialMovementRow>> GetMovementsAsync(SerialNumberFilter filter, bool includeUnposted = false, CancellationToken ct = default);

    /// <summary>لكل رقم في فاتورة: الفاتورة التي أدخلته إذا كان خارجاً، أو التي أخرجته إذا كان داخلاً.</summary>
    Task<IReadOnlyList<SerialCounterpart>> GetCounterpartsAsync(Guid billId, CancellationToken ct = default);

    /// <summary>فحص أرقام قبل إدخالها في فاتورة: هل هي معروفة؟ وأين هي؟</summary>
    Task<IReadOnlyList<SerialNumberStatus>> GetStatusAsync(Guid materialId, IReadOnlyList<string> values, CancellationToken ct = default);

    /// <summary>أقلام الفواتير التي ينقصها أو يزيد فيها أرقام، في المواد الإلزامية.</summary>
    Task<IReadOnlyList<MissingSerialsRow>> GetMissingAsync(SerialNumberFilter filter, bool includeUnposted = false, CancellationToken ct = default);

    /// <summary>الحركات التي أخرجت رقماً من مستودع لم يكن فيه.</summary>
    Task<IReadOnlyList<SerialMovementRow>> GetNegativeAsync(SerialNumberFilter filter, CancellationToken ct = default);

    /// <summary>ربح كل رقم خرج: سعر خروجه ناقص سعر دخوله.</summary>
    Task<IReadOnlyList<SerialProfitRow>> GetProfitsAsync(SerialNumberFilter filter, CancellationToken ct = default);

    /// <summary>تصحيح رقم في كل فواتيره وفي بطاقة أصله الثابت.</summary>
    Task RenameAsync(Guid id, RenameSerialRequest request, CancellationToken ct = default);

    /// <summary>مقارنة كميات الأرقام وحركاتها بالفواتير، دون تغيير.</summary>
    Task<SerialCheckResult> CheckAsync(CancellationToken ct = default);

    /// <summary>تصحيح ما يظهر في الفحص. يعيد ما صُحّح.</summary>
    Task<SerialCheckResult> RepairAsync(CancellationToken ct = default);
}
