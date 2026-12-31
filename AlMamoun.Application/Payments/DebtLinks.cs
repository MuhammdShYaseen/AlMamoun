using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Accounting.Payments;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Payments;

/// <summary>
/// إبقاء الدفعات مربوطة بعد إعادة توليد القيد. المصدر: prcBill_reConnectPayments.
/// ربط الفاتورة يبقى في القاعدة ومعه معرّفها. وربط السند والقيد اليدوي يُحذف مع القيد القديم، فيُؤخذ قبله ويُعاد بعده، والأصل يضيّعه.
/// </summary>
public sealed class DebtLinks(IRepository<DebtSettlement> settlements, IRepository<JournalEntry> entries)
{
    /// <summary>طرف من ربط يلزمه سطر جديد.</summary>
    /// <param name="IsDebtSide">الطرف المفقود هو الدين، وإلا فهو الدفعة.</param>
    /// <param name="IsDebit">جهة السطر المفقود.</param>
    internal sealed record Loose(DebtSettlement Settlement, bool IsDebtSide, Guid AccountId, bool IsDebit)
    {
        public decimal Value => IsDebtSide ? Settlement.Value : Settlement.TakenFromPayment;
    }

    private sealed record Line(Guid Id, Guid AccountId, bool IsDebit, DateTime Date, int EntryNumber);

    /// <summary>ينقل دفعات الفاتورة إلى قيدها الجديد. ما لا يتسع له يُفك ويُنبَّه إليه.</summary>
    internal async Task<IReadOnlyList<DomainWarning>> ReconnectAsync(Bill bill, GeneratedEntry generated, CancellationToken ct)
    {
        var id = bill.Id;
        var rows = await settlements.Query().Where(s => s.ParentDebitId == id || s.ParentPayId == id).ToListAsync(ct);
        if (rows.Count == 0)
            return [];
        var others = await LoadLinesAsync(rows.ConvertAll(s => s.ParentDebitId == id ? s.PaymentLineId : s.DebtLineId), ct);
        // قيد الطرف الآخر قد يكون محذوفاً هو أيضاً، فيُؤخذ حساب الفاتورة وجهة ما عليها
        var isDebit = generated.Entry.Lines.Where(l => l.AccountId == bill.CustomerAccountId).Sum(l => l.Debit - l.Credit) > 0;
        var loose = new List<(Loose Side, DateTime Date, int Number)>();
        foreach (var row in rows)
        {
            if (row.ParentDebitId == id)
                Add(row, isDebtSide: true, others.GetValueOrDefault(row.PaymentLineId), isDebit);
            if (row.ParentPayId == id)
                Add(row, isDebtSide: false, others.GetValueOrDefault(row.DebtLineId), row.ParentDebitId == id ? !isDebit : isDebit);
        }
        return Relink([.. loose.OrderBy(x => x.Date).ThenBy(x => x.Number).Select(x => x.Side)], generated.Entry, generated.Settlements, id);

        void Add(DebtSettlement row, bool isDebtSide, Line? other, bool side) => loose.Add((
            new Loose(row, isDebtSide, other?.AccountId ?? bill.CustomerAccountId, other is null ? side : !other.IsDebit),
            other?.Date ?? DateTime.MaxValue, other?.EntryNumber ?? 0));
    }

    /// <summary>الروابط التي ستُحذف مع هذه القيود. يُستدعى قبل حذفها.</summary>
    internal async Task<List<Loose>> TakeAsync(IReadOnlyList<JournalEntry> old, CancellationToken ct)
    {
        var lines = old.SelectMany(e => e.Lines).ToDictionary(l => l.Id);
        var ids = lines.Keys.ToList();
        var rows = await settlements.Query().Where(s => ids.Contains(s.DebtLineId) || ids.Contains(s.PaymentLineId)).ToListAsync(ct);
        // ما كان طرفاه في القيد نفسه يولّده القيد الجديد إذا لزم
        return [.. rows.Where(s => lines.ContainsKey(s.DebtLineId) != lines.ContainsKey(s.PaymentLineId)).Select(s =>
        {
            var isDebtSide = lines.TryGetValue(s.DebtLineId, out var line);
            line ??= lines[s.PaymentLineId];
            return new Loose(s, isDebtSide, line.AccountId, line.Debit > 0);
        })];
    }

