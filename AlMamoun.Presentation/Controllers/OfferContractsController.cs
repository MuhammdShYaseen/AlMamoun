using AlMamoun.Contracts.DTOs.Offers;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>الحسم المشروط في عقود العروض: احتسابه لفترة بقيد، ثم تصحيحه في نهاية السنة لمن لم يحقق الشرط.</summary>
[ApiController, Screen(PermissionSubject.SpecialOffers)]
[Route("api/offer-contracts")]
public sealed class OfferContractsController(IOfferContractService service) : ControllerBase
{
    /// <summary>مشتريات الزبائن من المواد التي عليها حسم مشروط، وما استحق منها وما سُجّل.</summary>
    /// <param name="accountId">زبائن هذا الحساب وما تحته.</param>
    /// <param name="byMonth">سطر لكل شهر بدل سطر للمدة كلها.</param>
    [HttpGet("discounts")]
    public Task<IReadOnlyList<ConditionalDiscountRow>> GetDiscounts(
        [BindRequired] DateTime from, [BindRequired] DateTime to, Guid? accountId, Guid? customerId, Guid? branchId, CancellationToken ct,
        bool byMonth = false) =>
        service.GetDiscountsAsync(from, to, accountId, customerId, branchId, byMonth, ct);

    /// <summary>الفترات المحتسبة وقيودها.</summary>
    [HttpGet("periods")]
    public Task<IReadOnlyList<OfferPeriodResponse>> GetPeriods(int? year, Guid? branchId, CancellationToken ct) =>
        service.GetPeriodsAsync(year, branchId, ct);

    /// <summary>يحتسب الحسم لفترة ويولّد قيدها، دون فحص الشرط لأن السنة لم تنته. ما تداخل معها من فترات سابقة يُحذف مع قيوده.</summary>
    [HttpPost("periods")]
    public Task<OfferPeriodResponse> CalculatePeriod(OfferPeriodRequest request, CancellationToken ct) =>
        service.CalculatePeriodAsync(request, ct);

    /// <summary>يعيد توليد قيود فترات السنة لمن حقق الشرط وحده. يلزم أن تغطي الفترات السنة كلها.</summary>
    [HttpPost("years/{year:int}")]
    public Task<IReadOnlyList<OfferPeriodResponse>> CloseYear(int year, Guid? branchId, CancellationToken ct) =>
        service.CloseYearAsync(year, branchId, ct);

    /// <summary>يحذف احتساب فترة مع قيدها.</summary>
    [HttpDelete("periods/{id:guid}")]
    public Task DeletePeriod(Guid id, CancellationToken ct) =>
        service.DeletePeriodAsync(id, ct);
}
