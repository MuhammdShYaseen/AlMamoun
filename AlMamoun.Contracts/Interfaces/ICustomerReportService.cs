using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>أرصدة الزبائن وتحصيلهم وحركتهم واستحقاقهم.</summary>
public interface ICustomerReportService
{
    /// <summary>رصيد كل زبون وحركته في المدة وسقفه وآخر حركاته.</summary>
    Task<CustomerBalancesReport> GetBalancesAsync(CustomerBalancesFilter filter, CancellationToken ct = default);

    /// <summary>نسبة ما حُصّل من كل حساب، أو ما سُدّد له، في المدة وفي كل فترة.</summary>
    Task<CollectionReport> GetCollectionRatesAsync(CollectionRatesFilter filter, CancellationToken ct = default);

    /// <summary>من لم يتحرك في المدة.</summary>
    Task<IReadOnlyList<IdleCustomerRow>> GetIdleAsync(IdleCustomersFilter filter, CancellationToken ct = default);

    /// <summary>من بدأ التعامل معهم في المدة، بترتيب أول حركة.</summary>
    Task<IReadOnlyList<NewCustomerRow>> GetNewAsync(NewCustomersFilter filter, CancellationToken ct = default);

    /// <summary>صافي كل نمط سندات وأوراق لكل زبون، أو لكل مدينة أو غيرها.</summary>
    Task<CustomerActivityReport> GetActivityAsync(CustomerActivityFilter filter, CancellationToken ct = default);

    /// <summary>ما يستحق في كل فترة من الفواتير والأوراق.</summary>
    Task<CustomerDuesReport> GetDuesAsync(CustomerDuesFilter filter, CancellationToken ct = default);
}
