using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Domain.Billing.Bills;

/// <summary>قلم في الفاتورة. الجدول: bi000</summary>
public class BillItem : Entity
{
    public int Number { get; private set; }
    public decimal Quantity { get; private set; }  // Qty
    public decimal OrderIndex { get; private set; }  // Order
    public decimal OrderQuantity { get; private set; }  // OrderQnt
    public MaterialUnit Unit { get; private set; } = MaterialUnit.First;  // Unity
    public decimal Price { get; private set; }
    public decimal BonusQuantity { get; private set; }  // BonusQnt
    public decimal Discount { get; private set; }
    public decimal BonusDiscount { get; private set; }  // BonusDisc
    public decimal Extra { get; private set; }
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public string Notes { get; private set; } = string.Empty;
    public decimal Profits { get; private set; }
    public decimal Number1 { get; private set; }  // Num1
    public decimal Number2 { get; private set; }  // Num2
    public decimal Quantity2 { get; private set; }  // Qty2
    public decimal Quantity3 { get; private set; }  // Qty3
    public string ClassName { get; private set; } = string.Empty;  // ClassPtr
    public DateTime ExpireDate { get; private set; } = NoDate;
    public DateTime ProductionDate { get; private set; } = NoDate;
    public decimal Length { get; private set; }
    public decimal Width { get; private set; }
    public decimal Height { get; private set; }
    public decimal Vat { get; private set; }  // VAT
    public decimal VatRatio { get; private set; }  // VATRatio
    public Guid BillId { get; private set; }  // ParentGUID
    public Guid MaterialId { get; private set; }  // MatGUID
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public Guid StoreId { get; private set; }  // StoreGUID
    public Guid CostCenterId { get; private set; }  // CostGUID
    /// <summary>1 لقلم من مواد العرض، و2 لقلم من هداياه.</summary>
    public int SpecialOfferType { get; private set; }  // SOType

    /// <summary>بند العرض، لا العرض نفسه: مادة منه أو هدية أو ميزانية فترة.</summary>
    public Guid SpecialOfferId { get; private set; }  // SOGuid
    public decimal Count { get; private set; }
    public int SpecialOfferGroup { get; private set; }  // SOGroup
    public decimal TotalDiscountPercent { get; private set; }
    public decimal TotalExtraPercent { get; private set; }

    private BillItem() { }

    public BillItem(
        Guid materialId, decimal? quantity = null, decimal? orderIndex = null, decimal? orderQuantity = null,
        MaterialUnit? unit = null, decimal? price = null, decimal? bonusQuantity = null, decimal? discount = null,
        decimal? bonusDiscount = null, decimal? extra = null, decimal? currencyRate = null, string? notes = null,
        decimal? number1 = null, decimal? number2 = null, decimal? quantity2 = null, decimal? quantity3 = null,
        string? className = null, DateTime? expireDate = null, DateTime? productionDate = null,
        decimal? length = null, decimal? width = null, decimal? height = null, decimal? vat = null,
        decimal? vatRatio = null, Guid? currencyId = null, Guid? storeId = null, Guid? costCenterId = null,
        int? specialOfferType = null, Guid? specialOfferId = null, decimal? count = null,
        int? specialOfferGroup = null, decimal? totalDiscountPercent = null, decimal? totalExtraPercent = null)
    {
        MaterialId = NotEmpty(materialId);
        Quantity = quantity ?? Quantity;
        OrderIndex = orderIndex ?? OrderIndex;
        OrderQuantity = orderQuantity ?? OrderQuantity;
        Unit = unit ?? Unit;
        Price = price ?? Price;
        BonusQuantity = bonusQuantity ?? BonusQuantity;
        Discount = discount ?? Discount;
        BonusDiscount = bonusDiscount ?? BonusDiscount;
        Extra = extra ?? Extra;
        CurrencyRate = currencyRate ?? CurrencyRate;
        Notes = Limit(notes, Notes, 1000);
        Number1 = number1 ?? Number1;
        Number2 = number2 ?? Number2;
        Quantity2 = quantity2 ?? Quantity2;
        Quantity3 = quantity3 ?? Quantity3;
        ClassName = Limit(className, ClassName, 250);
        ExpireDate = expireDate ?? ExpireDate;
        ProductionDate = productionDate ?? ProductionDate;
        Length = length ?? Length;
        Width = width ?? Width;
        Height = height ?? Height;
        Vat = vat ?? Vat;
        VatRatio = vatRatio ?? VatRatio;
        CurrencyId = currencyId ?? CurrencyId;
        StoreId = storeId ?? StoreId;
        CostCenterId = costCenterId ?? CostCenterId;
        SpecialOfferType = specialOfferType ?? SpecialOfferType;
        SpecialOfferId = specialOfferId ?? SpecialOfferId;
        Count = count ?? Count;
        SpecialOfferGroup = specialOfferGroup ?? SpecialOfferGroup;
        TotalDiscountPercent = totalDiscountPercent ?? TotalDiscountPercent;
        TotalExtraPercent = totalExtraPercent ?? TotalExtraPercent;
    }

