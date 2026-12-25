namespace AlMamoun.Contracts.DTOs.Materials;

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record MaterialRequest
{
    public string? Code { get; init; }
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    public Guid? GroupId { get; init; }
    /// <summary>عند اختيار أصل ثابت تُنشأ له بطاقة أصل، وتُحذف إذا تغيّر النوع بعدها.</summary>
    public MaterialType? Type { get; init; }
    public string? Specification { get; init; }
    public string? CodedCode { get; init; }
    public string? Origin { get; init; }
    public string? Company { get; init; }
    public string? Position { get; init; }
    public string? Dimensions { get; init; }
    public string? Color { get; init; }
    public string? Provenance { get; init; }
    public string? Quality { get; init; }
    public string? Model { get; init; }
    public Guid? PictureId { get; init; }
    public bool? IsHidden { get; init; }
    /// <summary>درجة السرية المطلوبة لرؤية المادة.</summary>
    public int? Security { get; init; }

    public string? Unit1 { get; init; }
    public string? Unit2 { get; init; }
    /// <summary>كم من الوحدة الأولى في الوحدة الثانية. لا يتغير إذا كانت الوحدة مستعملة في الفواتير.</summary>
    public decimal? Unit2Factor { get; init; }
    /// <summary>المعامل يُدخل في كل قلم فاتورة، مثل مادة تُباع بالقطعة ويختلف وزنها.</summary>
    public bool? IsUnit2FactorVariable { get; init; }
    public string? Unit3 { get; init; }
    public decimal? Unit3Factor { get; init; }
    public bool? IsUnit3FactorVariable { get; init; }
    /// <summary>الوحدة التي تُقترح في الفواتير والتقارير.</summary>
    public MaterialUnit? DefaultUnit { get; init; }
    /// <summary>لا تُقبل كمية فيها كسور.</summary>
    public bool? IsIntegerQuantity { get; init; }

    /// <summary>باركود الوحدة الأولى.</summary>
    public string? Barcode { get; init; }
    public string? Barcode2 { get; init; }
    public string? Barcode3 { get; init; }
    /// <summary>باركودات غير الثلاثة السابقة. القائمة المرسلة تحل محل القائمة السابقة كلها.</summary>
    public IReadOnlyList<MaterialBarcodeItem>? ExtraBarcodes { get; init; }

    /// <summary>هل الأسعار المرسلة حقيقية أم نسب ربح مئوية، وفوق أي سعر تُحسب.</summary>
    public MaterialPriceBasis? PriceBasis { get; init; }
    /// <summary>أسعار الوحدة الأولى، بالعملة الأساسية.</summary>
    public MaterialPricesRequest? Prices { get; init; }
    /// <summary>أسعار الوحدة الثانية. ما لا يُرسل يُحسب من سعر الأولى إذا تغيّر هو أو المعامل.</summary>
    public MaterialPricesRequest? Unit2Prices { get; init; }
    public MaterialPricesRequest? Unit3Prices { get; init; }
    /// <summary>آخر سعر شراء للوحدة الأولى. يُدخل يدوياً ما دامت لا توجد فاتورة تحدده.</summary>
    public decimal? LastPrice { get; init; }
    /// <summary>سعر المادة المجمّعة هو مجموع أسعار مكوّناتها.</summary>
    public bool? CalculatePriceFromComponents { get; init; }
    /// <summary>عملة المادة، وتُعرض أسعارها بها. القيم المخزّنة تبقى بالعملة الأساسية.</summary>
    public Guid? CurrencyId { get; init; }
    /// <summary>إذا لم يُرسل يؤخذ سعر العملة اليوم.</summary>
    public decimal? CurrencyRate { get; init; }
    /// <summary>نسبة الضريبة المئوية.</summary>
    public decimal? VatRatio { get; init; }
    /// <summary>حقلا الهدايا في البطاقة: يُحفظان كما يُرسلان، ولا تُحسب منهما هدية تلقائياً.</summary>
    public decimal? Bonus { get; init; }
    public decimal? BonusOne { get; init; }

    /// <summary>حدود الرصيد بالوحدة الأولى. الصفر يعني أن الحد غير محدد.</summary>
    public decimal? LowLimit { get; init; }
    public decimal? HighLimit { get; init; }
    public decimal? OrderLimit { get; init; }

    /// <summary>عند تفعيله يصبح إدخال الأرقام التسلسلية إلزامياً في كل فاتورة، إلا إذا أُرسل أحد حقلي الإلزام التاليين.</summary>
    public bool? HasSerialNumbers { get; init; }
    public bool? ForceSerialOnInput { get; init; }
    public bool? ForceSerialOnOutput { get; init; }
    /// <summary>عند تفعيله يصبح تاريخ الصلاحية إلزامياً في كل فاتورة، إلا إذا أُرسل أحد حقلي الإلزام التاليين.</summary>
    public bool? HasExpireDate { get; init; }
    public bool? ForceExpireOnInput { get; init; }
    public bool? ForceExpireOnOutput { get; init; }
    public bool? HasProductionDate { get; init; }

    /// <summary>مكوّنات المادة المجمّعة. القائمة المرسلة تحل محل السابقة كلها، والفارغة تجعلها مادة عادية.</summary>
    public IReadOnlyList<MaterialComponentRequest>? Components { get; init; }
    /// <summary>حسابات المادة الخاصة بكل نمط فاتورة. القائمة المرسلة تحل محل السابقة كلها.</summary>
    public IReadOnlyList<BillTypeAccounts>? Accounts { get; init; }
    /// <summary>قيم الحقول الإضافية. في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    public IReadOnlyList<CustomFieldInput>? CustomFields { get; init; }
}

