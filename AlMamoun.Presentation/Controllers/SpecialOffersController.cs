using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Offers;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>العروض الخاصة: هدايا، وحسم على الكمية، وعرض متعدد المواد، وعقود، وميزانيات حسم.</summary>
[ApiController, Screen(PermissionSubject.SpecialOffers)]
[Route("api/special-offers")]
public sealed class SpecialOffersController(ISpecialOfferService service) : ControllerBase
{
    /// <summary>العروض، الأحدث أولاً.</summary>
    /// <param name="search">الرمز، أو جزء من الاسم.</param>
    /// <param name="materialId">العروض التي هذه المادة من بنودها. لا تشمل المجموعات والشروط.</param>
    /// <param name="accountId">العروض المخصصة لهذا الحساب أو لما تحته.</param>
    /// <param name="isRunning">فعّال وتاريخ اليوم ضمن مدته.</param>
    /// <param name="isUsed">دخل في فاتورة.</param>
    [HttpGet]
    public Task<PagedResult<SpecialOfferSummary>> GetList(
        string? search, SpecialOfferKind? kind, Guid? materialId, Guid? accountId, Guid? costCenterId, bool? isRunning, bool? isUsed,
        CancellationToken ct, int page = 1, int pageSize = 100) =>
        service.GetListAsync(search, kind, materialId, accountId, costCenterId, isRunning, isUsed, page, pageSize, ct);

    /// <summary>عرض واحد مع بنوده.</summary>
    [HttpGet("{id:guid}")]
    public Task<SpecialOfferDetails> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(SpecialOfferRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو. لا تُحذف البنود التي استعملتها فواتير.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, SpecialOfferRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذف. يُرفض إذا كان العرض مستعملاً.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);

    /// <summary>العروض التي تناسب فاتورة لم تُحفظ بعد، وما يتغير فيها مع كل عرض. لا تحفظ شيئاً.</summary>
    [HttpPost("proposals"), Screen]
    public Task<IReadOnlyList<OfferProposal>> Propose(OfferProposalRequest request, CancellationToken ct) =>
        service.ProposeAsync(request, ct);

    /// <summary>ما أعطته العروض في كل فاتورة.</summary>
    /// <param name="accountId">فواتير هذا الحساب وما تحته.</param>
    [HttpGet("usage")]
    public Task<IReadOnlyList<OfferUsageRow>> GetUsage(
        DateTime? from, DateTime? to, SpecialOfferKind? kind, Guid? offerId, Guid? accountId, Guid? customerId, Guid? customerConditionId,
        CancellationToken ct) =>
        service.GetUsageAsync(from, to, kind, offerId, accountId, customerId, customerConditionId, ct);

    /// <summary>مجموع ما أعطاه كل عرض.</summary>
    [HttpGet("totals")]
    public Task<IReadOnlyList<OfferTotalRow>> GetTotals(DateTime? from, DateTime? to, SpecialOfferKind? kind, CancellationToken ct) =>
        service.GetTotalsAsync(from, to, kind, ct);

    /// <summary>ينقل العروض القديمة إلى الصيغة الجديدة، ويوجّه أقلام فواتيرها إليها. ما نُقل قبلاً لا يُنقل ثانية. يعيد عدد ما نُقل.</summary>
    [HttpPost("upgrade-old"), Screen(PermissionSubject.Maintenance, PermissionOperation.Modify)]
    public Task<int> UpgradeOld(CancellationToken ct) =>
        service.UpgradeOldAsync(ct);
}
