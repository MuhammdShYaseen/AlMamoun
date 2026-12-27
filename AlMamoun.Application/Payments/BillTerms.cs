using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Billing.PaymentTerms;

namespace AlMamoun.Application.Payments;

/// <summary>استحقاق الفاتورة: يُؤخذ من شرط زبونها أو نمطها، ويتبعها إذا عُدّلت. المصدر: prcSavePayCond.</summary>
public sealed class BillTerms(IRepository<PaymentTerm> terms)
{
    internal Task<PaymentTerm?> FindAsync(PaymentTermOwner owner, Guid ownerId, CancellationToken ct) =>
        terms.Query().FirstOrDefaultAsync(t => t.OwnerType == owner && t.OwnerId == ownerId && !t.IsTransferred, ct);

    /// <summary>بعد كل حفظ للفاتورة. الفاتورة النقدية لا استحقاق لها.</summary>
    /// <param name="dueDate">تاريخ حدده المستخدم، أو null ليُحسب.</param>
    internal async Task FollowAsync(Bill bill, BillType type, DateTime? dueDate, CancellationToken ct)
    {
        var term = await FindAsync(PaymentTermOwner.Bill, bill.Id, ct);
        if (bill.PaymentMethod != PaymentMethod.Credit)
        {
            if (dueDate is not null)
                throw new DomainException("DueDate", Messages.DueDateNeedsCredit);
            if (term is not null)
                terms.Remove(term);
            return;
        }
        // زبون آخر، فشرط آخر
        if (term is not null && term.CustomerAccountId != bill.CustomerAccountId && dueDate is null)
        {
            terms.Remove(term);
            term = null;
        }
        if (term is null)
        {
            term = dueDate is not null ? new PaymentTerm(PaymentTermOwner.Bill, bill.Id)
                : type.PayTerms && await FindTemplateAsync(bill, type, ct) is { } template ? PaymentTerm.ForBill(bill.Id, template) : null;
            if (term is null)
                return;
            await terms.AddAsync(term, ct);
        }
        if (dueDate is { } date)
            term.SetDueDate(bill.Date, date);
        term.Follow(bill, type);
    }

    private async Task<PaymentTerm?> FindTemplateAsync(Bill bill, BillType type, CancellationToken ct)
    {
        var ofCustomer = bill.CustomerId == Guid.Empty ? null : await FindAsync(PaymentTermOwner.Customer, bill.CustomerId, ct);
        if (ofCustomer is { IsDisabled: false })
            return ofCustomer;
        return await FindAsync(PaymentTermOwner.BillType, type.Id, ct) is { IsDisabled: false } ofType ? ofType : null;
    }

    /// <summary>مع حذف الزبون أو النمط أو الفاتورة.</summary>
    internal async Task RemoveAsync(PaymentTermOwner owner, Guid ownerId, CancellationToken ct) =>
        terms.RemoveRange(await terms.Query().Where(t => t.OwnerType == owner && t.OwnerId == ownerId && !t.IsTransferred).ToListAsync(ct));
}
