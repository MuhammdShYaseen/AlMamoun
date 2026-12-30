using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>كشوف حسابات الزبائن.</summary>
public interface ICustomerStatementService
{
    /// <summary>كشف لكل زبون: مستنداته ورصيده بعد كل منها، والأوراق التي لم تنته، وأعمار دينه.</summary>
    Task<IReadOnlyList<CustomerStatement>> GetAsync(CustomerStatementFilter filter, CancellationToken ct = default);
}
