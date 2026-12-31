using AlMamoun.Contracts.DTOs.Years;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>تدوير السنة: ملف جديد فيه البطاقات والأرصدة الافتتاحية، دون حركات السنة المنتهية.</summary>
public interface INewYearService
{
    /// <summary>ما سيُنقل وما يمنع التدوير، دون إنشاء شيء.</summary>
    Task<NewYearPreview> PreviewAsync(NewYearRequest request, CancellationToken ct = default);

    /// <summary>ينشئ قاعدة السنة الجديدة على السيرفر نفسه. إذا فشلت أي خطوة تُحذف القاعدة الجديدة، والحالية لا تتغير في كل الأحوال.</summary>
    Task<NewYearResult> CreateAsync(NewYearRequest request, CancellationToken ct = default);

    /// <summary>
    /// بعد تصحيح السنة المنتهية: يستبدل المستندات الافتتاحية في ملف سنة جديدة أُنشئ من قبل، وينقل إليه البطاقات والأوراق الناقصة.
    /// حركات السنة الجديدة تبقى، ومعها دفعاتها على الأرصدة الافتتاحية. الطلبيات لا تتغير. أرسل خيارات التدوير نفسها.
    /// إذا فشلت أي خطوة يبقى ملف السنة الجديدة كما كان.
    /// </summary>
    Task<YearUpdateResult> UpdateAsync(NewYearRequest request, CancellationToken ct = default);
}