public sealed record MaterialPricesRequest
{
    public decimal? Whole { get; init; }
    public decimal? Half { get; init; }
    public decimal? Export { get; init; }
    public decimal? Vendor { get; init; }
    public decimal? Retail { get; init; }
    public decimal? EndUser { get; init; }
}

public sealed record MaterialPrices(decimal Whole, decimal Half, decimal Export, decimal Vendor, decimal Retail, decimal EndUser);

public sealed record MaterialBarcodeItem
{
    public required string Barcode { get; init; }
    public MaterialUnit Unit { get; init; } = MaterialUnit.First;
}

public sealed record MaterialComponentRequest
{
    public required Guid MaterialId { get; init; }
    public required decimal Quantity { get; init; }
    public MaterialUnit Unit { get; init; } = MaterialUnit.First;
    /// <summary>يمكن استبداله أو تغيير كميته في الفاتورة.</summary>
    public bool IsFlexible { get; init; }
    public bool IsRequired { get; init; }
    public bool PrintInBill { get; init; }
    public bool PrintPriceInBill { get; init; }
    public bool SharedField { get; init; }
    public decimal BonusValue { get; init; }
}

public sealed record MaterialComponentResponse(
    Guid MaterialId, string Code, string Name, decimal Quantity, MaterialUnit Unit, string UnitName, bool IsFlexible, bool IsRequired,
    bool PrintInBill, bool PrintPriceInBill, bool SharedField, decimal BonusValue);

/// <summary>حسابات مادة أو مجموعة في نمط فاتورة. الحساب الذي لا يُرسل يؤخذ من المجموعة ثم من النمط.</summary>
public sealed record BillTypeAccounts
{
    public required Guid BillTypeId { get; init; }
    public Guid MaterialAccountId { get; init; }
    public Guid DiscountAccountId { get; init; }
    public Guid ExtraAccountId { get; init; }
    public Guid VatAccountId { get; init; }
    public Guid StoreAccountId { get; init; }
    public Guid CostAccountId { get; init; }
    public Guid BonusAccountId { get; init; }
    public Guid BonusContraAccountId { get; init; }
    public Guid CashAccountId { get; init; }
}

public sealed record MaterialResponse(
    Guid Id, string Code, string Name, string LatinName, Guid GroupId, MaterialType Type, bool IsHidden, bool IsAssembled, string Barcode,
    string Unit1, string Unit2, decimal Unit2Factor, string Unit3, decimal Unit3Factor, MaterialUnit DefaultUnit,
    MaterialPriceBasis PriceBasis, MaterialPrices Prices, decimal VatRatio, decimal Quantity, decimal AveragePrice, decimal LastPrice);

/// <summary>بطاقة المادة كاملة. الكميات في المستودعات تعطيها تقارير المستودعات.</summary>
public sealed record MaterialDetails
{
    public required Guid Id { get; init; }
    public required int Number { get; init; }
    public required string Code { get; init; }
    public required string Name { get; init; }
    public required string LatinName { get; init; }
    public required Guid GroupId { get; init; }
    public required MaterialType Type { get; init; }
    public required string Specification { get; init; }
    public required string CodedCode { get; init; }
    public required string Origin { get; init; }
    public required string Company { get; init; }
    public required string Position { get; init; }
    public required string Dimensions { get; init; }
    public required string Color { get; init; }
    public required string Provenance { get; init; }
    public required string Quality { get; init; }
    public required string Model { get; init; }
    public required Guid PictureId { get; init; }
    public required bool IsHidden { get; init; }
    public required int Security { get; init; }
    public required DateTime CreateDate { get; init; }

    public required string Unit1 { get; init; }
    public required string Unit2 { get; init; }
    public required decimal Unit2Factor { get; init; }
    public required bool IsUnit2FactorVariable { get; init; }
    public required string Unit3 { get; init; }
    public required decimal Unit3Factor { get; init; }
    public required bool IsUnit3FactorVariable { get; init; }
    public required MaterialUnit DefaultUnit { get; init; }
    public required bool IsIntegerQuantity { get; init; }

    public required string Barcode { get; init; }
    public required string Barcode2 { get; init; }
    public required string Barcode3 { get; init; }
    public required IReadOnlyList<MaterialBarcodeItem> ExtraBarcodes { get; init; }