    /// <summary>روابط طرفاها في قيدين مختلفين من هذه القيود. لا يأخذها TakeAsync.</summary>
    internal async Task<int> CountBetweenAsync(IReadOnlyList<JournalEntry> old, CancellationToken ct)
    {
        var entryOf = old.SelectMany(e => e.Lines.Select(l => (l.Id, Entry: e.Id))).ToDictionary(l => l.Id, l => l.Entry);
        var ids = entryOf.Keys.ToList();
        return (await settlements.Query().AsNoTracking().Where(s => ids.Contains(s.DebtLineId) && ids.Contains(s.PaymentLineId)).ToListAsync(ct))
            .Count(s => entryOf[s.DebtLineId] != entryOf[s.PaymentLineId]);
    }

    /// <summary>يعيد ما أخذه TakeAsync إلى القيد البديل.</summary>
    internal async Task<IReadOnlyList<DomainWarning>> RestoreAsync(
        IReadOnlyList<Loose> taken, JournalEntry entry, Guid documentId, CancellationToken ct)
    {
        var copies = taken.Select(t => t with { Settlement = t.Settlement.Copy() }).ToList();
        await settlements.AddRangeAsync(copies.Select(c => c.Settlement), ct);
        return Relink(copies, entry, [], documentId);
    }

    /// <summary>المصدر: prcDeleteBillPays.</summary>
    internal async Task<int> RemoveByBillAsync(Guid billId, CancellationToken ct)
    {
        var rows = await settlements.Query().Where(s => s.ParentDebitId == billId || s.ParentPayId == billId).ToListAsync(ct);
        settlements.RemoveRange(rows);
        return rows.Count;
    }

    /// <summary>لكل طرف أصغر سطر يتسع له، على الحساب نفسه وفي الجهة نفسها.</summary>
    private IReadOnlyList<DomainWarning> Relink(
        IReadOnlyList<Loose> loose, JournalEntry entry, IReadOnlyList<DebtSettlement> own, Guid documentId)
    {
        var free = entry.Lines.ToDictionary(l => l.Id, l => l.Debit + l.Credit
            - own.Sum(s => s.DebtLineId == l.Id ? s.Value : s.PaymentLineId == l.Id ? s.TakenFromPayment : 0));
        var lost = new HashSet<DebtSettlement>();
        foreach (var side in loose.Where(s => !lost.Contains(s.Settlement)))
        {
            var line = entry.Lines.Where(l => l.AccountId == side.AccountId && (side.IsDebit ? l.Debit : l.Credit) > 0 && free[l.Id] >= side.Value - Tolerance.Price)
                .OrderBy(l => l.Debit + l.Credit).ThenBy(l => l.Number).FirstOrDefault();
            if (line is null)
            {
                lost.Add(side.Settlement);
                continue;
            }
            free[line.Id] -= side.Value;
            if (side.IsDebtSide)
                side.Settlement.Relink(debtLineId: line.Id);
            else
                side.Settlement.Relink(paymentLineId: line.Id);
        }
        settlements.RemoveRange(lost);
        return lost.Count == 0 ? [] : [new DomainWarning("MamW0083", documentId, Messages.PaymentsNotReconnected, lost.Count)];
    }

    private async Task<Dictionary<Guid, Line>> LoadLinesAsync(List<Guid> ids, CancellationToken ct) =>
        await (
            from e in entries.Query().AsNoTracking().IgnoreAutoIncludes()
            from l in e.Lines
            where ids.Contains(l.Id)
            select new Line(l.Id, l.AccountId, l.Debit > 0, e.Date, e.Number)).ToDictionaryAsync(l => l.Id, ct);
}
