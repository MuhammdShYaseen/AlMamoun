using AlMamoun.Application.Security;
using AlMamoun.Application.Currencies;
using AlMamoun.Application.JournalEntries;
using AlMamoun.Application.Settings;
using AlMamoun.Contracts.DTOs.Allotments;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.Allotments;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Accounting.Payments;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Allotments;

/// <summary>تخصيص المصاريف على أشهر.</summary>
public sealed class AllotmentService(
    IRepository<Allotment> allotments,
    IRepository<AllocationEntry> allocationEntries,
    IRepository<Account> accounts,
    IRepository<JournalEntry> entries,
    IRepository<JournalEntrySource> sources,
    IRepository<JournalEntryType> voucherTypes,
    IRepository<PaymentVoucher> vouchers,
    IRepository<Option> options,
    Ledger ledger,
    CustomFieldEditor customFields,
    CurrencyService currencies,
    BranchAccess branches,
    UserAccess access,
    IUnitOfWork unitOfWork) : IAllotmentService
{
    // ── البطاقة ──────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<AllotmentSummary>> GetAllAsync(CancellationToken ct = default)
    {
        var reach = (await access.LoadAsync(ct)).Branches;
        var all = (await allotments.Query().AsNoTracking().OrderBy(a => a.Number).ToListAsync(ct)).FindAll(a => reach?.CanRead(a.BranchId) != false);
        var ids = all.SelectMany(a => a.Allocations).Select(a => a.Id).ToList();
        var generated = (await Living(ids).Select(e => e.AllocationId).Distinct().ToListAsync(ct)).ToHashSet();
        return [.. all.Select(a => new AllotmentSummary(a.Id, a.Number, a.Name, a.Notes, a.BranchId, a.Allocations.Sum(x => x.Total),
            a.Allocations.Count == 0 ? null : a.Allocations.Min(x => x.FromMonth), a.Allocations.Count == 0 ? null : a.Allocations.Max(x => x.ToMonth),
            a.Allocations.Any(x => generated.Contains(x.Id))))];
    }

    public async Task<AllotmentDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var allotment = await allotments.GetRequiredAsync(id, ct);
        (await access.LoadAsync(ct)).Branches?.EnsureCanRead(allotment.BranchId);
        var recorded = await Living(IdsOf(allotment)).AsNoTracking().ToListAsync(ct);
        var entryIds = recorded.Select(e => e.JournalEntryId).Distinct().ToList();
        var entryOf = await entries.Query().IgnoreAutoIncludes().Where(e => entryIds.Contains(e.Id))
            .Select(e => new { e.Id, e.Number, e.Date, e.IsPosted }).ToDictionaryAsync(e => e.Id, ct);
        var accountIds = allotment.Allocations.SelectMany(a => new[] { a.CreditAccountId, a.DebitAccountId }).Distinct().ToList();
        var names = await accounts.Query().Where(a => accountIds.Contains(a.Id)).Select(a => new { a.Id, a.Name, a.LatinName })
            .ToDictionaryAsync(a => a.Id, a => LocalName.Of(a.Name, a.LatinName), ct);
        var byMonth = recorded.ToLookup(e => Allocation.FirstDay(e.Date));

        return new AllotmentDetails(allotment.Id, allotment.Number, allotment.Name, allotment.Notes, allotment.BranchId, allotment.Security,
            [.. allotment.Allocations.OrderBy(a => a.AllocNumber).Select(a => new AllocationResponse(a.Id, a.AllocNumber,
                a.CreditAccountId, names.GetValueOrDefault(a.CreditAccountId, ""), a.DebitAccountId, names.GetValueOrDefault(a.DebitAccountId, ""),
                a.Total, a.PaymentsCount, a.MonthPortion, a.FromMonth, a.ToMonth, recorded.Where(e => e.AllocationId == a.Id).Sum(e => e.MonthPortion)))],
            [.. allotment.Months().Select(month =>
            {
                if (byMonth[month].FirstOrDefault() is not { } first)
                    return new AllotmentMonth(month, allotment.AllocationsOf(month).Sum(a => a.MonthPortion), null, null, null, false);
                var entry = entryOf[first.JournalEntryId];
                return new AllotmentMonth(month, byMonth[month].Sum(e => e.MonthPortion), entry.Id, entry.Number, entry.Date, entry.IsPosted);
            })]);
    }

    public Task<Guid> CreateAsync(AllotmentRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var allotment = new Allotment(request.Name ?? "");
            allotment.Update(number: await allotments.Query().NextNumberAsync(a => a.Number, ct), security: 1,
                branchId: await branches.ResolveAsync(request.BranchId, Guid.Empty, ct));
            await ApplyAsync(allotment, request, ct);
            await allotments.AddAsync(allotment, ct);
            return allotment.Id;
        }, ct);

    public Task UpdateAsync(Guid id, AllotmentRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var (allotment, _) = await LoadAsync(id, ct);
            var branchId = await branches.ResolveAsync(request.BranchId, allotment.BranchId, ct);
            if (branchId != allotment.BranchId)
            {
                allotment.EnsureCanDelete();
                allotment.Update(branchId: branchId);
            }
            await ApplyAsync(allotment, request, ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var (allotment, _) = await LoadAsync(id, ct);
            allotment.EnsureCanDelete();
            allotments.Remove(allotment);
            return true;
        }, ct);

    private async Task ApplyAsync(Allotment allotment, AllotmentRequest r, CancellationToken ct)
    {
        allotment.Update(name: r.Name, notes: r.Notes, security: r.Security);
        if (r.Allocations is not { } rows)
            return;
        var accountOf = await accounts.LoadRequiredAsync(rows.SelectMany(a => new[] { a.CreditAccountId, a.DebitAccountId }), ct);
        allotment.SetAllocations([.. rows.Select(a =>
            (a.Id, new Allocation(accountOf[a.CreditAccountId], accountOf[a.DebitAccountId], a.Total, a.FromMonth, a.ToMonth)))]);
    }

    // ── القيود ───────────────────────────────────────────────────────────────

    // المصدر: prcGenerateAllocations. الأصل يرحّل القيد دون أن يحدّث أرصدة حساباته
    public Task<IReadOnlyList<AllotmentMonthResult>> GenerateEntriesAsync(Guid id, AllotmentEntriesRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync<IReadOnlyList<AllotmentMonthResult>>(async () =>
        {
            var (allotment, recorded) = await LoadAsync(id, ct);
            var type = request.VoucherTypeId is { } typeId && typeId != Guid.Empty ? await voucherTypes.GetRequiredAsync(typeId, ct) : null;
            if (type is not null)
            {
                // سند القبض أو الدفع يقابل كل أسطره حسابه الرئيسي، وقيد التخصيص متوازن بلا حساب ثالث
                if (type.DefaultAccountId != Guid.Empty)
                    throw new DomainException("AllotmentVoucherType", Messages.AllotmentVoucherTypeInvalid, type.Name);
                await branches.EnsureCardsAllowedAsync(allotment.BranchId, [type], ct);
            }

            var dates = request.Date is { } date
                ? [date.Date]
                : allotment.Months(request.From ?? await options.GetDateAsync(OptionNames.PeriodStart, ct),
                    request.To ?? await options.GetDateAsync(OptionNames.PeriodEnd, ct)).ToList();
            if (dates.Count == 0 || allotment.AllocationsOf(Allocation.FirstDay(dates[0])).Count == 0)
                throw new DomainException("AllotmentMonth", Messages.AllotmentMonthEmpty, allotment);

            var results = new List<AllotmentMonthResult>();
            foreach (var day in dates)
            {
                var month = Allocation.FirstDay(day);
                var old = recorded.Where(e => Allocation.FirstDay(e.Date) == month).ToList();
                results.Add(old.Count > 0 && !request.Regenerate
                    ? new AllotmentMonthResult(month, AllotmentMonthStatus.AlreadyGenerated, old[0].JournalEntryId,
                        (await entries.GetRequiredAsync(old[0].JournalEntryId, ct)).Number, [])
                    : await GenerateAsync(allotment, day, old, request, type, ct));
            }
            return results;
        }, ct);

    private async Task<AllotmentMonthResult> GenerateAsync(
        Allotment allotment, DateTime date, List<AllocationEntry> old, AllotmentEntriesRequest request, JournalEntryType? type, CancellationToken ct)
    {
        var (oldNumber, oldVoucher) = await RemoveAsync(old, ct);
        // ضمن الـ transaction نفسها، لأن الأرقام التالية تُقرأ من القاعدة
        await unitOfWork.SaveChangesAsync(ct);

        var month = (request.UseWesternMonths ? Messages.MonthNamesWestern : Messages.MonthNames).Split(',')[date.Month - 1].Trim();
        var (currencyId, _) = await currencies.ResolveAsync(null, null, date, ct);
        var entry = allotment.CreateEntry(date, oldNumber ?? await ledger.NextNumberAsync(allotment.BranchId, ct), request.Notes ?? allotment.Notes,
            NoteOf(request.CreditNotes), NoteOf(request.DebitNotes), currencyId, type?.Id ?? Guid.Empty);
        var warnings = type is null ? await AddAsync(entry, ct) : await ledger.AddAsync(await AddVoucherAsync(entry, type, oldVoucher, ct), true, ct, type);
        await allocationEntries.AddRangeAsync(allotment.AllocationsOf(Allocation.FirstDay(date)).Select(a => new AllocationEntry(a, entry)), ct);
        await unitOfWork.SaveChangesAsync(ct);
        return new AllotmentMonthResult(Allocation.FirstDay(date), old.Count > 0 ? AllotmentMonthStatus.Regenerated : AllotmentMonthStatus.Generated,
            entry.Id, entry.Number, warnings);

        string NoteOf(string? text) => $"{(string.IsNullOrWhiteSpace(text) ? allotment.Name : text.Trim())} {month}";
    }

    private async Task<IReadOnlyList<DomainWarning>> AddAsync(JournalEntry entry, CancellationToken ct)
    {
        await entries.AddAsync(entry, ct);
        return await ledger.PostAsync(entry, ct);
    }

    /// <param name="old">السند المستبدَل: يؤخذ رقمه إذا كان من النمط نفسه.</param>
    private async Task<GeneratedEntry> AddVoucherAsync(JournalEntry entry, JournalEntryType type, PaymentVoucher? old, CancellationToken ct)
    {
        var voucher = new PaymentVoucher(type.Id);
        voucher.Update(number: old?.TypeId == type.Id
                ? old.Number
                : await vouchers.Query().Where(v => v.TypeId == type.Id && (entry.BranchId == Guid.Empty || v.BranchId == entry.BranchId)).NextNumberAsync(v => v.Number, ct),
            date: entry.Date, notes: entry.Notes, currencyId: entry.CurrencyId, currencyRate: entry.CurrencyRate, security: 1, branchId: entry.BranchId);
        await vouchers.AddAsync(voucher, ct);
        var source = new JournalEntrySource(entry.Id, voucher.Id, JournalEntrySourceType.PaymentVoucher);
        source.Update(voucher.Number);
        return new GeneratedEntry(entry, source, []);
    }

    public Task<int> DeleteEntriesAsync(Guid id, DateTime? month = null, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var (allotment, recorded) = await LoadAsync(id, ct);
            var removed = recorded.Where(e => month is null || Allocation.FirstDay(e.Date) == Allocation.FirstDay(month.Value)).ToList();
            await RemoveAsync(removed, ct);
            allotment.RefreshGenerated(recorded.Except(removed).Select(e => e.AllocationId).ToHashSet());
            return removed.DistinctBy(e => e.JournalEntryId).Count();
        }, ct);

    /// <summary>يحذف القيود وسنداتها. ويعيد رقم أول قيد وسنده، ليأخذ البديل رقميهما.</summary>
    private async Task<(int? Number, PaymentVoucher? Voucher)> RemoveAsync(List<AllocationEntry> removed, CancellationToken ct)
    {
        (int? Number, PaymentVoucher? Voucher) first = default;
        foreach (var entryId in removed.Select(e => e.JournalEntryId).Distinct())
        {
            var entry = await entries.GetRequiredAsync(entryId, ct);
            var links = sources.Query().Where(s => s.JournalEntryId == entryId && s.SourceType == JournalEntrySourceType.PaymentVoucher);
            var voucher = await vouchers.Query().FirstOrDefaultAsync(v => links.Any(s => s.SourceId == v.Id), ct);
            first = first.Number is null ? (entry.Number, voucher) : first;
            await ledger.DeleteAsync(entry, ct);
            if (voucher is null)
                continue;
            await customFields.DeleteAsync(CustomFieldTarget.Voucher, voucher.Id, ct);
            vouchers.Remove(voucher);
        }
        allocationEntries.RemoveRange(removed);
        return first;
    }

    private static List<Guid> IdsOf(Allotment allotment) => [.. allotment.Allocations.Select(a => a.Id)];

    /// <summary>حصص الأشهر التي ما زالت قيودها موجودة.</summary>
    private IQueryable<AllocationEntry> Living(List<Guid> allocationIds) =>
        allocationEntries.Query().Where(e => allocationIds.Contains(e.AllocationId) && entries.Query().Any(x => x.Id == e.JournalEntryId));

    /// <summary>
    /// البطاقة وحصص أشهرها. ما حُذف قيده في البرنامج الآخر يُزال من الحصص، فيمكن توليده ثانية.
    /// المصدر: prcAuditAllocationEntries.
    /// </summary>
    private async Task<(Allotment Allotment, List<AllocationEntry> Recorded)> LoadAsync(Guid id, CancellationToken ct)
    {
        var allotment = await allotments.GetRequiredAsync(id, ct);
        (await access.LoadAsync(ct)).Branches?.EnsureCanWrite(allotment.BranchId);
        var ids = IdsOf(allotment);
        var living = await Living(ids).ToListAsync(ct);
        allocationEntries.RemoveRange((await allocationEntries.Query().Where(e => ids.Contains(e.AllocationId)).ToListAsync(ct)).Except(living));
        allotment.RefreshGenerated(living.Select(e => e.AllocationId).ToHashSet());
        return (allotment, living);
    }
}
