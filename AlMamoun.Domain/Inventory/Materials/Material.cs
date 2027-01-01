using System.Globalization;
using AlMamoun.Domain.Inventory.Costing;

namespace AlMamoun.Domain.Inventory.Materials;

/// <summary>مادة. الجدول: mt000</summary>
public class Material : CardEntity, IGuardedCard
{
    Guid IGuardedCard.ParentCardId => GroupId;

    public string Barcode { get; private set; } = string.Empty;  // BarCode
    public string CodedCode { get; private set; } = string.Empty;
    public string Unit1 { get; private set; } = string.Empty;  // Unity
    public string Specification { get; private set; } = string.Empty;  // Spec
    public decimal Quantity { get; private set; }  // Qty
    public decimal HighLimit { get; private set; }  // High
    public decimal LowLimit { get; private set; }  // Low
    public decimal Whole { get; private set; }
    public decimal Half { get; private set; }
    public decimal Retail { get; private set; }
    public decimal EndUser { get; private set; }
    public decimal Export { get; private set; }
    public decimal Vendor { get; private set; }
    public decimal MaxPrice { get; private set; }
    public decimal AveragePrice { get; private set; }  // AvgPrice
    public decimal LastPrice { get; private set; }
    public MaterialPriceBasis PriceBasis { get; private set; }  // PriceType
    public int SellType { get; private set; }
    public decimal BonusOne { get; private set; }
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public int UsageCount { get; private set; }  // UseFlag (float)
    public string Origin { get; private set; } = string.Empty;
    public string Company { get; private set; } = string.Empty;
    public MaterialType Type { get; private set; }
    public DateTime LastPriceDate { get; private set; } = NoDate;
    public decimal Bonus { get; private set; }
    public string Unit2 { get; private set; } = string.Empty;
    public decimal Unit2Factor { get; private set; }  // Unit2Fact
    public string Unit3 { get; private set; } = string.Empty;
    public decimal Unit3Factor { get; private set; }  // Unit3Fact
    public int Flag { get; private set; }  // Flag (float)
    public string Position { get; private set; } = string.Empty;  // Pos
    public string Dimensions { get; private set; } = string.Empty;  // Dim
    public bool HasExpireDate { get; private set; }  // ExpireFlag
    public bool HasProductionDate { get; private set; }  // ProductionFlag
    public bool IsUnit2FactorVariable { get; private set; }  // Unit2FactFlag
    public bool IsUnit3FactorVariable { get; private set; }  // Unit3FactFlag
    public string Barcode2 { get; private set; } = string.Empty;  // BarCode2
    public string Barcode3 { get; private set; } = string.Empty;  // BarCode3
    public bool HasSerialNumbers { get; private set; }  // SNFlag
    public bool ForceSerialOnInput { get; private set; }  // ForceInSN
    public bool ForceSerialOnOutput { get; private set; }  // ForceOutSN
    public decimal Vat { get; private set; }  // VAT
    public string Color { get; private set; } = string.Empty;
    public string Provenance { get; private set; } = string.Empty;
    public string Quality { get; private set; } = string.Empty;
    public string Model { get; private set; } = string.Empty;
    public decimal Whole2 { get; private set; }
    public decimal Half2 { get; private set; }
    public decimal Retail2 { get; private set; }
    public decimal EndUser2 { get; private set; }
    public decimal Export2 { get; private set; }
    public decimal Vendor2 { get; private set; }
    public decimal MaxPrice2 { get; private set; }
    public decimal LastPrice2 { get; private set; }
    public decimal Whole3 { get; private set; }
    public decimal Half3 { get; private set; }
    public decimal Retail3 { get; private set; }
    public decimal EndUser3 { get; private set; }
    public decimal Export3 { get; private set; }
    public decimal Vendor3 { get; private set; }
    public decimal MaxPrice3 { get; private set; }
    public decimal LastPrice3 { get; private set; }
    public Guid GroupId { get; private set; }  // GroupGUID
    public Guid PictureId { get; private set; }  // PictureGUID
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public MaterialUnit DefaultUnit { get; private set; } = MaterialUnit.First;  // DefUnit
    public bool Hide { get; private set; }  // bHide
    public long BranchMask { get; private set; }  // branchMask
    public Guid OldId { get; private set; }  // OldGUID
    public Guid NewId { get; private set; }  // NewGUID
    public bool Assemble { get; private set; }
    public decimal OrderLimit { get; private set; }
    public bool CalculatePriceFromComponents { get; private set; }  // CalPriceFromDetail
    public bool ForceExpireOnInput { get; private set; }  // ForceInExpire
    public bool ForceExpireOnOutput { get; private set; }  // ForceOutExpire
    public DateTime CreateDate { get; private set; } = NoDate;
    public bool IsIntegerQuantity { get; private set; }
    /// <summary>آخر سعر جاء من فاتورة، فلا يُعدّل يدوياً.</summary>
    public bool DisableLastPrice { get; private set; }
    public decimal LastPriceCurrencyRate { get; private set; }  // LastPriceCurVal

