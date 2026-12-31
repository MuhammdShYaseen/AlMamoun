using AlMamoun.Application.Security;
using AlMamoun.Application.Settings;
using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Customers;

namespace AlMamoun.Application.Reports;

/// <summary>زبائن التقرير. المصدر: prcGetCustsList.</summary>
public sealed class ReportCustomers(IRepository<Customer> customers, IRepository<Account> accounts, CardAccess access, CardScope scope, ConditionFilter conditions)
{
    /// <summary>الشرط الفارغ لا يقيّد الاختيار.</summary>
    /// <param name="everything">كل الزبائن مهما كانت صلاحية المستخدم، لما يولّد قيداً.</param>
    internal async Task<IQueryable<Customer>> SelectAsync(Guid? customerId, Guid? accountId, Guid? conditionId, CancellationToken ct, bool everything = false)
    {
        var selected = customers.Query().AsNoTracking().Where(c => c.AccountId != Guid.Empty);
        var limit = everything ? int.MaxValue : await access.LimitAsync(PermissionSubject.Customer, PermissionOperation.Browse, ct);
        var accountLimit = everything ? int.MaxValue : await access.LimitAsync(PermissionSubject.Account, PermissionOperation.Browse, ct);
        if (limit != int.MaxValue)
            selected = selected.Where(c => c.Security <= limit);
        if (accountLimit != int.MaxValue)
            selected = selected.Where(c => accounts.Query().Any(a => a.Id == c.AccountId && a.Security <= accountLimit));
        if (conditionId is { } condition && condition != Guid.Empty)
            selected = await conditions.ApplyAsync(selected, condition, ct);
        if (customerId is { } id && id != Guid.Empty)
            selected = selected.Where(c => c.Id == id);
        if (accountId is { } rootId && rootId != Guid.Empty)
        {
            var accountIds = (await scope.OfAccountAsync(rootId, ct)).ConvertAll(a => a.Id);
            selected = selected.Where(c => accountIds.Contains(c.AccountId));
        }
        return selected;
    }

    /// <summary>بترتيب الاسم.</summary>
    internal async Task<List<ReportCustomer>> LoadAsync(IQueryable<Customer> selected, CancellationToken ct) =>
        [.. (await (from c in selected join a in accounts.Query() on c.AccountId equals a.Id select new { Card = c, a.Code, a.Name, a.LatinName }).ToListAsync(ct))
            .Select(x => new ReportCustomer(x.Card.Id, x.Card.Number, LocalName.Of(x.Card.CustomerName, x.Card.LatinName), x.Card.AccountId, x.Code,
                LocalName.Of(x.Name, x.LatinName), x.Card.Phone1, x.Card.Mobile, x.Card.Email, x.Card.Address, x.Card.Area, x.Card.City, x.Card.Country, x.Card.Notes,
                x.Card.GpsX, x.Card.GpsY))
            .OrderBy(c => c.Name, StringComparer.CurrentCulture).ThenBy(c => c.Number)];
}
