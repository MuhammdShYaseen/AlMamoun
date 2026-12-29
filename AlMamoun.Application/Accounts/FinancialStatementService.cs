using AlMamoun.Contracts.DTOs.Accounts;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Accounts;

/// <summary>إعداد القوائم المالية.</summary>
public sealed class FinancialStatementService(
    IRepository<BalanceSheetSection> sections,
    IRepository<CashFlowCorrectiveAccount> correctives,
    IRepository<Account> accounts,
    AccountService accountService,
    CardScope scope,
    IUnitOfWork unitOfWork) : IFinancialStatementService
{
    public Task<IReadOnlyList<StatementLineResponse>> GetLinesAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<StatementLineResponse>>([.. StatementLine.All.Select(l => new StatementLineResponse(l.Number, ((StatementRowKind)l.Number).ToText(), l.Statement, l.Activity))]);

    // ── البنود ───────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<StatementSectionResponse>> GetSectionsAsync(CancellationToken ct = default) =>
        await sections.Query().AsNoTracking().OrderBy(s => s.Group).ThenBy(s => s.Number)
            .Select(s => new StatementSectionResponse(s.Id, s.Number, s.Group, s.Name, s.LatinName, s.IsCash,
                accounts.Query().Count(a => a.BalanceSheetSectionId == s.Id))).ToListAsync(ct);

    public Task<Guid> CreateSectionAsync(StatementSectionRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var section = new BalanceSheetSection(request.Name ?? "");
            Apply(section, request with { Number = request.Number ?? await sections.Query().NextNumberAsync(s => s.Number, ct) });
            await sections.AddAsync(section, ct);
            return section.Id;
        }, ct);

    public Task UpdateSectionAsync(Guid id, StatementSectionRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            Apply(await sections.GetRequiredAsync(id, ct), request);
            return true;
        }, ct);

    public Task DeleteSectionAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var section = await sections.GetRequiredAsync(id, ct);
            section.EnsureCanDelete(await accounts.Query().AnyAsync(a => a.BalanceSheetSectionId == id, ct));
            sections.Remove(section);
            return true;
        }, ct);

    private static void Apply(BalanceSheetSection section, StatementSectionRequest r) =>
        section.Update(number: r.Number, group: r.Group, name: r.Name, latinName: r.LatinName, isCash: r.IsCash);

    // ── الحسابات التصحيحية ───────────────────────────────────────────────────

    public async Task<IReadOnlyList<CorrectiveAccountResponse>> GetCorrectiveAccountsAsync(CancellationToken ct = default)
    {
        var rows = await (
            from c in correctives.Query()
            join a in accounts.Query() on c.AccountId equals a.Id
            orderby a.Code
            select new { a.Id, a.Code, a.Name, a.LatinName, c.OperatingEffect, c.Destination }).ToListAsync(ct);
        return [.. rows.Select(r => new CorrectiveAccountResponse(r.Id, r.Code, LocalName.Of(r.Name, r.LatinName), r.OperatingEffect, r.Destination))];
    }

    public Task SetCorrectiveAccountsAsync(IReadOnlyList<CorrectiveAccountRequest> requested, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var cards = await accounts.LoadRequiredAsync(requested.Select(r => r.AccountId), ct);
            var parentOf = await accounts.LoadParentsAsync(a => new CardParent(a.Id, a.ParentId), ct);
            foreach (var account in cards.Values)
            {
                account.EnsureCanBeCorrective();
                // الحساب يشمل ما تحته، فلا يُحسب مبلغ مرتين
                if (requested.Count(r => r.AccountId == account.Id) > 1 || Hierarchy.WithParents(account.Id, parentOf).Any(id => id != account.Id && cards.ContainsKey(id)))
                    throw new DomainException("CorrectiveAccount", Messages.CorrectiveAccountRepeated, account);
            }

            var current = await correctives.Query().ToListAsync(ct);
            correctives.RemoveRange(current.Where(c => !cards.ContainsKey(c.AccountId)));
            foreach (var r in requested)
            {
                if (current.Find(c => c.AccountId == r.AccountId) is { } existing)
                    existing.Update(r.OperatingEffect, r.Destination);
                else
                    await correctives.AddAsync(new CashFlowCorrectiveAccount(r.AccountId, r.OperatingEffect, r.Destination), ct);
            }
            return true;
        }, ct);

    // ── تصنيف الحسابات ───────────────────────────────────────────────────────

    // المصدر: العدد الذي تعيده repBalanceSheetMenue و repCashFlow في آخرها. الأصل يعيد العدد وحده
    public async Task<IReadOnlyList<UnclassifiedAccount>> GetUnclassifiedAsync(bool withBalanceOnly = false, CancellationToken ct = default)
    {
        var all = await accounts.Query().AsNoTracking().OrderBy(a => a.Code).ToListAsync(ct);
        var finals = all.Where(a => a.Type == AccountType.Final).ToDictionary(a => a.Id);
        return [.. all.Where(a => a.AcceptsEntries && a.IsLeaf && (!withBalanceOnly || Math.Abs(a.Balance) > Tolerance.Price)).Select(a =>
        {
            var final = finals.GetValueOrDefault(a.FinalAccountId);
            return a.FindUnclassifiedReason(final) is { } reason
                ? new UnclassifiedAccount(a.Id, a.Code, LocalName.Of(a.Name, a.LatinName), a.FinalAccountId,
                    final is null ? "" : LocalName.Of(final.Name, final.LatinName), a.IncomeType, a.Balance, reason)
                : null;
        }).OfType<UnclassifiedAccount>()];
    }

    // المصدر: prcUpdateFinancialstatementOptionsSubAcc
    public Task<int> ApplyToDescendantsAsync(Guid accountId, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var account = await accounts.GetRequiredAsync(accountId, ct);
            account.EnsureNotFinal();
            var ids = (await scope.OfAccountAsync(accountId, ct)).Where(a => a.Level > 0).Select(a => a.Id).ToList();
            var below = await accounts.Query().Where(a => ids.Contains(a.Id) && a.Type != AccountType.Final).ToListAsync(ct);
            var finals = below.Select(a => a.FinalAccountId).Append(account.FinalAccountId).ToHashSet();
            below.ForEach(a => a.ClassifyAs(account));
            await accountService.RefreshChildrenCountAsync(finals, ct);
            return below.Count;
        }, ct);
}
