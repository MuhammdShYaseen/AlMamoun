using AlMamoun.Application.Currencies;
using AlMamoun.Application.Materials;
using AlMamoun.Application.Security;
using AlMamoun.Application.Settings;
using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Application.Reports;

/// <summary>قلم فاتورة مع رأسه ونمطه. الكميات بالوحدة الأولى، والمبالغ بعملة التقرير.</summary>
internal sealed record StockLine
{
    public required Material Card { get; init; }
    public BillItem? Item { get; init; }
    public Guid BillId { get; init; }
    public int BillNumber { get; init; }
    public DateTime Date { get; init; }
    public string BillNotes { get; init; } = "";
    public bool IsPosted { get; init; }
    public Guid StoreId { get; init; }
    public Guid CostCenterId { get; init; }
    public Guid BranchId { get; init; }
    public Guid CustomerId { get; init; }
    public string CustomerName { get; init; } = "";
    public Guid CustomerAccountId { get; init; }
    public PaymentMethod PaymentMethod { get; init; }
    public long SalesmanNumber { get; init; }
    public long VendorNumber { get; init; }
    public Guid TypeId { get; init; }
    public BillTypeGroup Group { get; init; }
    public BillKind Kind { get; init; }
    public int SortFlag { get; init; }
    public bool IsInput { get; init; }
    public bool AffectsProfit { get; init; }
    /// <summary>من فاتورة بضاعة أول المدة.</summary>
    public bool IsOpening { get; init; }
    public DateTime ExpireDate { get; init; } = Entity.NoDate;

    public decimal Quantity { get; init; }
    public decimal Bonus { get; init; }
    public decimal Quantity2 { get; init; }
    public decimal Quantity3 { get; init; }
    /// <summary>كم وحدة أولى في وحدة القلم.</summary>
    public decimal BilledFactor { get; init; } = 1;

    /// <summary>سعر الوحدة الأولى دون الضريبة.</summary>
    public decimal BasePrice { get; init; }
    /// <summary>سعر الوحدة الأولى، شاملاً الضريبة إذا كان النمط يكتبه شاملاً.</summary>
    public decimal UnitPrice { get; init; }
    public decimal Value { get; init; }
    public decimal Discount { get; init; }
    public decimal Extra { get; init; }
    public decimal Vat { get; init; }
    public decimal Profits { get; init; }
    /// <summary>كلفة الكمية مع الهدايا بالوسطي عند الترحيل.</summary>
    public decimal Cost { get; init; }
    /// <summary>هل يستعرض المستخدم فاتورته؟ لا يكون false إلا حين تُقرأ كل الفواتير.</summary>
    public bool IsVisible { get; init; } = true;
    /// <summary>مبالغ الفاتورة التي لا يرى أسعارها صفر.</summary>
    public bool SeesPrices { get; init; } = true;

    public decimal Moved => Quantity + Bonus;
    public decimal Signed => IsInput ? Moved : -Moved;
    public bool IsTransfer => Group is BillTypeGroup.TransferInput or BillTypeGroup.TransferOutput;
    public bool IsSale => Kind == BillKind.Sale && Group == BillTypeGroup.Standard;
    /// <summary>المبيعات ومرتجعها، وكل نمط يؤثر في الأرباح.</summary>
    public bool CountsInProfits => AffectsProfit || IsSale || (Kind == BillKind.SaleReturn && Group == BillTypeGroup.Standard);
    /// <summary>كلفة الوحدة الأولى عند الترحيل.</summary>
    public decimal UnitCost => Moved == 0 ? 0 : Cost / Moved;
    public bool IsPurchase => Kind == BillKind.Purchase && Group == BillTypeGroup.Standard;
}

/// <summary>ما يدخل في التقرير من الفواتير.</summary>
internal enum StockReading
{
    /// <summary>الفواتير التي يستعرضها المستخدم.</summary>
    Visible,
    /// <summary>كل الفواتير، لأن الرصيد لا يصح دونها. يلزمه أن يرى رصيد المواد. المصدر: prcCallPricesProcs2.</summary>
    Balance,
    /// <summary>كل الفواتير، ويُسقط التقرير نفسه ما ليس IsVisible.</summary>
    Everything
}

/// <param name="Cards">كل المواد المختارة، ومنها ما لم يتحرك.</param>
internal sealed record StockData(IReadOnlyDictionary<Guid, Material> Cards, List<StockLine> Lines);

