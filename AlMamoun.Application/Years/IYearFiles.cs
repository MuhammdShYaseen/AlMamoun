namespace AlMamoun.Application.Years;

/// <summary>ما يبقى في الملف الجديد من مستندات السنة المنتهية. وكل ما عداه من الحركات يُفرّغ.</summary>
/// <param name="PeriodEnd">ما انتهى من بطاقات التخصيص حتى هذا اليوم لا يبقى.</param>
public sealed record YearKeep(DateTime PeriodEnd, IReadOnlyCollection<Guid> Orders, IReadOnlyCollection<Guid> Cheques);

/// <summary>المستندات الافتتاحية التي كُتبت في الملف الجديد.</summary>
/// <param name="Dues">كل استحقاق، ومستنده الأصلي في الملف القديم.</param>
public sealed record YearDocuments(
    IReadOnlyList<Guid> Bills, IReadOnlyList<Guid> Entries, IReadOnlyList<(Guid Id, Guid SourceId)> Dues, IReadOnlyList<DomainWarning> Warnings);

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
}
