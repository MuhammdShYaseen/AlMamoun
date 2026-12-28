using AlMamoun.Contracts.DTOs.Orders;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>خطط الشراء: ما يلزم شراؤه لتغطية طلبيات البيع.</summary>
public interface IPurchasePlanService
{
    /// <summary>أقلام طلبيات البيع التي يمكن وضعها في خطة.</summary>
    Task<IReadOnlyList<PurchaseCandidate>> GetCandidatesAsync(PurchaseCandidateFilter filter, CancellationToken ct = default);

    /// <summary>الخطط، الأحدث أولاً.</summary>
    /// <param name="isOrdered">true لما وُلّدت طلبيته، و false لما لم تُولَّد.</param>
    /// <param name="salesOrderId">الخطط التي فيها أقلام من طلبية بيع.</param>
    Task<IReadOnlyList<PurchasePlanSummary>> GetAllAsync(Guid? supplierId = null, bool? isOrdered = null, Guid? salesOrderId = null, CancellationToken ct = default);

    Task<PurchasePlanDetails> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>إضافة خطة وحساب كمياتها. تعيد معرّفها.</summary>
    Task<Guid> CreateAsync(PurchasePlanRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو. يُرفض بعد توليد طلبية الشراء.</summary>
    Task UpdateAsync(Guid id, PurchasePlanRequest request, CancellationToken ct = default);

    /// <summary>إعادة حساب كميات الخطة من المتوفر الآن.</summary>
    Task RecalculateAsync(Guid id, bool perStore = false, CancellationToken ct = default);

    /// <summary>توليد طلبية الشراء. حذفها يعيد الخطة قابلة للتعديل.</summary>
    Task<SaveResult> GenerateOrderAsync(Guid id, PurchasePlanOrderRequest request, CancellationToken ct = default);

    /// <summary>يُرفض بعد توليد طلبية الشراء.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
