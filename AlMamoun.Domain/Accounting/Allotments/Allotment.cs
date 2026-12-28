using AlMamoun.Domain.Accounting.JournalEntries;

namespace AlMamoun.Domain.Accounting.Allotments;

/// <summary>بطاقة تخصيص مصاريف على أشهر. الجدول: Allotment000</summary>
public class Allotment : AggregateRoot
{
    public int Number { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public int Security { get; private set; }
    public long BranchMask { get; private set; }
    public Guid BranchId { get; private set; }  // BranchGuid
    public string Notes { get; private set; } = string.Empty;

    private Allotment() { }

    public Allotment(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? name = null, int? security = null, long? branchMask = null, Guid? branchId = null,
        string? notes = null)
    {
        Number = number ?? Number;
        Name = NotBlank(name, Name, 250);
        Security = security ?? Security;
        BranchMask = branchMask ?? BranchMask;
        BranchId = branchId ?? BranchId;
        Notes = Limit(notes, Notes, 250);
    }

    public override string ToString() => Name;

    private readonly List<Allocation> _allocations = [];

    public IReadOnlyList<Allocation> Allocations => _allocations;

    /// <summary>القائمة المرسلة تحل محل السابقة. السطر المرسل بمعرّفه يُعدّل في مكانه، لأن قيوده مربوطة به.</summary>
    public void SetAllocations(IReadOnlyList<(Guid? Id, Allocation Values)> rows)
    {
        var kept = new List<Allocation>();
        foreach (var (id, values) in rows)
        {
            if (id is null)
            {
                kept.Add(values);
                continue;
            }
            var current = _allocations.Find(a => a.Id == id);
            Ensure(current is not null && !kept.Contains(current), "AllocationNotFound", Messages.AllocationNotFound, this);
            current!.ChangeTo(values);
            kept.Add(current);
        }
        foreach (var removed in _allocations.Except(kept))
            removed.EnsureNotGenerated();
        _allocations.RemoveAll(a => !kept.Contains(a));
        _allocations.AddRange(kept.Where(a => !_allocations.Contains(a)));
        foreach (var (allocation, index) in kept.Select((a, index) => (a, index)))
            allocation.AttachTo(Id, index + 1);
    }

    /// <summary>يحدّث حال كل سطر من القيود الموجودة فعلاً. المصدر: prcAuditAllocationEntries.</summary>
    public void RefreshGenerated(IReadOnlySet<Guid> allocationsWithEntries)
    {
        foreach (var allocation in _allocations)
            if (allocation.IsGenerated != allocationsWithEntries.Contains(allocation.Id))
                allocation.MarkGenerated(!allocation.IsGenerated);
    }

    /// <summary>أشهر البطاقة، من أول شهر في أسطرها إلى آخرها.</summary>
    /// <param name="from">لا شهر قبله.</param>
    /// <param name="to">لا شهر بعده.</param>
    public IEnumerable<DateTime> Months(DateTime? from = null, DateTime? to = null)
    {
        if (_allocations.Count == 0)
            yield break;
        var last = _allocations.Max(a => a.ToMonth);
        for (var month = Allocation.FirstDay(_allocations.Min(a => a.FromMonth)); month <= last; month = month.AddMonths(1))
            if ((from is null || month >= Allocation.FirstDay(from.Value)) && (to is null || month <= to) && _allocations.Any(a => a.Covers(month)))
                yield return month;
    }

    public IReadOnlyList<Allocation> AllocationsOf(DateTime month) =>
        [.. _allocations.Where(a => a.Covers(month)).OrderBy(a => a.AllocNumber)];

    /// <summary>قيد شهر واحد: لكل سطر من أسطر البطاقة سطر دائن وسطر مدين. المصدر: prcGenerateAllocations و prcAddAllocationEntry.</summary>
    public JournalEntry CreateEntry(
        DateTime date, int number, string notes, string creditNotes, string debitNotes, Guid currencyId, Guid voucherTypeId = default)
    {
        var allocations = AllocationsOf(Allocation.FirstDay(date));
        Ensure(allocations.Count > 0, "AllotmentMonth", Messages.AllotmentMonthEmpty, this);
        var entry = new JournalEntry(date);
        entry.Update(type: 1, number: number, notes: notes, currencyRate: 1, security: 1, branchId: BranchId, currencyId: currencyId,
            journalEntryTypeId: voucherTypeId);
        foreach (var a in allocations)
        {
            entry.AddLine(new(a.CreditAccountId, credit: a.MonthPortion, notes: creditNotes, currencyRate: 1, currencyId: currencyId, contraAccountId: a.DebitAccountId));
            entry.AddLine(new(a.DebitAccountId, debit: a.MonthPortion, notes: debitNotes, currencyRate: 1, currencyId: currencyId, contraAccountId: a.CreditAccountId));
            a.MarkGenerated(true);
        }
        return entry;
    }

    public void EnsureCanDelete()
    {
        foreach (var allocation in _allocations)
            allocation.EnsureNotGenerated();
    }
}
