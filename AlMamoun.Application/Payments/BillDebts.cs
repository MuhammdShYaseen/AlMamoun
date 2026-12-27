using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Accounting.Payments;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Billing.PaymentTerms;
using AlMamoun.Domain.Customers;

namespace AlMamoun.Application.Payments;

/// <summary>ما على كل فاتورة وما سُدّد منها، لعدة فواتير معاً. الحساب نفسه في DebtSettlementService.GetByBillAsync لفاتورة واحدة.</summary>
public sealed class BillDebts(
    IRepository<JournalEntrySource> sources,
    IRepository<JournalEntry> entries,
    IRepository<DebtSettlement> settlements,
    IRepository<PaymentTerm> terms,
    IRepository<Bill> bills,
    IRepository<BillType> types,
    IRepository<Customer> customers)
{
    /// <summary>أصغر باقٍ يُعدّ الزبون متأخراً به. المصدر: fnIsCustomerHasDuePayments.</summary>
    private const decimal OverdueTolerance = 0.9m;

    /// <param name="Net">صافي القيد على حساب الفاتورة: موجب إذا كان لنا.</param>
    /// <param name="Settled">ما رُبط به من مستندات أخرى، بالعملة الأساسية.</param>
    internal sealed record Debt(decimal Net, decimal Settled)
    {
        public decimal Amount => Math.Abs(Net);
        public decimal Remaining => Amount - Settled;
    }

    /// <summary>المستند الذي لا قيد له لا يرد في النتيجة.</summary>
    /// <param name="documents">معرّفات الفواتير، أو قيود الاستحقاقات الافتتاحية.</param>
    /// <param name="accountOf">حساب الزبون في كل مستند.</param>
    internal async Task<Dictionary<Guid, Debt>> LoadAsync(IQueryable<Guid> documents, IReadOnlyDictionary<Guid, Guid> accountOf, CancellationToken ct)
    {
        var linked =
            from s in sources.Query()
            where (s.SourceType == JournalEntrySourceType.Bill || s.SourceType == JournalEntrySourceType.OpeningDue) && documents.Contains(s.SourceId)
            join e in entries.Query().IgnoreAutoIncludes() on s.JournalEntryId equals e.Id
            from l in e.Lines
            select new { DocumentId = s.SourceId, l.Id, l.AccountId, l.Debit, l.Credit };
        var lines = (await linked.ToListAsync(ct)).FindAll(l => accountOf.TryGetValue(l.DocumentId, out var account) && account == l.AccountId);
        var asDebt = await (from p in settlements.Query() join l in linked on p.DebtLineId equals l.Id select p).AsNoTracking().ToListAsync(ct);
        var asPayment = await (from p in settlements.Query() join l in linked on p.PaymentLineId equals l.Id select p).AsNoTracking().ToListAsync(ct);

        var documentOf = lines.ToDictionary(l => l.Id, l => l.DocumentId);
        var isDebit = lines.ToDictionary(l => l.Id, l => l.Debit > 0);
        // موجب لما سُدّد من سطر مدين، وسالب لما سُدّد من سطر دائن
        var signed = new Dictionary<Guid, decimal>();
        foreach (var p in asDebt.Concat(asPayment).DistinctBy(p => p.Id))
        {
            var debtOf = documentOf.TryGetValue(p.DebtLineId, out var debtDocument) ? debtDocument : (Guid?)null;
            var paymentOf = documentOf.TryGetValue(p.PaymentLineId, out var paymentDocument) ? paymentDocument : (Guid?)null;
            // ما رُبط داخل المستند نفسه، كالدفعة الأولى، محسوب في صافيه
            if (debtOf == paymentOf)
                continue;
            Add(debtOf, p.DebtLineId, p.Value);
            Add(paymentOf, p.PaymentLineId, p.TakenFromPayment);
        }
        return lines.GroupBy(l => l.DocumentId).ToDictionary(g => g.Key, g =>
        {
            var net = g.Sum(l => l.Debit - l.Credit);
            return new Debt(net, signed.GetValueOrDefault(g.Key) * (net < 0 ? -1 : 1));
        });

        void Add(Guid? document, Guid lineId, decimal value)
        {
            if (document is { } id)
                signed[id] = signed.GetValueOrDefault(id) + (isDebit[lineId] ? value : -value);
        }
    }

    /// <summary>هل على الزبون فاتورة إخراج آجلة مرحّلة فات استحقاقها ولم تُسدَّد؟ المصدر: trg_bu000_StopCustomer و fnIsCustomerHasDuePayments.</summary>
    internal async Task<bool> HasOverdueAsync(Guid customerId, DateTime today, CancellationToken ct)
    {
        if (customerId == Guid.Empty || await customers.GetByIdAsync(customerId, ct) is not { } customer)
            return false;
        var accountId = customer.AccountId;
        var late = terms.Query().Where(t => t.OwnerType == PaymentTermOwner.Bill && t.DueDate < today.Date);
        var outputs = types.Query().Where(t => t.IsOutput).Select(t => t.Id);
        var found = await (
            from b in bills.Query().IgnoreAutoIncludes()
            where b.CustomerId == customerId && b.IsPosted && b.PaymentMethod == PaymentMethod.Credit && outputs.Contains(b.BillTypeId)
                && late.Any(t => !t.IsTransferred && t.OwnerId == b.Id)
            select new { b.Id, b.CustomerAccountId }).ToListAsync(ct);
        var opening = await late.Where(t => t.IsTransferred && t.CustomerAccountId == accountId && t.Debit > 0).Select(t => t.OwnerId).ToListAsync(ct);
        var accountOf = found.ToDictionary(b => b.Id, b => b.CustomerAccountId);
        foreach (var id in opening)
            accountOf[id] = accountId;
        if (accountOf.Count == 0)
            return false;
        var ids = accountOf.Keys.ToList();
        var debts = await LoadAsync(late.Where(t => ids.Contains(t.OwnerId)).Select(t => t.OwnerId), accountOf, ct);
        return debts.Values.Any(d => d.Net > 0 && d.Remaining > OverdueTolerance);
    }
}
