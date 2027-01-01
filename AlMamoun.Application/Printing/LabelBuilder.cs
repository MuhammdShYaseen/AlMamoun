using AlMamoun.Contracts.DTOs.Printing;
using AlMamoun.Application.Materials;
using AlMamoun.Application.Security;
using AlMamoun.Application.Settings;
using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Domain.Accounting.Currencies;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.SerialNumbers;
using AlMamoun.Domain.Printing;

namespace AlMamoun.Application.Printing;

/// <summary>ما يُطبع على اللصاقات وكم مرة. المصدر: repLabelSN و fnGetLableMatQty، وللمواد والزبائن الوثائق الرسمية لأنها من داخل البرنامج.</summary>
public sealed class LabelBuilder(
    IRepository<Bill> bills, IRepository<BillType> billTypes, IRepository<Material> materials, IRepository<MaterialGroup> groups, IRepository<Customer> customers,
    IRepository<Currency> currencies, IRepository<SerialNumber> serials, IRepository<LabelPaper> papers, MaterialSelector selector, ConditionFilter conditions, CardScope scope,
    CardAccess cards, DocumentAccess documents)
{
    internal async Task<LabelsResponse> BuildAsync(LabelRequest r, CancellationToken ct)
    {
        if (r.Source != LabelSource.Bill && r.Count <= 0)
            throw new DomainException("LabelCount", Messages.LabelCountMissing);
        if (r.Source is LabelSource.MaterialGroup or LabelSource.Bill && !r.IncludeInStock && !r.IncludeOutOfStock && !r.IncludeNegative)
            throw new DomainException("LabelStock", Messages.LabelStockMissing);
        var (labels, fractional) = r.Source switch
        {
            LabelSource.Bill => await OfBillAsync(r, ct),
            LabelSource.Customer => (await OfCustomersAsync(r, ct), 0),
            _ => (await OfMaterialsAsync(r, ct), 0)
        };
        if (labels.Count == 0)
            throw new DomainException("LabelsEmpty", fractional > 0 ? Messages.LabelsAllFractions : Messages.LabelsEmpty);
        var total = labels.Sum(l => l.Count);
        int? pages = r.PaperId is { } paperId && (await papers.GetRequiredAsync(paperId, ct)).LabelsPerSheet is var perSheet and > 0
            ? (total + (r.StartAt - 1) % perSheet + perSheet - 1) / perSheet : null;
        return new LabelsResponse(labels, total, fractional, pages);
    }

    private async Task<List<LabelLine>> OfMaterialsAsync(LabelRequest r, CancellationToken ct)
    {
        var isOne = r.Source == LabelSource.Material;
        var query = await selector.SelectAsync(new MaterialFilter
        {
            MaterialIds = isOne && r.MaterialId is { } id && id != Guid.Empty ? [id] : null, GroupId = isOne ? null : r.GroupId, ConditionId = r.MaterialConditionId
        }, ct);
        if (!isOne)
            query = query.Where(m => (r.IncludeInStock && m.Quantity > 0) || (r.IncludeOutOfStock && m.Quantity == 0) || (r.IncludeNegative && m.Quantity < 0));
        var found = await (await cards.MaterialsAsync(query, PermissionOperation.Browse, ct)).AsNoTracking().OrderBy(m => m.Code).ToListAsync(ct);
        var toLabel = await MaterialLabelsAsync(found, ct);
        return found.ConvertAll(m => new LabelLine(r.Count, toLabel(m, UnitOf(r.Unit, MaterialUnit.First, m)), null, null));
    }

    private async Task<List<LabelLine>> OfCustomersAsync(LabelRequest r, CancellationToken ct)
    {
        var query = await cards.CustomersAsync(customers.Query(), ct);
        if (r.AccountId is { } accountId && accountId != Guid.Empty)
        {
            var accountIds = (await scope.OfAccountAsync(accountId, ct)).ConvertAll(a => a.Id);
            query = query.Where(c => accountIds.Contains(c.AccountId));
        }
        return (await query.AsNoTracking().OrderBy(c => c.CustomerName).ToListAsync(ct)).ConvertAll(c => new LabelLine(r.Count, null,
            new LabelCustomer(c.Id, c.CustomerName, c.LatinName, c.Address, c.City, c.Phone1, c.Mobile, c.Barcode, c.PictureId), null));
    }

    private async Task<(List<LabelLine>, int)> OfBillAsync(LabelRequest r, CancellationToken ct)
    {
        var type = await billTypes.GetRequiredAsync(r.BillTypeId ?? throw new DomainException("LabelBill", Messages.LabelBillMissing), ct);
        var found = await (await documents.VisibleAsync(bills.Query(), ct)).AsNoTracking().Where(b => b.BillTypeId == type.Id && b.Number == r.BillNumber).ToListAsync(ct);
        if (found.Count == 0)
            throw RepositoryExtensions.NotFound<Bill>();
        var ids = found.SelectMany(b => b.Items).Select(i => i.MaterialId).Distinct().ToList();
        var allowed = (await (await conditions.ApplyAsync(await cards.MaterialsAsync(materials.Query().Where(m => ids.Contains(m.Id)), PermissionOperation.Browse, ct), r.MaterialConditionId, ct))
            .AsNoTracking().ToListAsync(ct)).Where(m => (r.IncludeInStock && m.Quantity > 0) || (r.IncludeOutOfStock && m.Quantity == 0) || (r.IncludeNegative && m.Quantity < 0))
            .ToDictionary(m => m.Id);
        var toLabel = await MaterialLabelsAsync(allowed.Values, ct);
        var itemIds = found.SelectMany(b => b.Items).Select(i => i.Id).ToList();
        var serialsOf = (await serials.Query().SelectMany(s => s.Movements, (s, m) => new { s.Value, m.BillItemId, m.Item }).Where(x => itemIds.Contains(x.BillItemId)).ToListAsync(ct))
            .OrderBy(x => x.Item).ThenBy(x => x.Value, StringComparer.Ordinal).ToLookup(x => x.BillItemId, x => x.Value);

        var (labels, fractional) = (new List<LabelLine>(), 0);
        foreach (var b in found)
        {
            var seesPrices = await documents.CanAsync(type, PermissionOperation.ReadPrice, b.Security, ct);
            foreach (var i in b.Items.OrderBy(i => i.Number))
            {
                if (!allowed.TryGetValue(i.MaterialId, out var card))
                    continue;
                var unit = UnitOf(r.Unit, i.Unit, card);
                LabelLine Label(int count, string serial) => new(count, toLabel(card, unit), null, new LabelBillLine(b.Id, b.Number, b.Date, b.CustomerName, i.Number,
                    seesPrices ? i.Price / (b.CurrencyRate == 0 ? 1 : b.CurrencyRate) : 0, Real(i.ExpireDate), Real(i.ProductionDate), i.ClassName, i.Notes, serial));
                // لكل رقم تسلسلي لصاقة، مهما كانت الكمية
                if (serialsOf[i.Id].ToList() is { Count: > 0 } numbers)
                {
                    labels.AddRange(numbers.Select(n => Label(1, n)));
                    continue;
                }
                var (count, hasFraction) = CountOf(r, i, card);
                fractional += hasFraction ? 1 : 0;
                if (count > 0)
                    labels.Add(Label(count, ""));
            }
        }
        return (labels, fractional);
    }

    /// <summary>العدد المطلوب، أو كمية القلم مع هداياه، مقسوماً على معامل الوحدة. الكسر يسقط.</summary>
    private static (int Count, bool HasFraction) CountOf(LabelRequest r, BillItem i, Material card)
    {
        var unit = r.Unit == LabelUnit.Default ? card.DefaultUnit : (MaterialUnit)(int)r.Unit;
        var factor = r.Unit is LabelUnit.Billed or LabelUnit.First || unit == MaterialUnit.First ? 1 : card.UnitFactor(unit);
        // وحدة لا معامل لها: كمية القلم بوحدته
        var inBilled = r.Unit == LabelUnit.Billed || factor == 0;
        if (factor == 0)
            factor = 1;
        var quantity = r.Count > 0 ? r.Count : inBilled ? i.QuantityInUnit(card) + i.BonusInUnit(card) : i.Quantity + i.BonusQuantity;
        var count = quantity / factor;
        return ((int)Math.Clamp(Math.Truncate(count), 0, 100_000), count != Math.Truncate(count));
    }

    /// <summary>الوحدة التي يُطبع باركودها. وحدة غير معرّفة في البطاقة تعود إلى الأولى.</summary>
    private static MaterialUnit UnitOf(LabelUnit wanted, MaterialUnit billed, Material card)
    {
        var unit = wanted switch { LabelUnit.Billed => billed, LabelUnit.Default => card.DefaultUnit, _ => (MaterialUnit)(int)wanted };
        return unit is MaterialUnit.Second or MaterialUnit.Third && card.UnitName(unit).Length > 0 ? unit : MaterialUnit.First;
    }

    private async Task<Func<Material, MaterialUnit, LabelMaterial>> MaterialLabelsAsync(IEnumerable<Material> found, CancellationToken ct)
    {
        var (groupIds, currencyIds) = (found.Select(m => m.GroupId).Distinct().ToList(), found.Select(m => m.CurrencyId).Distinct().ToList());
        var groupNames = groupIds.Count == 0 ? [] : (await groups.Query().AsNoTracking().Select(g => new { g.Id, g.Name, g.LatinName }).ToListAsync(ct)).ToDictionary(g => g.Id, g => LocalName.Of(g.Name, g.LatinName));
        var currencyNames = (await currencies.Query().AsNoTracking().Where(c => currencyIds.Contains(c.Id)).ToListAsync(ct)).ToDictionary(c => c.Id, c => LocalName.Of(c.Name, c.LatinName));
        return (m, unit) =>
        {
            var (barcode, prices) = unit switch
            {
                MaterialUnit.Second => (m.Barcode2, new MaterialPrices(m.Whole2, m.Half2, m.Export2, m.Vendor2, m.Retail2, m.EndUser2)),
                MaterialUnit.Third => (m.Barcode3, new MaterialPrices(m.Whole3, m.Half3, m.Export3, m.Vendor3, m.Retail3, m.EndUser3)),
                _ => (m.Barcode, new MaterialPrices(m.Whole, m.Half, m.Export, m.Vendor, m.Retail, m.EndUser))
            };
            return new LabelMaterial(m.Id, m.Code, m.Name, m.LatinName, groupNames.GetValueOrDefault(m.GroupId, ""), barcode, m.UnitName(unit), prices,
                currencyNames.GetValueOrDefault(m.CurrencyId, ""), m.Specification, m.Origin, m.Company, m.Position, m.Dimensions, m.Color, m.Provenance, m.Quality, m.Model, m.Quantity, m.PictureId);
        };
    }

    private static DateTime? Real(DateTime date) => date == Entity.NoDate ? null : date;
}
