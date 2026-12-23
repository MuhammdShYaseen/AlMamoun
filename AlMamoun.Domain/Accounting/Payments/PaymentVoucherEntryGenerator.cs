using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.JournalEntries;

namespace AlMamoun.Domain.Accounting.Payments;

/// <summary>
/// يولّد قيد سند القبض أو الدفع أو اليومية من الأسطر التي أدخلها المستخدم. المصدر: prcReGenEntry_Py.
/// الأسطر المدخلة لا تتضمن حساب السند الرئيسي: أسطره تضاف هنا.
/// </summary>
/// <param name="findAccount">يعيد الحساب أو null.</param>
public sealed class PaymentVoucherEntryGenerator(Func<Guid, Account?> findAccount)
{
    public GeneratedEntry Generate(
        PaymentVoucher voucher, JournalEntryType type, IReadOnlyList<JournalEntryLine> lines, int entryNumber)
    {
        if (lines.Count == 0)
            throw new DomainException("NoLines", Messages.VoucherHasNoLines, voucher.Number);
        if (voucher.AccountId != Guid.Empty && lines.Any(l => l.AccountId == voucher.AccountId))
            throw new DomainException("VoucherAccount", Messages.VoucherAccountInLines, voucher.Number);

        var entry = new JournalEntry(voucher.Date);
        entry.Update(type: 1, number: entryNumber, notes: voucher.Notes, currencyRate: voucher.CurrencyRate,
            security: voucher.Security, branchId: voucher.BranchId, currencyId: voucher.CurrencyId,
            journalEntryTypeId: type.Id);

        var hasMainAccount = voucher.AccountId != Guid.Empty;
        var taxes = new List<JournalEntryLine>();
        foreach (var line in lines)
        {
            entry.AddLine(WithoutTax(line, type, hasMainAccount ? voucher.AccountId : line.ContraAccountId, taxes));
            if (hasMainAccount && type.Detailed)
                entry.AddLine(ContraLine(line, voucher, type));
        }
        foreach (var tax in taxes)
            entry.AddLine(tax);
        if (hasMainAccount && !type.Detailed)
            AddSummary(entry, voucher, lines);

        var source = new JournalEntrySource(entry.Id, voucher.Id, JournalEntrySourceType.PaymentVoucher);
        source.Update(voucher.Number);
        return new GeneratedEntry(entry, source, []);
    }

    /// <summary>المبلغ المدخل يشمل الضريبة: تُفصل في سطر على حساب الضريبة، ويبقى للحساب الصافي.</summary>
    private JournalEntryLine WithoutTax(
        JournalEntryLine line, JournalEntryType type, Guid contraAccountId, List<JournalEntryLine> taxes)
    {
        var account = type.IsUsingAddedValue ? findAccount(line.AccountId) : null;
        var rate = account is { IsUsingAddedValue: true } ? account.DefaultAddedValue : 0;
        var share = rate > 0 ? rate / (rate + 100) : 0;

        var net = Copy(line, line.AccountId, line.Debit * (1 - share), line.Credit * (1 - share), contraAccountId,
            line.CostCenterId, line.CurrencyId, line.CurrencyRate, line.Notes, addedValue: line.AddedValue);
        if (share > 0)
            taxes.Add(Copy(line, account!.AddedValueAccountId, line.Debit * share, line.Credit * share, contraAccountId,
                line.CostCenterId, line.CurrencyId, line.CurrencyRate,
                string.Format(Messages.NoteVoucherTax, line.Notes), parentVatLineId: net.Id));
        return net;
    }

    private static JournalEntryLine ContraLine(JournalEntryLine line, PaymentVoucher voucher, JournalEntryType type) =>
        Copy(line, voucher.AccountId, line.Credit, line.Debit, line.AccountId,
            type.CostForBothAccount ? line.CostCenterId : Guid.Empty, voucher.CurrencyId,
            line.CurrencyId == voucher.CurrencyId ? line.CurrencyRate : voucher.CurrencyRate, line.Notes);

    /// <summary>السند غير التفصيلي: يقابل كل الأسطر سطر واحد على الحساب الرئيسي لكل جهة.</summary>
    private static void AddSummary(JournalEntry entry, PaymentVoucher voucher, IReadOnlyList<JournalEntryLine> lines)
    {
        var debit = lines.Sum(l => l.Credit);
        var credit = lines.Sum(l => l.Debit);
        if (debit > 0)
            entry.AddLine(new(voucher.AccountId, debit: debit, currencyId: voucher.CurrencyId, currencyRate: voucher.CurrencyRate));
        if (credit > 0)
            entry.AddLine(new(voucher.AccountId, credit: credit, currencyId: voucher.CurrencyId, currencyRate: voucher.CurrencyRate));
    }

    private static JournalEntryLine Copy(
        JournalEntryLine line, Guid accountId, decimal debit, decimal credit, Guid contraAccountId, Guid costCenterId,
        Guid currencyId, decimal currencyRate, string notes, decimal addedValue = 0, Guid parentVatLineId = default) =>
        new(accountId, line.Date, debit, credit, notes, currencyRate, line.Class, line.Number1, line.Number2,
            line.VendorNumber, line.SalesmanNumber, currencyId, costCenterId, contraAccountId, addedValue, parentVatLineId);
}
