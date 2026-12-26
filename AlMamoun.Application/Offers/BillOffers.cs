using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Offers;

namespace AlMamoun.Application.Offers;

/// <summary>ربط أقلام الفواتير ببنود العروض والعقود. المصدر: prcBillItem_Add و vwSOAccounts.</summary>
public sealed class BillOffers(IRepository<SpecialOffer> offers, IRepository<ContractBillItem> contractItems)
{
    internal const int ItemOfOffer = 1;
    internal const int GiftOfOffer = 2;

    /// <summary>العروض التي منها هذه البنود، حسب معرّف البند.</summary>
    internal async Task<Dictionary<Guid, SpecialOffer>> LoadAsync(IEnumerable<Guid> lineIds, CancellationToken ct)
    {
        var ids = lineIds.Where(id => id != Guid.Empty).Distinct().ToList();
        if (ids.Count == 0)
            return [];
        var found = await offers.Query().AsNoTracking().Where(o => o.Items.Any(i => ids.Contains(i.Id)) || o.Gifts.Any(g => ids.Contains(g.Id))
            || o.Budgets.Any(b => ids.Contains(b.Id))).ToListAsync(ct);
        return found.SelectMany(o => LineIdsOf(o).Select(id => (id, o))).Where(x => ids.Contains(x.id)).ToDictionary(x => x.id, x => x.o);
    }

    /// <summary>كل ما قد يشير إليه قلم فاتورة من العرض.</summary>
    internal static IEnumerable<Guid> LineIdsOf(SpecialOffer offer) =>
        [.. offer.Items.Select(i => i.Id), .. offer.Gifts.Select(g => g.Id), .. offer.Budgets.Select(b => b.Id)];

    /// <summary>البنود المرسلة موجودة، ومن النوع الصحيح، وعروضها سارية في تاريخ الفاتورة. لا يفحص أن المادة من العرض ولا أن كميتها تكفي.</summary>
    internal async Task<Dictionary<Guid, SpecialOffer>> LoadRequestedAsync(BillRequest request, CancellationToken ct)
    {
        var found = await LoadAsync(request.Items.SelectMany(i => new[] { i.SpecialOfferLineId ?? Guid.Empty, i.ContractItemId ?? Guid.Empty }), ct);
        foreach (var (item, index) in request.Items.Select((i, index) => (i, index)))
        {
            Check(item.SpecialOfferLineId, index, isContract: false);
            Check(item.ContractItemId, index, isContract: true);
        }
        return found;

        void Check(Guid? lineId, int index, bool isContract)
        {
            if (lineId is not { } id || id == Guid.Empty)
                return;
            if (!found.TryGetValue(id, out var offer) || offer.Kind == SpecialOfferKind.Contract != isContract)
                throw new DomainException("OfferLine", Messages.OfferLineInvalid, index + 1);
            if (!offer.Covers(request.Date))
                throw new DomainException("OfferDate", Messages.OfferNotInDate, offer.Name);
        }
    }

    internal static int TypeOf(Guid lineId, Dictionary<Guid, SpecialOffer> found) =>
        !found.TryGetValue(lineId, out var offer) ? 0 : offer.Gifts.Any(g => g.Id == lineId) ? GiftOfOffer : ItemOfOffer;

    internal async Task AddContractAsync(BillItem item, Guid? contractItemId, decimal discount, CancellationToken ct)
    {
        if (contractItemId is { } id && id != Guid.Empty)
            await contractItems.AddAsync(new ContractBillItem(id, item.Id, discount, item.Discount), ct);
    }

    internal async Task<Dictionary<Guid, ContractBillItem>> GetContractsAsync(IEnumerable<Guid> itemIds, CancellationToken ct)
    {
        var ids = itemIds.ToList();
        return (await contractItems.Query().Where(c => ids.Contains(c.BillItemId)).ToListAsync(ct))
            .DistinctBy(c => c.BillItemId).ToDictionary(c => c.BillItemId);
    }

    internal async Task RemoveContractsAsync(IEnumerable<Guid> itemIds, CancellationToken ct)
    {
        var ids = itemIds.ToList();
        contractItems.RemoveRange(await contractItems.Query().Where(c => ids.Contains(c.BillItemId)).ToListAsync(ct));
    }

    /// <summary>حسابات العروض لأقلام الفاتورة، لتوليد قيدها. القلم الذي ليس في عرض لا يرد.</summary>
    internal async Task<Dictionary<Guid, BillItemOffer>> GetAccountsAsync(Bill bill, CancellationToken ct)
    {
        var contracts = await GetContractsAsync(bill.Items.Select(i => i.Id), ct);
        var found = await LoadAsync(bill.Items.Select(i => i.SpecialOfferId).Concat(contracts.Values.Select(c => c.ContractItemId)), ct);
        var result = new Dictionary<Guid, BillItemOffer>();
        foreach (var item in bill.Items)
        {
            var offer = found.GetValueOrDefault(item.SpecialOfferId);
            var contract = contracts.TryGetValue(item.Id, out var link) ? found.GetValueOrDefault(link.ContractItemId) : null;
            if (offer is null && contract is null)
                continue;
            var isGift = offer?.Gifts.Any(g => g.Id == item.SpecialOfferId) ?? false;
            // حسابات العقد تُستعمل للقلم كله إذا لم يكن في عرض آخر
            result[item.Id] = new BillItemOffer(
                isGift ? offer!.GiftsAccount : (offer ?? contract)!.ItemsAccount,
                isGift ? offer!.GiftsDiscountAccount : (offer ?? contract)!.ItemsDiscountAccount,
                contract?.ItemsDiscountAccount ?? Guid.Empty, contract is null ? 0 : link!.Discount);
        }
        return result;
    }
}
