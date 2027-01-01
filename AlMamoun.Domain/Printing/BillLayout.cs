namespace AlMamoun.Domain.Printing;

/// <summary>تنسيق طباعة الفاتورة: ما يظهر فيها وترتيبه. المصدر: prcGetBillLayoutHeaders و prcGetBillLayoutItems. الجدول: BLMain000</summary>
public class BillLayout : AggregateRoot
{
    public int Number { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public Guid UserId { get; private set; }  // UserGUID
    public int HorizontalLine { get; private set; }
    public int VerticalLine { get; private set; }
    public int EndBillDistance { get; private set; }
    public int PricePrecision { get; private set; }  // PricePrec
    public bool ShowGridLines { get; private set; }  // bShowGridLines
    public bool DataOnly { get; private set; }  // bDataOnly
    public bool HideStockMaterials { get; private set; }  // bHideStockProducts
    public bool HideServices { get; private set; }  // bHideServiceProducts
    public bool ExcludeStockFromTotal { get; private set; }  // bStockProductsDontAffectTotal
    public bool ExcludeServicesFromTotal { get; private set; }  // bServiceProductsDontAffectTotal
    public bool HideStockPrices { get; private set; }  // bHideStockProductsPrices
    public bool HideServicePrices { get; private set; }  // bHideServiceProductsPrices
    public bool DiscardTopMarginAfterFirstPage { get; private set; }  // bDiscardTopMarginAfterFirstPage
    public bool GroupItems { get; private set; }  // bGrouping
    public int GroupField { get; private set; }  // GroupFldIndex
    public int QuantityPrecision { get; private set; }  // QuantityPrec
    public bool ShowDebtAgesForCreditBills { get; private set; }  // bShowDebtAgesForCreditBills
    public int SortBy { get; private set; }
    public bool ShowPosPaymentDetails { get; private set; }  // bShowPOSBillPaymentsDetails
    public bool DetailItemsByStore { get; private set; }  // bDETAILINGBILLPENSBYWAREHOUSE

    private readonly List<BillLayoutField> _fields = [];
    public IReadOnlyList<BillLayoutField> Fields => _fields;

    private readonly List<BillLayoutColumn> _columns = [];
    public IReadOnlyList<BillLayoutColumn> Columns => _columns;

    private BillLayout() { }

    public BillLayout(Guid userId, string name)
    {
        UserId = userId;
        Name = NotBlank(name, Name, 250);
    }

    public override string ToString() => Name;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? name = null, string? latinName = null, int? horizontalLine = null, int? verticalLine = null,
        int? endBillDistance = null, int? pricePrecision = null, bool? showGridLines = null, bool? dataOnly = null, bool? hideStockMaterials = null,
        bool? hideServices = null, bool? excludeStockFromTotal = null, bool? excludeServicesFromTotal = null, bool? hideStockPrices = null,
        bool? hideServicePrices = null, bool? discardTopMarginAfterFirstPage = null, bool? groupItems = null, int? groupField = null,
        int? quantityPrecision = null, bool? showDebtAgesForCreditBills = null, int? sortBy = null, bool? showPosPaymentDetails = null,
        bool? detailItemsByStore = null)
    {
        Number = number ?? Number;
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        HorizontalLine = horizontalLine ?? HorizontalLine;
        VerticalLine = verticalLine ?? VerticalLine;
        EndBillDistance = endBillDistance ?? EndBillDistance;
        PricePrecision = pricePrecision ?? PricePrecision;
        ShowGridLines = showGridLines ?? ShowGridLines;
        DataOnly = dataOnly ?? DataOnly;
        HideStockMaterials = hideStockMaterials ?? HideStockMaterials;
        HideServices = hideServices ?? HideServices;
        ExcludeStockFromTotal = excludeStockFromTotal ?? ExcludeStockFromTotal;
        ExcludeServicesFromTotal = excludeServicesFromTotal ?? ExcludeServicesFromTotal;
        HideStockPrices = hideStockPrices ?? HideStockPrices;
        HideServicePrices = hideServicePrices ?? HideServicePrices;
        DiscardTopMarginAfterFirstPage = discardTopMarginAfterFirstPage ?? DiscardTopMarginAfterFirstPage;
        GroupItems = groupItems ?? GroupItems;
        GroupField = groupField ?? GroupField;
        QuantityPrecision = quantityPrecision ?? QuantityPrecision;
        ShowDebtAgesForCreditBills = showDebtAgesForCreditBills ?? ShowDebtAgesForCreditBills;
        SortBy = sortBy ?? SortBy;
        ShowPosPaymentDetails = showPosPaymentDetails ?? ShowPosPaymentDetails;
        DetailItemsByStore = detailItemsByStore ?? DetailItemsByStore;
    }

    /// <summary>القائمة الممررة تحل محل السابقة كلها.</summary>
    public void SetFields(IReadOnlyList<BillLayoutField> fields)
    {
        _fields.Clear();
        foreach (var item in fields)
            item.AttachTo(Id);
        _fields.AddRange(fields);
    }

    /// <summary>القائمة الممررة تحل محل السابقة كلها.</summary>
    public void SetColumns(IReadOnlyList<BillLayoutColumn> columns)
    {
        _columns.Clear();
        foreach (var item in columns)
            item.AttachTo(Id);
        _columns.AddRange(columns);
    }
}
