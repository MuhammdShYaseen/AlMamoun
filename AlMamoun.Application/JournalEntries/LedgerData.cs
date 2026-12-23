using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Accounting.JournalEntries;

namespace AlMamoun.Application.JournalEntries;

/// <summary>
/// الحسابات ومراكز الكلفة التي تحتاجها عملية واحدة، محمّلة مسبقاً لأن خدمات الدومين لا تتصل بالقاعدة.
/// السجل غير الموجود في القاعدة قيمته null. وطلب معرّف لم يُحمَّل خطأ في الكود، فيرمي KeyNotFoundException.
/// </summary>
internal sealed class LedgerData
{
    public Dictionary<Guid, Account?> Accounts { get; } = [];
    public Dictionary<Guid, CostCenter?> CostCenters { get; } = [];
    public List<CompositeAccountItem> AccountItems { get; } = [];
    public List<CostCenterItem> CostCenterItems { get; } = [];
    public List<DistributionRatioOverride> DocumentRatios { get; } = [];

    public Account? FindAccount(Guid id) => Accounts[id];

    public CostCenter? FindCostCenter(Guid id) => CostCenters[id];

    public JournalEntryPosting Posting => new(FindAccount, FindCostCenter);

    public EntryDistribution Distribution => new(
        FindAccount,
        FindCostCenter,
        id => [.. AccountItems.Where(i => i.ParentId == id).OrderBy(i => i.Item)],
        id => [.. CostCenterItems.Where(i => i.ParentId == id).OrderBy(i => i.Number)],
        id => [.. DocumentRatios.Where(r => r.ParentId == id)]);
}
