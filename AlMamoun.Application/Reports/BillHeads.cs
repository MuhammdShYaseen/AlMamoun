using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Application.Reports;

/// <summary>رأس فاتورة مع نمطها ومجموع حسوماتها وإضافاتها.</summary>
internal sealed record BillHead
{
    public Guid Id { get; init; }
    public int Number { get; init; }
    public DateTime Date { get; init; }
    public string Notes { get; init; } = "";
    public bool IsPosted { get; init; }
    public int Security { get; init; }
    public Guid StoreId { get; init; }
    public Guid CostCenterId { get; init; }
    public Guid BranchId { get; init; }
    public Guid CustomerId { get; init; }
    public string CustomerName { get; init; } = "";
    public Guid CustomerAccountId { get; init; }
    public PaymentMethod PaymentMethod { get; init; }
    public long SalesmanNumber { get; init; }
    public long VendorNumber { get; init; }
    public decimal Total { get; init; }
    public Guid CurrencyId { get; init; }
    public decimal CurrencyRate { get; init; }
    public Guid BillTypeId { get; init; }
    public BillType Type { get; init; } = null!;
    public decimal Discount { get; init; }
    public decimal Extra { get; init; }
}

/// <summary>
/// يقرأ أقلام الفواتير ثم رؤوسها، كلاً في استعلام، ومن القلم ما يلزم التقارير وحده: نصف أعمدته لا يقرؤه أي تقرير. تكرار الرأس مع كل قلم، وجمع حسوماته لكل قلم، يضاعفان وقت التقرير على ملف كبير.
/// </summary>
internal static class BillHeads
{
    /// <summary>أكثر ما يُكتب من معرّفات في استعلام واحد.</summary>
    internal const int Chunk = 1000;

    /// <summary>الأنماط كلها، وشرط يُسقط من الفواتير ما ليس نمطه مطلوباً. المعرّفات القليلة في الشرط أسرع من ربط جدول الأنماط بكل قلم.</summary>
    public static async Task<(Dictionary<Guid, BillType> Types, IQueryable<Bill> Bills)> OfTypesAsync(
        IQueryable<Bill> bills, IQueryable<BillType> types, Func<BillType, bool> isWanted, CancellationToken ct)
    {
        var all = await types.IgnoreAutoIncludes().AsNoTracking().ToDictionaryAsync(t => t.Id, ct);
        var others = all.Values.Where(t => !isWanted(t)).Select(t => t.Id).ToList();
        return (all, others.Count == 0 ? bills : bills.Where(b => !others.Contains(b.BillTypeId)));
    }

    /// <param name="items">الأقلام المطلوبة.</param>
    /// <param name="bills">الفواتير التي منها الأقلام.</param>
    /// <param name="cards">ما كان من مادة ليست فيها يُسقط.</param>
    public static async Task<List<(BillItem Item, BillHead Bill)>> LoadAsync(
        IQueryable<BillItem> items, IQueryable<Bill> bills, Dictionary<Guid, BillType> typeOf, IReadOnlyDictionary<Guid, Material> cards, CancellationToken ct)
    {
        var found = await items.Select(i => BillItem.ForReading(i.Id, i.BillId, i.Number, i.Profits, new BillItem(i.MaterialId, i.Quantity, null, null, i.Unit, i.Price, i.BonusQuantity,
            i.Discount, i.BonusDiscount, i.Extra, null, i.Notes, null, null, i.Quantity2, i.Quantity3, i.ClassName, i.ExpireDate, null, null, null, null, i.Vat, i.VatRatio, null,
            i.StoreId, i.CostCenterId, null, i.SpecialOfferId, null, null, null, null))).ToListAsync(ct);
        found.RemoveAll(i => !cards.ContainsKey(i.MaterialId));
        var ids = found.Select(i => i.BillId).Distinct().ToList();
        if (ids.Count == 0)
            return [];
        // فواتير قليلة تُقرأ بمعرّفاتها، والكثيرة بشروطها
        var selected = bills.IgnoreAutoIncludes();
        if (ids.Count <= Chunk)
            selected = selected.Where(b => ids.Contains(b.Id));
        var sums = (await selected.SelectMany(b => b.Adjustments).GroupBy(a => a.BillId)
            .Select(g => new { g.Key, Discount = g.Sum(a => a.Discount), Extra = g.Sum(a => a.Extra) }).ToListAsync(ct)).ToDictionary(g => g.Key);
        var heads = (await selected.Select(b => new BillHead
        {
            Id = b.Id, Number = b.Number, Date = b.Date, Notes = b.Notes, IsPosted = b.IsPosted, Security = b.Security, StoreId = b.StoreId, CostCenterId = b.CostCenterId,
            BranchId = b.BranchId, CustomerId = b.CustomerId, CustomerName = b.CustomerName, CustomerAccountId = b.CustomerAccountId, PaymentMethod = b.PaymentMethod,
            SalesmanNumber = b.SalesmanNumber, VendorNumber = b.VendorNumber, Total = b.Total, CurrencyId = b.CurrencyId, CurrencyRate = b.CurrencyRate, BillTypeId = b.BillTypeId
        }).ToListAsync(ct)).Where(b => typeOf.ContainsKey(b.BillTypeId)).ToDictionary(b => b.Id, b => b with
        {
            Type = typeOf[b.BillTypeId], Discount = sums.GetValueOrDefault(b.Id)?.Discount ?? 0, Extra = sums.GetValueOrDefault(b.Id)?.Extra ?? 0
        });
        // فاتورة حُذفت بين القراءتين لا رأس لها
        var result = new List<(BillItem, BillHead)>(found.Count);
        foreach (var item in found)
            if (heads.TryGetValue(item.BillId, out var head))
                result.Add((item, head));
        return result;
    }
}
