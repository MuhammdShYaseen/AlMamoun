using AlMamoun.Domain.FixedAssets.Assets;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد FixedAssets/Assets مع جداولها.

public class AssetConfiguration : IEntityTypeConfiguration<Asset>
{
    public void Configure(EntityTypeBuilder<Asset> builder)
    {
        builder.ToTable("as000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.CalculationType, "CalcType", "int", "(0)");
        builder.Column(x => x.LifeExpectancy, "LifeExp", "float", "(0)");
        builder.Column(x => x.AccountId, "AccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DepreciationAccountId, "DepAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AccumulatedDepreciationAccountId, "AccuDepAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Spec, "Spec", "nvarchar(250)", "''");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.ExpensesAccountId, "ExpensesAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.RevaluationAccountId, "RevaluationAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CapitalProfitAccountId, "CapitalProfitAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CapitalLossAccountId, "CapitalLossAccGUID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.Number, "as000_ndx_314");
        builder.HasIndex(x => x.Code, "as000_ndx_315");
        builder.HasIndex(x => x.Name, "as000_ndx_316");
        builder.HasIndex(x => x.LatinName, "as000_ndx_317");
        builder.HasIndex(x => x.ParentId, "as000_ndx_318");
    }
}

public class AssetBranchAgeConfiguration : IEntityTypeConfiguration<AssetBranchAge>
{
    public void Configure(EntityTypeBuilder<AssetBranchAge> builder)
    {
        builder.ToTable("bap000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ObjectId, "ObjGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchId, "BranchGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Age, "Age", "float", "(0)");

        builder.HasIndex(x => x.BranchId, "bap000_ndx_312");
        builder.HasIndex(x => x.ObjectId, "bap000_ndx_313");
    }
}

public class AssetItemConfiguration : IEntityTypeConfiguration<AssetItem>
{
    public void Configure(EntityTypeBuilder<AssetItem> builder)
    {
        builder.ToTable("ad000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.SerialNumber, "SN", "nvarchar(250)", "''");
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.InValue, "InVal", "float", "(0)");
        builder.Column(x => x.InCurrencyId, "InCurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.InCurrencyRate, "InCurrencyVal", "float", "(0)");
        builder.Column(x => x.InDate, "InDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.OutValue, "OutVal", "float", "(0)");
        builder.Column(x => x.OutCurrencyId, "OutCurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.OutCurrencyRate, "OutCurrencyVal", "float", "(0)");
        builder.Column(x => x.OutDate, "OutDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.AddedValue, "AddedVal", "float", "(0)");
        builder.Column(x => x.DeductValue, "DeductVal", "float", "(0)");
        builder.Column(x => x.MaintenValue, "MaintenVal", "float", "(0)");
        builder.Column(x => x.DeprecationValue, "DeprecationVal", "float", "(0)");
        builder.Column(x => x.PurchaseOrder, "PurchaseOrder", "nvarchar(250)", "''");
        builder.Column(x => x.PurchaseOrderDate, "PurchaseOrderDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Model, "Model", "nvarchar(250)", "''");
        builder.Column(x => x.Origin, "Origin", "nvarchar(250)", "''");
        builder.Column(x => x.Company, "Company", "nvarchar(250)", "''");
        builder.Column(x => x.ManufacturingDate, "ManufDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Supplier, "Supplier", "nvarchar(250)", "''");
        builder.Column(x => x.LKind, "LKind", "nvarchar(250)", "''");
        builder.Column(x => x.LetterOfCreditNumber, "LCNum", "nvarchar(250)", "''");
        builder.Column(x => x.LetterOfCreditDate, "LCDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.ImportPermit, "ImportPermit", "nvarchar(250)", "''");
        builder.Column(x => x.ArrivalDate, "ArrvDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.ArrivalPlace, "ArrvPlace", "nvarchar(250)", "''");
        builder.Column(x => x.CustomsStatement, "CustomsStatement", "nvarchar(250)", "''");
        builder.Column(x => x.CustomsCost, "CustomsCost", "nvarchar(21)", "''");
        builder.Column(x => x.CustomsDate, "CustomsDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.ContractGuaranty, "ContractGuaranty", "nvarchar(250)", "''");
        builder.Column(x => x.ContractGuarantyDate, "ContractGuarantyDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.ContractGuarantyEndDate, "ContractGuarantyEndDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.JobPolicy, "JobPolicy", "nvarchar(250)", "''");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.ScrapValue, "ScrapValue", "float", "(0)");
        builder.Column(x => x.BillId, "BillGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.UseFlag, "UseFlag", "float", "(0)");
        builder.Column(x => x.DailyRental, "DailyRental", "float", "(0)");
        builder.Column(x => x.Site, "SITE", "nvarchar(250)", "''");
        builder.Column(x => x.Guarantee, "GUARANTEE", "nvarchar(250)", "''");
        builder.Column(x => x.GuaranteeBeginDate, "GUARANTEE_BEGINDATE", "datetime", "'1/1/1980'");
        builder.Column(x => x.GuaranteeEndDate, "GUARANTEE_ENDDATE", "datetime", "'1/1/1980'");
        builder.Column(x => x.Department, "DEPARTMENT", "nvarchar(250)", "''");
        builder.Column(x => x.Barcode, "BARCODE", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.CostCenterId, "CoGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchId, "BrGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Status, "status", "int", "(0)");
        builder.Column(x => x.SerialNumberId, "SnGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Age, "Age", "float", "(0)");

        builder.HasIndex(x => x.ParentId, "ad000_ndx_325");
        builder.HasIndex(x => x.SerialNumber, "ad000_ndx_326");
    }
}

public class AssetTransactionConfiguration : IEntityTypeConfiguration<AssetTransaction>
{
    public void Configure(EntityTypeBuilder<AssetTransaction> builder)
    {
        builder.ToTable("ax000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.AssetItemId, "ADGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Spec, "Spec", "nvarchar(250)", "''");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Value, "Value", "float", "(0)");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.EntryId, "EntryGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.EntryNumber, "EntryNum", "float", "(0)");
        builder.Column(x => x.EntryDate, "EntryDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.AccountId, "AccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.BranchId, "BranchGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CostCenterId, "CostGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.EntryTypeId, "EntryTypeGuid", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.Type, "ax000_ndx_319");
        builder.HasIndex(x => x.Number, "ax000_ndx_320");
        builder.HasIndex(x => x.AssetItemId, "ax000_ndx_321");
        builder.HasIndex(x => x.Date, "ax000_ndx_322");
        builder.HasIndex(x => x.EntryId, "ax000_ndx_323");
        builder.HasIndex(x => x.BranchId, "ax000_ndx_324");
    }
}
