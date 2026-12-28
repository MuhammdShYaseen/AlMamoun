using AlMamoun.Contracts.DTOs.Orders;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Orders;
using AlMamoun.Domain.Security;

namespace AlMamoun.Application.Orders;

/// <summary>بطاقات من ينوبون عن غيرهم في الموافقة على الطلبيات.</summary>
public sealed class OrderAlternativeUserService(
    IRepository<OrderAlternativeUser> cards,
    IRepository<OrderApprovalDecision> decisions,
    IRepository<User> users,
    IRepository<BillType> types,
    IUnitOfWork unitOfWork) : IOrderAlternativeUserService
{
    public async Task<IReadOnlyList<OrderAlternativeUserResponse>> GetAllAsync(Guid? userId = null, CancellationToken ct = default)
    {
        var found = await cards.Query().AsNoTracking().Where(c => userId == null || c.UserId == userId || c.AlternativeUserId == userId)
            .OrderBy(c => c.Number).ToListAsync(ct);
        var nameOf = await users.Query().Select(u => new { u.Id, u.LoginName }).ToDictionaryAsync(u => u.Id, u => u.LoginName, ct);
        return found.ConvertAll(c => new OrderAlternativeUserResponse(c.Id, c.Number, c.UserId, nameOf.GetValueOrDefault(c.UserId, ""),
            c.AlternativeUserId, nameOf.GetValueOrDefault(c.AlternativeUserId, ""), c.Kind, c.IsActive, c.IsLimitedActive,
            c.StartDate == Entity.NoDate ? null : c.StartDate, c.ExpireDate == Entity.NoDate ? null : c.ExpireDate, c.IsAllAvailableTypes,
            [.. c.Types.Select(t => t.OrderTypeId)]));
    }

    public Task<Guid> CreateAsync(OrderAlternativeUserRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var (userId, alternativeId) = (request.UserId ?? Guid.Empty, request.AlternativeUserId ?? Guid.Empty);
            var card = new OrderAlternativeUser(userId, alternativeId,
                await cards.Query().AnyAsync(c => c.UserId == userId && c.AlternativeUserId == alternativeId, ct),
                await cards.Query().NextNumberAsync(c => c.Number, ct));
            await users.LoadRequiredAsync([userId, alternativeId], ct);
            await ApplyAsync(card, request with { AllTypes = request.AllTypes ?? request.OrderTypeIds is null, IsActive = request.IsActive ?? request.IsActiveInPeriod != true },
                isUsed: false, ct);
            await cards.AddAsync(card, ct);
            return card.Id;
        }, ct);

    public Task UpdateAsync(Guid id, OrderAlternativeUserRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await ApplyAsync(await cards.GetRequiredAsync(id, ct), request, await IsUsedAsync(id, ct), ct);
            return true;
        }, ct);

    // المصدر: trg_OrderAlternativeUsers000_delete
    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var card = await cards.GetRequiredAsync(id, ct);
            card.EnsureCanDelete(await IsUsedAsync(id, ct));
            cards.Remove(card);
            return true;
        }, ct);

    // المصدر: fnOrderAlternativeUser_IsUsed
    private Task<bool> IsUsedAsync(Guid id, CancellationToken ct) => decisions.Query().AnyAsync(d => d.AlternativeCardId == id, ct);

    private async Task ApplyAsync(OrderAlternativeUser card, OrderAlternativeUserRequest r, bool isUsed, CancellationToken ct)
    {
        foreach (var type in (await types.LoadRequiredAsync(r.OrderTypeIds ?? [], ct)).Values)
            type.EnsureIsOrder();
        card.Update(isUsed, r.Kind, r.IsActive, r.IsActiveInPeriod, r.StartDate, r.EndDate, r.AllTypes, r.OrderTypeIds?.ToHashSet());
    }
}
