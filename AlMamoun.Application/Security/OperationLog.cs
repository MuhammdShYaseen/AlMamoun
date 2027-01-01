using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Accounting.Payments;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Cheques;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Security;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Security;

/// <summary>
/// يكتب سجل العمليات إذا كان مفعّلاً، ضمن العملية نفسها: إذا فشلت لا يبقى أثر. العملية الواحدة لها سطر واحد لكل سجل (AlMamounContext).
/// المصدر: prcCopyBills و prcupdateNotes و prcUpdateFinancialstatementOptionsSubAcc.
/// </summary>
public sealed class OperationLog(IRepository<UserLog> logs, IRepository<Option> options, ICurrentUser currentUser)
{
    private bool? _isOn;

    internal Task RecordAsync(Bill b, UserLogEvent happened, CancellationToken ct, string notes = "") =>
        RecordAsync(UserLogOperation.Bill, happened, b.Id, ct, b.Number, b.BillTypeId, b.BranchId, notes);

    internal Task RecordAsync(JournalEntry e, UserLogEvent happened, CancellationToken ct, string notes = "") =>
        RecordAsync(UserLogOperation.JournalEntry, happened, e.Id, ct, e.Number, e.JournalEntryTypeId, e.BranchId, notes);

    internal Task RecordAsync(PaymentVoucher v, UserLogEvent happened, CancellationToken ct) =>
        RecordAsync(UserLogOperation.Voucher, happened, v.Id, ct, v.Number, v.TypeId, v.BranchId);

    internal Task RecordAsync(Cheque c, UserLogEvent happened, CancellationToken ct, string notes = "") =>
        RecordAsync(UserLogOperation.Cheque, happened, c.Id, ct, c.Number, c.ChequeTypeId, c.BranchId, notes);

    internal Task RecordAsync(UserLogOperation operation, CardEntity card, UserLogEvent happened, CancellationToken ct) =>
        RecordAsync(operation, happened, card.Id, ct, card.Number, notes: card.ToString());

    internal Task RecordAsync(Customer c, UserLogEvent happened, CancellationToken ct) =>
        RecordAsync(UserLogOperation.Customer, happened, c.Id, ct, c.Number, notes: c.CustomerName);

    /// <summary>ترحيل أو فكه.</summary>
    internal static string PostingNote(bool isPosted) => isPosted ? Messages.LogPosted : Messages.LogUnposted;

    private async Task RecordAsync(
        UserLogOperation operation, UserLogEvent happened, Guid id, CancellationToken ct, int number = 0, Guid typeId = default, Guid branchId = default, string notes = "")
    {
        if (!await IsOnAsync(ct))
            return;
        var row = new UserLog(currentUser.UserId, currentUser.Computer, operation, happened);
        row.Update(recordId: id, recordNumber: number, subId: typeId, branchId: branchId, notes: notes);
        await logs.AddAsync(row, ct);
    }

    internal async Task RecordScreenAsync(int screen, UserLogEvent happened, Guid recordId, string notes, CancellationToken ct, Guid? userId = null)
    {
        if (!await IsOnAsync(ct))
            return;
        var row = new UserLog(userId ?? currentUser.UserId, currentUser.Computer, UserLogOperation.Screen, happened);
        row.Update(reportId: screen, recordId: recordId, notes: notes);
        await logs.AddAsync(row, ct);
    }

    /// <summary>بدء التسجيل وإيقافه وإفراغه يُكتب دائماً.</summary>
    internal Task RecordLogAsync(UserLogEvent happened, CancellationToken ct, string notes = "")
    {
        var row = new UserLog(currentUser.UserId, currentUser.Computer, UserLogOperation.Screen, happened);
        row.Update(notes: notes);
        return logs.AddAsync(row, ct);
    }

    internal async Task<bool> IsOnAsync(CancellationToken ct) => _isOn ??= await options.IsOnAsync(OptionNames.OperationsAreLogged, ct);
}
