using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Billing/BillTypes مع جداولها.

public class AssemblyBillTypeConfiguration : IEntityTypeConfiguration<AssemblyBillType>
{
    public void Configure(EntityTypeBuilder<AssemblyBillType> builder)
    {
        builder.ToTable("AssemBillType000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.OutTypeId, "OutTypeGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.InTypeId, "InTypeGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.FinalVirtualTypeId, "FinalVirtualTypeGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.FinalTypeId, "FinalTypeGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.AbbreviationName, "AbbName", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.AbbreviationLatinName, "AbbLatinName", "nvarchar(250)", "''");
        builder.Column(x => x.DefaultTypePrice, "bDefTypePrice", "int", "(0)");
        builder.Column(x => x.OldAssemblyType, "bOldAssemType", "int", "(0)");
        builder.Column(x => x.AllowModify, "bAllowModify", "int", "(0)");

        builder.HasIndex(x => x.OutTypeId, "AssemBillType000_ndx_432");
        builder.HasIndex(x => x.InTypeId, "AssemBillType000_ndx_433");
        builder.HasIndex(x => x.FinalVirtualTypeId, "AssemBillType000_ndx_434");
        builder.HasIndex(x => x.FinalTypeId, "AssemBillType000_ndx_435");
    }
}

public class BillTypeConfiguration : IEntityTypeConfiguration<BillType>
{
    public void Configure(EntityTypeBuilder<BillType> builder)
    {
        builder.ToTable("bt000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Group, "Type", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.SortNumber, "SortNum", "int", "(0)");
        builder.Column(x => x.MenuGroup, "BillGroup", "int", "(0)");
        builder.Column(x => x.Kind, "BillType", "int", "(0)");
        builder.Column(x => x.SortFlag, "SortFlag", "int", "(0)");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Abbreviation, "Abbrev", "nvarchar(100)", "''");
        builder.Column(x => x.LatinAbbreviation, "LatinAbbrev", "nvarchar(100)", "''");
        builder.Column(x => x.Color1, "Color1", "int", "(0)");
        builder.Column(x => x.Color2, "Color2", "int", "(0)");
        builder.Column(x => x.DefaultPrice, "DefPrice", "int", "(0)");
        builder.Column(x => x.DefaultCostPrice, "DefCostPrice", "int", "(0)");
        builder.Column(x => x.IsInput, "bIsInput", "bit", "(0)");
        builder.Column(x => x.IsOutput, "bIsOutput", "bit", "(0)");
        builder.Column(x => x.AffectsCostPrice, "bAffectCostPrice", "bit", "(0)");
        builder.Column(x => x.AffectsLastPrice, "bAffectLastPrice", "bit", "(0)");
        builder.Column(x => x.AffectsCustomerPrice, "bAffectCustPrice", "bit", "(0)");
        builder.Column(x => x.AffectsProfit, "bAffectProfit", "bit", "(0)");
        builder.Column(x => x.DiscountAffectsProfit, "bDiscAffectProfit", "bit", "(0)");
        builder.Column(x => x.ExtraAffectsProfit, "bExtraAffectProfit", "bit", "(0)");
        builder.Column(x => x.VatAffectsProfit, "bVATAffectProfit", "bit", "(0)");
        builder.Column(x => x.DiscountAffectsCost, "bDiscAffectCost", "bit", "(0)");
        builder.Column(x => x.ExtraAffectsCost, "bExtraAffectCost", "bit", "(0)");
        builder.Column(x => x.VatAffectsCost, "bVATAffectCost", "bit", "(0)");
        builder.Column(x => x.NoEntry, "bNoEntry", "bit", "(0)");
        builder.Column(x => x.AutoEntry, "bAutoEntry", "bit", "(0)");
        builder.Column(x => x.AutoEntryPost, "bAutoEntryPost", "bit", "(0)");
        builder.Column(x => x.NoPost, "bNoPost", "bit", "(0)");
        builder.Column(x => x.AutoPost, "bAutoPost", "bit", "(0)");
        builder.Column(x => x.ExtraToCash, "bExtraToCash", "bit", "(0)");
        builder.Column(x => x.NoCostField, "bNoCostFld", "bit", "(0)");
        builder.Column(x => x.NoStatField, "bNoStatFld", "bit", "(0)");
        builder.Column(x => x.NoVendorField, "bNoVendorFld", "bit", "(0)");
        builder.Column(x => x.NoSalesmanField, "bNoSalesManFld", "bit", "(0)");
        builder.Column(x => x.ContinuousInventory, "bContInv", "bit", "(0)");
        builder.Column(x => x.BarCodeBill, "bBarCodeBill", "bit", "(0)");
        builder.Column(x => x.IsPosBill, "bPOSBill", "bit", "(0)");
        builder.Column(x => x.PrintReceipt, "bPrintReceipt", "bit", "(0)");
        builder.Column(x => x.FieldName, "FldName", "int", "(0)");
        builder.Column(x => x.FieldCode, "FldCode", "int", "(0)");
        builder.Column(x => x.FieldLatinName, "FldLatinName", "int", "(0)");
        builder.Column(x => x.FieldBarcode, "FldBarCode", "int", "(0)");
        builder.Column(x => x.FieldBarcode2, "FldBarCode2", "int", "(0)");
        builder.Column(x => x.FieldBarcode3, "FldBarCode3", "int", "(0)");
        builder.Column(x => x.FieldUnit, "FldUnity", "int", "(0)");
        builder.Column(x => x.FieldUnitPrice, "FldUnitPrice", "int", "(0)");
        builder.Column(x => x.FieldTotalPrice, "FldTotalPrice", "int", "(0)");
        builder.Column(x => x.FieldBonus, "FldBonus", "int", "(0)");
        builder.Column(x => x.FieldBonusDiscount, "FldBonusDisc", "int", "(0)");
        builder.Column(x => x.FieldStore, "FldStore", "int", "(0)");
        builder.Column(x => x.FieldCostCenter, "FldCostPtr", "int", "(0)");
        builder.Column(x => x.FieldClass, "FldStat", "int", "(0)");
        builder.Column(x => x.FieldLength, "FldLength", "int", "(0)");
        builder.Column(x => x.FieldWidth, "FldWidth", "int", "(0)");
        builder.Column(x => x.FieldHeight, "FldHeight", "int", "(0)");
        builder.Column(x => x.FieldDiscountValue, "FldDiscValue", "int", "(0)");
        builder.Column(x => x.FieldExtraValue, "FldExtraValue", "int", "(0)");
        builder.Column(x => x.FieldDiscountRatio, "FldDiscRatio", "int", "(0)");
        builder.Column(x => x.FieldExtraRatio, "FldExtraRatio", "int", "(0)");
        builder.Column(x => x.FieldQuantity, "FldQty", "int", "(0)");
        builder.Column(x => x.FieldQuantity2, "FldQty2", "int", "(0)");
        builder.Column(x => x.FieldQuantity3, "FldQty3", "int", "(0)");
        builder.Column(x => x.FieldProductionDate, "FldProdDate", "int", "(0)");
        builder.Column(x => x.FieldExpireDate, "FldExpireDate", "int", "(0)");
        builder.Column(x => x.FieldNotes, "FldNotes", "int", "(0)");
        builder.Column(x => x.FieldVat, "FldVAT", "int", "(0)");
        builder.Column(x => x.FieldVatRatio, "FldVATR", "int", "(0)");
        builder.Column(x => x.FieldSpecification, "FldSpec", "int", "(0)");
        builder.Column(x => x.FieldGroup, "FldGroup", "int", "(0)");
        builder.Column(x => x.FieldSize, "FldSize", "int", "(0)");
        builder.Column(x => x.FieldPosition, "FldPos", "int", "(0)");
        builder.Column(x => x.FieldOrigin, "FldOrigin", "int", "(0)");
        builder.Column(x => x.FieldCompany, "FldCompany", "int", "(0)");
        builder.Column(x => x.FieldColor, "FldColor", "int", "(0)");
        builder.Column(x => x.FieldProvenance, "FldProvenance", "int", "(0)");
        builder.Column(x => x.FieldQuality, "FldQuality", "int", "(0)");
        builder.Column(x => x.FieldModel, "FldModel", "int", "(0)");
        builder.Column(x => x.FieldWholePrice, "FldWholePrice", "int", "(0)");
        builder.Column(x => x.FieldHalfPrice, "FldSpecialPrice", "int", "(0)");
        builder.Column(x => x.FieldVendorPrice, "FldVendorPrice", "int", "(0)");
        builder.Column(x => x.FieldExportPrice, "FldExportPrice", "int", "(0)");
        builder.Column(x => x.FieldRetailPrice, "FldRetailPrice", "int", "(0)");
        builder.Column(x => x.FieldEndUserPrice, "FldEndUserPrice", "int", "(0)");
        builder.Column(x => x.FieldLastPrice, "FldLastPrice", "int", "(0)");
        builder.Column(x => x.FieldMaxPrice, "FldMaxPrice", "int", "(0)");
        builder.Column(x => x.FieldAveragePrice, "FldAvgPrice", "int", "(0)");
        builder.Column(x => x.FieldCustomerPrice, "FldCustPrice", "int", "(0)");
        builder.Column(x => x.FieldUnit1, "FldUnit1", "int", "(0)");
        builder.Column(x => x.FieldUnit2, "FldUnit2", "int", "(0)");
        builder.Column(x => x.FieldUnit2Factor, "FldUnit2Factor", "int", "(0)");
        builder.Column(x => x.FieldUnit3, "FldUnit3", "int", "(0)");
        builder.Column(x => x.FieldUnit3Factor, "FldUnit3Factor", "int", "(0)");
        builder.Column(x => x.FieldDefaultUnit, "FldDefUnit", "int", "(0)");
        builder.Column(x => x.FieldDefaultUnitFactor, "FldDefUnitFactor", "int", "(0)");
        builder.Column(x => x.FieldCurrentQuantity, "FldCurQty", "int", "(0)");
        builder.Column(x => x.FieldCurrentStoreQuantity, "FldCurStoreQty", "int", "(0)");
        builder.Column(x => x.FieldMaxLimit, "FldMaxLimit", "int", "(0)");
        builder.Column(x => x.FieldMinLimit, "FldMinLimit", "int", "(0)");
        builder.Column(x => x.FieldType, "FldType", "int", "(0)");
        builder.Column(x => x.CostToItems, "bCostToItems", "bit", "(0)");
        builder.Column(x => x.GenerateContraAccount, "bGenContraAcc", "bit", "(0)");
        builder.Column(x => x.DefaultStoreId, "DefStoreGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DefaultBillAccountId, "DefBillAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DefaultCashAccountId, "DefCashAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DefaultDiscountAccountId, "DefDiscAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DefaultExtraAccountId, "DefExtraAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DefaultVatAccountId, "DefVATAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DefaultCostAccountId, "DefCostAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DefaultStockAccountId, "DefStockAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ShortEntry, "bShortEntry", "bit", "(0)");
        builder.Column(x => x.PayTerms, "bPayTerms", "bit", "(0)");
        builder.Column(x => x.DefaultCostCenterId, "DefCostGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CostToCustomer, "bCostToCust", "bit", "(0)");
        builder.Column(x => x.VatSystem, "VATSystem", "int", "(0)");
        builder.Column(x => x.BranchMask, "branchMask", "bigint", "(0)");
        builder.Column(x => x.DefaultBonusAccountId, "DefBonusAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DefaultBonusContraAccountId, "DefBonusContraAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DefaultBonusPrice, "DefBonusPrice", "int", "(0)");
        builder.Column(x => x.MenuName, "MenuName", "nvarchar(250)", "''");
        builder.Column(x => x.MenuLatinName, "MenuLatinName", "nvarchar(250)", "''");
        builder.Column(x => x.CashBill, "bCashBill", "bit", "(0)");
        builder.Column(x => x.FieldCount, "FldCount", "int", "(0)");
        builder.Column(x => x.NoExpiredDate, "bNoExpiredDate", "bit", "(0)");
        builder.Column(x => x.ForceCost, "bForceCost", "bit", "(0)");
        builder.Column(x => x.ForcePayType, "bForcePayType", "bit", "(0)");
        builder.Column(x => x.ForceDate, "bForceDate", "bit", "(0)");
        builder.Column(x => x.DefaultBranchId, "DefBranchGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.FixedDefaultValues, "FixedDefaultValues", "bit", "(0)");
        builder.Column(x => x.IsStopDate, "IsStopDate", "bit", "(0)");
        builder.Column(x => x.StopDate, "StopDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.DefaultCurrencyId, "DefCurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.PurchaseMaxLimit, "PurchaseMaxLimit", "int", "(0)");
        builder.Column(x => x.DefaultDeliveryDays, "DefaultDeliveryDays", "int", "(0)");
        builder.Column(x => x.NoPrepareCmd, "bNoPrepareCmd", "bit", "(0)");
        builder.Column(x => x.NoGenerateCmd, "bNoGenerateCmd", "bit", "(0)");
        builder.Column(x => x.NoPostCmd, "bNoPostCmd", "bit", "(0)");
        builder.Column(x => x.NoDivideOrder, "bNoDivideOrder", "bit", "(0)");
        builder.Column(x => x.RepeatedPhrase, "bRepeatedPhrase", "bit", "(0)");
        builder.Column(x => x.TaxBeforeDiscount, "taxBeforeDiscount", "bit", "(0)");
        builder.Column(x => x.UseSalesTax, "useSalesTax", "bit", "(0)");
        builder.Column(x => x.IsApplyTaxOnGifts, "isApplyTaxOnGifts", "bit", "(0)");
        builder.Column(x => x.IsTimeScheduleEnabled, "IsTimeScheduleEnabled", "bit", "(0)");
        builder.Column(x => x.StopDaysCount, "StopDaysCount", "int", "(0)");
        builder.Column(x => x.IncludeTaxDifferenceOnSales, "IncludeTTCDiffOnSales", "bit", "(0)");
        builder.Column(x => x.ConsideredGiftsOfSales, "ConsideredGiftsOfSales", "bit", "(0)");
        builder.Column(x => x.IsDetermineCustomer, "IsDetermineCustomer", "bit", "(0)");
        builder.Column(x => x.ShowItemsCount, "ShowItemsCount", "bit", "(0)");
        builder.Column(x => x.TotalDiscountRegardlessItemDiscount, "TotalDiscRegardlessItemDisc", "bit", "(0)");
        builder.Column(x => x.TotalExtraRegardlessItemExtra, "TotalExtraRegardlessItemExtra", "bit", "(0)");
        builder.Column(x => x.TaxBeforeExtra, "taxBeforeExtra", "bit", "(0)");

        builder.HasIndex(x => x.Group, "bt000_ndx_110");
        builder.HasIndex(x => x.SortNumber, "bt000_ndx_111");
        builder.HasIndex(x => x.BranchMask, "bt000_ndx_112");
        builder.HasIndex(x => new { x.SortNumber, x.Id, x.BranchMask }, "bt000_Key_0");
    }
}

public class BillTypeMaturityAlertConfiguration : IEntityTypeConfiguration<BillTypeMaturityAlert>
{
    public void Configure(EntityTypeBuilder<BillTypeMaturityAlert> builder)
    {
        builder.ToTable("MaturityBills000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.BillTypeId, "BillTypeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.BillTypeName, "BillTypeName", "nvarchar(250)", "''");
        builder.Column(x => x.DaysCount, "DaysCount", "int", "(0)");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.IsChecked, "IsChecked", "int", "(0)");
    }
}

public class BillTypeOrderStateConfiguration : IEntityTypeConfiguration<BillTypeOrderState>
{
    public void Configure(EntityTypeBuilder<BillTypeOrderState> builder)
    {
        builder.ToTable("btStateOrder000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.BillTypeId, "btinGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.PriceOffer, "bPriceOffer", "bit", "(0)");
        builder.Column(x => x.Approvment, "bApprovment", "bit", "(0)");
        builder.Column(x => x.Rejection, "bRejection", "bit", "(0)");
        builder.Column(x => x.Assembling, "Assembling", "bit", "(0)");
        builder.Column(x => x.FAssembling, "FAssembling", "bit", "(0)");
        builder.Column(x => x.Finishing, "bFinishing", "bit", "(0)");
        builder.Column(x => x.Lock, "bLock", "bit", "(0)");
    }
}

public class BillTypeSalesTaxConfiguration : IEntityTypeConfiguration<BillTypeSalesTax>
{
    public void Configure(EntityTypeBuilder<BillTypeSalesTax> builder)
    {
        builder.ToTable("SalesTax000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.BillTypeId, "BillTypeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Name, "Name", "nvarchar(100)", "''");
        builder.Column(x => x.IsPercent, "ValueType", "bit", "(0)");
        builder.Column(x => x.Value, "Value", "float", "(0)");
        builder.Column(x => x.AccountId, "AccountGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.IsWithheld, "TaxType", "bit", "(0)");
    }
}

public class ContraTypeCardConfiguration : IEntityTypeConfiguration<ContraTypeCard>
{
    public void Configure(EntityTypeBuilder<ContraTypeCard> builder)
    {
        builder.ToTable("ContraTypes000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
    }
}

public class ContraTypeItemConfiguration : IEntityTypeConfiguration<ContraTypeItem>
{
    public void Configure(EntityTypeBuilder<ContraTypeItem> builder)
    {
        builder.ToTable("ContraTypeItems000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.TypeId, "TypeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ContraTypeId, "ContraTypeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ContraCustomerId, "ContraCustGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ContraStoreId, "ContraStoreGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
    }
}

public class SalesReturnTypeLinkConfiguration : IEntityTypeConfiguration<SalesReturnTypeLink>
{
    public void Configure(EntityTypeBuilder<SalesReturnTypeLink> builder)
    {
        builder.ToTable("gbt000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.SalesBillType, "SalesBillType", "uniqueidentifier", "0x00");
        builder.Column(x => x.RSalesBillType, "RSalesBillType", "uniqueidentifier", "0x00");
        builder.Column(x => x.ParentId, "ParentID", "uniqueidentifier", "0x00");
    }
}
