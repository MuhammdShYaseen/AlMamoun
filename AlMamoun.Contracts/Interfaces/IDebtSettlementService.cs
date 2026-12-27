using AlMamoun.Contracts.DTOs.Payments;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>ربط الدفعات بالديون: ما سُدّد من كل فاتورة وما بقي.</summary>
public interface IDebtSettlementService
{
    /// <summary>ديون الحساب أو دفعاته، وما بقي من كل منها، الأقدم أولاً.</summary>
    Task<IReadOnlyList<DebtLineResponse>> GetLinesAsync(DebtLineFilter filter, CancellationToken ct = default);

    /// <summary>ما رُبط بسطر، ديناً كان أو دفعة.</summary>
    Task<IReadOnlyList<SettlementResponse>> GetByLineAsync(Guid lineId, CancellationToken ct = default);

    /// <summary>دفعات فاتورة وما بقي منها.</summary>
    Task<BillPaymentsResponse> GetByBillAsync(Guid billId, CancellationToken ct = default);

    /// <summary>يربط دفعة بدين. تعيد معرّف الربط.</summary>
    Task<Guid> CreateAsync(SettlementRequest request, CancellationToken ct = default);

    /// <summary>يربط آلياً: أقدم دين بأقدم دفعة، لكل حساب وحده.</summary>
    Task<AutoSettlementResult> SettleAutomaticallyAsync(AutoSettlementRequest request, CancellationToken ct = default);

    /// <summary>يفك ربطاً واحداً. القيدان لا يتغيران.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);

    /// <summary>يفك ربط الفاتورة بكل المستندات الأخرى. تعيد عدد ما فُك.</summary>
    Task<int> DeleteByBillAsync(Guid billId, CancellationToken ct = default);

    /// <summary>يفك ربط كل أسطر الحساب في جهة واحدة، دون ما تحته. تعيد عدد ما فُك.</summary>
    /// <param name="isDebit">true للأسطر المدينة، و false للدائنة.</param>
    /// <param name="costCenterId">المركز وما تحته.</param>
    Task<int> DeleteByAccountAsync(Guid accountId, bool isDebit, Guid? costCenterId = null, CancellationToken ct = default);
}