    /// <summary>قلم للقراءة وحدها، فيه ما طلبه التقرير من أعمدة. لا يُحفظ.</summary>
    public static BillItem ForReading(Guid id, Guid billId, int number, decimal profits, BillItem values)
    {
        values.UseId(id);
        values.AttachTo(billId, number);
        values.SetProfits(profits);
        return values;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        BillId = parentId;
        Number = number;
    }

    /// <summary>معامل وحدة القلم. إذا كان متغيراً يحسب من الكميتين المدخلتين.</summary>
    public decimal UnitFactor(Material material) => Unit switch
    {
        MaterialUnit.Second when material.HasVariableFactor(Unit) => Quantity / (Quantity2 == 0 ? 1 : Quantity2),
        MaterialUnit.Third when material.HasVariableFactor(Unit) => Quantity / (Quantity3 == 0 ? 1 : Quantity3),
        _ => material.UnitFactor(Unit)
    };

    /// <summary>الكمية بوحدة القلم. الخاصية Quantity مخزّنة دائماً بالوحدة الأولى.</summary>
    public decimal QuantityInUnit(Material material) => Quantity / FactorOrCard(material);

    /// <summary>كمية الهدايا بوحدة القلم.</summary>
    public decimal BonusInUnit(Material material) => BonusQuantity / FactorOrCard(material);

    /// <summary>قلم الهدايا وحدها لا كمية فيه يُحسب منها المعامل المتغير، فيؤخذ معامل البطاقة.</summary>
    private decimal FactorOrCard(Material material)
    {
        var factor = UnitFactor(material);
        return factor == 0 ? material.UnitFactor(Unit) : factor;
    }

    /// <summary>سعر الوحدة الأولى.</summary>
    public decimal UnitPrice(Material material)
    {
        var factor = UnitFactor(material);
        return factor == 0 ? 0 : Price / factor;
    }

    /// <summary>حسم الوحدة الأولى: حسم القلم، وحصته من حسميات الفاتورة، وحسم الهدايا.</summary>
    public decimal UnitDiscount(Bill bill, Material material) => UnitDiscount(bill.Total, bill.AdjustmentsDiscount, material);

    /// <param name="adjustments">حسميات الفاتورة نفسها، دون حسميات الأقلام.</param>
    public decimal UnitDiscount(decimal billTotal, decimal adjustments, Material material)
    {
        var fromItem = PerUnit(Discount);
        var fromBill = billTotal == 0
            ? BonusDiscount
            : adjustments * UnitPrice(material) / billTotal;
        return fromItem + fromBill + PerUnit(BonusDiscount);
    }

    /// <summary>إضافة الوحدة الأولى: إضافة القلم وحصته من إضافات الفاتورة.</summary>
    public decimal UnitExtra(Bill bill, Material material) => UnitExtra(bill.Total, bill.AdjustmentsExtra, material);

    /// <param name="adjustments">إضافات الفاتورة نفسها، دون إضافات الأقلام.</param>
    public decimal UnitExtra(decimal billTotal, decimal adjustments, Material material) =>
        PerUnit(Extra) + (billTotal == 0 ? 0 : adjustments * UnitPrice(material) / billTotal);

    private decimal PerUnit(decimal value) => Quantity == 0 ? 0 : value / Quantity;

    internal void SetProfits(decimal profits) => Profits = profits;

    internal void SetOfferLine(Guid lineId) => SpecialOfferId = lineId;

    internal void KeepOfferOf(BillItem source) =>
        (SpecialOfferType, SpecialOfferId, SpecialOfferGroup) = (source.SpecialOfferType, source.SpecialOfferId, source.SpecialOfferGroup);

    internal void SetVat(decimal vat) => Vat = vat;

    internal void MoveTo(Guid? storeId, Guid? costCenterId)
    {
        StoreId = storeId ?? StoreId;
        CostCenterId = costCenterId ?? CostCenterId;
    }

    internal void SetExtra(decimal extra) => Extra = extra;

    internal void SetPrice(decimal price) => Price = price;

    internal void ChangePrice(decimal price, Bill.RepricingRules rules)
    {
        var factor = rules.KeepsAmounts || Price == 0 ? 1 : price / Price;
        (Price, Discount, Extra) = (price, rules.ClearsDiscounts ? 0 : Discount * factor, rules.ClearsExtras ? 0 : Extra * factor);
    }

