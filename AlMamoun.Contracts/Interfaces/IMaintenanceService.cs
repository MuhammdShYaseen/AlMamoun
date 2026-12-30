using AlMamoun.Contracts.DTOs.Maintenance;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>صيانة البيانات.</summary>
public interface IMaintenanceService
{
    /// <summary>أرصدة الحسابات ومراكز الكلفة التي لا تطابق القيود المرحّلة. لا يغيّر شيئاً.</summary>
    Task<BalanceCheck> CheckBalancesAsync(CancellationToken ct = default);

    /// <summary>يعيد حساب الأرصدة من القيود المرحّلة، ويسجل العملية في سجل الصيانة. يعيد ما صحّحه.</summary>
    Task<BalanceCheck> RebuildBalancesAsync(CancellationToken ct = default);

    /// <summary>يعيد ترقيم القيود والسندات، ويسجل العملية في سجل الصيانة.</summary>
    Task<RenumberResult> RenumberAsync(RenumberRequest request, CancellationToken ct = default);

    /// <summary>الأرقام الناقصة بين أول رقم وآخر رقم، لكل نمط وفرع.</summary>
    /// <param name="typeIds">أنماط الفواتير والسندات والأوراق المالية، وGuid.Empty للقيود. إذا لم تُرسل فكلها.</param>
    /// <param name="from">أول رقم يُفحص.</param>
    Task<IReadOnlyList<MissingNumbers>> GetMissingNumbersAsync(IReadOnlyCollection<Guid>? typeIds = null, int from = 1, CancellationToken ct = default);

    /// <summary>يملأ الحساب المقابل الفارغ في كل القيود التي فيها مدين واحد أو دائن واحد. لا يغيّر المملوء.</summary>
    /// <returns>عدد الأسطر التي مُلئت.</returns>
    Task<int> AssignContraAccountsAsync(CancellationToken ct = default);
}
