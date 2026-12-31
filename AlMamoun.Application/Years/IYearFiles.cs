using AlMamoun.Contracts.DTOs.Files;

namespace AlMamoun.Application.Years;

/// <summary>ما يبقى في الملف الجديد من مستندات السنة المنتهية. وكل ما عداه من الحركات يُفرّغ.</summary>
/// <param name="PeriodEnd">ما انتهى من بطاقات التخصيص حتى هذا اليوم لا يبقى.</param>
public sealed record YearKeep(DateTime PeriodEnd, IReadOnlyCollection<Guid> Orders, IReadOnlyCollection<Guid> Cheques);

/// <summary>المستندات الافتتاحية التي كُتبت في الملف الجديد.</summary>
/// <param name="Dues">كل استحقاق، ومستنده الأصلي في الملف القديم.</param>
public sealed record YearDocuments(
    IReadOnlyList<Guid> Bills, IReadOnlyList<Guid> Entries, IReadOnlyList<(Guid Id, Guid SourceId)> Dues, IReadOnlyList<DomainWarning> Warnings);

/// <summary>ملف السنة الجديدة قبل استبدال مستنداته الافتتاحية.</summary>
/// <param name="Bills">فواتير بضاعة أول المدة.</param>
/// <param name="Dues">كل استحقاق، ومستنده الأصلي في الملف القديم.</param>
/// <param name="Map">بطاقة في الملف القديم، ومقابلها هناك إذا اختلف المعرّف وتساوى الرمز.</param>
/// <param name="NewCheques">أوراق نُسخت الآن ولم تُجهّز بعد للسنة الجديدة.</param>
public sealed record YearTarget(
    IReadOnlyList<Guid> Bills, IReadOnlyList<Guid> Entries, IReadOnlyList<(Guid Id, Guid SourceId)> Dues, IReadOnlyDictionary<Guid, Guid> Map, IReadOnlyList<Guid> NewCheques);

/// <param name="ChangedCheques">أوراق تغيّرت في السنتين معاً، فتُركت.</param>
/// <param name="MissingOrders">طلبيات مفتوحة ليست في السنة الجديدة.</param>
public sealed record YearUpdated(YearDocuments Documents, TransferCardsResult Cards, int ChangedCheques, int MissingOrders, int Cheques, string BackupFile);

/// <summary>قواعد السنوات على السيرفر. تنفذه طبقة الـ Infrastructure.</summary>
public interface IYearFiles
{
    /// <summary>جداول فيها حركات من قطاعات لا يعرف التدوير كيف ينقلها، فلا يجوز تفريغها دون علم المستخدم.</summary>
    Task<IReadOnlyList<string>> FindUnsupportedAsync(CancellationToken ct);

    /// <summary>
    /// ينسخ القاعدة الحالية باسم جديد، ويفرّغ حركاتها، ثم يكتب فيها ما يطلبه fill. إذا فشل شيء تُحذف القاعدة الجديدة.
    /// </summary>
    /// <param name="fill">يعمل بخدمات متصلة بالقاعدة الجديدة.</param>
    Task<YearDocuments> CreateAsync(string database, YearKeep keep, Func<YearOpening, Task<YearDocuments>> fill, CancellationToken ct);

    /// <summary>
    /// يحدّث نسخة من ملف السنة الجديدة، ثم يضعها مكانه. الحفظ في الملف متوقف أثناء ذلك، وإذا فشل شيء يبقى كما كان.
    /// </summary>
    /// <param name="replace">يستبدل المستندات الافتتاحية بخدمات متصلة بالنسخة.</param>
    Task<YearUpdated> UpdateAsync(string database, YearKeep keep, Func<YearReplacement, YearTarget, Task<YearDocuments>> replace, CancellationToken ct);
}
