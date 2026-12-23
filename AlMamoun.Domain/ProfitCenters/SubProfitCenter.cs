namespace AlMamoun.Domain.ProfitCenters;

/// <summary>مركز ربحية فرعي. الجدول: SubProfitCenter000</summary>
public class SubProfitCenter : CardEntity
{
    public Guid ParentId { get; private set; }  // ParentGuid
    public int Price { get; private set; }
    public Guid StoreId { get; private set; }  // StoreGuid
    public Guid MainCurrentAccountId { get; private set; }  // MainCurrentAccGuid
    public string SubCurrentAccountName { get; private set; } = string.Empty;  // SubCurrentAccName
    public Guid MainGoodsOfSaleAccountId { get; private set; }  // MainGoodsOfSaleAccGuid
    public string SubGoodsOfSaleAccountName { get; private set; } = string.Empty;  // SubGoodsOfSaleAccName
    public Guid MainCashAccountId { get; private set; }  // MainCashAccGuid
    public string SubCashAccountName { get; private set; } = string.Empty;  // SubCashAccName
    public Guid MainDebitorsAccountId { get; private set; }  // MainDebitorsAccGuid
    public string SubDebitorsAccountName { get; private set; } = string.Empty;  // SubDebitorsAccName
    public Guid MainExpensesVoucherAccountId { get; private set; }  // MainExpensesVoucherAccGuid
    public string SubExpensesVoucherAccountName { get; private set; } = string.Empty;  // SubExpensesVoucherAccName
    public Guid MainExpensesAccountId { get; private set; }  // MainExpensesAccGuid
    public Guid SubCurrentAccountId { get; private set; }  // SubCurrentAccGuid
    public Guid MainCreditorsAccountId { get; private set; }  // MainCreditorsAccGuid
    public string SubCreditorsAccountName { get; private set; } = string.Empty;  // SubCreditorsAccName
    public Guid GoodsOnRoadStoreId { get; private set; }  // GORStoreGuid
    public Guid DirectPurchasingTypeId { get; private set; }  // DirectPurchasingTypeGuid
    public Guid DirectReturnPurchasingTypeId { get; private set; }  // DirectReturnPurchasingTypeGuid
    public Guid MediatorAccountId { get; private set; }  // MediatorAccountGuid
    public byte IsDirectPurchasingEnabled { get; private set; }
    public byte DirectPurchasingEnablingFlag { get; private set; }

    private SubProfitCenter() { }

    public SubProfitCenter(string code, string name, Guid parentId)
    {
        SetCard(code, name);
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        int? price = null, Guid? storeId = null, Guid? mainCurrentAccountId = null,
        string? subCurrentAccountName = null, Guid? mainGoodsOfSaleAccountId = null,
        string? subGoodsOfSaleAccountName = null, Guid? mainCashAccountId = null, string? subCashAccountName = null,
        Guid? mainDebitorsAccountId = null, string? subDebitorsAccountName = null,
        Guid? mainExpensesVoucherAccountId = null, string? subExpensesVoucherAccountName = null,
        Guid? mainExpensesAccountId = null, Guid? subCurrentAccountId = null, Guid? mainCreditorsAccountId = null,
        string? subCreditorsAccountName = null, Guid? goodsOnRoadStoreId = null, Guid? directPurchasingTypeId = null,
        Guid? directReturnPurchasingTypeId = null, Guid? mediatorAccountId = null,
        byte? isDirectPurchasingEnabled = null, byte? directPurchasingEnablingFlag = null)
    {
        SetCard(code, name, latinName, number, security);
        Price = price ?? Price;
        StoreId = storeId ?? StoreId;
        MainCurrentAccountId = mainCurrentAccountId ?? MainCurrentAccountId;
        SubCurrentAccountName = Limit(subCurrentAccountName, SubCurrentAccountName, 250);
        MainGoodsOfSaleAccountId = mainGoodsOfSaleAccountId ?? MainGoodsOfSaleAccountId;
        SubGoodsOfSaleAccountName = Limit(subGoodsOfSaleAccountName, SubGoodsOfSaleAccountName, 250);
        MainCashAccountId = mainCashAccountId ?? MainCashAccountId;
        SubCashAccountName = Limit(subCashAccountName, SubCashAccountName, 250);
        MainDebitorsAccountId = mainDebitorsAccountId ?? MainDebitorsAccountId;
        SubDebitorsAccountName = Limit(subDebitorsAccountName, SubDebitorsAccountName, 250);
        MainExpensesVoucherAccountId = mainExpensesVoucherAccountId ?? MainExpensesVoucherAccountId;
        SubExpensesVoucherAccountName = Limit(subExpensesVoucherAccountName, SubExpensesVoucherAccountName, 250);
        MainExpensesAccountId = mainExpensesAccountId ?? MainExpensesAccountId;
        SubCurrentAccountId = subCurrentAccountId ?? SubCurrentAccountId;
        MainCreditorsAccountId = mainCreditorsAccountId ?? MainCreditorsAccountId;
        SubCreditorsAccountName = Limit(subCreditorsAccountName, SubCreditorsAccountName, 250);
        GoodsOnRoadStoreId = goodsOnRoadStoreId ?? GoodsOnRoadStoreId;
        DirectPurchasingTypeId = directPurchasingTypeId ?? DirectPurchasingTypeId;
        DirectReturnPurchasingTypeId = directReturnPurchasingTypeId ?? DirectReturnPurchasingTypeId;
        MediatorAccountId = mediatorAccountId ?? MediatorAccountId;
        IsDirectPurchasingEnabled = isDirectPurchasingEnabled ?? IsDirectPurchasingEnabled;
        DirectPurchasingEnablingFlag = directPurchasingEnablingFlag ?? DirectPurchasingEnablingFlag;
    }
}
