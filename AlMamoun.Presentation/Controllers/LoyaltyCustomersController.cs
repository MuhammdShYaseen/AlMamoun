using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Customers;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>برنامج نقاط الزبائن: المشتركون ومشترياتهم ونقاطهم.</summary>
[ApiController, Screen(PermissionSubject.LoyaltyCustomers)]
[Route("api/loyalty-customers")]
public sealed class LoyaltyCustomersController(ILoyaltyService service) : ControllerBase
{
    /// <summary>الزبائن المشتركون في برنامج النقاط، مع أحدث بطاقة لكل منهم.</summary>
    /// <param name="search">رقم الاشتراك أو الرمز كاملاً، أو جزء من الاسم أو الهاتف.</param>
    /// <param name="customerId">بطاقة الزبون في المحاسبة.</param>
    /// <param name="cardTypeId">من له بطاقة من هذا النمط، ومثله statusId.</param>
    /// <param name="withoutCard">من ليست له بطاقة حسم فقط.</param>
    /// <param name="dateField">أي تاريخ يقع بين from وto. اليومان ضمن المدة.</param>
    [HttpGet]
    public Task<PagedResult<LoyaltyCustomerSummary>> GetList(string? search = null, Guid? customerId = null, Guid? offeredBranchId = null, Guid? cardTypeId = null, Guid? statusId = null,
        bool withoutCard = false, int? birthMonth = null, int? birthDay = null, LoyaltyDateField dateField = LoyaltyDateField.Any, DateTime? from = null,
        DateTime? to = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        service.GetListAsync(search, customerId, offeredBranchId, cardTypeId, statusId, withoutCard, birthMonth, birthDay, dateField, from, to, page,
            pageSize, ct);

    /// <summary>زبون واحد، برصيده وبطاقاته.</summary>
    [HttpGet("{id:guid}")]
    public Task<LoyaltyCustomerDetails> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(LoyaltyCustomerRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, LoyaltyCustomerRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذف. يُرفض إذا كانت له مشتريات أو نقاط.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);

    /// <summary>بطاقات الحسم التي يحملها زبائن النقاط، الأحدث أولاً.</summary>
    /// <param name="id">بطاقات زبون واحد.</param>
    [HttpGet("cards")]
    public Task<PagedResult<LoyaltyCardResponse>> GetCards(Guid? id = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        service.GetCardsAsync(id, page, pageSize, ct);

    /// <summary>مشتريات الزبون ومرتجعاته، الأحدث أولاً.</summary>
    [HttpGet("{id:guid}/purchases")]
    public Task<PagedResult<LoyaltyPurchaseResponse>> GetPurchases(Guid id, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        service.GetPurchasesAsync(id, page, pageSize, ct);

    /// <summary>يسجّل فاتورة للزبون ونقاطها، على بطاقته. إذا عُدّلت الفاتورة تبعها المبلغ، وإذا حُذفت حُذف التسجيل.</summary>
    [HttpPost("{id:guid}/purchases")]
    public Task<Guid> AddPurchase(Guid id, LoyaltyPurchaseRequest request, CancellationToken ct) =>
        service.AddPurchaseAsync(id, request, ct);

    /// <summary>يلغي تسجيل الفاتورة ونقاطها، ولا يحذف الفاتورة.</summary>
    [HttpDelete("{id:guid}/purchases/{purchaseId:guid}")]
    public Task DeletePurchase(Guid id, Guid purchaseId, CancellationToken ct) =>
        service.DeletePurchaseAsync(id, purchaseId, ct);

    /// <summary>حركات النقاط من غير المشتريات، الأحدث أولاً.</summary>
    [HttpGet("{id:guid}/points")]
    public Task<PagedResult<LoyaltyPointsResponse>> GetPoints(Guid id, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        service.GetPointsAsync(id, page, pageSize, ct);

    /// <summary>يضيف نقاطاً للزبون أو يصرفها من رصيده.</summary>
    [HttpPost("{id:guid}/points")]
    public Task<Guid> AddPoints(Guid id, LoyaltyPointsRequest request, CancellationToken ct) =>
        service.AddPointsAsync(id, request, ct);

    /// <summary>يحذف حركة نقاط.</summary>
    [HttpDelete("{id:guid}/points/{transactionId:guid}")]
    public Task DeletePoints(Guid id, Guid transactionId, CancellationToken ct) =>
        service.DeletePointsAsync(id, transactionId, ct);
}
