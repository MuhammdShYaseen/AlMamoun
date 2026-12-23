namespace AlMamoun.Domain.Inventory.Materials;

/// <summary>مادة. الجدول: mt000</summary>
public class Material : CardEntity
{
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
    public int PriceType { get; private set; }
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
    public int DefaultUnit { get; private set; }  // DefUnit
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
    public bool DisableLastPrice { get; private set; }
    public decimal LastPriceCurrencyRate { get; private set; }  // LastPriceCurVal

    private Material() { }

    public Material(string code, string name)
    {
        SetCard(code, name);
    }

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
        bool? isUnit3FactorVariable = null, string? barcode2 = null, string? barcode3 = null, int? defaultUnit = null)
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
    }

    /// <summary>أسعار البيع. يعدّل القيم الممررة فقط.</summary>
    public void SetPrices(
        decimal? whole = null, decimal? half = null, decimal? retail = null, decimal? endUser = null,
        decimal? export = null, decimal? vendor = null, int? priceType = null, int? sellType = null,
        decimal? bonusOne = null, decimal? currencyRate = null, decimal? bonus = null, decimal? whole2 = null,
        decimal? half2 = null, decimal? retail2 = null, decimal? endUser2 = null, decimal? export2 = null,
        decimal? vendor2 = null, decimal? whole3 = null, decimal? half3 = null, decimal? retail3 = null,
        decimal? endUser3 = null, decimal? export3 = null, decimal? vendor3 = null, Guid? currencyId = null,
        bool? calculatePriceFromComponents = null, bool? disableLastPrice = null,
        decimal? lastPriceCurrencyRate = null)
    {
        Whole = whole ?? Whole;
        Half = half ?? Half;
        Retail = retail ?? Retail;
        EndUser = endUser ?? EndUser;
        Export = export ?? Export;
        Vendor = vendor ?? Vendor;
        PriceType = priceType ?? PriceType;
        SellType = sellType ?? SellType;
        BonusOne = bonusOne ?? BonusOne;
        CurrencyRate = currencyRate ?? CurrencyRate;
        Bonus = bonus ?? Bonus;
        Whole2 = whole2 ?? Whole2;
        Half2 = half2 ?? Half2;
        Retail2 = retail2 ?? Retail2;
        EndUser2 = endUser2 ?? EndUser2;
        Export2 = export2 ?? Export2;
        Vendor2 = vendor2 ?? Vendor2;
        Whole3 = whole3 ?? Whole3;
        Half3 = half3 ?? Half3;
        Retail3 = retail3 ?? Retail3;
        EndUser3 = endUser3 ?? EndUser3;
        Export3 = export3 ?? Export3;
        Vendor3 = vendor3 ?? Vendor3;
        CurrencyId = currencyId ?? CurrencyId;
        CalculatePriceFromComponents = calculatePriceFromComponents ?? CalculatePriceFromComponents;
        DisableLastPrice = disableLastPrice ?? DisableLastPrice;
        LastPriceCurrencyRate = lastPriceCurrencyRate ?? LastPriceCurrencyRate;
    }

    /// <summary>الأرقام التسلسلية والصلاحية وحدود الرصيد. يعدّل القيم الممررة فقط.</summary>
    public void SetTracking(
        decimal? highLimit = null, decimal? lowLimit = null, bool? hasExpireDate = null,
        bool? hasProductionDate = null, bool? hasSerialNumbers = null, bool? forceSerialOnInput = null,
        bool? forceSerialOnOutput = null, decimal? orderLimit = null, bool? forceExpireOnInput = null,
        bool? forceExpireOnOutput = null)
    {
        HighLimit = highLimit ?? HighLimit;
        LowLimit = lowLimit ?? LowLimit;
        HasExpireDate = hasExpireDate ?? HasExpireDate;
        HasProductionDate = hasProductionDate ?? HasProductionDate;
        HasSerialNumbers = hasSerialNumbers ?? HasSerialNumbers;
        ForceSerialOnInput = forceSerialOnInput ?? ForceSerialOnInput;
        ForceSerialOnOutput = forceSerialOnOutput ?? ForceSerialOnOutput;
        OrderLimit = orderLimit ?? OrderLimit;
        ForceExpireOnInput = forceExpireOnInput ?? ForceExpireOnInput;
        ForceExpireOnOutput = forceExpireOnOutput ?? ForceExpireOnOutput;
    }

    public bool IsService => Type == MaterialType.Service;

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

    /// <summary>سعر البيع حسب نوعه ووحدته.</summary>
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
        _ => throw new ArgumentOutOfRangeException(nameof(priceType), priceType, Messages.UnknownPriceType)
    };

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
        var moved = quantity + bonus;
        if (affectsCost)
        {
            if (Quantity > 0)
            {
                var value = AveragePrice * Quantity + direction * quantity * unitCost;
                var newQuantity = Quantity + direction * moved;
                if (value > 0 && newQuantity > 0)
                    AveragePrice = value / newQuantity;
            }
            else if (moved > 0 && quantity * unitCost > 0)
            {
                AveragePrice = quantity * unitCost / moved;
            }
        }
        Quantity += direction * moved;
    }

    /// <summary>
    /// يسجّل آخر سعر وأعلى سعر للوحدة الأولى. عند فك الترحيل يجب إعادة حساب آخر سعر من الفواتير المرحّلة.
    /// </summary>
    internal void RecordLastPrice(decimal unitPrice, DateTime date)
    {
        if (unitPrice == 0 || date < LastPriceDate)
            return;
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

    /// <summary>عدد مرات استخدام المادة في الأنماط والبطاقات الأخرى.</summary>
    public void ChangeUsage(int change) => UsageCount += change;
}
