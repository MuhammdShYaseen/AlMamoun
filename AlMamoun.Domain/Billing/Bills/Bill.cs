using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Domain.Billing.Bills;

/// <summary>فاتورة. الجدول: bu000</summary>
public class Bill : AggregateRoot, IBranchDocument
{
    public int Number { get; private set; }
    public string CustomerName { get; private set; } = string.Empty;  // Cust_Name
    public DateTime Date { get; private set; } = NoDate;
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public string Notes { get; private set; } = string.Empty;
    public decimal Total { get; private set; }
    public PaymentMethod PaymentMethod { get; private set; }  // PayType
    public decimal TotalDiscount { get; private set; }  // TotalDisc
    public decimal TotalExtra { get; private set; }
    public decimal ItemsDiscount { get; private set; }  // ItemsDisc
    public decimal BonusDiscount { get; private set; }  // BonusDisc
    public decimal FirstPayment { get; private set; }  // FirstPay
    public decimal Profits { get; private set; }
    public bool IsPosted { get; private set; }  // IsPosted (int)
    public int Security { get; private set; }
    public long VendorNumber { get; private set; }  // Vendor
    public long SalesmanNumber { get; private set; }  // SalesManPtr
    public Guid BranchId { get; private set; }  // Branch
    public decimal Vat { get; private set; }  // VAT
    public Guid BillTypeId { get; private set; }  // TypeGUID
    public Guid CustomerId { get; private set; }  // CustGUID
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public Guid StoreId { get; private set; }  // StoreGUID
    public Guid CustomerAccountId { get; private set; }  // CustAccGUID
    public Guid MaterialAccountId { get; private set; }  // MatAccGUID
    public Guid ItemsDiscountAccountId { get; private set; }  // ItemsDiscAccGUID
    public Guid BonusDiscountAccountId { get; private set; }  // BonusDiscAccGUID
    public Guid FirstPaymentAccountId { get; private set; }  // FPayAccGUID
    public Guid CostCenterId { get; private set; }  // CostGUID
    public Guid UserId { get; private set; }  // UserGUID
    public Guid ChequeTypeId { get; private set; }  // CheckTypeGUID
    public string TextField1 { get; private set; } = string.Empty;  // TextFld1
    public string TextField2 { get; private set; } = string.Empty;  // TextFld2
    public string TextField3 { get; private set; } = string.Empty;  // TextFld3
    public string TextField4 { get; private set; } = string.Empty;  // TextFld4
    public int ReconciliationState { get; private set; }  // RecState
    public decimal ItemsExtra { get; private set; }
    public Guid ItemsExtraAccountId { get; private set; }  // ItemsExtraAccGUID
    public Guid CostAccountId { get; private set; }  // CostAccGUID
    public Guid StockAccountId { get; private set; }  // StockAccGUID
    public Guid VatAccountId { get; private set; }  // VATAccGUID
    public Guid BonusAccountId { get; private set; }  // BonusAccGUID
    public Guid BonusContraAccountId { get; private set; }  // BonusContraAccGUID
    public bool IsPrinted { get; private set; }
    public bool IsGeneratedByPocket { get; private set; }
    public decimal TotalSalesTax { get; private set; }

    private Bill() { }

    public Bill(Guid billTypeId, DateTime date)
    {
        BillTypeId = NotEmpty(billTypeId);
        Date = date;
    }

