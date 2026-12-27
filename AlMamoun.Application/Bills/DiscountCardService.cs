using AlMamoun.Application.Currencies;
using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Domain.Billing.Discounts;
using AlMamoun.Domain.Customers;

namespace AlMamoun.Application.Bills;

/// <summary>بطاقات حسم الزبائن. المصدر: prcGetCustomerCardId و prcPOSGetDiscountInfo و repChangeStateFromReport.</summary>
public sealed class DiscountCardService(
    IRepository<DiscountCard> cards,
    IRepository<DiscountCardType> cardTypes,
    IRepository<DiscountCardStatus> statuses,
    IRepository<DiscountType> discountTypes,
    IRepository<Customer> customers,
    IRepository<LoyaltyPurchase> loyaltyPurchases,
    IRepository<LoyaltyPointTransaction> loyaltyPoints,
    DiscountTypeService discounts,
    CurrencyService currencies,
    BranchAccess branches,
    IUsageChecker usage,
    IUnitOfWork unitOfWork) : IDiscountCardService
{
    // ── البطاقات ─────────────────────────────────────────────────────────────

    public Task<PagedResult<DiscountCardResponse>> GetListAsync(
        string? search = null, Guid? customerId = null, Guid? cardTypeId = null, Guid? statusId = null, DateTime? validOn = null, int page = 1,
        int pageSize = 100, CancellationToken ct = default)
    {
        var day = validOn?.Date;
        return Rows(cards.Query().Where(c => (customerId == null || c.CustomerId == customerId) && (cardTypeId == null || c.CardTypeId == cardTypeId)
                && (statusId == null || c.StatusId == statusId))
            .Where(c => day == null || (!c.IsLocked && (c.StartDate == Entity.NoDate || c.StartDate < day.Value.AddDays(1))
                && (c.EndDate == Entity.NoDate || c.EndDate >= day))), search).ToPagedAsync(page, pageSize, ct);
    }

    public async Task<DiscountCardResponse> GetAsync(Guid id, CancellationToken ct = default) =>
        await Rows(cards.Query().Where(c => c.Id == id), null).FirstOrDefaultAsync(ct) ?? throw RepositoryExtensions.NotFound<DiscountCard>();

    /// <summary>ما يشير إليه السجل قد يكون محذوفاً في البرنامج الأصلي، فتبقى البطاقة ظاهرة باسم فارغ.</summary>
    private IQueryable<DiscountCardResponse> Rows(IQueryable<DiscountCard> query, string? search) =>
        from c in query
        join u in customers.Query() on c.CustomerId equals u.Id into owners
        from customer in owners.DefaultIfEmpty()
        join t in cardTypes.Query() on c.CardTypeId equals t.Id into ofType
        from type in ofType.DefaultIfEmpty()
        join s in statuses.Query() on c.StatusId equals s.Id into ofStatus
        from status in ofStatus.DefaultIfEmpty()
        where search == null || c.Code == search || (customer != null && customer.CustomerName.Contains(search))
        orderby c.CardNumber descending, c.Code
        select new DiscountCardResponse(c.Id, c.Code, c.CardNumber, c.CustomerId, customer == null ? "" : customer.CustomerName,
            c.CardTypeId, type == null ? "" : type.Name, c.StatusId, status == null ? "" : status.Name,
            c.StartDate == Entity.NoDate ? null : c.StartDate, c.EndDate == Entity.NoDate ? null : c.EndDate, c.IsLocked,
            c.TotalBuy, c.TotalPoints, c.BranchId, c.Notes);

    public Task<Guid> CreateAsync(DiscountCardRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var card = new DiscountCard(request.Code ?? "", await cards.Query().NextNumberAsync(c => c.Number, ct),
                await cards.Query().NextNumberAsync(c => c.CardNumber, ct), await branches.ResolveAsync(request.BranchId, Guid.Empty, ct));
            await ApplyAsync(card, request, ct);
            await cards.AddAsync(card, ct);
            return card.Id;
        }, ct);

    public Task UpdateAsync(Guid id, DiscountCardRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await branches.EnsureUsableAsync(request.BranchId, ct);
            await ApplyAsync(await cards.GetRequiredAsync(id, ct), request, ct);
            return true;
        }, ct);

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        // حركات النقاط تشير إلى رقم البطاقة لا إلى معرّفها
        var card = await cards.GetRequiredAsync(id, ct);
        var number = card.CardNumber;
        if (number != 0 && (await loyaltyPurchases.Query().AnyAsync(p => p.CardNumber == number, ct)
            || await loyaltyPoints.Query().AnyAsync(p => p.CardNumber == number, ct)))
            throw new DomainException("InUse", Messages.CardInUse, card);
        await DeleteAsync(cards, id, ct);
    }

    public Task SetLockedAsync(Guid id, bool isLocked, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            (await cards.GetRequiredAsync(id, ct)).SetLocked(isLocked);
            return true;
        }, ct);

    public async Task<DiscountCalculation> CalculateAsync(Guid id, DiscountCalculationRequest request, CancellationToken ct = default)
    {
        var card = await cards.GetRequiredAsync(id, ct);
        var cardType = await cardTypes.GetRequiredAsync(card.CardTypeId, ct);
        return await discounts.CalculateAsync(await discountTypes.GetRequiredAsync(cardType.DiscountTypeId, ct), request,
            card.FindObstacle(request.Date ?? DateTime.Today), ct);
    }

    private async Task ApplyAsync(DiscountCard card, DiscountCardRequest r, CancellationToken ct)
    {
        if (r.Code is { } code && await cards.Query().AnyAsync(c => c.Code == code && c.Id != card.Id, ct))
            throw new DomainException("CodeUsed", Messages.CodeAlreadyUsed, code);
        if (r.CustomerId is { } customerId)
            await customers.GetRequiredAsync(customerId, ct);
        if (r.CardTypeId is { } typeId)
            await cardTypes.GetRequiredAsync(typeId, ct);
        if (r.StatusId is { } statusId)
            await statuses.GetRequiredAsync(statusId, ct);
        card.Update(r.Code, r.CardTypeId, r.CustomerId, r.StatusId, r.StartDate, r.EndDate, r.Notes, r.BranchId);
    }

    // ── أنماط البطاقات ───────────────────────────────────────────────────────

    public async Task<IReadOnlyList<DiscountCardTypeResponse>> GetTypesAsync(CancellationToken ct = default) =>
        await (
            from t in cardTypes.Query()
            join d in discountTypes.Query() on t.DiscountTypeId equals d.Id into found
            from discount in found.DefaultIfEmpty()
            orderby t.Number
            select new DiscountCardTypeResponse(t.Id, t.Number, t.Name, t.DiscountTypeId, discount == null ? "" : discount.Name, t.MinimumPurchases,
                t.Period, t.CurrencyId, t.CurrencyRate, t.UsesPoints, t.CollectPoint, t.SpendPoint, t.IsFinishedDate != 0)).ToListAsync(ct);

    public Task<Guid> CreateTypeAsync(DiscountCardTypeRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = new DiscountCardType(request.Name ?? "", request.DiscountTypeId ?? Guid.Empty, await cardTypes.Query().NextNumberAsync(t => t.Number, ct));
            await ApplyAsync(type, request with { CurrencyId = request.CurrencyId ?? Guid.Empty }, ct);
            await cardTypes.AddAsync(type, ct);
            return type.Id;
        }, ct);

    public Task UpdateTypeAsync(Guid id, DiscountCardTypeRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await ApplyAsync(await cardTypes.GetRequiredAsync(id, ct), request, ct);
            return true;
        }, ct);

    public Task DeleteTypeAsync(Guid id, CancellationToken ct = default) => DeleteAsync(cardTypes, id, ct);

    private async Task ApplyAsync(DiscountCardType type, DiscountCardTypeRequest r, CancellationToken ct)
    {
        if (r.DiscountTypeId is { } discountTypeId)
            await discountTypes.GetRequiredAsync(discountTypeId, ct);
        type.Update(r.Name, r.DiscountTypeId, r.MinimumPurchases, r.Period, r.UsesPoints, r.CollectPoint, r.SpendPoint, r.HasEndDate);
        if (r.CurrencyId is null && r.CurrencyRate is null)
            return;
        var (currencyId, rate) = await currencies.ResolveAsync(r.CurrencyId ?? type.CurrencyId, r.CurrencyRate, DateTime.Today, ct);
        type.SetCurrency(currencyId, rate);
    }

    // ── حالات البطاقات ───────────────────────────────────────────────────────

    public async Task<IReadOnlyList<DiscountCardStatusResponse>> GetStatusesAsync(CancellationToken ct = default) =>
        await statuses.Query().OrderBy(s => s.Number).Select(s => new DiscountCardStatusResponse(s.Id, s.Number, s.Name, s.State)).ToListAsync(ct);

    public Task<Guid> CreateStatusAsync(DiscountCardStatusRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var status = new DiscountCardStatus(request.Name ?? "", await statuses.Query().NextNumberAsync(s => s.Number, ct));
            status.Update(request.Name, request.State);
            await statuses.AddAsync(status, ct);
            return status.Id;
        }, ct);

    public Task UpdateStatusAsync(Guid id, DiscountCardStatusRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            (await statuses.GetRequiredAsync(id, ct)).Update(request.Name, request.State);
            return true;
        }, ct);

    public Task DeleteStatusAsync(Guid id, CancellationToken ct = default) => DeleteAsync(statuses, id, ct);

    // ── أدوات ────────────────────────────────────────────────────────────────

    private Task DeleteAsync<T>(IRepository<T> repository, Guid id, CancellationToken ct) where T : AggregateRoot =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var card = await repository.GetRequiredAsync(id, ct);
            if (await usage.IsUsedAsync<T>(id, ct))
                throw new DomainException("InUse", Messages.CardInUse, card);
            repository.Remove(card);
            return true;
        }, ct);
}
