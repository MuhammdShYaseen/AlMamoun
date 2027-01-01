using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Currencies;
using AlMamoun.Domain.Accounting.Currencies;
using AlMamoun.Domain.Accounting.JournalEntries;

namespace AlMamoun.Application.Currencies;

/// <summary>العملات وأسعارها.</summary>
public sealed class CurrencyService(
    IRepository<Currency> currencies,
    IRepository<CurrencyRate> rates,
    IRepository<JournalEntry> entries,
    CardAccess cards,
    IUsageChecker usage,
    IUnitOfWork unitOfWork) : ICurrencyService
{
    // ── العملات ──────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<CurrencyResponse>> GetAllAsync(CancellationToken ct = default) =>
        await (await cards.InBranchesAsync(currencies.Query(), ct)).AsNoTracking().OrderBy(c => c.Number)
            .Select(c => new CurrencyResponse(c.Id, c.Number, c.Code, c.Name, c.LatinName, c.Rate, c.Number == 1,
                c.PartName, c.LatinPartName, c.PartPrecision, c.Security))
            .ToListAsync(ct);

    public Task<Guid> CreateAsync(CurrencyRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(() => AddAsync(request, ct), ct);

    /// <summary>يعمل داخل IUnitOfWork.ExecuteAsync.</summary>
    /// <param name="id">معرّف السجل المستورد.</param>
    internal async Task<Guid> AddAsync(CurrencyRequest request, CancellationToken ct, Guid? id = null)
    {
        await currencies.EnsureCodeIsFreeAsync(request.Code, Guid.Empty, ct);
        var currency = new Currency(request.Code ?? "", request.Name ?? "");
        currency.KeepImportedId(id);
        currency.Update(number: await currencies.Query().NextNumberAsync(c => c.Number, ct), rate: 1, date: DateTime.Today,
            security: 1);
        Apply(currency, request);
        await cards.PlaceAsync(currency, ct);
        await currencies.AddAsync(currency, ct);
        return currency.Id;
    }

    public Task UpdateAsync(Guid id, CurrencyRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await currencies.EnsureCodeIsFreeAsync(request.Code, id, ct);
            Apply(await currencies.GetRequiredAsync(id, ct), request);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var currency = await currencies.GetRequiredAsync(id, ct);
            if (await usage.IsUsedAsync<Currency>(id, ct, typeof(CurrencyRate)))
                throw new DomainException("InUse", Messages.CardInUse, currency);
            rates.RemoveRange(await rates.Query().Where(r => r.CurrencyId == id).ToListAsync(ct));
            currencies.Remove(currency);
            return true;
        }, ct);

    // ── سجل الأسعار ──────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<CurrencyRateResponse>> GetRatesAsync(
        Guid currencyId, DateTime? from = null, DateTime? to = null, CancellationToken ct = default) =>
        await rates.Query().AsNoTracking()
            .Where(r => r.CurrencyId == currencyId && (from == null || r.Date >= from) && (to == null || r.Date <= to))
            .OrderByDescending(r => r.Date)
            .Select(r => new CurrencyRateResponse(r.Id, r.Date, r.Rate))
            .ToListAsync(ct);

    public async Task<decimal> GetRateAsync(Guid currencyId, DateTime? date = null, CancellationToken ct = default) =>
        (await ResolveAsync(currencyId, null, date ?? DateTime.Today, ct)).Rate;

    // المصدر: prcSetCurVal
    public Task SetRateAsync(Guid currencyId, DateTime date, decimal rate, bool overwrite = false, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            EnsurePositive(rate);
            var currency = await currencies.GetRequiredAsync(currencyId, ct);
            currency.EnsureBaseRate(rate);

            var existing = await rates.Query().Where(r => r.CurrencyId == currencyId && r.Date == date).ToListAsync(ct);
            if (existing.Count > 0 && !overwrite)
                throw new DomainException("RateExists", Messages.RateAlreadyExists, currency, date.ToString("yyyy-MM-dd"));
            await SaveRateAsync(currencyId, date, rate, existing, ct);
            return true;
        }, ct);

    public Task DeleteRateAsync(Guid currencyId, Guid rateId, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var rate = await rates.GetRequiredAsync(rateId, ct);
            if (rate.CurrencyId != currencyId)
                throw RepositoryExtensions.NotFound<CurrencyRate>();
            rates.Remove(rate);
            return true;
        }, ct);

    // المصدر: prcCurrency_GenHistory
    public Task<int> GenerateRatesAsync(GenerateRatesRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var until = request.To.Date.AddDays(1);
            var baseIds = await currencies.Query().Where(c => c.Number == 1).Select(c => c.Id).ToListAsync(ct);
            var used = await entries.Query().SelectMany(e => e.Lines)
                .Where(l => l.Date >= request.From.Date && l.Date < until && l.CurrencyRate > 0 && l.CurrencyRate < ExchangeDifference.NeutralRate && !baseIds.Contains(l.CurrencyId))
                .Where(l => request.CurrencyId == null || l.CurrencyId == request.CurrencyId)
                .Select(l => new { l.CurrencyId, l.Date, l.CurrencyRate }).ToListAsync(ct);
            var known = (await currencies.Query().Select(c => c.Id).ToListAsync(ct)).ToHashSet();
            var saved = (await rates.Query().Where(r => r.Date >= request.From.Date && r.Date < until).ToListAsync(ct))
                .ToLookup(r => (r.CurrencyId, r.Date.Date));

            var count = 0;
            foreach (var day in used.Where(l => known.Contains(l.CurrencyId)).GroupBy(l => (l.CurrencyId, l.Date.Date)))
            {
                var existing = saved[day.Key].ToList();
                if (existing.Count > 0 && !request.Overwrite)
                    continue;
                var rate = request.Policy switch
                {
                    DailyRatePolicy.Lowest => day.Min(l => l.CurrencyRate),
                    DailyRatePolicy.Highest => day.Max(l => l.CurrencyRate),
                    _ => day.Average(l => l.CurrencyRate)
                };
                await SaveRateAsync(day.Key.CurrencyId, day.Key.Date, rate, existing, ct);
                count++;
            }
            return count;
        }, ct);

    /// <summary>يبقى سعر واحد لليوم: يُعدّل الأول ويُحذف المكرر.</summary>
    private async Task SaveRateAsync(Guid currencyId, DateTime date, decimal rate, List<CurrencyRate> existing, CancellationToken ct)
    {
        if (existing.Count == 0)
        {
            await rates.AddAsync(new CurrencyRate(currencyId, date, rate), ct);
            return;
        }
        existing[0].ChangeRate(rate);
        rates.RemoveRange(existing.Skip(1));
    }

    // ── أدوات ────────────────────────────────────────────────────────────────

    /// <summary>عملة المستند وسعرها: القيم المرسلة، وإلا العملة الأساسية وسعر العملة بتاريخ المستند.</summary>
    internal async Task<(Guid Id, decimal Rate)> ResolveAsync(Guid? currencyId, decimal? rate, DateTime date, CancellationToken ct)
    {
        var currency = currencyId is { } id && id != Guid.Empty
            ? await currencies.GetRequiredAsync(id, ct)
            : await currencies.Query().Where(c => c.Rate == 1).OrderBy(c => c.Number).FirstOrDefaultAsync(ct)
                ?? throw new DomainException("NotFound", Messages.DefaultCurrencyMissing);

        if (rate is null)
        {
            var history = await rates.Query().AsNoTracking()
                .Where(r => r.CurrencyId == currency.Id && r.Date <= date)
                .OrderByDescending(r => r.Date).Take(1).ToListAsync(ct);
            rate = CurrencyConverter.RateAt(currency, date, history);
        }
        EnsurePositive(rate.Value);
        return (currency.Id, rate.Value);
    }

    /// <summary>
    /// دالة تحوّل مبلغاً مخزّناً بالعملة الأساسية: المبلغ، ثم عملة سطره وسعره وتاريخه. دون عملة مطلوبة يبقى المبلغ كما هو.
    /// </summary>
    internal async Task<Func<decimal, Guid, decimal, DateTime, decimal>> ConverterAsync(Guid? currencyId, CancellationToken ct)
    {
        if (currencyId is not { } id || id == Guid.Empty)
            return (amount, _, _, _) => amount;
        var target = await currencies.GetRequiredAsync(id, ct);
        var history = await rates.Query().AsNoTracking().Where(r => r.CurrencyId == id).ToListAsync(ct);
        return (amount, own, rate, date) => CurrencyConverter.FromBase(amount, own, rate, target, date, history);
    }

    private static void Apply(Currency currency, CurrencyRequest request)
    {
        if (request.Rate is { } rate)
            EnsurePositive(rate);
        currency.Update(code: request.Code, name: request.Name, latinName: request.LatinName, rate: request.Rate,
            partName: request.PartName, latinPartName: request.LatinPartName, partPrecision: request.PartPrecision, security: request.Security);
    }

    internal static void EnsurePositive(decimal rate)
    {
        if (rate <= 0)
            throw new DomainException("CurrencyRate", Messages.RateNotPositive);
    }
}
