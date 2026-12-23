using AlMamoun.Application.Accounts;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Customers;

namespace AlMamoun.Application.Customers;

/// <summary>الزبائن والموردون. لكل منهم حساب في شجرة الحسابات.</summary>
public sealed class CustomerService(
    IRepository<Customer> customers,
    IRepository<Account> accounts,
    AccountService accountService,
    IUsageChecker usage,
    IUnitOfWork unitOfWork)
{
    public async Task<CustomerResponse> GetAsync(Guid id, CancellationToken ct = default) =>
        await Responses(customers.Query().Where(c => c.Id == id)).FirstOrDefaultAsync(ct)
            ?? throw RepositoryExtensions.NotFound<Customer>();

    /// <param name="search">جزء من الاسم أو رقم الهاتف.</param>
    public Task<PagedResult<CustomerResponse>> GetListAsync(
        string? search = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        Responses(customers.Query()
                .Where(c => search == null || c.CustomerName.Contains(search) || c.LatinName.Contains(search)
                    || c.Phone1.Contains(search) || c.Mobile.Contains(search))
                .OrderBy(c => c.CustomerName))
            .ToPagedAsync(page, pageSize, ct);

    public Task<Guid> CreateAsync(CustomerRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            Guid accountId;
            if (request.AccountId is { } existing)
                accountId = (await accounts.GetRequiredAsync(existing, ct)).Id;
            else
                accountId = await accountService.AddAsync(new AccountRequest
                {
                    Code = request.AccountCode, Name = request.Name, LatinName = request.LatinName,
                    ParentId = request.ParentAccountId
                }, ct);

            var customer = new Customer(request.Name ?? "", accountId);
            customer.Update(number: await customers.Query().NextNumberAsync(c => c.Number, ct), security: 1);
            Apply(customer, request);
            await customers.AddAsync(customer, ct);
            return customer.Id;
        }, ct);

    /// <summary>حساب الزبون لا يتغير بعد إنشائه.</summary>
    public Task UpdateAsync(Guid id, CustomerRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            Apply(await customers.GetRequiredAsync(id, ct), request);
            return true;
        }, ct);

    /// <summary>يحذف بطاقة الزبون ويبقى حسابه، ويمكن حذفه من شجرة الحسابات إذا لم يكن مستخدماً.</summary>
    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var customer = await customers.GetRequiredAsync(id, ct);
            if (await usage.IsUsedAsync<Customer>(id, ct))
                throw new DomainException("InUse", Messages.CardInUse, customer.CustomerName);
            customers.Remove(customer);
            return true;
        }, ct);

    private IQueryable<CustomerResponse> Responses(IQueryable<Customer> query) =>
        from c in query.AsNoTracking()
        join a in accounts.Query() on c.AccountId equals a.Id
        select new CustomerResponse(c.Id, c.Number, c.CustomerName, c.LatinName, c.AccountId, a.Code, a.Debit, a.Credit,
            c.Phone1, c.Mobile, c.Email, c.Address, c.City, c.Country, c.Notes);

    private static void Apply(Customer customer, CustomerRequest request)
    {
        customer.Update(customerName: request.Name, latinName: request.LatinName, notes: request.Notes,
            defaultPrice: request.DefaultPrice, discountRatio: request.DiscountRatio,
            addedValueAccountId: request.AddedValueAccountId, costCenterId: request.CostCenterId);
        customer.SetContact(address: request.Address, phone1: request.Phone, email: request.Email, mobile: request.Mobile,
            city: request.City, country: request.Country);
    }
}