    private Material() { }

    public Material(string code, string name)
    {
        SetCard(code, name);
    }

    public void SetBranches(long mask) => BranchMask = mask;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        string? codedCode = null, string? specification = null, string? origin = null, string? company = null,
        MaterialType? type = null, int? flag = null, string? position = null, string? dimensions = null,
        decimal? vat = null, string? color = null, string? provenance = null, string? quality = null,
        string? model = null, Guid? groupId = null, Guid? pictureId = null, bool? hide = null,
        long? branchMask = null, Guid? oldId = null, Guid? newId = null, bool? assemble = null,
        DateTime? createDate = null, bool? isIntegerQuantity = null)
    {
        SetCard(code, name, latinName, number, security);
        CodedCode = Limit(codedCode, CodedCode, 250);
        Specification = Limit(specification, Specification, 1000);
        Origin = Limit(origin, Origin, 250);
        Company = Limit(company, Company, 250);
        Type = type ?? Type;
        Flag = flag ?? Flag;
        Position = Limit(position, Position, 250);
        Dimensions = Limit(dimensions, Dimensions, 250);
        Vat = vat ?? Vat;
        Color = Limit(color, Color, 250);
        Provenance = Limit(provenance, Provenance, 250);
        Quality = Limit(quality, Quality, 250);
        Model = Limit(model, Model, 250);
        GroupId = groupId ?? GroupId;
        PictureId = pictureId ?? PictureId;
        Hide = hide ?? Hide;
        BranchMask = branchMask ?? BranchMask;
        OldId = oldId ?? OldId;
        NewId = newId ?? NewId;
        Assemble = assemble ?? Assemble;
        CreateDate = createDate ?? CreateDate;
        IsIntegerQuantity = isIntegerQuantity ?? IsIntegerQuantity;
    }

    /// <summary>الوحدات والباركود. يعدّل القيم الممررة فقط.</summary>
    public void SetUnits(
        string? barcode = null, string? unit1 = null, string? unit2 = null, decimal? unit2Factor = null,
        string? unit3 = null, decimal? unit3Factor = null, bool? isUnit2FactorVariable = null,
        bool? isUnit3FactorVariable = null, string? barcode2 = null, string? barcode3 = null, MaterialUnit? defaultUnit = null)
    {
        Barcode = Limit(barcode, Barcode, 100);
        Unit1 = Limit(unit1, Unit1, 100);
        Unit2 = Limit(unit2, Unit2, 100);
        Unit2Factor = unit2Factor ?? Unit2Factor;
        Unit3 = Limit(unit3, Unit3, 100);
        Unit3Factor = unit3Factor ?? Unit3Factor;
        IsUnit2FactorVariable = isUnit2FactorVariable ?? IsUnit2FactorVariable;
        IsUnit3FactorVariable = isUnit3FactorVariable ?? IsUnit3FactorVariable;
        Barcode2 = Limit(barcode2, Barcode2, 100);
        Barcode3 = Limit(barcode3, Barcode3, 100);
        DefaultUnit = defaultUnit ?? DefaultUnit;
        Ensure(Unit2Factor >= 0 && Unit3Factor >= 0, "MaterialUnit", Messages.UnitFactorNegative, this);
        // المصدر: prcUpdateMatAcc. حذف الوحدة الافتراضية يعيد الافتراضية إلى الأولى
        if (defaultUnit is { } unit)
            EnsureHasUnit(unit);
        else if (!HasUnit(DefaultUnit))
            DefaultUnit = MaterialUnit.First;
    }

    /// <summary>الفواتير المسجلة تحسب سعر وحدتها من معامل البطاقة، فتغييره يغيّرها. المصدر: prc_Used_Mat.</summary>
    /// <param name="isUsed">هل الوحدة مستعملة في فاتورة أو عملية تصنيع؟</param>
    public void EnsureCanChangeFactor(MaterialUnit unit, decimal? newFactor, bool isUsed)
    {
        var (current, isVariable) = unit == MaterialUnit.Second
            ? (Unit2Factor, IsUnit2FactorVariable)
            : (Unit3Factor, IsUnit3FactorVariable);
        Ensure(newFactor is null || newFactor == current || isVariable || !isUsed, "MaterialUnit", Messages.UnitFactorLocked, this);
    }

    /// <summary>طريقة التسعير والعملة. يعدّل القيم الممررة فقط.</summary>
    public void SetPricing(
        MaterialPriceBasis? priceBasis = null, int? sellType = null, decimal? bonusOne = null, decimal? bonus = null,
        Guid? currencyId = null, decimal? currencyRate = null, bool? calculatePriceFromComponents = null)
    {
        PriceBasis = priceBasis ?? PriceBasis;
        SellType = sellType ?? SellType;
        BonusOne = bonusOne ?? BonusOne;
        Bonus = bonus ?? Bonus;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        CalculatePriceFromComponents = calculatePriceFromComponents ?? CalculatePriceFromComponents;
    }

    /// <summary>يغيّر سعر بيع واحد لوحدة واحدة. السعر الوسطي لا يُغيَّر من هنا، لأنه ينتج عن الفواتير.</summary>
    public void SetPrice(MaterialPriceType priceType, MaterialUnit unit, decimal value)
    {
        Ensure(value >= 0 || (PriceBasis != MaterialPriceBasis.Fixed && priceType != MaterialPriceType.LastPrice),
            "MaterialPrice", Messages.PriceNegative, this);
        switch (priceType, unit)
        {
            case (MaterialPriceType.Whole, MaterialUnit.First): Whole = value; break;
            case (MaterialPriceType.Whole, MaterialUnit.Second): Whole2 = value; break;
            case (MaterialPriceType.Whole, _): Whole3 = value; break;
            case (MaterialPriceType.Half, MaterialUnit.First): Half = value; break;
            case (MaterialPriceType.Half, MaterialUnit.Second): Half2 = value; break;
            case (MaterialPriceType.Half, _): Half3 = value; break;
            case (MaterialPriceType.Export, MaterialUnit.First): Export = value; break;
            case (MaterialPriceType.Export, MaterialUnit.Second): Export2 = value; break;
            case (MaterialPriceType.Export, _): Export3 = value; break;
            case (MaterialPriceType.Vendor, MaterialUnit.First): Vendor = value; break;
            case (MaterialPriceType.Vendor, MaterialUnit.Second): Vendor2 = value; break;
            case (MaterialPriceType.Vendor, _): Vendor3 = value; break;
            case (MaterialPriceType.Retail, MaterialUnit.First): Retail = value; break;
            case (MaterialPriceType.Retail, MaterialUnit.Second): Retail2 = value; break;
            case (MaterialPriceType.Retail, _): Retail3 = value; break;
            case (MaterialPriceType.EndUser, MaterialUnit.First): EndUser = value; break;
            case (MaterialPriceType.EndUser, MaterialUnit.Second): EndUser2 = value; break;
            case (MaterialPriceType.EndUser, _): EndUser3 = value; break;
            case (MaterialPriceType.LastPrice, _): SetLastPrice(value / UnitFactor(unit)); break;
            default: throw new DomainException("MaterialPrice", Messages.PriceNotEditable, this);
        }
    }

    /// <summary>آخر سعر يُدخل يدوياً ما دامت لا توجد فاتورة تحدده.</summary>
    private void SetLastPrice(decimal unitPrice)
    {
        Ensure(!DisableLastPrice, "MaterialPrice", Messages.LastPriceFromBills, this);
        LastPrice = unitPrice;
        LastPrice2 = unitPrice * Unit2Factor;
        LastPrice3 = unitPrice * Unit3Factor;
        LastPriceDate = DateTime.Today;
        LastPriceCurrencyRate = CurrencyRate;
    }

    /// <summary>
    /// يحسب أسعار الوحدة الثانية أو الثالثة من أسعار الأولى: السعر الحقيقي يُضرب بالمعامل، ونسبة الربح تبقى كما هي.
    /// </summary>
    public decimal PriceFromFirstUnit(MaterialPriceType priceType, MaterialUnit unit) =>
        GetPrice(priceType, MaterialUnit.First)
            * (PriceBasis != MaterialPriceBasis.Fixed ? 1 : unit == MaterialUnit.Second ? Unit2Factor : Unit3Factor);

    /// <summary>الأرقام التسلسلية والصلاحية وحدود الرصيد. يعدّل القيم الممررة فقط.</summary>
    public void SetTracking(
        decimal? highLimit = null, decimal? lowLimit = null, bool? hasExpireDate = null,
        bool? hasProductionDate = null, bool? hasSerialNumbers = null, bool? forceSerialOnInput = null,
        bool? forceSerialOnOutput = null, decimal? orderLimit = null, bool? forceExpireOnInput = null,
        bool? forceExpireOnOutput = null)
    {
        HighLimit = highLimit ?? HighLimit;
        LowLimit = lowLimit ?? LowLimit;
        OrderLimit = orderLimit ?? OrderLimit;
        // المصدر: prcUpdateMatAcc. الصفر يعني أن الحد غير محدد
        if (highLimit is not null || lowLimit is not null || orderLimit is not null)
            Ensure((HighLimit == 0 || HighLimit >= LowLimit)
                    && (OrderLimit == 0 || (OrderLimit >= LowLimit && (HighLimit == 0 || OrderLimit <= HighLimit))),
                "MaterialLimits", Messages.MaterialLimitsOrder, this);

        HasSerialNumbers = hasSerialNumbers ?? HasSerialNumbers;
        ForceSerialOnInput = HasSerialNumbers && (forceSerialOnInput ?? hasSerialNumbers ?? ForceSerialOnInput);
        ForceSerialOnOutput = HasSerialNumbers && (forceSerialOnOutput ?? hasSerialNumbers ?? ForceSerialOnOutput);
        HasExpireDate = hasExpireDate ?? HasExpireDate;
        ForceExpireOnInput = HasExpireDate && (forceExpireOnInput ?? hasExpireDate ?? ForceExpireOnInput);
        ForceExpireOnOutput = HasExpireDate && (forceExpireOnOutput ?? hasExpireDate ?? ForceExpireOnOutput);
        HasProductionDate = hasProductionDate ?? HasProductionDate;
    }

    public bool IsService => Type == MaterialType.Service;

    /// <summary>للوحدة معامل، أو معاملها متغير يُدخل في كل قلم.</summary>
    public bool HasUnit(MaterialUnit unit) => unit switch
    {
        MaterialUnit.First => true,
        MaterialUnit.Second => Unit2Factor != 0 || IsUnit2FactorVariable,
        MaterialUnit.Third => Unit3Factor != 0 || IsUnit3FactorVariable,
        _ => false
    };

    public bool HasVariableFactor(MaterialUnit unit) =>
        (unit == MaterialUnit.Second && IsUnit2FactorVariable) || (unit == MaterialUnit.Third && IsUnit3FactorVariable);

    /// <param name="factor">المعامل المدخل في القلم.</param>
    public void EnsureFactorAllowed(MaterialUnit unit, decimal? factor) =>
        Ensure(factor is null || (factor > 0 && HasVariableFactor(unit)), "MaterialUnit", Messages.UnitFactorNotAllowed, this);

    /// <summary>الوحدة الافتراضية، أو الأولى إذا كانت الافتراضية غير معرّفة.</summary>
    public MaterialUnit MainUnit => HasUnit(DefaultUnit) ? DefaultUnit : MaterialUnit.First;

    public string UnitName(MaterialUnit unit) => unit switch
    {
        MaterialUnit.Second => Unit2,
        MaterialUnit.Third => Unit3,
        _ => Unit1
    };

    /// <summary>الوحدة التي باركودها في البطاقة هو القيمة المطلوبة، أو null.</summary>
    public MaterialUnit? UnitOfBarcode(string barcode)
    {
        return Same(Barcode) ? MaterialUnit.First : Same(Barcode2) ? MaterialUnit.Second : Same(Barcode3) ? MaterialUnit.Third : null;

        bool Same(string own) => own.Length > 0 && string.Equals(own, barcode, StringComparison.OrdinalIgnoreCase);
    }

    public void EnsureHasUnit(MaterialUnit unit) =>
        Ensure(HasUnit(unit), "MaterialUnit", Messages.UnitNotDefined, this, (int)unit);

    /// <summary>كمية القلم أو المكوّن: موجبة، وبلا كسور إذا كانت البطاقة تشترط ذلك.</summary>
    public void EnsureQuantity(decimal quantity)
    {
        Ensure(quantity > 0, "Quantity", Messages.QuantityNotPositive);
        Ensure(!IsIntegerQuantity || decimal.Truncate(quantity) == quantity, "Quantity", Messages.QuantityNotInteger, this);
    }

    /// <summary>كم وحدة أولى في الوحدة المطلوبة. المعامل الصفري يعامل كأنه 1.</summary>
    public decimal UnitFactor(MaterialUnit unit)
    {
        var factor = unit switch
        {
            MaterialUnit.Second => Unit2Factor,
            MaterialUnit.Third => Unit3Factor,
            _ => 1
        };
        return factor == 0 ? 1 : factor;
    }

    /// <summary>الوحدة المطلوبة إذا كانت للمادة، وإلا فالأولى.</summary>
    public MaterialUnit UnitOr(MaterialUnit unit) => HasUnit(unit) ? unit : MaterialUnit.First;

    /// <summary>
    /// يوزّع كمية على وحدات المادة من الأكبر: صناديق كاملة، ثم علب كاملة، ثم الباقي قطعاً. الوحدة ذات المعامل المتغير لا تدخل.
    /// المصدر: repStockCompare، الوحدة 5.
    /// </summary>
    public List<(MaterialUnit Unit, decimal Quantity)> Split(decimal quantity)
    {
        var result = new List<(MaterialUnit, decimal)>();
        MaterialUnit[] larger = [.. new[] { MaterialUnit.Second, MaterialUnit.Third }
            .Where(u => UnitFactor(u) > 1 && !HasVariableFactor(u)).OrderByDescending(UnitFactor)];
        foreach (var unit in larger)
        {
            var whole = decimal.Truncate(quantity / UnitFactor(unit));
            if (whole == 0)
                continue;
            result.Add((unit, whole));
            quantity -= whole * UnitFactor(unit);
        }
        if (Math.Abs(quantity) > Tolerance.Quantity || result.Count == 0)
            result.Add((MaterialUnit.First, quantity));
        return result;
    }

    /// <summary>السعر كما هو مخزّن في البطاقة. إذا كانت المادة تُسعّر بالنسبة فهو نسبة الربح، والسعر الفعلي في SellingPrice.</summary>
    public decimal GetPrice(MaterialPriceType priceType, MaterialUnit unit) => (priceType, unit) switch
    {
        (MaterialPriceType.Cost, _) => AveragePrice * UnitFactor(unit),
        (MaterialPriceType.Whole, MaterialUnit.First) => Whole,
        (MaterialPriceType.Whole, MaterialUnit.Second) => Whole2,
        (MaterialPriceType.Whole, _) => Whole3,
        (MaterialPriceType.Half, MaterialUnit.First) => Half,
        (MaterialPriceType.Half, MaterialUnit.Second) => Half2,
        (MaterialPriceType.Half, _) => Half3,
        (MaterialPriceType.Export, MaterialUnit.First) => Export,
        (MaterialPriceType.Export, MaterialUnit.Second) => Export2,
        (MaterialPriceType.Export, _) => Export3,
        (MaterialPriceType.Vendor, MaterialUnit.First) => Vendor,
        (MaterialPriceType.Vendor, MaterialUnit.Second) => Vendor2,
        (MaterialPriceType.Vendor, _) => Vendor3,
        (MaterialPriceType.Retail, MaterialUnit.First) => Retail,
        (MaterialPriceType.Retail, MaterialUnit.Second) => Retail2,
        (MaterialPriceType.Retail, _) => Retail3,
        (MaterialPriceType.EndUser, MaterialUnit.First) => EndUser,
        (MaterialPriceType.EndUser, MaterialUnit.Second) => EndUser2,
        (MaterialPriceType.EndUser, _) => EndUser3,
        (MaterialPriceType.LastPrice, MaterialUnit.First) => LastPrice,
        (MaterialPriceType.LastPrice, MaterialUnit.Second) => LastPrice2,
        (MaterialPriceType.LastPrice, _) => LastPrice3,
        _ => throw new ArgumentOutOfRangeException(nameof(priceType), priceType, Messages.UnknownPriceType)
    };

    /// <summary>هل القيمة المخزّنة نسبة ربح لا سعر؟</summary>
    public bool IsPercent(MaterialPriceType priceType) =>
        PriceBasis != MaterialPriceBasis.Fixed && priceType is not (MaterialPriceType.Cost or MaterialPriceType.LastPrice);

    /// <summary>
    /// سعر البيع الفعلي. المصدر: vwMtPrices و fnExtended_mt.
    /// الوسطي هناك لا يُضرب بمعامل الوحدة الثانية والثالثة، فيخرج سعر الصندوق مساوياً لسعر القطعة. هنا يُضرب.
    /// </summary>
    public decimal SellingPrice(MaterialPriceType priceType, MaterialUnit unit)
    {
        var value = GetPrice(priceType, unit);
        if (!IsPercent(priceType))
            return value;

        var basis = PriceBasis switch
        {
            MaterialPriceBasis.AveragePrice => GetPrice(MaterialPriceType.Cost, unit),
            MaterialPriceBasis.LastPrice => GetPrice(MaterialPriceType.LastPrice, unit),
            _ => unit switch { MaterialUnit.Second => MaxPrice2, MaterialUnit.Third => MaxPrice3, _ => MaxPrice }
        };
        return basis * (1 + value / 100);
    }

    /// <summary>
    /// وزن الوحدة الأولى عند توزيع مبلغ على المواد: 1 للكمية، أو الرقم المكتوب في حقل نصي من البطاقة، أو صفر إذا لم يكن رقماً.
    /// </summary>
    public decimal ApportionFactor(CostApportionment method)
    {
        var text = method switch
        {
            CostApportionment.Quantity => "1",
            CostApportionment.Dimensions => Dimensions,
            CostApportionment.Origin => Origin,
            CostApportionment.Position => Position,
            CostApportionment.Company => Company,
            CostApportionment.Color => Color,
            CostApportionment.Provenance => Provenance,
            CostApportionment.Quality => Quality,
            CostApportionment.Model => Model,
            _ => ""
        };
        return decimal.TryParse(text, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite | NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out var number) ? number : 0;
    }

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE0060", Messages.MaterialInUse, this);

    /// <summary>
    /// يحدّث الكمية والسعر الوسطي بعد حركة سطر فاتورة. المصدر: prcBill_post.
    /// الهدايا تزيد الكمية ولا تزيد القيمة، فينخفض الوسطي.
    /// </summary>
    /// <param name="direction">+1 لدخول المادة و-1 لخروجها.</param>
    /// <param name="unitCost">كلفة الوحدة بعد الحسم والإضافة المؤثرين على الكلفة.</param>
    internal void ApplyMovement(int direction, decimal quantity, decimal bonus, decimal unitCost, bool affectsCost)
    {
        if (affectsCost)
            AveragePrice = AverageCost.After(Quantity, AveragePrice, direction, quantity, bonus, unitCost);
        Quantity += direction * (quantity + bonus);
    }

    /// <summary>يفحص الكمية بعد نقصانها. المصدر: trg_ms000_CheckBalance و trg_mt000_CheckBalance.</summary>
    /// <param name="quantity">الكمية في المستودع، أو في كل المستودعات.</param>
    /// <param name="preventNegative">الكمية السالبة تمنع العملية بدل التنبيه.</param>
    internal IEnumerable<DomainWarning> CheckStock(decimal quantity, bool preventNegative)
    {
        if (IsService)
            yield break;

        if (quantity < -Tolerance.Quantity)
        {
            Ensure(!preventNegative, "MamW0062", Messages.StockNegative, this, quantity);
            yield return new("MamW0062", Id, Messages.StockNegative, this, quantity);
        }
        if (quantity < LowLimit)
            yield return new("MamW0063", Id, Messages.StockBelowLowLimit, this, LowLimit);
        if (quantity < OrderLimit)
            yield return new("MamW0064", Id, Messages.StockBelowOrderLimit, this, OrderLimit);
    }

    /// <summary>
    /// يسجّل آخر سعر وأعلى سعر للوحدة الأولى. عند فك الترحيل يجب إعادة حساب آخر سعر من الفواتير المرحّلة.
    /// </summary>
    /// <param name="currencyRate">سعر عملة المادة بتاريخ الفاتورة.</param>
    internal void RecordLastPrice(decimal unitPrice, DateTime date, decimal currencyRate)
    {
        // السعر المدخل يدوياً لا يمنع سعر الفاتورة مهما كان تاريخها
        if (unitPrice == 0 || (DisableLastPrice && date < LastPriceDate))
            return;
        DisableLastPrice = true;
        LastPriceCurrencyRate = currencyRate;
        LastPrice = unitPrice;
        LastPrice2 = unitPrice * Unit2Factor;
        LastPrice3 = unitPrice * Unit3Factor;
        LastPriceDate = date;
        if (MaxPrice < unitPrice)
        {
            MaxPrice = unitPrice;
            MaxPrice2 = unitPrice * Unit2Factor;
            MaxPrice3 = unitPrice * Unit3Factor;
        }
    }

    /// <summary>يعيد آخر سعر إلى آخر فاتورة باقية بعد فك ترحيل الأحدث. المصدر: prcMaterial_SetLastPrice.</summary>
    /// <param name="unitPrice">null إذا لم تبق فاتورة: يبقى السعر ويمكن تعديله يدوياً.</param>
    public void RestoreLastPrice(decimal? unitPrice, DateTime date, decimal currencyRate)
    {
        DisableLastPrice = false;
        if (unitPrice is { } price)
            RecordLastPrice(price, date, currencyRate);
    }

    /// <summary>يكتب ما أعطته إعادة ترحيل كل الفواتير. آخر سعر يكتبه RestoreLastPrice قبله. المصدر: prcBill_rePost.</summary>
    public void CorrectStock(decimal quantity, decimal averagePrice, decimal maxPrice) =>
        (Quantity, AveragePrice, MaxPrice, MaxPrice2, MaxPrice3) = (quantity, averagePrice, maxPrice, maxPrice * Unit2Factor, maxPrice * Unit3Factor);

    /// <summary>يمحو آخر سعر من مادة لا فاتورة تعطيها سعراً.</summary>
    public void ClearLastPrice() =>
        (LastPrice, LastPrice2, LastPrice3, LastPriceDate, LastPriceCurrencyRate, DisableLastPrice) = (0, 0, 0, NoDate, CurrencyRate, false);

    /// <summary>يصحّح السعر الوسطي بعد إعادة حسابه من الفواتير المرحّلة.</summary>
    public void CorrectAveragePrice(decimal averagePrice) => AveragePrice = averagePrice;

    /// <summary>عدد مرات استخدام المادة في الأنماط والبطاقات الأخرى.</summary>
    public void ChangeUsage(int change) => UsageCount += change;
}
