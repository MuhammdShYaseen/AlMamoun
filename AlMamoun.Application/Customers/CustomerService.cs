using AlMamoun.Application.Accounts;
using AlMamoun.Application.Payments;
using AlMamoun.Application.Security;
using AlMamoun.Application.Settings;
using AlMamoun.Contracts.DTOs.Accounts;
using AlMamoun.Contracts.DTOs.Customers;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Distribution.Visits;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Settings;
using AlMamoun.Domain.Accounting.CostCenters;

namespace AlMamoun.Application.Customers;

/// <summary>الزبائن والموردون. لكل منهم حساب في شجرة الحسابات.</summary>
public sealed class CustomerService(
    IRepository<Customer> customers,
    IRepository<Account> accounts,
    IRepository<CustomerMaterialPrice> prices,
    IRepository<Material> materials,
    IRepository<DistributionRoute> routes,
    IRepository<Option> options,
    IRepository<Picture> pictures,
    IRepository<CostCenter> costCenters,
    AccountService accountService,
    CardScope scope,
    CardAccess access,
    ConditionFilter conditions,
    CustomFieldEditor customFields,
    BillTerms billTerms,
    IUsageChecker usage,
    OperationLog log,
    IUnitOfWork unitOfWork) : ICustomerService
{
    // ── القراءة ──────────────────────────────────────────────────────────────

    public async Task<CustomerDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var c = await customers.GetRequiredAsync(id, ct);
        await access.EnsureAsync(PermissionOperation.Browse, c, ct);
        var account = await accounts.GetByIdAsync(c.AccountId, ct);
        var balance = account?.Security <= await BalanceLimitAsync(ct) ? account : null;
        return new CustomerDetails
        {
            Id = c.Id, Number = c.Number, Name = c.CustomerName, LatinName = c.LatinName, Notes = c.Notes, Security = c.Security,
            AccountId = c.AccountId, AccountCode = account?.Code ?? "", Debit = balance?.Debit ?? 0, Credit = balance?.Credit ?? 0,
            DefaultPrice = c.DefaultPrice, DiscountRatio = c.DiscountRatio, ContraDiscountAccountId = c.ContraDiscountAccountId,
            ConditionalContraDiscountAccountId = c.ConditionalContraDiscountAccountId, AddedValueAccountId = c.AddedValueAccountId,
            CostCenterId = c.CostCenterId, Barcode = c.Barcode, Head = c.Head, PictureId = c.PictureId, IsHidden = c.Hide,
            Phone = c.Phone1, Phone2 = c.Phone2, Mobile = c.Mobile, Fax = c.Fax, Telex = c.Telex, Pager = c.Pager, Email = c.Email,
            HomePage = c.HomePage, Country = c.Country, City = c.City, Area = c.Area, Street = c.Street, Address = c.Address,
            PostBox = c.PostBox, ZipCode = c.ZipCode, GpsX = c.GpsX, GpsY = c.GpsY, GpsZ = c.GpsZ,
            Prefix = c.Prefix, Suffix = c.Suffix, Nationality = c.Nationality, Gender = c.Gender, Certificate = c.Certificate,
            Job = c.Job, JobCategory = c.JobCategory, Hobbies = c.Hobbies,
            DateOfBirth = c.DateOfBirth == Entity.NoDate ? null : c.DateOfBirth,
            UserField1 = c.UserField1, UserField2 = c.UserField2, UserField3 = c.UserField3, UserField4 = c.UserField4,
            CustomFields = await customFields.GetAsync(CustomFieldTarget.Customer, id, ct)
        };
    }

    public async Task<PagedResult<CustomerResponse>> GetListAsync(
        string? search = null, Guid? accountId = null, bool includeHidden = true, Guid? conditionId = null, int page = 1, int pageSize = 100,
        CancellationToken ct = default)
    {
        var accountIds = accountId is { } id ? (await scope.OfAccountAsync(id, ct)).ConvertAll(a => a.Id) : null;
        var balanceLimit = await BalanceLimitAsync(ct);
        var query = (await access.CustomersAsync(customers.Query(), ct)).AsNoTracking()
            .Where(c => search == null || c.CustomerName.Contains(search) || c.LatinName.Contains(search)
                || c.Phone1.Contains(search) || c.Phone2.Contains(search) || c.Mobile.Contains(search) || c.Barcode == search)
            .Where(c => includeHidden || !c.Hide);
        if (accountIds is not null)
            query = query.Where(c => accountIds.Contains(c.AccountId));
        query = await conditions.ApplyAsync(query, conditionId, ct);
        return await (
            from c in query
            join a in accounts.Query() on c.AccountId equals a.Id
            orderby c.CustomerName
            select new CustomerResponse(c.Id, c.Number, c.CustomerName, c.LatinName, c.AccountId, a.Code,
                a.Security <= balanceLimit ? a.Debit : 0, a.Security <= balanceLimit ? a.Credit : 0,
                c.Phone1, c.Mobile, c.Email, c.Address, c.City, c.Country, c.Hide, c.Notes)).ToPagedAsync(page, pageSize, ct);
    }

    public async Task<IReadOnlyList<CustomerPriceResponse>> GetPricesAsync(Guid id, CancellationToken ct = default)
    {
        await access.EnsureAsync(PermissionOperation.Browse, await customers.GetRequiredAsync(id, ct), ct);
        var visible = await access.MaterialsAsync(materials.Query(), PermissionOperation.Browse, ct);
        return await (
            from p in prices.Query().AsNoTracking()
            join m in visible on p.MaterialId equals m.Id
            where p.CustomerId == id
            orderby m.Code, p.Unit
            select new CustomerPriceResponse(m.Id, m.Code, m.Name, p.Unit, p.Price, p.DiscountValue, p.ExtraValue,
                p.CurrencyId, p.CurrencyRate, p.Date)).ToListAsync(ct);
    }

    // ── التعديل ──────────────────────────────────────────────────────────────

    public Task<Guid> CreateAsync(CustomerRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(() => AddAsync(request, ct), ct);

    /// <summary>يعمل داخل IUnitOfWork.ExecuteAsync.</summary>
    internal async Task<Guid> AddAsync(CustomerRequest request, CancellationToken ct, Guid? id = null)
    {
        await access.EnsureAsync(PermissionSubject.Customer, PermissionOperation.Enter, request.Security ?? 1, ct);
        await EnsureBarcodeIsFreeAsync(request.Barcode, Guid.Empty, ct);
        if (request.AccountId is { } existing)
            (await accounts.GetRequiredAsync(existing, ct)).EnsureAcceptsEntries();
        var accountId = request.AccountId ?? await accountService.AddAsync(new AccountRequest
        {
            Code = request.AccountCode, Name = request.Name, LatinName = request.LatinName,
            ParentId = request.ParentAccountId ?? await GetDefaultParentAsync(ct)
        }, ct);

        var customer = new Customer(request.Name ?? "", accountId);
        customer.KeepImportedId(id);
        customer.Update(number: await customers.Query().NextNumberAsync(c => c.Number, ct), security: 1);
        await ApplyAsync(customer, request, ct);
        await customers.AddAsync(customer, ct);
        await log.RecordAsync(customer, UserLogEvent.Add, ct);
        await customFields.SaveAsync(CustomFieldTarget.Customer, customer.Id, request.CustomFields, isNew: true, ct);
        return customer.Id;
    }

    public Task UpdateAsync(Guid id, CustomerRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await ChangeAsync(id, request, ct);
            return true;
        }, ct);

    /// <summary>يعمل داخل IUnitOfWork.ExecuteAsync.</summary>
    internal async Task ChangeAsync(Guid id, CustomerRequest request, CancellationToken ct)
    {
        await EnsureBarcodeIsFreeAsync(request.Barcode, id, ct);
        var customer = await customers.GetRequiredAsync(id, ct);
        await access.EnsureAsync(PermissionOperation.Modify, customer, ct, request.Security ?? 0);
        await log.RecordAsync(customer, UserLogEvent.Modify, ct);
        if (request.AccountId is { } accountId && accountId != customer.AccountId)
        {
            (await accounts.GetRequiredAsync(accountId, ct)).EnsureAcceptsEntries();
            customer.ChangeAccount(accountId);
        }
        await ApplyAsync(customer, request, ct);
        await customFields.SaveAsync(CustomFieldTarget.Customer, id, request.CustomFields, isNew: false, ct);
    }

    // المصدر: prcAccount_delete و trg_cu000_DistLines
    public Task DeleteAsync(Guid id, bool withAccount = false, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var customer = await customers.GetRequiredAsync(id, ct);
            await access.EnsureAsync(PermissionOperation.Delete, customer, ct);
            if (withAccount)
                await accountService.EnsureCanDeleteAsync(customer.AccountId, ct);
            if (await usage.IsUsedAsync<Customer>(id, ct, typeof(CustomerMaterialPrice), typeof(DistributionRoute)))
                throw new DomainException("InUse", Messages.CardInUse, customer.CustomerName);

            prices.RemoveRange(await prices.Query().Where(p => p.CustomerId == id).ToListAsync(ct));
            routes.RemoveRange(await routes.Query().Where(r => r.CustomerId == id).ToListAsync(ct));
            await customFields.DeleteAsync(CustomFieldTarget.Customer, id, ct);
            await billTerms.RemoveAsync(PaymentTermOwner.Customer, id, ct);
            await log.RecordAsync(customer, UserLogEvent.Delete, ct);
            customers.Remove(customer);
            if (withAccount)
            {
                // حفظ ضمن الـ transaction نفسها، حتى لا يُعدّ الحساب مستخدماً في بطاقة الزبون المحذوفة
                await unitOfWork.SaveChangesAsync(ct);
                await accountService.RemoveAsync(customer.AccountId, ct);
            }
            return true;
        }, ct);

    private Task<int> BalanceLimitAsync(CancellationToken ct) => access.LimitAsync(PermissionSubject.AccountBalance, PermissionOperation.Enter, ct);

    private async Task<Guid?> GetDefaultParentAsync(CancellationToken ct) =>
        await options.IsOnAsync(OptionNames.CustomerAccountIsAutomatic, ct)
            ? await options.GetGuidAsync(OptionNames.CustomerParentAccount, ct)
            : null;

    // المصدر: trg_cu000_Barcode
    private async Task EnsureBarcodeIsFreeAsync(string? barcode, Guid customerId, CancellationToken ct)
    {
        if (!string.IsNullOrEmpty(barcode)
            && await customers.Query().FirstOrDefaultAsync(c => c.Barcode == barcode && c.Id != customerId, ct) is { } other)
            throw new DomainException("MamE0550", Messages.CustomerBarcodeUsed, barcode, other.CustomerName);
    }

    private async Task ApplyAsync(Customer customer, CustomerRequest r, CancellationToken ct)
    {
        if (r.PictureId is { } pictureId && pictureId != Guid.Empty)
            await pictures.GetRequiredAsync(pictureId, ct);
        await accounts.EnsureExistAsync(ct, r.ContraDiscountAccountId, r.ConditionalContraDiscountAccountId, r.AddedValueAccountId);
        await costCenters.EnsureExistAsync(ct, r.CostCenterId);
        customer.Update(customerName: r.Name, latinName: r.LatinName, notes: r.Notes, security: r.Security,
            defaultPrice: r.DefaultPrice, discountRatio: r.DiscountRatio, contraDiscountAccountId: r.ContraDiscountAccountId,
            conditionalContraDiscountAccountId: r.ConditionalContraDiscountAccountId, addedValueAccountId: r.AddedValueAccountId,
            costCenterId: r.CostCenterId, barcode: r.Barcode, head: r.Head, pictureId: r.PictureId, hide: r.IsHidden);
        customer.SetContact(address: r.Address, phone1: r.Phone, phone2: r.Phone2, fax: r.Fax, telex: r.Telex, email: r.Email,
            homePage: r.HomePage, gpsX: r.GpsX, gpsY: r.GpsY, gpsZ: r.GpsZ, area: r.Area, city: r.City, street: r.Street,
            postBox: r.PostBox, zipCode: r.ZipCode, mobile: r.Mobile, pager: r.Pager, country: r.Country);
        customer.SetPersonal(nationality: r.Nationality, prefix: r.Prefix, suffix: r.Suffix, hobbies: r.Hobbies, gender: r.Gender,
            certificate: r.Certificate, dateOfBirth: r.DateOfBirth, job: r.Job, jobCategory: r.JobCategory,
            userField1: r.UserField1, userField2: r.UserField2, userField3: r.UserField3, userField4: r.UserField4);
    }
}
