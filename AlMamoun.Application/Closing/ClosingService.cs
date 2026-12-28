using AlMamoun.Application.JournalEntries;
using AlMamoun.Application.Vouchers;
using AlMamoun.Contracts.DTOs.Closing;
using AlMamoun.Contracts.DTOs.JournalEntries;
using AlMamoun.Contracts.DTOs.Vouchers;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Cheques;
using AlMamoun.Domain.Settings;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Closing;

/// <summary>إغلاق الفترات وقيود الإقفال.</summary>
public sealed class ClosingService(
    IRepository<Account> accounts,
    IRepository<JournalEntry> entries,
    IRepository<JournalEntrySource> sources,
    IRepository<Bill> bills,
    IRepository<BillType> billTypes,
    IRepository<Cheque> cheques,
    IRepository<Option> options,
    JournalEntryService journalEntries,
    VoucherService vouchers,
    CardScope scope,
    IUnitOfWork unitOfWork) : IClosingService
{
    public async Task<ClosingCheck> CheckAsync(DateTime stopDate, CancellationToken ct = default)
    {
        var before = stopDate.Date;
        var old = bills.Query().Where(b => b.Date < before);
        return new ClosingCheck(before,
            await entries.Query().CountAsync(e => !e.IsPosted && e.Date < before, ct),
            await old.CountAsync(b => !b.IsPosted && billTypes.Query().Any(t => t.Id == b.BillTypeId && !t.NoPost), ct),
            await old.CountAsync(b => billTypes.Query().Any(t => t.Id == b.BillTypeId && !t.NoEntry) && !sources.Query().Any(s => s.SourceId == b.Id), ct));
    }

    // المصدر: prcBondCarryover
    public Task<PostEntriesResult> PostEntriesAsync(PostEntriesRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var (from, next, typeIds, manual) = (request.From.Date, request.To.Date.AddDays(1), request.TypeIds, request.IncludeManual);
            var query = entries.Query().Where(e => !e.IsPosted && e.Date >= from && e.Date < next)
                .Where(e => manual || sources.Query().Any(s => s.JournalEntryId == e.Id));
            if (typeIds is not null)
                query = query.Where(e => typeIds.Contains(e.JournalEntryTypeId) || !sources.Query().Any(s => s.JournalEntryId == e.Id)
                    || sources.Query().Any(s => s.JournalEntryId == e.Id && (bills.Query().Any(b => b.Id == s.SourceId && typeIds.Contains(b.BillTypeId))
                        || cheques.Query().Any(c => c.Id == s.SourceId && typeIds.Contains(c.ChequeTypeId)))));
            var warnings = new List<DomainWarning>();
            var unposted = await query.OrderBy(e => e.Date).ThenBy(e => e.Number).ToListAsync(ct);
            foreach (var entry in unposted)
                warnings.AddRange(await journalEntries.PostAsync(entry, ct));
            return new PostEntriesResult(unposted.Count, warnings);
        }, ct);

    public async Task<ClosingPreview> PreviewEntryAsync(ClosingEntryRequest request, CancellationToken ct = default)
    {
        var (target, balances) = await LoadAsync(request, ct);
        var ids = balances.Select(b => b.AccountId).Distinct().ToList();
        var cards = await accounts.Query().Where(a => ids.Contains(a.Id)).Select(a => new { a.Id, a.Code, a.Name, a.LatinName }).ToDictionaryAsync(a => a.Id, ct);
        return new ClosingPreview(target.Id,
            [.. balances.Select(b => new ClosingLine(b.AccountId, cards[b.AccountId].Code, LocalName.Of(cards[b.AccountId].Name, cards[b.AccountId].LatinName),
                b.CostCenterId, b.CurrencyId, b.Rate, Math.Max(-b.Net, 0), Math.Max(b.Net, 0))).OrderBy(l => l.AccountCode, StringComparer.Ordinal)],
            -balances.Sum(b => b.Net));
    }

    // المصدر: prcGenerateCloseExpensesEntry. الأصل يقفل نفقات يوم واحد، ويُسقط مراكز الكلفة
    public Task<SaveResult> CreateEntryAsync(ClosingEntryRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var (target, balances) = await LoadAsync(request, ct);
            var final = await accounts.GetRequiredAsync(request.FinalAccountId, ct);
            var notes = request.Notes ?? string.Format(Messages.NoteClosing, LocalName.Of(final.Name, final.LatinName));
            var lines = balances.ConvertAll(b => new EntryLineRequest
            {
                AccountId = b.AccountId, CostCenterId = b.CostCenterId, CurrencyId = b.CurrencyId, CurrencyRate = b.Rate, Notes = notes,
                ContraAccountId = target.Id, Debit = Math.Max(-b.Net, 0) / b.Rate, Credit = Math.Max(b.Net, 0) / b.Rate
            });
            if (request.VoucherTypeId is { } typeId && typeId != Guid.Empty)
                return await vouchers.AddAsync(new VoucherRequest
                    { TypeId = typeId, Date = request.To.Date, AccountId = target.Id, Notes = notes, BranchId = request.BranchId, Lines = lines }, ct);

            // سطر واحد بالعملة الأساسية يقابل الجميع
            var net = balances.Sum(b => b.Net);
            if (Math.Abs(net) > Tolerance.Price)
                lines.Add(new EntryLineRequest { AccountId = target.Id, Debit = Math.Max(net, 0), Credit = Math.Max(-net, 0), Notes = notes });
            return await journalEntries.AddAsync(new JournalEntryRequest
                { Date = request.To.Date, Notes = notes, BranchId = request.BranchId, Lines = lines }, ct);
        }, ct);

    /// <param name="Net">موجب للمدين وسالب للدائن، بالعملة الأساسية.</param>
    private sealed record Balance(Guid AccountId, Guid CostCenterId, Guid CurrencyId, decimal Rate, decimal Net);

    /// <summary>أرصدة الحسابات التي تُقفل، من القيود المرحّلة وحدها.</summary>
    private async Task<(Account Target, List<Balance> Balances)> LoadAsync(ClosingEntryRequest request, CancellationToken ct)
    {
        var final = await accounts.GetRequiredAsync(request.FinalAccountId, ct);
        final.EnsureFinal();
        var targetId = request.TargetAccountId ?? await options.GetGuidAsync(OptionNames.ProfitAccount, ct);
        if (targetId == Guid.Empty)
            throw new DomainException("Required", Messages.ValueRequired, nameof(request.TargetAccountId));
        var target = await accounts.GetRequiredAsync(targetId, ct);
        target.EnsureAcceptsEntries();
        if (request.From > request.To)
            throw new DomainException("Period", Messages.PeriodEndBeforeStart);

        var below = (await scope.OfAccountAsync(final.Id, ct)).ConvertAll(a => a.Id);
        var finals = accounts.Query().Where(a => below.Contains(a.Id) && a.Type == AccountType.Final).Select(a => a.Id);
        if (await finals.ContainsAsync(target.FinalAccountId, ct))
            throw new DomainException("ClosingTarget", Messages.ClosingTargetInvalid, target, final);
        var closed = accounts.Query().Where(a => a.Type == AccountType.Normal && finals.Contains(a.FinalAccountId)).Select(a => a.Id);

        var (from, next, branchId) = (request.From?.Date, request.To.Date.AddDays(1), request.BranchId);
        var sums = await entries.Query().Where(e => e.IsPosted && (branchId == null || e.BranchId == branchId)).SelectMany(e => e.Lines)
            .Where(l => (from == null || l.Date >= from) && l.Date < next && closed.Contains(l.AccountId))
            .GroupBy(l => new { l.AccountId, l.CostCenterId, l.CurrencyId, l.CurrencyRate })
            .Select(g => new { g.Key, Debit = g.Sum(l => l.Debit), Credit = g.Sum(l => l.Credit) }).ToListAsync(ct);
        var balances = sums.Select(s => new Balance(s.Key.AccountId, s.Key.CostCenterId, s.Key.CurrencyId,
            s.Key.CurrencyRate == 0 ? 1 : s.Key.CurrencyRate, s.Debit - s.Credit)).Where(b => Math.Abs(b.Net) > Tolerance.Price).ToList();
        return balances.Count > 0 ? (target, balances) : throw new DomainException("ClosingEmpty", Messages.ClosingEmpty, final);
    }
}
