using AlMamoun.Contracts.DTOs.Offers;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>العروض الخاصة: هدايا، وحسم على الكمية، وعرض متعدد المواد، وعقود، وميزانيات حسم.</summary>
public interface ISpecialOfferService
{
    /// <summary>العروض، الأحدث أولاً.</summary>
    /// <param name="search">الرمز، أو جزء من الاسم.</param>
    /// <param name="materialId">العروض التي هذه المادة من بنودها. لا تشمل المجموعات والشروط.</param>
    /// <param name="accountId">العروض المخصصة لهذا الحساب أو لما تحته.</param>
    /// <param name="isRunning">فعّال وتاريخ اليوم ضمن مدته.</param>
    /// <param name="isUsed">دخل في فاتورة.</param>
    Task<PagedResult<SpecialOfferSummary>> GetListAsync(
        string? search = null, SpecialOfferKind? kind = null, Guid? materialId = null, Guid? accountId = null, Guid? costCenterId = null,
        bool? isRunning = null, bool? isUsed = null, int page = 1, int pageSize = 100, CancellationToken ct = default);

    /// <summary>عرض واحد مع بنوده.</summary>
    Task<SpecialOfferDetails> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(SpecialOfferRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو. لا تُحذف البنود التي استعملتها فواتير.</summary>
    Task UpdateAsync(Guid id, SpecialOfferRequest request, CancellationToken ct = default);

    /// <summary>حذف. يُرفض إذا كان العرض مستعملاً.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);

    /// <summary>العروض التي تناسب فاتورة لم تُحفظ بعد، وما يتغير فيها مع كل عرض. لا تحفظ شيئاً.</summary>
    Task<IReadOnlyList<OfferProposal>> ProposeAsync(OfferProposalRequest request, CancellationToken ct = default);

    /// <summary>ما أعطته العروض في كل فاتورة.</summary>
    /// <param name="accountId">فواتير هذا الحساب وما تحته.</param>
    Task<IReadOnlyList<OfferUsageRow>> GetUsageAsync(
        DateTime? from = null, DateTime? to = null, SpecialOfferKind? kind = null, Guid? offerId = null, Guid? accountId = null, Guid? customerId = null,
        Guid? customerConditionId = null, CancellationToken ct = default);

    /// <summary>مجموع ما أعطاه كل عرض.</summary>
    Task<IReadOnlyList<OfferTotalRow>> GetTotalsAsync(
        DateTime? from = null, DateTime? to = null, SpecialOfferKind? kind = null, CancellationToken ct = default);

    /// <summary>ينقل العروض القديمة إلى الصيغة الجديدة، ويوجّه أقلام فواتيرها إليها. ما نُقل قبلاً لا يُنقل ثانية. يعيد عدد ما نُقل.</summary>
    Task<int> UpgradeOldAsync(CancellationToken ct = default);
}
