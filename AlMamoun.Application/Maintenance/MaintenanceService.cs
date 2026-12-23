using System.Globalization;
using AlMamoun.Application.JournalEntries;
using AlMamoun.Contracts.DTOs.Maintenance;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Settings;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Maintenance;

/// <summary>صيانة البيانات. المصدر: prcEntry_rePost.</summary>
public sealed class MaintenanceService(
    IRepository<Account> accounts,
    IRepository<CostCenter> costCenters,
    IRepository<JournalEntry> entries,
    IRepository<MaintenanceLog> logs,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IMaintenanceService
{
    // القيم نفسها التي يكتبها البرنامج الأصلي في سجل الصيانة
    private const int RebuildBalances = 7;
    private const int AccountSource = 0x10017000;
    private const byte Corrected = 2;
    private const string Completed = "3";

    public async Task<BalanceCheck> CheckBalancesAsync(CancellationToken ct = default) =>
        Compare(await accounts.Query().AsNoTracking().ToDictionaryAsync(a => a.Id, ct),
            await costCenters.Query().AsNoTracking().ToDictionaryAsync(c => c.Id, ct), await SumAsync(ct));

    public Task<BalanceCheck> RebuildBalancesAsync(CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var started = DateTime.Now;
            var allAccounts = await accounts.Query().ToDictionaryAsync(a => a.Id, ct);
            var allCostCenters = await costCenters.Query().ToDictionaryAsync(c => c.Id, ct);
            var wrong = Compare(allAccounts, allCostCenters, await SumAsync(ct));

            foreach (var d in wrong.Accounts)
                allAccounts[d.Id].CorrectBalance(d.CorrectDebit, d.CorrectCredit);
            foreach (var d in wrong.CostCenters)
                allCostCenters[d.Id].CorrectBalance(d.CorrectDebit, d.CorrectCredit);

            await logs.AddAsync(CreateLog(wrong, started), ct);
            return wrong;
        }, ct);

    private async Task<(List<(Guid, decimal, decimal)> Accounts, List<(Guid, decimal, decimal)> CostCenters)> SumAsync(CancellationToken ct)
    {
        var posted = entries.Query().Where(e => e.IsPosted);
        return (await posted.SumByAccountAsync(ct), await posted.SumByCostCenterAsync(ct));
    }

    private static BalanceCheck Compare(
        Dictionary<Guid, Account> accounts, Dictionary<Guid, CostCenter> costCenters,
        (List<(Guid, decimal, decimal)> Accounts, List<(Guid, decimal, decimal)> CostCenters) sums)
    {
        var accountTotals = Hierarchy.SumWithParents(sums.Accounts, id => accounts.GetValueOrDefault(id)?.ParentId);
        var costCenterTotals = Hierarchy.SumWithParents(sums.CostCenters, id => costCenters.GetValueOrDefault(id)?.ParentId);
        return new BalanceCheck(
            Differences(accounts.Values, a => (a.Debit, a.Credit), accountTotals),
            Differences(costCenters.Values, c => (c.Debit, c.Credit), costCenterTotals));
    }

    private static List<BalanceDifference> Differences<TCard>(
        IEnumerable<TCard> cards, Func<TCard, (decimal Debit, decimal Credit)> stored,
        Dictionary<Guid, (decimal Debit, decimal Credit)> totals) where TCard : CardEntity =>
        [.. from card in cards
            let old = stored(card)
            let correct = totals.GetValueOrDefault(card.Id)
            where Math.Abs(old.Debit - correct.Debit) > Tolerance.Price || Math.Abs(old.Credit - correct.Credit) > Tolerance.Price
            orderby card.Code
            select new BalanceDifference(card.Id, card.Code, LocalName.Of(card.Name, card.LatinName),
                old.Debit, old.Credit, correct.Debit, correct.Credit)];

    private MaintenanceLog CreateLog(BalanceCheck corrected, DateTime started)
    {
        var log = new MaintenanceLog();
        log.Update(startLogTime: started, endLogTime: DateTime.Now, sequenceNumber: RebuildBalances,
            userId: currentUser.UserId, computer: Environment.MachineName, closeReason: Completed);
        foreach (var d in corrected.Accounts)
        {
            var item = new MaintenanceLogItem();
            item.Update(severity: Corrected, logTime: DateTime.Now, errorSourceId1: d.Id, errorSourceType1: AccountSource,
                notes: string.Create(CultureInfo.InvariantCulture,
                    $"{d.Code}-{d.Name} debit {d.CorrectDebit}:{d.StoredDebit} credit {d.CorrectCredit}:{d.StoredCredit}"));
            log.AddItem(item);
        }
        return log;
    }
}