    public required MaterialPriceBasis PriceBasis { get; init; }
    /// <summary>القيم المخزّنة في البطاقة: أسعار أو نسب ربح حسب PriceBasis.</summary>
    public required MaterialPrices Prices { get; init; }
    public required MaterialPrices Unit2Prices { get; init; }
    public required MaterialPrices Unit3Prices { get; init; }
    /// <summary>أسعار البيع الفعلية بعد حساب نسب الربح أو جمع أسعار المكوّنات.</summary>
    public required MaterialPrices SellingPrices { get; init; }
    public required MaterialPrices Unit2SellingPrices { get; init; }
    public required MaterialPrices Unit3SellingPrices { get; init; }
    public required decimal AveragePrice { get; init; }
    public required decimal MaxPrice { get; init; }
    public required decimal LastPrice { get; init; }
    public required DateTime LastPriceDate { get; init; }
    /// <summary>آخر سعر جاء من فاتورة، فلا يُعدّل يدوياً.</summary>
    public required bool IsLastPriceFromBill { get; init; }
    public required bool CalculatePriceFromComponents { get; init; }
    public required Guid CurrencyId { get; init; }
    public required decimal CurrencyRate { get; init; }
    public required decimal VatRatio { get; init; }
    public required decimal Bonus { get; init; }
    public required decimal BonusOne { get; init; }

    public required decimal Quantity { get; init; }
    public required decimal LowLimit { get; init; }
    public required decimal HighLimit { get; init; }
    public required decimal OrderLimit { get; init; }
    public required bool HasSerialNumbers { get; init; }
    public required bool ForceSerialOnInput { get; init; }
    public required bool ForceSerialOnOutput { get; init; }
    public required bool HasExpireDate { get; init; }
    public required bool ForceExpireOnInput { get; init; }
    public required bool ForceExpireOnOutput { get; init; }
    public required bool HasProductionDate { get; init; }

    public required IReadOnlyList<MaterialComponentResponse> Components { get; init; }
    public required IReadOnlyList<BillTypeAccounts> Accounts { get; init; }
    /// <summary>كل الحقول الإضافية للبطاقة، ومنها الفارغة.</summary>
    public IReadOnlyList<CustomFieldValueResponse> CustomFields { get; init; } = [];
}

/// <summary>اختيار مواد: في القائمة، وفي التعديل بالجملة، وفي تعديل الأسعار. الحقل الذي لا يُرسل لا يقيّد الاختيار.</summary>
public sealed record MaterialFilter
{
    /// <summary>جزء من الرمز أو الاسم، أو كامل الباركود، أو كامل قيمة إحدى الخصائص مثل اللون والمنشأ.</summary>
    public string? Search { get; init; }
    /// <summary>المجموعة وكل ما تحتها، أو مواد المجموعة التجميعية.</summary>
    public Guid? GroupId { get; init; }
    public IReadOnlyList<Guid>? MaterialIds { get; init; }
    public MaterialType? Type { get; init; }
    public bool? IsHidden { get; init; }
    public bool? IsAssembled { get; init; }
    /// <summary>true للمواد ذات الأسعار الحقيقية، و false للمسعّرة بنسبة الربح.</summary>
    public bool? HasFixedPrices { get; init; }
    public string? CodeFrom { get; init; }
    public string? CodeTo { get; init; }
    /// <summary>المواد الواردة في فاتورة واحدة.</summary>
    public Guid? BillId { get; init; }
    /// <summary>شرط مواد محفوظ. يُطبَّق مع بقية الشروط.</summary>
    public Guid? ConditionId { get; init; }
}

/// <summary>مادة وُجدت بباركودها أو رمزها أو اسمها.</summary>
/// <param name="Unit">وحدة الباركود، أو null إذا وُجدت بالرمز أو الاسم.</param>
public sealed record MaterialMatch(Guid Id, string Code, string Name, MaterialUnit? Unit);

/// <summary>تعديل حقول مجموعة مواد معاً، وإعادة توليد رموزها وأسمائها.</summary>
public sealed record MaterialBulkRequest
{
    public required MaterialFilter Filter { get; init; }
    /// <summary>كل الحقول متاحة إلا الرمز والاسم والباركود، لأنها لا تتكرر بين المواد.</summary>
    public MaterialRequest? Changes { get; init; }
    public MaterialNamingRequest? Naming { get; init; }
}

/// <summary>توليد الرمز من رموز الخصائص، والاسم من قيمها، بالترتيب المرسل.</summary>
public sealed record MaterialNamingRequest
{
    /// <summary>إذا كانت فارغة تبقى الرموز كما هي.</summary>
    public IReadOnlyList<MaterialCodingField> CodeParts { get; init; } = [];
    public string CodeSeparator { get; init; } = "";
    /// <summary>إذا كانت فارغة تبقى الأسماء كما هي.</summary>
    public IReadOnlyList<MaterialCodingField> NameParts { get; init; } = [];
    public string NameSeparator { get; init; } = " ";
}

/// <param name="Updated">عدد المواد المعدّلة.</param>
/// <param name="NotRenamed">مواد بقي رمزها واسمها، لأن الناتج فارغ أو مستعمل عند مادة أخرى.</param>
public sealed record MaterialBulkResult(int Updated, IReadOnlyList<MaterialMatch> NotRenamed);