/// <summary>أقلام الفواتير التي تحقق شروط التقرير. المصدر: fnExtended_bi_Fixed و vwExtended_bi و prcGetBillsTypesList2.</summary>
public sealed class StockLines(
    IRepository<Bill> bills,
    IRepository<BillType> types,
    IRepository<Customer> customers,
    MaterialSelector selector,
    ConditionFilter conditions,
    CardAccess access,
    DocumentAccess documents,
    StockAccess stock,
    IRepository<Account> accounts,
    CardScope scope,
    CurrencyService currencies)
{
    /// <param name="from">أول يوم يُقرأ. null من أول الملف.</param>
    /// <param name="withRecost">فواتير بطاقات التكليف: كمية تخرج وتدخل نفسها لتغيير كلفتها، فلا تُعد حركة.</param>
    /// <param name="by">أبعاد التقرير: ما هو في بطاقة محجوبة منها لا يدخل.</param>
    internal async Task<StockData> LoadAsync(
        StockReportFilter f, DateTime? from, DateTime to, CancellationToken ct, bool withRecost = false, bool withServices = true,
        StockReading reading = StockReading.Visible, IReadOnlyList<StockDimension>? by = null)
    {
        if (reading == StockReading.Balance)
            await stock.EnsureBalanceAsync(ct);
        var materials = await selector.SelectAsync(new MaterialFilter
        {
            MaterialIds = f.MaterialId is { } materialId && materialId != Guid.Empty ? [materialId] : null, GroupId = f.GroupId, ConditionId = f.ConditionId,
            Type = f.MaterialType
        }, ct);
        materials = await access.MaterialsAsync(materials, PermissionOperation.Browse, ct);
        if (reading == StockReading.Balance && (await stock.LoadAsync(ct)).Quantity is var limit and not int.MaxValue)
            materials = materials.Where(m => m.Security <= limit);
        if (!withServices && f.MaterialType is null)
            materials = materials.Where(m => m.Type != MaterialType.Service);
        var cards = await materials.AsNoTracking().ToDictionaryAsync(m => m.Id, ct);
        var ids = materials.Select(m => m.Id);

        var selected = await BillsAsync(f, from, to, ct);
        if (reading != StockReading.Everything)
            selected = await documents.InBranchesAsync(selected, ct);
        var (typeOf, ofTypes) = await BillHeads.OfTypesAsync(selected, types.Query(), t => t.Group != BillTypeGroup.SalesOrder && t.Group != BillTypeGroup.PurchaseOrder
            && (withRecost || t.SortNumber != 0 || (t.Group != BillTypeGroup.TransferInput && t.Group != BillTypeGroup.TransferOutput)), ct);
        var rows = ofTypes.SelectMany(b => b.Items, (b, i) => new { Bill = b, Item = i });
        // كل المواد: يُسقط ما ليس منها بعد القراءة، وهو أسرع من ربط جدولها بكل قلم
        if (f.MaterialType is not null || new[] { f.MaterialId, f.GroupId, f.ConditionId }.Any(id => id is { } chosen && chosen != Guid.Empty))
            rows = rows.Where(r => ids.Contains(r.Item.MaterialId));
        if (f.StoreId is { } storeId && storeId != Guid.Empty)
        {
            var storeIds = await scope.OfStoreAsync(storeId, ct);
            rows = rows.Where(r => storeIds.Contains(r.Item.StoreId == Guid.Empty ? r.Bill.StoreId : r.Item.StoreId));
        }
        if (f.CostCenterId is { } centerId && centerId != Guid.Empty)
        {
            var centerIds = await scope.OfCostCenterAsync(centerId, ct);
            rows = rows.Where(r => centerIds.Contains(r.Item.CostCenterId == Guid.Empty ? r.Bill.CostCenterId : r.Item.CostCenterId));
        }
        if (f.Class is { Length: > 0 } itemClass)
            rows = rows.Where(r => r.Item.ClassName == itemClass);
        if (f.NotesContain is { Length: > 0 } wanted)
            rows = rows.Where(r => r.Item.Notes.Contains(wanted) || r.Bill.Notes.Contains(wanted));
        if (f.NotesExclude is { Length: > 0 } unwanted)
            rows = rows.Where(r => !r.Item.Notes.Contains(unwanted) && !r.Bill.Notes.Contains(unwanted));

        var found = await BillHeads.LoadAsync(rows.Select(r => r.Item), ofTypes, typeOf, cards, ct);
        var limits = await documents.BillLimitsAsync(ct);
        if (reading == StockReading.Visible && !limits.HasAll)
            found = found.FindAll(r => limits.CanBrowse(r.Bill.BillTypeId, r.Bill.IsPosted, r.Bill.Security, r.Bill.BranchId));

        var convert = await currencies.ConverterAsync(f.CurrencyId, ct);
        var factors = new Dictionary<(Guid, decimal, DateTime), decimal>();
        var isShown = await ByCardsAsync(reading, by, ct);
        return new StockData(cards, found.ConvertAll(r =>
        {
            var (i, b) = r;
            var (card, type) = (cards[i.MaterialId], b.Type);
            if (!factors.TryGetValue((b.CurrencyId, b.CurrencyRate, b.Date), out var inReport))
                factors[(b.CurrencyId, b.CurrencyRate, b.Date)] = inReport = convert(1, b.CurrencyId, b.CurrencyRate, b.Date);
            var isVisible = limits.CanBrowse(type.Id, b.IsPosted, b.Security, b.BranchId);
            var seesPrices = isVisible && limits.SeesPrices(type.Id, b.Security);
            if (!seesPrices)
                inReport = 0;
            var billed = i.UnitFactor(card) is var own && own != 0 ? own : card.UnitFactor(i.Unit);
            var value = i.Quantity * i.UnitPrice(card);
            var discount = i.Quantity * i.UnitDiscount(b.Total, b.Discount, card);
            var extra = i.Quantity * i.UnitExtra(b.Total, b.Extra, card);
            // عكس حساب الربح عند الترحيل
            var cost = !b.IsPosted ? 0 : value - (type.DiscountAffectsProfit ? discount : 0) + (type.ExtraAffectsProfit ? extra : 0) - i.Profits;
            return new StockLine
            {
                Card = card, Item = i, BillId = b.Id, BillNumber = b.Number, Date = b.Date, BillNotes = b.Notes, IsPosted = b.IsPosted,
                StoreId = i.StoreId == Guid.Empty ? b.StoreId : i.StoreId, CostCenterId = i.CostCenterId == Guid.Empty ? b.CostCenterId : i.CostCenterId,
                BranchId = b.BranchId, CustomerId = b.CustomerId, CustomerName = b.CustomerName, CustomerAccountId = b.CustomerAccountId, PaymentMethod = b.PaymentMethod, SalesmanNumber = b.SalesmanNumber,
                VendorNumber = b.VendorNumber, TypeId = type.Id, Group = type.Group, Kind = type.Kind, SortFlag = type.SortFlag, IsInput = type.IsInput, AffectsProfit = type.AffectsProfit,
                IsOpening = type.Group == BillTypeGroup.System && type.SortNumber == 1,
                ExpireDate = card.HasExpireDate ? i.ExpireDate : Entity.NoDate, Quantity = i.Quantity, Bonus = i.BonusQuantity,
                Quantity2 = InUnit(card, MaterialUnit.Second, i.Quantity, i.Quantity2), Quantity3 = InUnit(card, MaterialUnit.Third, i.Quantity, i.Quantity3),
                BilledFactor = billed, BasePrice = i.UnitPrice(card) * inReport, UnitPrice = i.UnitPrice(card) * (type.VatSystem == VatSystem.Included ? 1 + i.VatRatio / 100 : 1) * inReport,
                Value = value * inReport, Discount = discount * inReport, Extra = extra * inReport, Vat = i.Vat * inReport, Profits = i.Profits * inReport,
                Cost = cost * inReport, IsVisible = isVisible, SeesPrices = seesPrices
            };
        }).FindAll(isShown));
    }

    /// <summary>المستودع يُفحص في الأرصدة دائماً، وغيره إذا كان بُعداً في التقرير. المصدر: prcCheckSecurity.</summary>
    private async Task<Predicate<StockLine>> ByCardsAsync(StockReading reading, IReadOnlyList<StockDimension>? by, CancellationToken ct)
    {
        if ((await documents.BillLimitsAsync(ct)).HasAll)
            return _ => true;
        bool Has(StockDimension d) => by?.Contains(d) == true;
        var store = reading == StockReading.Balance || Has(StockDimension.Store) ? await access.TreeAsync(PermissionSubject.Store, PermissionOperation.Browse, ct) : null;
        var center = Has(StockDimension.CostCenter) ? await access.TreeAsync(PermissionSubject.CostCenter, PermissionOperation.Browse, ct) : null;
        HashSet<Guid> hidden = [], hiddenAccounts = [];
        if (by?.Any(d => d is StockDimension.Customer or StockDimension.CustomerAccount || StockNames.CustomerFields.ContainsKey(d)) == true)
        {
            var shown = await access.CustomersAsync(customers.Query(), ct);
            hidden = [.. await customers.Query().Where(c => !shown.Any(s => s.Id == c.Id)).Select(c => c.Id).ToListAsync(ct)];
        }
        if (Has(StockDimension.CustomerAccount))
        {
            var shown = await access.AccountsAsync(accounts.Query(), ct);
            hiddenAccounts = [.. await customers.Query().Where(c => c.AccountId != Guid.Empty && !shown.Any(a => a.Id == c.AccountId)).Select(c => c.Id).ToListAsync(ct)];
        }
        return l => store?.Invoke(l.StoreId) != false && center?.Invoke(l.CostCenterId) != false && !hidden.Contains(l.CustomerId) && !hiddenAccounts.Contains(l.CustomerId);
    }

    /// <summary>المتغير يُدخل في القلم، والثابت يُحسب. ما لا وحدة له صفر.</summary>
    private static decimal InUnit(Material card, MaterialUnit unit, decimal quantity, decimal entered) =>
        card.HasVariableFactor(unit) ? entered : card.HasUnit(unit) ? quantity / card.UnitFactor(unit) : 0;

    private async Task<IQueryable<Bill>> BillsAsync(StockReportFilter f, DateTime? from, DateTime to, CancellationToken ct)
    {
        var end = EntryLines.NextDay(to);
        var selected = bills.Query().IgnoreAutoIncludes().Where(b => b.Date < end);
        if (from is { } start)
            selected = selected.Where(b => b.Date >= start);
        if (f.Posting != EntryPosting.All)
        {
            var isPosted = f.Posting == EntryPosting.Posted;
            selected = selected.Where(b => b.IsPosted == isPosted);
        }
        if (f.BillTypeIds is { Count: > 0 } typeIds)
            selected = selected.Where(b => typeIds.Contains(b.BillTypeId));
        if (f.BranchId is { } branchId)
            selected = selected.Where(b => b.BranchId == branchId);
        if (f.CustomerId is { } customerId)
            selected = selected.Where(b => b.CustomerId == customerId);
        if (f.AccountId is { } accountId && accountId != Guid.Empty)
        {
            var accountIds = (await scope.OfAccountAsync(accountId, ct)).ConvertAll(a => a.Id);
            var owners = customers.Query().Where(c => accountIds.Contains(c.AccountId)).Select(c => c.Id);
            selected = selected.Where(b => owners.Contains(b.CustomerId) || accountIds.Contains(b.CustomerAccountId));
        }
        if (f.CustomerConditionId is { } customerCondition && customerCondition != Guid.Empty)
        {
            var matched = (await conditions.ApplyAsync(customers.Query(), customerCondition, ct)).Select(c => c.Id);
            selected = selected.Where(b => matched.Contains(b.CustomerId));
        }
        if (f.RecordedById is { } recordedBy)
            selected = selected.Where(b => b.UserId == recordedBy);
        if (f.PaymentMethod is { } method)
            selected = selected.Where(b => b.PaymentMethod == method);
        if (f.SalesmanNumber is { } salesman)
            selected = selected.Where(b => b.SalesmanNumber == salesman);
        if (f.VendorNumber is { } vendor)
            selected = selected.Where(b => b.VendorNumber == vendor);
        return await conditions.ApplyAsync(selected, f.BillConditionId, ct);
    }

    /// <summary>آخر المدة وأولها.</summary>
    internal static (DateTime? From, DateTime To) PeriodOf(StockReportFilter f)
    {
        var to = (f.To ?? DateTime.Today).Date;
        var from = f.From?.Date;
        return from > to ? throw new DomainException("Period", Messages.PeriodEndBeforeStart) : (from, to);
    }

    /// <summary>كم وحدة أولى في وحدة التقرير.</summary>
    internal static decimal FactorOf(ReportUnit unit, StockLine line) =>
        unit == ReportUnit.Billed ? line.BilledFactor : line.Card.UnitFactor(UnitOf(unit, line.Card));

    internal static MaterialUnit UnitOf(ReportUnit unit, Material card) => unit switch
    {
        ReportUnit.Second => card.UnitOr(MaterialUnit.Second),
        ReportUnit.Third => card.UnitOr(MaterialUnit.Third),
        ReportUnit.Default => card.MainUnit,
        _ => MaterialUnit.First
    };
}