    public void SetBranch(Guid branchId) => BranchId = branchId;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? customerName = null, decimal? currencyRate = null, string? notes = null,
        PaymentMethod? paymentMethod = null, decimal? firstPayment = null, int? security = null,
        long? vendorNumber = null, long? salesmanNumber = null, Guid? branchId = null, Guid? customerId = null,
        Guid? currencyId = null, Guid? storeId = null, Guid? customerAccountId = null, Guid? materialAccountId = null,
        Guid? itemsDiscountAccountId = null, Guid? bonusDiscountAccountId = null, Guid? firstPaymentAccountId = null,
        Guid? costCenterId = null, Guid? userId = null, Guid? chequeTypeId = null, string? textField1 = null,
        string? textField2 = null, string? textField3 = null, string? textField4 = null,
        int? reconciliationState = null, Guid? itemsExtraAccountId = null, Guid? costAccountId = null,
        Guid? stockAccountId = null, Guid? vatAccountId = null, Guid? bonusAccountId = null,
        Guid? bonusContraAccountId = null, bool? isPrinted = null, bool? isGeneratedByPocket = null,
        decimal? totalSalesTax = null)
    {
        EnsureNotPosted();
        Number = number ?? Number;
        CustomerName = Limit(customerName, CustomerName, 250);
        CurrencyRate = currencyRate ?? CurrencyRate;
        Notes = Limit(notes, Notes, 1000);
        PaymentMethod = paymentMethod ?? PaymentMethod;
        FirstPayment = firstPayment ?? FirstPayment;
        Security = security ?? Security;
        VendorNumber = vendorNumber ?? VendorNumber;
        SalesmanNumber = salesmanNumber ?? SalesmanNumber;
        BranchId = branchId ?? BranchId;
        CustomerId = customerId ?? CustomerId;
        CurrencyId = currencyId ?? CurrencyId;
        StoreId = storeId ?? StoreId;
        CustomerAccountId = customerAccountId ?? CustomerAccountId;
        MaterialAccountId = materialAccountId ?? MaterialAccountId;
        ItemsDiscountAccountId = itemsDiscountAccountId ?? ItemsDiscountAccountId;
        BonusDiscountAccountId = bonusDiscountAccountId ?? BonusDiscountAccountId;
        FirstPaymentAccountId = firstPaymentAccountId ?? FirstPaymentAccountId;
        CostCenterId = costCenterId ?? CostCenterId;
        UserId = userId ?? UserId;
        ChequeTypeId = chequeTypeId ?? ChequeTypeId;
        TextField1 = Limit(textField1, TextField1, 100);
        TextField2 = Limit(textField2, TextField2, 100);
        TextField3 = Limit(textField3, TextField3, 100);
        TextField4 = Limit(textField4, TextField4, 100);
        ReconciliationState = reconciliationState ?? ReconciliationState;
        ItemsExtraAccountId = itemsExtraAccountId ?? ItemsExtraAccountId;
        CostAccountId = costAccountId ?? CostAccountId;
        StockAccountId = stockAccountId ?? StockAccountId;
        VatAccountId = vatAccountId ?? VatAccountId;
        BonusAccountId = bonusAccountId ?? BonusAccountId;
        BonusContraAccountId = bonusContraAccountId ?? BonusContraAccountId;
        IsPrinted = isPrinted ?? IsPrinted;
        IsGeneratedByPocket = isGeneratedByPocket ?? IsGeneratedByPocket;
        TotalSalesTax = totalSalesTax ?? TotalSalesTax;
    }

    private readonly List<BillItem> _items = [];
    private readonly List<BillAdjustment> _adjustments = [];

    public IReadOnlyList<BillItem> Items => _items;
    public IReadOnlyList<BillAdjustment> Adjustments => _adjustments;

    /// <summary>مجموع الحسميات على مستوى الفاتورة، دون حسميات الأقلام.</summary>
    public decimal AdjustmentsDiscount => _adjustments.Sum(a => a.Discount);

    /// <summary>مجموع الإضافات على مستوى الفاتورة، دون إضافات الأقلام.</summary>
    public decimal AdjustmentsExtra => _adjustments.Sum(a => a.Extra);

    /// <summary>
    /// صافي الفاتورة قبل ضريبة المبيعات، وهو ما يسجله قيدها على الزبون.
    /// الضريبة تضاف في نظامي VAT و TTC لأن سعر القلم مخزّن دونها. المصدر: prcBill_genEntry.
    /// </summary>
    public decimal NetTotal => Total - TotalDiscount + TotalExtra + Vat;

    /// <summary>الطباعة لا تغيّر الفاتورة، فتُقبل بعد الترحيل. المصدر: prcSetBillPrinted.</summary>
    public void MarkPrinted() => IsPrinted = true;

    public void ChangeDate(DateTime date)
    {
        EnsureNotPosted();
        Date = date;
    }

    public BillItem AddItem(BillItem item)
    {
        EnsureNotPosted();
        item.AttachTo(Id, _items.Count == 0 ? 0 : _items.Max(i => i.Number) + 1);
        _items.Add(item);
        return item;
    }

    /// <summary>كميات القلم وأسعاره ثابتة بعد إضافته: لتعديله احذفه وأضف قلماً جديداً.</summary>
    public void RemoveItem(Guid itemId)
    {
        EnsureNotPosted();
        _items.RemoveAll(i => i.Id == itemId);
    }

    public BillAdjustment AddAdjustment(BillAdjustment adjustment)
    {
        EnsureNotPosted();
        adjustment.AttachTo(Id, _adjustments.Count == 0 ? 0 : _adjustments.Max(a => a.Number) + 1);
        _adjustments.Add(adjustment);
        return adjustment;
    }

    public void RemoveAdjustment(Guid adjustmentId)
    {
        EnsureNotPosted();
        _adjustments.RemoveAll(a => a.Id == adjustmentId);
    }

    /// <summary>
    /// يصحح سعر عملة الفاتورة: المبالغ بعملتها تبقى، وتتغير بالعملة الأساسية. يلزم بعدها CalculateVat. المصدر: prcModifyCurValDifferences.
    /// </summary>
    public void ChangeRate(decimal rate)
    {
        EnsureNotPosted();
        FirstPayment *= rate / (CurrencyRate == 0 ? 1 : CurrencyRate);
        CurrencyRate = rate;
        foreach (var item in _items)
            item.ChangeRate(rate);
        foreach (var adjustment in _adjustments)
            adjustment.ChangeRate(rate);
    }

    /// <summary>يعيد حساب المجاميع من الأقلام. المصدر: prcCheckDB_bu_Sums.</summary>
    public void RecalculateTotals(Func<Guid, Material> findMaterial)
    {
        EnsureNotPosted();
        SumItems(findMaterial);
    }

    private void SumItems(Func<Guid, Material> findMaterial)
    {
        Total = _items.Sum(i => i.Price * i.QuantityInUnit(findMaterial(i.MaterialId)));
        ItemsDiscount = _items.Sum(i => i.Discount);
        BonusDiscount = _items.Sum(i => i.BonusDiscount);
        ItemsExtra = _items.Sum(i => i.Extra);
        Vat = _items.Sum(i => i.Vat);
        TotalDiscount = ItemsDiscount + BonusDiscount + AdjustmentsDiscount;
        TotalExtra = ItemsExtra + AdjustmentsExtra;
    }

    /// <summary>
    /// يحسب ضريبة كل قلم من نسبته، ثم مجاميع الفاتورة. المصدر: prcBill_rePrice.
    /// أساس الضريبة: قيمة القلم ناقص حسمه وحصته من حسم الفاتورة، زائد الإضافات، حسب خيارات النمط.
    /// </summary>
    public void CalculateVat(BillType type, Func<Guid, Material> findMaterial)
    {
        EnsureNotPosted();
        ApplyVat(type, findMaterial);
    }

    private void ApplyVat(BillType type, Func<Guid, Material> findMaterial)
    {
        SumItems(findMaterial);
        foreach (var item in _items)
        {
            var value = item.Price * item.QuantityInUnit(findMaterial(item.MaterialId));
            var share = Total == 0 ? 0 : value / Total;
            var taxable = value
                - (type.TaxBeforeDiscount ? 0 : item.Discount + AdjustmentsDiscount * share)
                + (type.TaxBeforeExtra ? 0 : item.Extra + AdjustmentsExtra * share);
            item.SetVat(type.VatSystem == VatSystem.None ? 0 : taxable * item.VatRatio / 100);
        }
        Vat = _items.Sum(i => i.Vat);
    }

    /// <summary>إضافة القلم دون حصته من كلف الاعتماد. فرق التقريب في الحصص لا يُعدّ إضافة. المصدر: repDailyTurnOver.</summary>
    public static decimal ExtraWithoutCosts(BillItem item, decimal costs)
    {
        if (costs == 0)
            return item.Extra;
        // الحصة كسر طويل، وإضافة القلم مخزّنة بـ 15 رقماً، فيبقى من طرحهما كسر لا معنى له
        var extra = Math.Round(item.Extra - costs, 6);
        return Math.Abs(extra) < Tolerance.Price ? 0 : extra;
    }

    /// <summary>يستبدل حصص الأقلام من كلف الاعتماد داخل إضافاتها. يلزم بعدها CalculateVat.</summary>
    /// <param name="before">الحصة السابقة لكل قلم.</param>
    /// <param name="after">الحصة الجديدة لكل قلم.</param>
    public void ReplaceCosts(IReadOnlyDictionary<Guid, decimal> before, IReadOnlyDictionary<Guid, decimal> after)
    {
        EnsureNotPosted();
        foreach (var item in _items)
            item.SetExtra(ExtraWithoutCosts(item, before.GetValueOrDefault(item.Id)) + after.GetValueOrDefault(item.Id));
    }

    /// <summary>
    /// يعيد تسعير أقلام فاتورة إخراج بكلفتها، ولو كانت مرحّلة: الكميات لا تتغير، والربح هو ما يزيد على الكلفة. المصدر: repFirstInFirstOut.
    /// </summary>
    /// <param name="unitCosts">كلفة الوحدة الأولى لكل قلم. القلم الذي لا يرد لا يتغير.</param>
    /// <param name="factor">يُضرب بالكلفة، مثل 1.1 لزيادة 10%.</param>
    public void Reprice(BillType type, IReadOnlyDictionary<Guid, decimal> unitCosts, decimal factor, Func<Guid, Material> findMaterial)
    {
        foreach (var item in _items)
            if (unitCosts.TryGetValue(item.Id, out var cost))
            {
                item.SetPrice(cost * factor * item.UnitFactor(findMaterial(item.MaterialId)));
                item.SetProfits(cost * (factor - 1) * item.Quantity);
            }
        ApplyVat(type, findMaterial);
        Profits = _items.Sum(i => i.Profits);
    }

    /// <summary>كيف تتغير الحسميات والإضافات عند إعادة التسعير.</summary>
    /// <param name="KeepsAmounts">تبقى مبالغها، وإلا تتغير بنسبة تغيّر السعر.</param>
    /// <param name="ClearsDiscounts">تُحذف حسميات الأقلام.</param>
    /// <param name="ClearsExtras">تُحذف إضافات الأقلام.</param>
    public readonly record struct RepricingRules(bool KeepsAmounts, bool ClearsDiscounts, bool ClearsExtras);

    /// <summary>
    /// يبدّل أسعار بعض الأقلام، ولو كانت الفاتورة مرحّلة، ثم يحسب الضريبة والمجاميع. يلزم بعده إعادة حساب المخزون والأرباح. المصدر: prcBill_rePrice.
    /// </summary>
    /// <param name="prices">سعر وحدة القلم بالعملة الأساسية دون ضريبة.</param>
    public void ChangePrices(BillType type, IReadOnlyDictionary<Guid, decimal> prices, RepricingRules rules, Func<Guid, Material> findMaterial)
    {
        var (discountBase, extraBase) = (Total - ItemsDiscount, Total + ItemsExtra);
        foreach (var item in _items)
            if (prices.TryGetValue(item.Id, out var price))
                item.ChangePrice(price, rules);
        SumItems(findMaterial);
        if (!rules.KeepsAmounts)
            foreach (var adjustment in _adjustments)
                adjustment.Scale(discountBase == 0 ? 1 : (Total - ItemsDiscount) / discountBase, extraBase == 0 ? 1 : (Total + ItemsExtra) / extraBase);
        ApplyVat(type, findMaterial);
    }

    /// <summary>يكتب أرباح الأقلام بعد إعادة حساب المخزون.</summary>
    public void CorrectProfits(IReadOnlyDictionary<Guid, decimal> profits)
    {
        foreach (var item in _items)
            if (profits.TryGetValue(item.Id, out var profit))
                item.SetProfits(profit);
        Profits = _items.Sum(i => i.Profits);
    }

    // ── نقل الحركات من بطاقة إلى أخرى ────────────────────────────────────────
    // تعمل على فاتورة مرحّلة، ويلزم بعد نقل المادة أو المستودع إعادة حساب المخزون

    /// <summary>المصدر: repTransAcc.</summary>
    /// <param name="customer">الزبون الجديد واسمه، أو null ليبقى زبون الفاتورة.</param>
    public void ReplaceAccount(Guid from, Guid to, (Guid Id, string Name)? customer)
    {
        Guid New(Guid id) => id == from ? to : id;
        (CustomerAccountId, MaterialAccountId, ItemsDiscountAccountId, BonusDiscountAccountId, FirstPaymentAccountId, ItemsExtraAccountId) =
            (New(CustomerAccountId), New(MaterialAccountId), New(ItemsDiscountAccountId), New(BonusDiscountAccountId), New(FirstPaymentAccountId), New(ItemsExtraAccountId));
        (CostAccountId, StockAccountId, VatAccountId, BonusAccountId, BonusContraAccountId) =
            (New(CostAccountId), New(StockAccountId), New(VatAccountId), New(BonusAccountId), New(BonusContraAccountId));
        if (customer is { } c)
            (CustomerId, CustomerName) = (c.Id, Limit(c.Name, CustomerName, 250));
        foreach (var adjustment in _adjustments)
            adjustment.ReplaceAccount(from, to);
    }

    /// <summary>كميات الأقلام وقيمها لا تتغير: سعر الوحدة الأولى يبقى، ويتغير سعر الوحدة الثانية والثالثة بمعاملها الجديد. المصدر: repTrnMatMove.</summary>
    public void ReplaceMaterial(Material from, Material to)
    {
        foreach (var item in _items.Where(i => i.MaterialId == from.Id))
        {
            Ensure(to.HasUnit(item.Unit) && to.HasVariableFactor(item.Unit) == from.HasVariableFactor(item.Unit), "MovementUnit", Messages.MovementUnitMissing, to);
            item.MoveTo(from, to);
        }
    }

    /// <returns>الأقلام التي تغيّر مستودعها. المصدر: repTrnStoreMove.</returns>
    public IReadOnlySet<Guid> ReplaceStore(Guid from, Guid to)
    {
        var moved = _items.Where(i => StoreOf(i) == from).ToList();
        moved.ForEach(i => i.MoveTo(to, null));
        if (StoreId == from)
            StoreId = to;
        return moved.Select(i => i.Id).ToHashSet();
    }

    /// <summary>
    /// يكتب تاريخ الصلاحية الناقص في قلم، ولو كانت الفاتورة مرحّلة، ويقسمه إذا أُخذ من أكثر من تاريخ. مجاميع الفاتورة لا تتغير.
    /// المصدر: prcCheckExpireDate.
    /// </summary>
    /// <param name="parts">ما أُخذ من كل تاريخ، مع الهدايا. ما يبقى من الكمية يبقى بلا تاريخ.</param>
    public void AssignExpireDates(Guid itemId, IReadOnlyList<(DateTime ExpireDate, decimal Quantity)> parts)
    {
        var item = _items.Single(i => i.Id == itemId);
        foreach (var (expireDate, quantity) in parts)
        {
            if (quantity >= item.Quantity + item.BonusQuantity - Tolerance.Quantity)
            {
                item.SetExpireDate(expireDate);
                return;
            }
            var part = item.SplitOff(quantity);
            part.SetExpireDate(expireDate);
            part.AttachTo(Id, _items.Max(i => i.Number) + 1);
            _items.Add(part);
        }
    }

    /// <summary>إعادة الترقيم تشمل الفواتير المرحّلة.</summary>
    public void ChangeNumber(int number) => Number = number;

    /// <summary>السرية تتغير ولو كانت الفاتورة مرحّلة. المصدر: prcBillsSetSecurity.</summary>
    public void ChangeSecurity(int security) => Security = security;

    /// <summary>يعدّل البيان وملاحظات الأقلام، ولو كانت الفاتورة مرحّلة. القيد لا يتغير. المصدر: prcupdatebuNote و prcupdatebiNote.</summary>
    /// <param name="notes">null يُبقي البيان كما هو.</param>
    /// <param name="itemNotes">الملاحظة لكل رقم قلم.</param>
    public void ChangeNotes(string? notes, IReadOnlyDictionary<int, string> itemNotes)
    {
        Notes = Limit(notes, Notes, 1000);
        foreach (var (number, text) in itemNotes)
        {
            var item = _items.Find(i => i.Number == number);
            Ensure(item is not null, "BillItem", Messages.BillItemNotFound, number, Number);
            item!.SetNotes(text);
        }
    }

    /// <summary>يوجّه الأقلام إلى بنود العروض الجديدة بعد نقل العروض القديمة، ولو كانت الفاتورة مرحّلة. المصدر: prcSO_UpgradeFromOldSystem.</summary>
    /// <param name="findLine">البند الجديد للقلم، أو null ليبقى كما هو.</param>
    public void RelinkOffers(Func<BillItem, Guid?> findLine)
    {
        foreach (var item in _items)
            if (findLine(item) is { } lineId)
                item.SetOfferLine(lineId);
    }

    // ── فاتورة من فواتير أخرى ────────────────────────────────────────────────

    /// <summary>قلم في الفاتورة الجديدة، والقلم الذي أُخذ منه.</summary>
    public readonly record struct TakenItem(BillItem Source, BillItem New);

    /// <summary>فاتورة جديدة بنمط آخر، بحقول الفاتورة الأصل وأقلامها، دون رقم. المصدر: prcCopyBills.</summary>
    /// <param name="parts">الأقلام المطلوبة، وكمية كل منها وهداياه بالوحدة الأولى. القيمة null للقلم كله.</param>
    /// <param name="withAdjustments">نقل حسميات الفاتورة وإضافاتها.</param>
    public static Bill CopyOf(
        Bill source, BillType type, DateTime date, IReadOnlyDictionary<Guid, (decimal Quantity, decimal Bonus)?> parts, bool withAdjustments,
        Func<Guid, Material> findMaterial, out IReadOnlyList<TakenItem> taken, CollectionTarget? target = null) =>
        Collect([source], type, date, parts, withAdjustments, findMaterial, merge: false, target ?? new CollectionTarget(), out taken);

    /// <summary>
    /// فاتورة من جزء من طلبية، أو طلبية مقسّمة منها: بعروض أقلامها، وبحصة المأخوذ من حسمياتها وإضافاتها.
    /// فمجموع الفواتير المولّدة من الطلبية يساوي صافيها.
    /// </summary>
    public static Bill FromOrder(
        Bill order, BillType type, DateTime date, IReadOnlyDictionary<Guid, (decimal Quantity, decimal Bonus)?> parts,
        Func<Guid, Material> findMaterial, CollectionTarget target, out IReadOnlyList<TakenItem> taken)
    {
        var bill = CopyOf(order, type, date, parts, withAdjustments: false, findMaterial, out taken, target);
        foreach (var (source, item) in taken)
            item.KeepOfferOf(source);

        var total = order.Items.Sum(i => ValueOf(i, i.Quantity));
        var share = total == 0 ? (parts.Count == order.Items.Count ? 1 : 0)
            : order.Items.Where(i => parts.ContainsKey(i.Id)).Sum(i => ValueOf(i, parts[i.Id]?.Quantity ?? i.Quantity)) / total;
        if (share != 0)
            foreach (var adjustment in order.Adjustments.OrderBy(a => a.Number))
                bill.AddAdjustment(adjustment.Copy(share));
        bill.CalculateVat(type, findMaterial);
        bill.FirstPayment = 0;
        return bill;

        decimal ValueOf(BillItem item, decimal quantity) => quantity * item.UnitPrice(findMaterial(item.MaterialId));
    }

    /// <summary>ما يحل في الفاتورة المجمّعة محل قيم الفواتير الأصل. المصدر: prcCollectCashBills.</summary>
    public sealed record CollectionTarget(
        Guid? CustomerId = null, string? CustomerName = null, Guid? AccountId = null, Guid? StoreId = null, Guid? CostCenterId = null);

    /// <summary>
    /// فاتورة واحدة من عدة فواتير لها CollectionKeyFor نفسه. الأقلام المتطابقة تُجمع في قلم واحد، وكذلك الدفعات الأولى.
    /// المصدر: prcCollectBillsinOneBill، الذي يأخذ أول دفعة وحدها فتضيع البقية.
    /// </summary>
    public static Bill CollectOf(
        IReadOnlyList<Bill> sources, BillType type, DateTime date, IReadOnlyDictionary<Guid, (decimal Quantity, decimal Bonus)?> parts,
        Func<Guid, Material> findMaterial, CollectionTarget target, out IReadOnlyList<TakenItem> taken) =>
        Collect(sources, type, date, parts, withAdjustments: true, findMaterial, merge: true, target, out taken);

    /// <summary>الفواتير التي تتساوى فيها هذه القيم وحدها تُجمع معاً.</summary>
    public object CollectionKeyFor(CollectionTarget target) => (target.CustomerId ?? CustomerId, target.AccountId ?? CustomerAccountId, CurrencyId,
        CurrencyRate, target.StoreId ?? StoreId, BranchId, target.CostCenterId ?? CostCenterId,
        (PaymentMethod, ChequeTypeId, FirstPaymentAccountId), IsPosted);

    private static Bill Collect(
        IReadOnlyList<Bill> sources, BillType type, DateTime date, IReadOnlyDictionary<Guid, (decimal Quantity, decimal Bonus)?> parts,
        bool withAdjustments, Func<Guid, Material> findMaterial, bool merge, CollectionTarget target, out IReadOnlyList<TakenItem> taken)
    {
        var first = sources[0];
        var bill = new Bill(type.Id, date)
        {
            CustomerName = target.CustomerName ?? first.CustomerName, CustomerId = target.CustomerId ?? first.CustomerId,
            CustomerAccountId = target.AccountId ?? first.CustomerAccountId, CurrencyId = first.CurrencyId, CurrencyRate = first.CurrencyRate,
            StoreId = target.StoreId ?? first.StoreId, BranchId = first.BranchId, CostCenterId = target.CostCenterId ?? first.CostCenterId, PaymentMethod = first.PaymentMethod, ChequeTypeId = first.ChequeTypeId,
            FirstPaymentAccountId = first.FirstPaymentAccountId, FirstPayment = sources.Sum(b => b.FirstPayment), Notes = first.Notes
        };
        if (sources.Count == 1)
            (bill.VendorNumber, bill.SalesmanNumber, bill.TextField1, bill.TextField2, bill.TextField3, bill.TextField4) =
                (first.VendorNumber, first.SalesmanNumber, first.TextField1, first.TextField2, first.TextField3, first.TextField4);

        var items = new List<TakenItem>();
        var merged = new Dictionary<object, BillItem>();
        foreach (var source in sources)
        {
            var wanted = source.Items.Where(i => parts.ContainsKey(i.Id)).OrderBy(i => i.Number).ToList();
            foreach (var item in wanted)
            {
                var copy = item.CopyFor(type.VatSystem, findMaterial(item.MaterialId), parts[item.Id]);
                copy.MoveTo(target.StoreId, target.CostCenterId);
                if (merge && merged.TryGetValue(copy.MergeKey, out var same))
                    same.Merge(copy);
                else
                    merged[copy.MergeKey] = same = bill.AddItem(copy);
                items.Add(new TakenItem(item, same));
            }
            // حسم الفاتورة على كل أقلامها، فلا يُنقل مع بعضها
            if (!withAdjustments || wanted.Count < source.Items.Count)
                continue;
            foreach (var adjustment in source.Adjustments.OrderBy(a => a.Number))
                if (!merge || bill._adjustments.Find(a => a.MergeKey.Equals(adjustment.MergeKey)) is not { } sameAdjustment)
                    bill.AddAdjustment(adjustment.Copy());
                else
                    sameAdjustment.Merge(adjustment);
        }
        Ensure(items.Count > 0, "NoItems", Messages.BillHasNoItems);
        type.EnsureAccepts(bill);
        bill.CalculateVat(type, findMaterial);
        taken = items;
        return bill;
    }

    public void EnsureCanDelete(bool isLetterOfCreditBill, bool isGeneratedFromAssembly)
    {
        Ensure(!IsPosted, "MamE0002", Messages.BillDeletePosted, Number);
        Ensure(!isLetterOfCreditBill, "MamE0006", Messages.BillLinkedToLetterOfCredit, Number);
        Ensure(!isGeneratedFromAssembly, "MamE1111", Messages.BillGeneratedFromAssembly, Number);
    }

    /// <summary>المستودع الفعلي للقلم: مستودعه إن وجد، وإلا مستودع الفاتورة.</summary>
    public Guid StoreOf(BillItem item) => item.StoreId == Guid.Empty ? StoreId : item.StoreId;

    /// <summary>مركز الكلفة الفعلي للقلم: مركزه إن وجد، وإلا مركز الفاتورة.</summary>
    public Guid CostCenterOf(BillItem item) => item.CostCenterId == Guid.Empty ? CostCenterId : item.CostCenterId;

    internal void MarkPosted(bool posted, decimal profits)
    {
        IsPosted = posted;
        Profits = profits;
    }

    private void EnsureNotPosted() =>
        Ensure(!IsPosted, "MamE0012", Messages.BillModifyPosted, Number);
}
