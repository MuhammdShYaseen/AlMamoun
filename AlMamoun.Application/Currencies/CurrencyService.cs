using AlMamoun.Domain.Accounting.Currencies;

namespace AlMamoun.Application.Currencies;

/// <summary>العملات وأسعارها.</summary>
public sealed class CurrencyService(
    IRepository<Currency> currencies, IRepository<CurrencyRate> rates, IUsageChecker usage, IUnitOfWork unitOfWork)
{
    public async Task<IReadOnlyList<CurrencyResponse>> GetAllAsync(CancellationToken ct = default) =>
        await currencies.Query().AsNoTracking().OrderBy(c => c.Number)
            .Select(c => new CurrencyResponse(c.Id, c.Number, c.Code, c.Name, c.LatinName, c.Rate))
            .ToListAsync(ct);

    public Task<Guid> CreateAsync(CurrencyRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await currencies.EnsureCodeIsFreeAsync(request.Code, Guid.Empty, ct);
            var currency = new Currency(request.Code ?? "", request.Name ?? "");
            currency.Update(number: await currencies.Query().NextNumberAsync(c => c.Number, ct), rate: 1, date: DateTime.Today);
            Apply(currency, request);
            await currencies.AddAsync(currency, ct);
            return currency.Id;
        }, ct);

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
            await usage.EnsureNotUsedAsync(currency, ct);
            currencies.Remove(currency);
            return true;
        }, ct);

    /// <summary>يسجل سعر العملة من هذا التاريخ فصاعداً.</summary>
    public Task AddRateAsync(Guid currencyId, DateTime date, decimal rate, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            EnsurePositive(rate);
            await currencies.GetRequiredAsync(currencyId, ct);
            await rates.AddAsync(new CurrencyRate(currencyId, date, rate), ct);
            return true;
        }, ct);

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

    private static void Apply(Currency currency, CurrencyRequest request)
    {
        if (request.Rate is { } rate)
            EnsurePositive(rate);
        currency.Update(code: request.Code, name: request.Name, latinName: request.LatinName, rate: request.Rate,
            partName: request.PartName, latinPartName: request.LatinPartName);
    }

    private static void EnsurePositive(decimal rate)
    {
        if (rate <= 0)
            throw new DomainException("CurrencyRate", Messages.RateNotPositive);
    }
}
