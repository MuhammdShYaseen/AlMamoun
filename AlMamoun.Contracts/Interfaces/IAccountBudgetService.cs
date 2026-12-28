using AlMamoun.Contracts.DTOs.Budgets;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>الموازنات التقديرية للحسابات ومراكز الكلفة.</summary>
public interface IAccountBudgetService
{
    /// <param name="accountId">موازنات حساب وما تحته.</param>
    Task<IReadOnlyList<AccountBudgetSummary>> GetListAsync(
        Guid? accountId = null, Guid? costCenterId = null, Guid? periodId = null, CancellationToken ct = default);

    Task<AccountBudgetDetails> GetAsync(Guid id, CancellationToken ct = default);

    Task<Guid> CreateAsync(AccountBudgetRequest request, CancellationToken ct = default);

    Task UpdateAsync(Guid id, AccountBudgetRequest request, CancellationToken ct = default);

    Task DeleteAsync(Guid id, CancellationToken ct = default);

    /// <summary>يستورد ما صح من الأسطر، ويعيد ما حدث لكل سطر.</summary>
    Task<IReadOnlyList<BudgetImportResult>> ImportAsync(BudgetImportRequest request, CancellationToken ct = default);

    /// <summary>هل تتجاوز حركة لم تُسجّل بعد موازنة الحساب أو سقف رصيده؟ لا يحفظ شيئاً.</summary>
    Task<BudgetCheckResponse> CheckAsync(BudgetCheckRequest request, CancellationToken ct = default);

    /// <summary>هل تتجاوز فاتورة أو طلبية محفوظة الموازنات؟ التي لها قيد يُفحص قيدها، وغيرها يُفحص ما على الزبون منها.</summary>
    Task<BudgetCheckResponse> CheckBillAsync(Guid billId, bool includePending = false, CancellationToken ct = default);

    /// <summary>هل يتجاوز قيد محفوظ الموازنات؟</summary>
    Task<BudgetCheckResponse> CheckEntryAsync(Guid entryId, bool includePending = false, CancellationToken ct = default);

    /// <summary>مراكز الكلفة بالترتيب المحفوظ لعرض الموازنات.</summary>
    Task<IReadOnlyList<BudgetCostCenter>> GetCostCenterOrderAsync(CancellationToken ct = default);

    /// <summary>القائمة المرسلة تحل محل الترتيب السابق كله.</summary>
    Task SetCostCenterOrderAsync(IReadOnlyList<Guid> costCenterIds, CancellationToken ct = default);
}
