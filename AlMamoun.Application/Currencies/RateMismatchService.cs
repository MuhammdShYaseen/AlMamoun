using AlMamoun.Application.Bills;
using AlMamoun.Application.Cheques;
using AlMamoun.Application.JournalEntries;
using AlMamoun.Application.Reports;
using AlMamoun.Contracts.DTOs.Cheques;
using AlMamoun.Contracts.DTOs.Currencies;
using AlMamoun.Domain.Accounting.Currencies;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Accounting.Payments;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Cheques;

namespace AlMamoun.Application.Currencies;

/// <summary>
/// أسعار العملات في المستندات مقابل سجل الأسعار. المصدر: prcGetCurValDifferences و prcModifyCurValDifferences.
/// الأصل يضرب المبالغ في الجداول مباشرة، وهنا يعاد ترحيل المستند، فتتبعه الأرصدة وكلف المواد والأرباح.
/// </summary>
public sealed class RateMismatchService(
    IRepository<Currency> currencies,
    IRepository<CurrencyRate> rates,
    IRepository<JournalEntry> entries,
    IRepository<JournalEntrySource> sources,
    IRepository<PaymentVoucher> vouchers,
    IRepository<Bill> bills,
    IRepository<BillType> billTypes,
    IRepository<Cheque> cheques,
    ReportLines reportLines,
    BillService billService,
    ChequeService chequeService,
    JournalEntryService journalEntries,
    Ledger ledger,
    IUnitOfWork unitOfWork) : IRateMismatchService
{
    /// <summary>سعر مكتوب في مستند أو في سطر منه.</summary>
    private sealed record Written(RatedDocument Kind, Guid Id, int Number, DateTime Date, Guid TypeId, Guid CurrencyId, decimal Rate, DateTime RateDate);

    public async Task<IReadOnlyList<RateMismatch>> GetAsync(RateMismatchFilter f, CancellationToken ct = default)
    {
        if (f.From?.Date > f.To?.Date)
            throw new DomainException("Period", Messages.PeriodEndBeforeStart);
        var listedRate = await ListedAsync(ct);
        var codeOf = await currencies.Query().ToDictionaryAsync(c => c.Id, c => c.Code, ct);
        var (documents, papers) = await reportLines.TypeNamesAsync(ct);
        return [.. (await WrittenAsync(f, ct)).Where(w => ExchangeDifference.IsRealRate(w.Rate) && (f.CurrencyId is null || w.CurrencyId == f.CurrencyId)
                && (f.TypeIds is not { Count: > 0 } typeIds || typeIds.Contains(w.TypeId)))
            .Select(w => (Written: w, Listed: listedRate(w.CurrencyId, w.RateDate))).Where(x => x.Listed is { } listed && Differs(x.Written.Rate, listed))
            .DistinctBy(x => (x.Written.Id, x.Written.CurrencyId, x.Written.Rate, x.Listed)).OrderBy(x => x.Written.Date).ThenBy(x => x.Written.Kind).ThenBy(x => x.Written.Number)
            .Select(x => new RateMismatch(x.Written.Kind, x.Written.Id, x.Written.Number, x.Written.Date, x.Written.TypeId,
                documents.GetValueOrDefault(x.Written.TypeId) ?? papers.GetValueOrDefault(x.Written.TypeId, ""), x.Written.CurrencyId, codeOf[x.Written.CurrencyId], x.Written.Rate,
                x.Listed!.Value))];
    }

    /// <summary>السعر في القاعدة float، ففرق ضئيل ليس فرقاً.</summary>
    private static bool Differs(decimal rate, decimal listed) => Math.Abs(rate - listed) > listed * 0.000000001m;

    /// <summary>دالة تعطي سعر عملة في يوم، و null للعملة الأساسية ولما ليس له بطاقة.</summary>
    private async Task<Func<Guid, DateTime, decimal?>> ListedAsync(CancellationToken ct)
    {
        var cards = await currencies.Query().AsNoTracking().Where(c => c.Number != 1).ToDictionaryAsync(c => c.Id, ct);
        var history = (await rates.Query().AsNoTracking().ToListAsync(ct)).ToLookup(r => r.CurrencyId);
        return (id, date) => cards.TryGetValue(id, out var card) ? CurrencyConverter.RateAt(card, date, history[id]) : null;
    }

    private async Task<List<Written>> WrittenAsync(RateMismatchFilter f, CancellationToken ct)
    {
        var result = new List<Written>();
        // أول يوم وآخر يوم يقبلهما عمود datetime
        var from = f.From?.Date ?? new DateTime(1753, 1, 1);
        var end = f.To is { } to ? EntryLines.NextDay(to) : new DateTime(9999, 12, 31);
        if (IsWanted(RatedDocument.Entry) || IsWanted(RatedDocument.Voucher))
        {
            var links = sources.Query();
            var inPeriod = entries.Query().AsNoTracking().IgnoreAutoIncludes().Where(e => e.Date >= from && e.Date < end);
            if (IsWanted(RatedDocument.Entry))
            {
                var manual = inPeriod.Where(e => !links.Any(s => s.JournalEntryId == e.Id));
                result.AddRange((await manual.Select(e => new { e.Id, e.Number, e.Date, e.JournalEntryTypeId, e.CurrencyId, e.CurrencyRate }).ToListAsync(ct))
                    .Select(e => new Written(RatedDocument.Entry, e.Id, e.Number, e.Date, e.JournalEntryTypeId, e.CurrencyId, e.CurrencyRate, e.Date)));
                result.AddRange((await manual.SelectMany(e => e.Lines, (e, l) => new { e.Id, e.Number, e.Date, e.JournalEntryTypeId, l.CurrencyId, l.CurrencyRate, LineDate = l.Date })
                        .Distinct().ToListAsync(ct))
                    .Select(l => new Written(RatedDocument.Entry, l.Id, l.Number, l.Date, l.JournalEntryTypeId, l.CurrencyId, l.CurrencyRate, l.LineDate)));
            }
            if (IsWanted(RatedDocument.Voucher))
            {
                var own = vouchers.Query().AsNoTracking().Where(v => v.Date >= from && v.Date < end);
                result.AddRange((await own.Select(v => new { v.Id, v.Number, v.Date, v.TypeId, v.CurrencyId, v.CurrencyRate }).ToListAsync(ct))
                    .Select(v => new Written(RatedDocument.Voucher, v.Id, v.Number, v.Date, v.TypeId, v.CurrencyId, v.CurrencyRate, v.Date)));
                result.AddRange((await (
                        from v in own
                        join s in links on v.Id equals s.SourceId
                        from e in entries.Query()
                        where e.Id == s.JournalEntryId && s.SourceType == JournalEntrySourceType.PaymentVoucher
                        from l in e.Lines
                        select new { v.Id, v.Number, v.Date, v.TypeId, l.CurrencyId, l.CurrencyRate, LineDate = l.Date }).Distinct().ToListAsync(ct))
                    .Select(l => new Written(RatedDocument.Voucher, l.Id, l.Number, l.Date, l.TypeId, l.CurrencyId, l.CurrencyRate, l.LineDate)));
            }
        }
        if (IsWanted(RatedDocument.Bill))
        {
            // الطلبية ليس لها قيد، وسعرها سعر الاتفاق
            var orderTypes = billTypes.Query().Where(t => t.Group == BillTypeGroup.SalesOrder || t.Group == BillTypeGroup.PurchaseOrder).Select(t => t.Id);
            result.AddRange((await bills.Query().AsNoTracking().IgnoreAutoIncludes().Where(b => b.Date >= from && b.Date < end && !orderTypes.Contains(b.BillTypeId))
                    .Select(b => new { b.Id, b.Number, b.Date, b.BillTypeId, b.CurrencyId, b.CurrencyRate }).ToListAsync(ct))
                .Select(b => new Written(RatedDocument.Bill, b.Id, b.Number, b.Date, b.BillTypeId, b.CurrencyId, b.CurrencyRate, b.Date)));
        }
        if (IsWanted(RatedDocument.Cheque))
            result.AddRange((await cheques.Query().AsNoTracking().Where(c => c.Date >= from && c.Date < end)
                    .Select(c => new { c.Id, c.Number, c.Date, c.ChequeTypeId, c.CurrencyId, c.CurrencyRate }).ToListAsync(ct))
                .Select(c => new Written(RatedDocument.Cheque, c.Id, c.Number, c.Date, c.ChequeTypeId, c.CurrencyId, c.CurrencyRate, c.Date)));
        return result;

        bool IsWanted(RatedDocument kind) => f.Kinds is not { Count: > 0 } kinds || kinds.Contains(kind);
    }

    public async Task<IReadOnlyList<RateFixResult>> FixAsync(RateFixRequest r, CancellationToken ct = default)
    {
        var listedRate = await ListedAsync(ct);
        var found = (await GetAsync(r, ct)).Where(m => r.Ids is not { Count: > 0 } ids || ids.Contains(m.Id)).DistinctBy(m => m.Id).ToList();
        var result = new List<RateFixResult>();
        foreach (var m in found)
        {
            try
            {
                await (m.Kind switch
                {
                    RatedDocument.Bill => billService.ChangeRateAsync(m.Id, m.ListedRate, ct),
                    RatedDocument.Cheque => chequeService.UpdateAsync(m.Id, new ChequeUpdateRequest { CurrencyRate = m.ListedRate }, ct),
                    _ => FixEntriesAsync(m, listedRate, ct)
                });
                result.Add(new RateFixResult(m.Kind, m.Id, m.Number, null, null));
            }
            catch (DomainException e)
            {
                // كل مستند في عملية وحده، فلا يبقى من الفاشل شيء
                result.Add(new RateFixResult(m.Kind, m.Id, m.Number, e.Code, e.Message));
            }
        }
        return result;
    }

    /// <summary>القيد اليدوي، أو السند مع قيده. الأسطر تبقى بمعرّفاتها، فتبقى روابطها بالديون.</summary>
    private Task<SaveResult> FixEntriesAsync(RateMismatch m, Func<Guid, DateTime, decimal?> listedRate, CancellationToken ct) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var warnings = new List<DomainWarning>();
            var own = m.Kind == RatedDocument.Entry ? [await entries.GetRequiredAsync(m.Id, ct)] : await ledger.GetByDocumentAsync(m.Id, ct);
            foreach (var entry in own)
            {
                var wasPosted = entry.IsPosted;
                if (wasPosted)
                    await ledger.UnpostAsync(entry, ct);
                entry.ChangeRates(listedRate);
                if (wasPosted)
                    warnings.AddRange(await journalEntries.PostAsync(entry, ct));
            }
            if (m.Kind == RatedDocument.Voucher)
            {
                var voucher = await vouchers.GetRequiredAsync(m.Id, ct);
                voucher.Update(currencyRate: listedRate(voucher.CurrencyId, voucher.Date) ?? voucher.CurrencyRate);
            }
            return new SaveResult(m.Id, m.Number, warnings);
        }, ct);
}
