using AlMamoun.Domain.Accounting.Closing;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Closing;

/// <summary>
/// يمنع تغيير ما في الأيام المغلقة. يستدعيه Ledger لكل قيد، وBillService لكل فاتورة، فتشمله كل خدمة تستعملهما.
/// صيانة الأرصدة والأرقام والبيان لا تمر منه، لأنها لا تغيّر المبالغ ولا الكميات.
/// </summary>
public sealed class DocumentLock(IRepository<Option> options, IRepository<JournalEntryType> voucherTypes)
{
    internal async Task EnsureOpenAsync(JournalEntry entry, CancellationToken ct)
    {
        var first = entry.Lines.Select(l => l.Date).Where(d => d != Entity.NoDate).Append(entry.Date).Min();
        (await LoadAsync(ct)).EnsureOpen(first, DateTime.Today);
        if (entry.JournalEntryTypeId != Guid.Empty && await voucherTypes.GetByIdAsync(entry.JournalEntryTypeId, ct) is { } type)
            StopDates.EnsureOpen(first, type);
    }

    internal async Task EnsureOpenAsync(DateTime date, BillType type, CancellationToken ct) =>
        (await LoadAsync(ct)).EnsureOpen(date, type, DateTime.Today);

    private async Task<StopDates> LoadAsync(CancellationToken ct)
    {
        string[] names = [OptionNames.StopDate, OptionNames.BillsAreStopped, OptionNames.BillStopDate, OptionNames.StopDays];
        var values = (await options.OfFile().AsNoTracking().Where(o => names.Contains(o.Name)).Select(o => new { o.Name, o.Value }).ToListAsync(ct))
            .ToLookup(o => o.Name, o => o.Value, StringComparer.OrdinalIgnoreCase);
        return new StopDates(OptionReader.ToDate(Value(OptionNames.StopDate)),
            Value(OptionNames.BillsAreStopped) == "1" ? OptionReader.ToDate(Value(OptionNames.BillStopDate)) : null,
            OptionReader.ToInt(Value(OptionNames.StopDays)));

        string? Value(string name) => values[name].FirstOrDefault();
    }
}
