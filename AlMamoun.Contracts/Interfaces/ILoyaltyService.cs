using AlMamoun.Contracts.DTOs.Customers;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>برنامج نقاط الزبائن: المشتركون ومشترياتهم ونقاطهم.</summary>
public interface ILoyaltyService
{
    /// <summary>الزبائن المشتركون في برنامج النقاط، مع أحدث بطاقة لكل منهم.</summary>
    /// <param name="search">رقم الاشتراك أو الرمز كاملاً، أو جزء من الاسم أو الهاتف.</param>
    /// <param name="customerId">بطاقة الزبون في المحاسبة.</param>
    /// <param name="cardTypeId">من له بطاقة من هذا النمط، ومثله statusId.</param>
    /// <param name="withoutCard">من ليست له بطاقة حسم فقط.</param>
    /// <param name="dateField">أي تاريخ يقع بين from وto. اليومان ضمن المدة.</param>
    Task<PagedResult<LoyaltyCustomerSummary>> GetListAsync(string? search = null, Guid? customerId = null, Guid? offeredBranchId = null, Guid? cardTypeId = null, Guid? statusId = null,
        bool withoutCard = false, int? birthMonth = null, int? birthDay = null, LoyaltyDateField dateField = LoyaltyDateField.Any, DateTime? from = null,
        DateTime? to = null, int page = 1, int pageSize = 100, CancellationToken ct = default);

    /// <summary>زبون واحد، برصيده وبطاقاته.</summary>
    Task<LoyaltyCustomerDetails> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(LoyaltyCustomerRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, LoyaltyCustomerRequest request, CancellationToken ct = default);

    /// <summary>حذف. يُرفض إذا كانت له مشتريات أو نقاط.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);

    /// <summary>بطاقات الحسم التي يحملها زبائن النقاط، الأحدث أولاً.</summary>
    /// <param name="id">بطاقات زبون واحد.</param>
    Task<PagedResult<LoyaltyCardResponse>> GetCardsAsync(Guid? id = null, int page = 1, int pageSize = 100, CancellationToken ct = default);

    /// <summary>مشتريات الزبون ومرتجعاته، الأحدث أولاً.</summary>
    Task<PagedResult<LoyaltyPurchaseResponse>> GetPurchasesAsync(Guid id, int page = 1, int pageSize = 100, CancellationToken ct = default);

    /// <summary>يسجّل فاتورة للزبون ونقاطها، على بطاقته. إذا عُدّلت الفاتورة تبعها المبلغ، وإذا حُذفت حُذف التسجيل.</summary>
    Task<Guid> AddPurchaseAsync(Guid id, LoyaltyPurchaseRequest request, CancellationToken ct = default);

    /// <summary>يلغي تسجيل الفاتورة ونقاطها، ولا يحذف الفاتورة.</summary>
    Task DeletePurchaseAsync(Guid id, Guid purchaseId, CancellationToken ct = default);

    /// <summary>حركات النقاط من غير المشتريات، الأحدث أولاً.</summary>
    Task<PagedResult<LoyaltyPointsResponse>> GetPointsAsync(Guid id, int page = 1, int pageSize = 100, CancellationToken ct = default);

    /// <summary>يضيف نقاطاً للزبون أو يصرفها من رصيده.</summary>
    Task<Guid> AddPointsAsync(Guid id, LoyaltyPointsRequest request, CancellationToken ct = default);

    /// <summary>يحذف حركة نقاط.</summary>
    Task DeletePointsAsync(Guid id, Guid transactionId, CancellationToken ct = default);
}
