using AlMamoun.Contracts.DTOs.Offers;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>الحسم المشروط في عقود العروض: احتسابه لفترة بقيد، ثم تصحيحه في نهاية السنة لمن لم يحقق الشرط.</summary>
public interface IOfferContractService
{
    /// <summary>مشتريات الزبائن من المواد التي عليها حسم مشروط، وما استحق منها وما سُجّل.</summary>
    /// <param name="accountId">زبائن هذا الحساب وما تحته.</param>
    /// <param name="byMonth">سطر لكل شهر بدل سطر للمدة كلها.</param>
    Task<IReadOnlyList<ConditionalDiscountRow>> GetDiscountsAsync(
        DateTime from, DateTime to, Guid? accountId = null, Guid? customerId = null, Guid? branchId = null, bool byMonth = false,
        CancellationToken ct = default);

    /// <summary>الفترات المحتسبة وقيودها.</summary>
    Task<IReadOnlyList<OfferPeriodResponse>> GetPeriodsAsync(int? year = null, Guid? branchId = null, CancellationToken ct = default);

    /// <summary>
    /// يحتسب الحسم لفترة ويولّد قيدها، دون فحص الشرط لأن السنة لم تنته. ما تداخل معها من فترات سابقة يُحذف مع قيوده.
    /// تُرفض إذا كانت الفترة محتسبة سنوياً.
    /// </summary>
    Task<OfferPeriodResponse> CalculatePeriodAsync(OfferPeriodRequest request, CancellationToken ct = default);

    /// <summary>يعيد توليد قيود فترات السنة لمن حقق الشرط وحده. يلزم أن تغطي الفترات السنة كلها.</summary>
    Task<IReadOnlyList<OfferPeriodResponse>> CloseYearAsync(int year, Guid? branchId = null, CancellationToken ct = default);

    /// <summary>يحذف احتساب فترة مع قيدها.</summary>
    Task DeletePeriodAsync(Guid id, CancellationToken ct = default);
}
