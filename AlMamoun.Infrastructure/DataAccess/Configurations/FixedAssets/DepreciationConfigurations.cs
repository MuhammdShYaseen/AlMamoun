using AlMamoun.Domain.FixedAssets.Depreciation;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد FixedAssets/Depreciation مع جداولها.

public class DepreciationConfiguration : IEntityTypeConfiguration<Depreciation>
{
    public void Configure(EntityTypeBuilder<Depreciation> builder)
    {
        builder.ToTable("dp000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.ToDate, "ToDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.EntryId, "EntryGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.BranchId, "BranchGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CostCenterId, "CostGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.EntryNumber, "EntryNum", "int", "(0)");
        builder.Column(x => x.CalculationMethod, "CalcMethod", "int", "(0)");
        builder.Column(x => x.AccountId, "AccGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.AccumulatedAccountId, "AccuAccGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialId, "MatGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.GroupId, "GroupGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.StoreId, "StoreGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.EntryType, "EntryType", "uniqueidentifier", "0x00");
        builder.Column(x => x.AssetItemId, "Ad_Guid", "uniqueidentifier", "0x00");
        builder.Column(x => x.SourceId, "SrcGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.IsEntryDetailed, "isEntryDetailed", "bit", "(0)");

        builder.HasIndex(x => x.Date, "dp000_ndx_327");
        builder.HasIndex(x => x.ToDate, "dp000_ndx_328");
        builder.HasIndex(x => x.EntryId, "dp000_ndx_329");
        builder.HasIndex(x => x.BranchId, "dp000_ndx_330");
        builder.Children(x => x.Items, x => x.ParentId);
    }
}

public class DepreciationItemConfiguration : IEntityTypeConfiguration<DepreciationItem>
{
    public void Configure(EntityTypeBuilder<DepreciationItem> builder)
    {
        builder.ToTable("dd000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AssetItemId, "ADGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Value, "Value", "float", "(0)");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.ToDate, "ToDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.CostCenterId, "CostGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Percent, "Percent", "float", "(0)");
        builder.Column(x => x.AddedValue, "AddedVal", "float", "(0)");
        builder.Column(x => x.DeductValue, "DeductVal", "float", "(0)");
        builder.Column(x => x.TotalDepreciation, "TotalDep", "float", "(0)");
        builder.Column(x => x.CurrencyAssetValue, "CurrAssVal", "float", "(0)");
        builder.Column(x => x.ReCalculationValue, "ReCalcVal", "float", "(0)");
        builder.Column(x => x.FromDate, "FromDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.PreviousDepreciation, "PrevDep", "float", "(0)");
        builder.Column(x => x.StoreId, "StoreGUID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.ParentId, "dd000_ndx_331");
        builder.HasIndex(x => x.AssetItemId, "dd000_ndx_332");
    }
}
