using AlMamoun.Contracts.DTOs.Payments;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Billing.PaymentTerms;
using AlMamoun.Domain.Customers;

namespace AlMamoun.Application.Payments;

/// <summary>شروط الدفع للزبائن وأنماط الفواتير، واستحقاق الفاتورة الواحدة.</summary>
public sealed class PaymentTermService(
    IRepository<PaymentTerm> terms,
    IRepository<Customer> customers,
    IRepository<BillType> billTypes,
    IRepository<Bill> bills,
    IRepository<Account> accounts,
    BillTerms billTerms,
    IUnitOfWork unitOfWork) : IPaymentTermService
{
    public async Task<PaymentTermResponse> GetAsync(PaymentTermOwner owner, Guid ownerId, CancellationToken ct = default)
    {
        var bill = await FindOwnerAsync(owner, ownerId, ct);
        var term = await FindAsync(owner, ownerId, ct);
        return new PaymentTermResponse(owner, ownerId, term.Rule, term.Days, term.IsDisabled, bill is null ? null : term.DueDate, bill?.NetTotal,
            [.. term.Discounts.OrderBy(d => d.Days).Select(d => new PaymentTermDiscountResponse(new PaymentTermDiscountLine
            {
                Days = d.Days, Ratio = d.DiscountRatio, Value = d.DiscountValue, AccountId = d.DiscountAccountId == Guid.Empty ? null : d.DiscountAccountId
            }, bill?.Date.Date.AddDays(d.Days), bill is null ? null : d.AmountOf(bill.NetTotal)))]);
    }

    public Task SetAsync(PaymentTermOwner owner, Guid ownerId, PaymentTermRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var bill = await FindOwnerAsync(owner, ownerId, ct);
            if (request.DueDate is not null && bill is null)
                throw new DomainException("DueDate", Messages.DueDateNeedsCredit);
            var term = await billTerms.FindAsync(owner, ownerId, ct);
            if (term is null)
                await terms.AddAsync(term = new PaymentTerm(owner, ownerId), ct);

            term.SetRule(request.Rule, request.Days, request.IsDisabled);
            if (request.Discounts is { } discounts)
            {
                await accounts.EnsureUsableAsDefaultAsync(ct, [.. discounts.Select(d => d.AccountId)]);
                term.SetDiscounts([.. discounts.Select(d => new PaymentTermDiscount(d.Days, d.Ratio, d.Value, d.AccountId ?? Guid.Empty))]);
            }
            if (bill is null)
                return true;
            if (request.DueDate is { } dueDate)
                term.SetDueDate(bill.Date, dueDate);
            term.Follow(bill, await billTypes.GetRequiredAsync(bill.BillTypeId, ct));
            return true;
        }, ct);

    public Task DeleteAsync(PaymentTermOwner owner, Guid ownerId, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            terms.Remove(await FindAsync(owner, ownerId, ct));
            return true;
        }, ct);

    private async Task<PaymentTerm> FindAsync(PaymentTermOwner owner, Guid ownerId, CancellationToken ct) =>
        await billTerms.FindAsync(owner, ownerId, ct) ?? throw RepositoryExtensions.NotFound<PaymentTerm>();

    /// <returns>الفاتورة، أو null إذا كان الشرط لزبون أو لنمط.</returns>
    private async Task<Bill?> FindOwnerAsync(PaymentTermOwner owner, Guid ownerId, CancellationToken ct)
    {
        switch (owner)
        {
            case PaymentTermOwner.Customer:
                await customers.GetRequiredAsync(ownerId, ct);
                return null;
            case PaymentTermOwner.BillType:
                await billTypes.GetRequiredAsync(ownerId, ct);
                return null;
            case PaymentTermOwner.Bill when await bills.GetRequiredAsync(ownerId, ct) is { PaymentMethod: PaymentMethod.Credit } bill:
                return bill;
            default:
                throw new DomainException("PaymentTermOwner", Messages.PaymentTermOwnerInvalid);
        }
    }
}
