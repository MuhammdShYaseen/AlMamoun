using AlMamoun.Contracts.DTOs.Cheques;
using AlMamoun.Domain.Cheques;

namespace AlMamoun.Application.Cheques;

/// <summary>المصارف.</summary>
public sealed class BankService(IRepository<Bank> banks, IUsageChecker usage, IUnitOfWork unitOfWork) : IBankService
{
    public async Task<IReadOnlyList<BankResponse>> GetAllAsync(CancellationToken ct = default) =>
        await banks.Query().AsNoTracking().OrderBy(b => b.Number)
            .Select(b => new BankResponse(b.Id, b.Number, b.Code, b.BankName, b.BankLatinName, b.Security))
            .ToListAsync(ct);

    public async Task<BankResponse> GetAsync(Guid id, CancellationToken ct = default)
    {
        var b = await banks.GetRequiredAsync(id, ct);
        return new BankResponse(b.Id, b.Number, b.Code, b.BankName, b.BankLatinName, b.Security);
    }

    public Task<Guid> CreateAsync(BankRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var bank = new Bank(request.Name ?? "");
            bank.Update(number: await banks.Query().NextNumberAsync(b => b.Number, ct), security: 1);
            await ApplyAsync(bank, request, ct);
            await banks.AddAsync(bank, ct);
            return bank.Id;
        }, ct);

    public Task UpdateAsync(Guid id, BankRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await ApplyAsync(await banks.GetRequiredAsync(id, ct), request, ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var bank = await banks.GetRequiredAsync(id, ct);
            bank.EnsureCanDelete(await usage.IsUsedAsync<Bank>(id, ct));
            banks.Remove(bank);
            return true;
        }, ct);

    private async Task ApplyAsync(Bank bank, BankRequest request, CancellationToken ct)
    {
        // الرمز اختياري، ولا يتكرر إذا كُتب
        if (!string.IsNullOrEmpty(request.Code) && await banks.Query().AnyAsync(b => b.Code == request.Code && b.Id != bank.Id, ct))
            throw new DomainException("CodeUsed", Messages.CodeAlreadyUsed, request.Code);
        bank.Update(code: request.Code, bankName: request.Name, bankLatinName: request.LatinName, security: request.Security);
    }
}
