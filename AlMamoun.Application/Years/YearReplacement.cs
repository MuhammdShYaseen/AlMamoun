using AlMamoun.Application.Bills;
using AlMamoun.Application.JournalEntries;
using AlMamoun.Application.Maintenance;
using AlMamoun.Application.Payments;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Accounting.Payments;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Billing.PaymentTerms;
using AlMamoun.Domain.Cheques;

namespace AlMamoun.Application.Years;

/// <summary>
/// يستبدل المستندات الافتتاحية في ملف سنة جديدة فيه حركات. المصدر: prcReTrance، الذي يحذفها ويترك دفعاتها معلّقة.
/// </summary>
public sealed class YearReplacement(
    IRepository<JournalEntry> entries,
    IRepository<JournalEntrySource> sources,
    IRepository<PaymentVoucher> vouchers,
    IRepository<Bill> bills,
    IRepository<BillType> types,
    IRepository<PaymentTerm> terms,
    IRepository<DebtAge> ages,
    IRepository<Cheque> cheques,
    BillService billService,
    Ledger ledger,
    DebtLinks debtLinks,
    YearOpening opening,
    StockRebuilder stock,
    IMaintenanceService maintenance,
    IUnitOfWork unitOfWork)
{
    /// <param name="SourceId">أصل الاستحقاق، أو Guid.Empty للقيد الافتتاحي.</param>
    private sealed record OldEntry(Guid BranchId, Guid SourceId, int Number, List<DebtLinks.Loose> Links);

    private sealed record Removed(List<OldEntry> Entries, Dictionary<Guid, int> BillNumbers, int Lost);

    internal async Task<YearDocuments> RunAsync(YearSnapshot snapshot, YearTarget target, CancellationToken ct)
    {
        var year = snapshot.In(target.Map);
        var old = await unitOfWork.ExecuteAsync(() => RemoveAsync(target, ct), ct);
        await unitOfWork.ExecuteAsync(async () =>
        {
            foreach (var cheque in await cheques.Query().Where(c => target.NewCheques.Contains(c.Id)).ToListAsync(ct))
                cheque.CarryOver();
            return true;
        }, ct);

        var written = await opening.WriteAsync(year, ct);
        var warnings = written.Warnings.ToList();
        await unitOfWork.ExecuteAsync(async () =>
        {
            warnings.AddRange(await ReconnectAsync(old, written, ct));
            return true;
        }, ct);
        // سعر بضاعة أول المدة يغيّر الوسطي وأرباح كل ما بعدها
        await unitOfWork.ExecuteAsync(() => stock.ApplyAsync(resets: false, ct), ct);
        await maintenance.RebuildBalancesAsync(ct);
        if (await bills.Query().AnyAsync(b => b.IsPosted && types.Query().Any(t => t.Id == b.BillTypeId && t.ContinuousInventory), ct))
            warnings.Add(new DomainWarning("YearStockEntries", Guid.Empty, Messages.YearStockEntries));
        return written with { Warnings = warnings };
    }

    // ── الحذف ────────────────────────────────────────────────────────────────

    private async Task<Removed> RemoveAsync(YearTarget target, CancellationToken ct)
    {
        var billNumbers = new Dictionary<Guid, int>();
        foreach (var id in target.Bills)
            if (await bills.GetByIdAsync(id, ct) is { } bill)
            {
                billNumbers.TryAdd(bill.BranchId, bill.Number);
                await RemoveAgesAsync(bill.Items.Select(i => i.Id), ct);
                await billService.RemoveAsync(bill, await types.GetRequiredAsync(bill.BillTypeId, ct), isGeneratedFromAssembly: false, ct);
                await unitOfWork.SaveChangesAsync(ct);
            }

        var sourceOf = target.Dues.ToDictionary(d => d.Id, d => d.SourceId);
        var ids = target.Entries.Concat(sourceOf.Keys).ToList();
        var all = await entries.Query().Where(e => ids.Contains(e.Id)).ToListAsync(ct);
        // تُؤخذ الروابط كلها قبل حذف أي قيد
        var entryOf = all.SelectMany(e => e.Lines.Select(l => (l.Id, Entry: e.Id))).ToDictionary(l => l.Id, l => l.Entry);
        var links = (await debtLinks.TakeAsync(all, ct)).ToLookup(l => entryOf[l.IsDebtSide ? l.Settlement.DebtLineId : l.Settlement.PaymentLineId]);
        var between = await debtLinks.CountBetweenAsync(all, ct);

        var result = new List<OldEntry>();
        foreach (var entry in all)
        {
            result.Add(new OldEntry(entry.BranchId, sourceOf.GetValueOrDefault(entry.Id), entry.Number, [.. links[entry.Id]]));
            await RemoveAgesAsync(entry.Lines.Select(l => l.Id), ct);
            terms.RemoveRange(await terms.Query().Where(t => t.OwnerId == entry.Id && t.IsTransferred).ToListAsync(ct));
            // السند الافتتاحي يُحذف مع قيده
            var voucherIds = await sources.Query().Where(s => s.JournalEntryId == entry.Id && s.SourceType == JournalEntrySourceType.PaymentVoucher).Select(s => s.SourceId).ToListAsync(ct);
            vouchers.RemoveRange(await vouchers.Query().Where(v => voucherIds.Contains(v.Id)).ToListAsync(ct));
            await ledger.DeleteAsync(entry, ct);
        }
        return new Removed(result, billNumbers, between);
    }

    private async Task RemoveAgesAsync(IEnumerable<Guid> references, CancellationToken ct)
    {
        var ids = references.ToList();
        ages.RemoveRange(await ages.Query().Where(a => ids.Contains(a.ReferenceId)).ToListAsync(ct));
    }

    // ── الربط ────────────────────────────────────────────────────────────────

    /// <summary>دفعات السنة الجديدة تعود إلى الاستحقاق نفسه وإلى القيد الافتتاحي لفرعها، وتأخذ المستندات أرقامها السابقة.</summary>
    private async Task<List<DomainWarning>> ReconnectAsync(Removed old, YearDocuments written, CancellationToken ct)
    {
        var warnings = new List<DomainWarning>();
        var lost = old.Lost;
        var sourceOf = written.Dues.ToDictionary(d => d.Id, d => d.SourceId);
        var ids = written.Entries.Concat(sourceOf.Keys).ToList();
        var fresh = await entries.Query().Where(e => ids.Contains(e.Id)).ToListAsync(ct);
        foreach (var previous in old.Entries)
        {
            var entry = fresh.Find(e => e.BranchId == previous.BranchId && sourceOf.GetValueOrDefault(e.Id) == previous.SourceId);
            if (entry is null)
            {
                lost += previous.Links.Count;
                continue;
            }
            fresh.Remove(entry);
            if (!await entries.Query().AnyAsync(e => e.Number == previous.Number && e.BranchId == previous.BranchId, ct))
                entry.ChangeNumber(previous.Number);
            warnings.AddRange(await debtLinks.RestoreAsync(previous.Links, entry, entry.Id, ct));
        }
        if (lost > 0)
            warnings.Add(new DomainWarning("MamW0083", Guid.Empty, Messages.PaymentsNotReconnected, lost));

        foreach (var bill in await bills.Query().Where(b => written.Bills.Contains(b.Id)).ToListAsync(ct))
            if (old.BillNumbers.TryGetValue(bill.BranchId, out var number) && !await bills.Query().AnyAsync(b => b.BillTypeId == bill.BillTypeId && b.BranchId == bill.BranchId && b.Number == number, ct))
                bill.ChangeNumber(number);
        return warnings;
    }
}
