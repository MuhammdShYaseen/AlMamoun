using System.Linq.Expressions;
using AlMamoun.Contracts.DTOs.Cheques;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Cheques;

namespace AlMamoun.Application.Cheques;

/// <summary>محافظ الأوراق المالية.</summary>
public sealed class ChequePortfolioService(
    IRepository<ChequePortfolio> portfolios, IRepository<Account> accounts, IUnitOfWork unitOfWork) : IChequePortfolioService
{
    private static readonly Expression<Func<ChequePortfolio, ChequePortfolioResponse>> ToResponse = p =>
        new ChequePortfolioResponse(p.Id, p.Number, p.ReceiveAccountId, p.PayAccountId, p.ReceivePayAccountId,
            p.EndorsementAccountId, p.CollectionAccountId, p.UnderDiscountingAccountId, p.DiscountingAccountId);

    public async Task<IReadOnlyList<ChequePortfolioResponse>> GetAllAsync(CancellationToken ct = default) =>
        await portfolios.Query().AsNoTracking().OrderBy(p => p.Number).Select(ToResponse).ToListAsync(ct);

    public async Task<ChequePortfolioResponse> GetAsync(Guid id, CancellationToken ct = default) =>
        await portfolios.Query().AsNoTracking().Where(p => p.Id == id).Select(ToResponse).FirstOrDefaultAsync(ct)
            ?? throw RepositoryExtensions.NotFound<ChequePortfolio>();

    public Task<Guid> CreateAsync(ChequePortfolioRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var portfolio = new ChequePortfolio();
            portfolio.Update(number: await portfolios.Query().NextNumberAsync(p => p.Number, ct));
            await ApplyAsync(portfolio, request, ct);
            await portfolios.AddAsync(portfolio, ct);
            return portfolio.Id;
        }, ct);

    public Task UpdateAsync(Guid id, ChequePortfolioRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await ApplyAsync(await portfolios.GetRequiredAsync(id, ct), request, ct);
            return true;
        }, ct);

    // لا يشير أي جدول إلى المحفظة: تُنسخ حساباتها إلى المستند عند اختيارها، فحذفها لا يؤثر عليه
    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            portfolios.Remove(await portfolios.GetRequiredAsync(id, ct));
            return true;
        }, ct);

    private async Task ApplyAsync(ChequePortfolio portfolio, ChequePortfolioRequest r, CancellationToken ct)
    {
        await accounts.EnsureUsableAsDefaultAsync(ct, r.ReceivableAccountId, r.PayableAccountId, r.CashAccountId,
            r.EndorsementAccountId, r.CollectionAccountId, r.UnderDiscountAccountId, r.DiscountAccountId);
        portfolio.Update(receiveAccountId: r.ReceivableAccountId, payAccountId: r.PayableAccountId, receivePayAccountId: r.CashAccountId,
            endorsementAccountId: r.EndorsementAccountId, collectionAccountId: r.CollectionAccountId,
            underDiscountingAccountId: r.UnderDiscountAccountId, discountingAccountId: r.DiscountAccountId);
    }
}
