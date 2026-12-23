using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Accounting/CostCenters مع جداولها.

public class CostCenterConfiguration : IEntityTypeConfiguration<CostCenter>
{
    public void Configure(EntityTypeBuilder<CostCenter> builder)
    {
        builder.ToTable("co000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Debit, "Debit", "float", "(0)");
        builder.Column(x => x.Credit, "Credit", "float", "(0)");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.Number1, "Num1", "float", "(0)");
        builder.Column(x => x.Number2, "Num2", "float", "(0)");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchMask, "branchMask", "bigint", "(0)");
        builder.Column(x => x.IsChangeableRatio, "IsChangeableRatio", "bit", "(0)");

        builder.HasIndex(x => x.Number, "co000_ndx_73");
        builder.HasIndex(x => x.Code, "co000_ndx_74");
        builder.HasIndex(x => x.Name, "co000_ndx_75");
        builder.HasIndex(x => x.ParentId, "co000_ndx_76");
        builder.HasIndex(x => x.BranchMask, "co000_ndx_77");
        builder.HasIndex(x => new { x.Number, x.Id, x.BranchMask }, "co000_Key_0");
    }
}

public class CostCenterItemConfiguration : IEntityTypeConfiguration<CostCenterItem>
{
    public void Configure(EntityTypeBuilder<CostCenterItem> builder)
    {
        builder.ToTable("CostItem000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ItemCostCenterId, "SonGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Rate, "Rate", "float", "(0)");
    }
}

public class DistributionRatioOverrideConfiguration : IEntityTypeConfiguration<DistributionRatioOverride>
{
    public void Configure(EntityTypeBuilder<DistributionRatioOverride> builder)
    {
        builder.ToTable("AccCostNewRatio000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DistributiveId, "PrimaryGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ItemId, "SonGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Ratio, "Ratio", "float", "(0)");
        builder.Column(x => x.ControlDbColumn, "ControlDbColumn", "nvarchar(250)", "''");
        builder.Column(x => x.EntryRelation, "Entry_Rel", "int", "(0)");
        builder.Column(x => x.Debit, "Debit", "int", "(0)");
        builder.Column(x => x.Number, "Number", "int", "(0)");
    }
}