    internal void MoveTo(Material from, Material to)
    {
        if (!from.HasVariableFactor(Unit))
            Price *= to.UnitFactor(Unit) / from.UnitFactor(Unit);
        MaterialId = to.Id;
    }

    internal void ChangeRate(decimal rate)
    {
        var factor = rate / (CurrencyRate == 0 ? 1 : CurrencyRate);
        (Price, Discount, BonusDiscount, Extra, CurrencyRate) = (Price * factor, Discount * factor, BonusDiscount * factor, Extra * factor, rate);
    }

    internal void SetExpireDate(DateTime expireDate) => ExpireDate = expireDate;

    /// <summary>قلم جديد بجزء من الكمية، وبحصته من الحسم والإضافة والضريبة. لا يحمل العرض الخاص ولا الربح.</summary>
    private BillItem Take(decimal quantity, decimal bonus, decimal share) =>
        new(MaterialId, quantity: quantity, orderIndex: OrderIndex, unit: Unit, price: Price, bonusQuantity: bonus,
            discount: Discount * share, bonusDiscount: BonusDiscount * share, extra: Extra * share, currencyRate: CurrencyRate, notes: Notes,
            number1: Number1, number2: Number2, quantity2: Quantity2 * share, quantity3: Quantity3 * share, className: ClassName,
            expireDate: ExpireDate, productionDate: ProductionDate, length: Length, width: Width, height: Height, vat: Vat * share,
            vatRatio: VatRatio, currencyId: CurrencyId, storeId: StoreId, costCenterId: CostCenterId, count: Count,
            totalDiscountPercent: TotalDiscountPercent * share, totalExtraPercent: TotalExtraPercent * share);

    /// <summary>نسخة لفاتورة أخرى. إذا كان نمطها بلا ضريبة تدخل ضريبة القلم في سعره، فيبقى صافيه نفسه. المصدر: prcCopyBills.</summary>
    /// <param name="part">الكمية المطلوبة والهدايا بالوحدة الأولى، أو null للقلم كله.</param>
    internal BillItem CopyFor(VatSystem vatSystem, Material material, (decimal Quantity, decimal Bonus)? part = null)
    {
        var (quantity, bonus) = part ?? (Quantity, BonusQuantity);
        var copy = Take(quantity, bonus, Quantity == 0 ? 1 : quantity / Quantity);
        if (vatSystem == VatSystem.None && Vat != 0 && Quantity != 0)
        {
            copy.Price += Vat / QuantityInUnit(material);
            copy.VatRatio = copy.Vat = 0;
        }
        return copy;
    }

    /// <summary>الأقلام التي تتساوى فيها هذه القيم تصير قلماً واحداً في الفاتورة المجمّعة. المصدر: prcCollectBillsinOneBill.</summary>
    internal object MergeKey => (MaterialId, Unit, Price, VatRatio, ClassName, ExpireDate, ProductionDate, (Length, Width, Height, Count),
        Notes, CurrencyId, CurrencyRate, StoreId, CostCenterId);

    internal void Merge(BillItem other)
    {
        Quantity += other.Quantity;
        BonusQuantity += other.BonusQuantity;
        Discount += other.Discount;
        BonusDiscount += other.BonusDiscount;
        Extra += other.Extra;
        Quantity2 += other.Quantity2;
        Quantity3 += other.Quantity3;
        Vat += other.Vat;
    }

    internal void SetNotes(string notes) => Notes = Limit(notes, Notes, 1000);

    /// <summary>يفصل جزءاً من الكمية في قلم جديد بالسعر نفسه، ويقسم الحسم والإضافة والضريبة والربح بنسبة الكمية. تؤخذ الكمية قبل الهدايا.</summary>
    internal BillItem SplitOff(decimal moved)
    {
        var quantity = Math.Min(moved, Quantity);
        var bonus = moved - quantity;
        var share = Quantity == 0 ? bonus / BonusQuantity : quantity / Quantity;
        var part = Take(quantity, bonus, share);
        (part.SpecialOfferType, part.SpecialOfferId, part.SpecialOfferGroup) = (SpecialOfferType, SpecialOfferId, SpecialOfferGroup);
        part.SetProfits(Profits * share);

        Quantity -= part.Quantity;
        BonusQuantity -= part.BonusQuantity;
        Discount -= part.Discount;
        BonusDiscount -= part.BonusDiscount;
        Extra -= part.Extra;
        Quantity2 -= part.Quantity2;
        Quantity3 -= part.Quantity3;
        Vat -= part.Vat;
        Profits -= part.Profits;
        TotalDiscountPercent -= part.TotalDiscountPercent;
        TotalExtraPercent -= part.TotalExtraPercent;
        return part;
    }
}
