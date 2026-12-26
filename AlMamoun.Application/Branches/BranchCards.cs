using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Accounting.Currencies;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Billing.Discounts;
using AlMamoun.Domain.Cheques;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Domain.Offers;

namespace AlMamoun.Application.Branches;

/// <summary>قراءة البطاقات التي تُربط بالفروع حسب نوعها. المصدر: prcBranch_Tree.</summary>
public sealed class BranchCards(
    IRepository<Account> accounts,
    IRepository<CostCenter> costCenters,
    IRepository<MaterialGroup> groups,
    IRepository<Material> materials,
    IRepository<Store> stores,
    IRepository<Currency> currencies,
    IRepository<BillType> billTypes,
    IRepository<JournalEntryType> voucherTypes,
    IRepository<ChequeType> chequeTypes,
    IRepository<DiscountType> discountTypes,
    IRepository<DiscountCardType> discountCardTypes,
    IRepository<DiscountCardStatus> discountCardStatuses,
    IRepository<DiscountCard> discountCards,
    IRepository<SpecialOffer> specialOffers)
{
    internal sealed class Row
    {
        public required Guid Id { get; init; }
        public Guid ParentId { get; init; }
        public string Code { get; init; } = "";
        public required string Name { get; init; }
        public required string LatinName { get; init; }
        public required long BranchMask { get; init; }
    }

    /// <summary>بطاقات النوع مرتبة بالرمز، والأنماط بترتيبها في القوائم.</summary>
    internal IQueryable<Row> Query(BranchCardKind kind) => kind switch
    {
        BranchCardKind.Account => accounts.Query().OrderBy(c => c.Code).ThenBy(c => c.Id).Select(c => new Row
            { Id = c.Id, ParentId = c.ParentId, Code = c.Code, Name = c.Name, LatinName = c.LatinName, BranchMask = c.BranchMask }),
        BranchCardKind.CostCenter => costCenters.Query().OrderBy(c => c.Code).ThenBy(c => c.Id).Select(c => new Row
            { Id = c.Id, ParentId = c.ParentId, Code = c.Code, Name = c.Name, LatinName = c.LatinName, BranchMask = c.BranchMask }),
        BranchCardKind.MaterialGroup => groups.Query().OrderBy(c => c.Code).ThenBy(c => c.Id).Select(c => new Row
            { Id = c.Id, ParentId = c.ParentId, Code = c.Code, Name = c.Name, LatinName = c.LatinName, BranchMask = c.BranchMask }),
        BranchCardKind.Material => materials.Query().OrderBy(c => c.Code).ThenBy(c => c.Id).Select(c => new Row
            { Id = c.Id, ParentId = c.GroupId, Code = c.Code, Name = c.Name, LatinName = c.LatinName, BranchMask = c.BranchMask }),
        BranchCardKind.Store => stores.Query().OrderBy(c => c.Code).ThenBy(c => c.Id).Select(c => new Row
            { Id = c.Id, ParentId = c.ParentId, Code = c.Code, Name = c.Name, LatinName = c.LatinName, BranchMask = c.BranchMask }),
        BranchCardKind.Currency => currencies.Query().OrderBy(c => c.Number).ThenBy(c => c.Id).Select(c => new Row
            { Id = c.Id, Code = c.Code, Name = c.Name, LatinName = c.LatinName, BranchMask = c.BranchMask }),
        BranchCardKind.BillType => billTypes.Query().OrderBy(t => t.Group).ThenBy(t => t.SortNumber).ThenBy(t => t.Id).Select(t => new Row
            { Id = t.Id, Name = t.Name, LatinName = t.LatinName, BranchMask = t.BranchMask }),
        BranchCardKind.VoucherType => voucherTypes.Query().OrderBy(t => t.SortNumber).ThenBy(t => t.Id).Select(t => new Row
            { Id = t.Id, Name = t.Name, LatinName = t.LatinName, BranchMask = t.BranchMask }),
        BranchCardKind.DiscountType => discountTypes.Query().OrderBy(t => t.SortNumber).ThenBy(t => t.Id).Select(t => new Row
            { Id = t.Id, Name = t.Name, LatinName = t.LatinName, BranchMask = t.BranchMask }),
        BranchCardKind.DiscountCardType => discountCardTypes.Query().OrderBy(t => t.Number).ThenBy(t => t.Id).Select(t => new Row
            { Id = t.Id, Name = t.Name, LatinName = "", BranchMask = t.BranchMask }),
        BranchCardKind.DiscountCardStatus => discountCardStatuses.Query().OrderBy(t => t.Number).ThenBy(t => t.Id).Select(t => new Row
            { Id = t.Id, Name = t.Name, LatinName = "", BranchMask = t.BranchMask }),
        BranchCardKind.DiscountCard => discountCards.Query().OrderBy(c => c.Code).ThenBy(c => c.Id).Select(c => new Row
            { Id = c.Id, Code = c.Code, Name = c.Code, LatinName = "", BranchMask = c.BranchMask }),
        BranchCardKind.SpecialOffer => specialOffers.Query().OrderBy(o => o.Number).ThenBy(o => o.Id).Select(o => new Row
            { Id = o.Id, Code = o.Code, Name = o.Name, LatinName = o.LatinName, BranchMask = o.BranchMask }),
        _ => chequeTypes.Query().OrderBy(t => t.SortNumber).ThenBy(t => t.Id).Select(t => new Row
            { Id = t.Id, Name = t.Name, LatinName = t.LatinName, BranchMask = t.BranchMask })
    };

    /// <summary>البطاقات المطلوبة للتعديل. البطاقة غير الموجودة ترمي خطأ.</summary>
    internal Task<Dictionary<Guid, IBranchCard>> LoadAsync(BranchCardKind kind, IEnumerable<Guid> ids, CancellationToken ct) => kind switch
    {
        BranchCardKind.Account => LoadAsync(accounts, ids, ct),
        BranchCardKind.CostCenter => LoadAsync(costCenters, ids, ct),
        BranchCardKind.MaterialGroup => LoadAsync(groups, ids, ct),
        BranchCardKind.Material => LoadAsync(materials, ids, ct),
        BranchCardKind.Store => LoadAsync(stores, ids, ct),
        BranchCardKind.Currency => LoadAsync(currencies, ids, ct),
        BranchCardKind.BillType => LoadAsync(billTypes, ids, ct),
        BranchCardKind.VoucherType => LoadAsync(voucherTypes, ids, ct),
        BranchCardKind.DiscountType => LoadAsync(discountTypes, ids, ct),
        BranchCardKind.DiscountCardType => LoadAsync(discountCardTypes, ids, ct),
        BranchCardKind.DiscountCardStatus => LoadAsync(discountCardStatuses, ids, ct),
        BranchCardKind.DiscountCard => LoadAsync(discountCards, ids, ct),
        BranchCardKind.SpecialOffer => LoadAsync(specialOffers, ids, ct),
        _ => LoadAsync(chequeTypes, ids, ct)
    };

    private static async Task<Dictionary<Guid, IBranchCard>> LoadAsync<T>(IRepository<T> repository, IEnumerable<Guid> ids, CancellationToken ct)
        where T : AggregateRoot, IBranchCard =>
        (await repository.LoadRequiredAsync(ids, ct)).ToDictionary(c => c.Key, c => (IBranchCard)c.Value);
}
