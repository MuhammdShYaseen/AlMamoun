using AlMamoun.Contracts.DTOs.Maintenance;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>صيانة البيانات.</summary>
public interface IMaintenanceService
{
    /// <summary>أرصدة الحسابات ومراكز الكلفة التي لا تطابق القيود المرحّلة. لا يغيّر شيئاً.</summary>
    Task<BalanceCheck> CheckBalancesAsync(CancellationToken ct = default);

    /// <summary>يعيد حساب الأرصدة من القيود المرحّلة، ويسجل العملية في سجل الصيانة. يعيد ما صحّحه.</summary>
    Task<BalanceCheck> RebuildBalancesAsync(CancellationToken ct = default);
}
