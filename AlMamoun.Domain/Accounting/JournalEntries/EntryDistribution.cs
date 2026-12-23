using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.CostCenters;

namespace AlMamoun.Domain.Accounting.JournalEntries;

/// <summary>
/// يوزع سطر القيد على فروع الحساب التوزيعي أو مركز الكلفة التوزيعي.
/// النسب المحددة في المستند نفسه (AccCostNewRatio000) لها الأولوية على نسب البطاقة.
/// </summary>
/// <param name="findAccount">يعيد الحساب أو null.</param>
/// <param name="findCostCenter">يعيد مركز الكلفة أو null.</param>
/// <param name="accountItems">فروع الحساب التوزيعي (ci000).</param>
/// <param name="costCenterItems">فروع مركز الكلفة التوزيعي (CostItem000).</param>
/// <param name="documentRatios">النسب المحددة في مستند معيّن: فاتورة أو نمط أو ورقة مالية.</param>
public sealed class EntryDistribution(
    Func<Guid, Account?> findAccount,
    Func<Guid, CostCenter?> findCostCenter,
    Func<Guid, IReadOnlyList<CompositeAccountItem>> accountItems,
    Func<Guid, IReadOnlyList<CostCenterItem>> costCenterItems,
    Func<Guid, IReadOnlyList<DistributionRatioOverride>> documentRatios)
{
    private const int MaxDepth = 20;

    internal Account? FindAccount(Guid id) => id == Guid.Empty ? null : findAccount(id);

    /// <param name="column">اسم الحقل في المستند الذي حُددت النسب له، أو null لاستخدام نسب البطاقة فقط.</param>
    internal IEnumerable<EntryLineDraft> SplitAccount(
        EntryLineDraft line, Guid documentId = default, string? column = null, int depth = 0)
    {
        var account = FindAccount(line.AccountId);
        if (account?.Type != AccountType.Distributive)
            return [line];

        var shares = DocumentShares(documentId, line.AccountId, column);
        if (shares.Count == 0)
            shares = [.. accountItems(line.AccountId).Select(i => (i.ItemAccountId, i.Number2))];
        if (shares.Count == 0 || depth == MaxDepth)
            throw new DomainException("DistributiveAccount", Messages.DistributiveAccountWithoutItems, account);

        return Split(line, shares, (l, id) => l with { AccountId = id })
            .SelectMany(l => SplitAccount(l, depth: depth + 1));
    }

    /// <param name="useCardRates">إذا لم تحدد نسب في المستند، هل تُستخدم نسب بطاقة المركز؟</param>
    internal IEnumerable<EntryLineDraft> SplitCostCenter(
        EntryLineDraft line, Guid documentId, string column, bool useCardRates)
    {
        if (line.CostCenterId == Guid.Empty)
            return [line];

        var shares = DocumentShares(documentId, line.CostCenterId, column);
        if (shares.Count == 0 && useCardRates && findCostCenter(line.CostCenterId)?.Type == CostCenterType.Distributive)
            shares = [.. costCenterItems(line.CostCenterId).Select(i => (i.ItemCostCenterId, i.Rate))];

        return shares.Count == 0 ? [line] : Split(line, shares, (l, id) => l with { CostCenterId = id });
    }

    private List<(Guid Id, decimal Ratio)> DocumentShares(Guid documentId, Guid distributiveId, string? column) =>
        documentId == Guid.Empty || column is null
            ? []
            : [.. documentRatios(documentId)
                .Where(r => r.DistributiveId == distributiveId && r.ControlDbColumn == column && r.Ratio > 0)
                .OrderBy(r => r.Number)
                .Select(r => (r.ItemId, r.Ratio))];

    private static IEnumerable<EntryLineDraft> Split(
        EntryLineDraft line, List<(Guid Id, decimal Ratio)> shares, Func<EntryLineDraft, Guid, EntryLineDraft> assign) =>
        shares.Where(s => s.Ratio != 0).Select(s => assign(line with { Amount = line.Amount * s.Ratio / 100 }, s.Id));
}
