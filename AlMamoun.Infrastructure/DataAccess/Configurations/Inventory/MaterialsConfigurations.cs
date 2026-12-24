using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Inventory/Materials مع جداولها.

public class AlternativeMaterialGroupConfiguration : IEntityTypeConfiguration<AlternativeMaterialGroup>
{
    public void Configure(EntityTypeBuilder<AlternativeMaterialGroup> builder)
    {
        builder.ToTable("AlternativeMats000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Notes, "Notes", "nvarchar(1000)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");

        builder.HasIndex(x => x.Number, "AlternativeMats000_ndx_373");
        builder.HasIndex(x => x.Id, "AlternativeMats000_ndx_374");
    }
}

public class AlternativeMaterialItemConfiguration : IEntityTypeConfiguration<AlternativeMaterialItem>
{
    public void Configure(EntityTypeBuilder<AlternativeMaterialItem> builder)
    {
        builder.ToTable("AlternativeMatsItems000");
        builder.HasKey(x => x.Number).IsClustered(true);
        builder.Ignore(x => x.Id);

        builder.Column(x => x.Number, "Number", "float", "(0)", nullable: false);
        builder.Column(x => x.AlternativeMaterialGroupId, "AltMatsGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialId, "MatGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
        builder.Column(x => x.Unit, "Unity", "float", "(0)");
        builder.Column(x => x.Price, "Price", "float", "(0)");
    }
}

public class CustomerMaterialPriceConfiguration : IEntityTypeConfiguration<CustomerMaterialPrice>
{
    public void Configure(EntityTypeBuilder<CustomerMaterialPrice> builder)
    {
        builder.ToTable("cp000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Price, "Price", "float", "(0)");
        builder.Column(x => x.Unit, "Unity", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.CustomerId, "CustGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialId, "MatGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DiscountValue, "DiscValue", "float", "(0)");
        builder.Column(x => x.ExtraValue, "ExtraValue", "float", "(0)");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");

        builder.HasIndex(x => new { x.CustomerId, x.MaterialId, x.Unit }, "cp000_Key_0").IsUnique().HasFilter(null);
    }
}

public class MaterialConfiguration : IEntityTypeConfiguration<Material>
{
    public void Configure(EntityTypeBuilder<Material> builder)
    {
        builder.ToTable("mt000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Barcode, "BarCode", "nvarchar(100)", "''");
        builder.Column(x => x.CodedCode, "CodedCode", "nvarchar(250)", "''");
        builder.Column(x => x.Unit1, "Unity", "nvarchar(100)", "''");
        builder.Column(x => x.Specification, "Spec", "nvarchar(1000)", "''");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
        builder.Column(x => x.HighLimit, "High", "float", "(0)");
        builder.Column(x => x.LowLimit, "Low", "float", "(0)");
        builder.Column(x => x.Whole, "Whole", "float", "(0)");
        builder.Column(x => x.Half, "Half", "float", "(0)");
        builder.Column(x => x.Retail, "Retail", "float", "(0)");
        builder.Column(x => x.EndUser, "EndUser", "float", "(0)");
        builder.Column(x => x.Export, "Export", "float", "(0)");
        builder.Column(x => x.Vendor, "Vendor", "float", "(0)");
        builder.Column(x => x.MaxPrice, "MaxPrice", "float", "(0)");
        builder.Column(x => x.AveragePrice, "AvgPrice", "float", "(0)");
        builder.Column(x => x.LastPrice, "LastPrice", "float", "(0)");
        builder.Column(x => x.PriceBasis, "PriceType", "int", "(0)");
        builder.Column(x => x.SellType, "SellType", "int", "(0)");
        builder.Column(x => x.BonusOne, "BonusOne", "float", "(0)");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.UsageCount, "UseFlag", "float", "(0)");
        builder.Column(x => x.Origin, "Origin", "nvarchar(250)", "''");
        builder.Column(x => x.Company, "Company", "nvarchar(250)", "''");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.LastPriceDate, "LastPriceDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Bonus, "Bonus", "float", "(0)");
        builder.Column(x => x.Unit2, "Unit2", "nvarchar(100)", "''");
        builder.Column(x => x.Unit2Factor, "Unit2Fact", "float", "(0)");
        builder.Column(x => x.Unit3, "Unit3", "nvarchar(100)", "''");
        builder.Column(x => x.Unit3Factor, "Unit3Fact", "float", "(0)");
        builder.Column(x => x.Flag, "Flag", "float", "(0)");
        builder.Column(x => x.Position, "Pos", "nvarchar(250)", "''");
        builder.Column(x => x.Dimensions, "Dim", "nvarchar(250)", "''");
        builder.Column(x => x.HasExpireDate, "ExpireFlag", "bit", "(0)");
        builder.Column(x => x.HasProductionDate, "ProductionFlag", "bit", "(0)");
        builder.Column(x => x.IsUnit2FactorVariable, "Unit2FactFlag", "bit", "(0)");
        builder.Column(x => x.IsUnit3FactorVariable, "Unit3FactFlag", "bit", "(0)");
        builder.Column(x => x.Barcode2, "BarCode2", "nvarchar(100)", "''");
        builder.Column(x => x.Barcode3, "BarCode3", "nvarchar(100)", "''");
        builder.Column(x => x.HasSerialNumbers, "SNFlag", "bit", "(0)");
        builder.Column(x => x.ForceSerialOnInput, "ForceInSN", "bit", "(0)");
        builder.Column(x => x.ForceSerialOnOutput, "ForceOutSN", "bit", "(0)");
        builder.Column(x => x.Vat, "VAT", "float", "(0)");
        builder.Column(x => x.Color, "Color", "nvarchar(250)", "''");
        builder.Column(x => x.Provenance, "Provenance", "nvarchar(250)", "''");
        builder.Column(x => x.Quality, "Quality", "nvarchar(250)", "''");
        builder.Column(x => x.Model, "Model", "nvarchar(250)", "''");
        builder.Column(x => x.Whole2, "Whole2", "float", "(0)");
        builder.Column(x => x.Half2, "Half2", "float", "(0)");
        builder.Column(x => x.Retail2, "Retail2", "float", "(0)");
        builder.Column(x => x.EndUser2, "EndUser2", "float", "(0)");
        builder.Column(x => x.Export2, "Export2", "float", "(0)");
        builder.Column(x => x.Vendor2, "Vendor2", "float", "(0)");
        builder.Column(x => x.MaxPrice2, "MaxPrice2", "float", "(0)");
        builder.Column(x => x.LastPrice2, "LastPrice2", "float", "(0)");
        builder.Column(x => x.Whole3, "Whole3", "float", "(0)");
        builder.Column(x => x.Half3, "Half3", "float", "(0)");
        builder.Column(x => x.Retail3, "Retail3", "float", "(0)");
        builder.Column(x => x.EndUser3, "EndUser3", "float", "(0)");
        builder.Column(x => x.Export3, "Export3", "float", "(0)");
        builder.Column(x => x.Vendor3, "Vendor3", "float", "(0)");
        builder.Column(x => x.MaxPrice3, "MaxPrice3", "float", "(0)");
        builder.Column(x => x.LastPrice3, "LastPrice3", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.GroupId, "GroupGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.PictureId, "PictureGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DefaultUnit, "DefUnit", "int", "(0)");
        builder.Column(x => x.Hide, "bHide", "bit", "(0)");
        builder.Column(x => x.BranchMask, "branchMask", "bigint", "(0)");
        builder.Column(x => x.OldId, "OldGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.NewId, "NewGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Assemble, "Assemble", "bit", "(0)");
        builder.Column(x => x.OrderLimit, "OrderLimit", "float", "(0)");
        builder.Column(x => x.CalculatePriceFromComponents, "CalPriceFromDetail", "bit", "(0)");
        builder.Column(x => x.ForceExpireOnInput, "ForceInExpire", "bit", "(0)");
        builder.Column(x => x.ForceExpireOnOutput, "ForceOutExpire", "bit", "(0)");
        builder.Column(x => x.CreateDate, "CreateDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.IsIntegerQuantity, "IsIntegerQuantity", "bit", "(0)");
        builder.Column(x => x.DisableLastPrice, "DisableLastPrice", "bit", "(0)");
        builder.Column(x => x.LastPriceCurrencyRate, "LastPriceCurVal", "float", "(0)");

        builder.HasIndex(x => x.Number, "mt000_ndx_35");
        builder.HasIndex(x => x.Code, "mt000_ndx_36");
        builder.HasIndex(x => x.Name, "mt000_ndx_37");
        builder.HasIndex(x => x.LatinName, "mt000_ndx_38");
        builder.HasIndex(x => x.Barcode, "mt000_ndx_39");
        builder.HasIndex(x => x.GroupId, "mt000_ndx_40");
        builder.HasIndex(x => x.Barcode2, "mt000_ndx_41");
        builder.HasIndex(x => x.Barcode3, "mt000_ndx_42");
        builder.HasIndex(x => x.BranchMask, "mt000_ndx_43");
        builder.HasIndex(x => new { x.Number, x.Id, x.BranchMask }, "mt000_Key_0");
    }
}

public class MaterialAccountsConfiguration : IEntityTypeConfiguration<MaterialAccounts>
{
    public void Configure(EntityTypeBuilder<MaterialAccounts> builder)
    {
        builder.ToTable("ma000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.ObjectId, "ObjGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BillTypeId, "BillTypeGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialAccountId, "MatAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DiscountAccountId, "DiscAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ExtraAccountId, "ExtraAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.VatAccountId, "VATAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.StoreAccountId, "StoreAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CostAccountId, "CostAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.BonusAccountId, "BonusAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BonusContraAccountId, "BonusContraAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CashAccountId, "CashAccGUID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.ObjectId, "ma000_ndx_44");
        builder.HasIndex(x => new { x.Type, x.BillTypeId, x.ObjectId }, "ma000_Key_0").IsUnique().HasFilter(null);
    }
}

public class MaterialBarcodeConfiguration : IEntityTypeConfiguration<MaterialBarcode>
{
    public void Configure(EntityTypeBuilder<MaterialBarcode> builder)
    {
        builder.ToTable("MatExBarcode000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.MaterialId, "MatGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialUnit, "MatUnit", "int", "(0)");
        builder.Column(x => x.Barcode, "Barcode", "nvarchar(250)", "''");
        builder.Column(x => x.IsDefault, "IsDefault", "int", "(0)");

        builder.HasIndex(x => x.MaterialId, "MatExBarcode000_ndx_174");
        builder.HasIndex(x => x.Barcode, "MatExBarcode000_ndx_175");
        builder.HasIndex(x => x.IsDefault, "MatExBarcode000_ndx_176");
        builder.HasIndex(x => x.Id, "MatExBarcode000_Key_0");
        builder.HasIndex(x => new { x.Barcode, x.MaterialId }, "MatExBarcode000_Key_1").IsUnique().HasFilter(null);
        builder.HasUniqueConstraint("barcode_uniqueConstraint", "Barcode", "MatGuid");
    }
}

public class MaterialCodingRuleConfiguration : IEntityTypeConfiguration<MaterialCodingRule>
{
    public void Configure(EntityTypeBuilder<MaterialCodingRule> builder)
    {
        builder.ToTable("GenMatOp000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
    }
}

public class MaterialComponentConfiguration : IEntityTypeConfiguration<MaterialComponent>
{
    public void Configure(EntityTypeBuilder<MaterialComponent> builder)
    {
        builder.ToTable("md000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialId, "MatGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
        builder.Column(x => x.Unit, "Unity", "int", "(0)");
        builder.Column(x => x.IsFlexible, "bFlexible", "int", "(0)");
        builder.Column(x => x.IsRequired, "bRequired", "int", "(0)");
        builder.Column(x => x.PrintInBill, "bPrintInBill", "int", "(0)");
        builder.Column(x => x.PrintPriceInBill, "bPrintPriceInBill", "int", "(0)");
        builder.Column(x => x.SharedField, "bSharedFld", "int", "(0)");
        builder.Column(x => x.BonusValue, "BounsFld", "float", "(0)");

        builder.HasIndex(x => x.ParentId, "md000_ndx_430");
        builder.HasIndex(x => x.MaterialId, "md000_ndx_431");
    }
}

public class MaterialGroupConfiguration : IEntityTypeConfiguration<MaterialGroup>
{
    public void Configure(EntityTypeBuilder<MaterialGroup> builder)
    {
        builder.ToTable("gr000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Vat, "VAT", "float", "(0)");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchMask, "branchMask", "bigint", "(0)");
        builder.Column(x => x.Kind, "Kind", "tinyint", "(0)");

        builder.HasIndex(x => x.Number, "gr000_ndx_45");
        builder.HasIndex(x => x.Code, "gr000_ndx_46");
        builder.HasIndex(x => x.Name, "gr000_ndx_47");
        builder.HasIndex(x => x.ParentId, "gr000_ndx_48");
        builder.HasIndex(x => x.BranchMask, "gr000_ndx_49");
        builder.HasIndex(x => new { x.Number, x.Id, x.BranchMask }, "gr000_Key_0");
    }
}

public class MaterialGroupItemConfiguration : IEntityTypeConfiguration<MaterialGroupItem>
{
    public void Configure(EntityTypeBuilder<MaterialGroupItem> builder)
    {
        builder.ToTable("gri000");
        builder.HasKey(x => new { x.GroupId, x.MaterialId }).IsClustered(true);
        builder.Ignore(x => x.Id);

        builder.Column(x => x.GroupId, "GroupGuid", "uniqueidentifier", "0x00", nullable: false);
        builder.Column(x => x.MaterialId, "MatGuid", "uniqueidentifier", "0x00", nullable: false);
    }
}

public class MaterialOutBalanceAveragePriceConfiguration : IEntityTypeConfiguration<MaterialOutBalanceAveragePrice>
{
    public void Configure(EntityTypeBuilder<MaterialOutBalanceAveragePrice> builder)
    {
        builder.ToTable("oap000");
        builder.HasKey(x => new { x.MaterialId, x.StartDate });
        builder.WithoutPrimaryKey();
        builder.Ignore(x => x.Id);

        builder.Column(x => x.MaterialId, "MaterialGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.StartDate, "StartDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.EndDate, "EndDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Price, "Price", "float", "(0)");
    }
}

public class MaterialPriceHistoryConfiguration : IEntityTypeConfiguration<MaterialPriceHistory>
{
    public void Configure(EntityTypeBuilder<MaterialPriceHistory> builder)
    {
        builder.ToTable("MaterialPriceHistory000");
        builder.HasKey(x => new { x.MaterialId, x.Date }).IsClustered(true);
        builder.Ignore(x => x.Id);

        builder.Column(x => x.MaterialId, "MatGuid", "uniqueidentifier", "0x00", nullable: false);
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'", nullable: false);
        builder.Column(x => x.Whole, "Whole", "float", "(0)");
        builder.Column(x => x.Half, "Half", "float", "(0)");
        builder.Column(x => x.Retail, "Retail", "float", "(0)");
        builder.Column(x => x.EndUser, "EndUser", "float", "(0)");
        builder.Column(x => x.Export, "Export", "float", "(0)");
        builder.Column(x => x.Vendor, "Vendor", "float", "(0)");
        builder.Column(x => x.Whole2, "Whole2", "float", "(0)");
        builder.Column(x => x.Half2, "Half2", "float", "(0)");
        builder.Column(x => x.Retail2, "Retail2", "float", "(0)");
        builder.Column(x => x.EndUser2, "EndUser2", "float", "(0)");
        builder.Column(x => x.Export2, "Export2", "float", "(0)");
        builder.Column(x => x.Vendor2, "Vendor2", "float", "(0)");
        builder.Column(x => x.Whole3, "Whole3", "float", "(0)");
        builder.Column(x => x.Half3, "Half3", "float", "(0)");
        builder.Column(x => x.Retail3, "Retail3", "float", "(0)");
        builder.Column(x => x.EndUser3, "EndUser3", "float", "(0)");
        builder.Column(x => x.Export3, "Export3", "float", "(0)");
        builder.Column(x => x.Vendor3, "Vendor3", "float", "(0)");
    }
}

public class MaterialTargetConfiguration : IEntityTypeConfiguration<MaterialTarget>
{
    public void Configure(EntityTypeBuilder<MaterialTarget> builder)
    {
        builder.ToTable("MatTargets000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.MaterialId, "mtGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.StoreId, "stGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.PeriodId, "bdpGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.TargetQuantity, "TargetQuantity", "float", "(0)");
        builder.Column(x => x.SalesPrice, "SalesPrice", "float", "(0)");
        builder.Column(x => x.TargetPrice, "TargetPrice", "float", "(0)");
    }
}
