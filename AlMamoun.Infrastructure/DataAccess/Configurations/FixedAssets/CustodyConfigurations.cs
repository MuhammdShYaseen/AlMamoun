using AlMamoun.Domain.FixedAssets.Custody;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد FixedAssets/Custody مع جداولها.

public class AssetCustodyFormConfiguration : IEntityTypeConfiguration<AssetCustodyForm>
{
    public void Configure(EntityTypeBuilder<AssetCustodyForm> builder)
    {
        builder.ToTable("AssetPossessionsForm000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.Employee, "Employee", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchId, "Branch", "uniqueidentifier", "0x00");
        builder.Column(x => x.OperationType, "OperationType", "int", "(0)");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Number2, "Number2", "int", "(0)");
    }
}

public class AssetCustodyFormItemConfiguration : IEntityTypeConfiguration<AssetCustodyFormItem>
{
    public void Configure(EntityTypeBuilder<AssetCustodyFormItem> builder)
    {
        builder.ToTable("AssetPossessionsFormItem000");
        builder.HasKey(x => new { x.ParentId, x.AssetId }).IsClustered(true);
        builder.Ignore(x => x.Id);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.AssetId, "AssetGuid", "uniqueidentifier", "0x00", nullable: false);
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00", nullable: false);
    }
}

public class AssetCustodyOpeningConfiguration : IEntityTypeConfiguration<AssetCustodyOpening>
{
    public void Configure(EntityTypeBuilder<AssetCustodyOpening> builder)
    {
        builder.ToTable("AssetStartDatePossessions000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.IsTransferred, "IsTransfered", "bit", "(0)");
    }
}

public class AssetEmployeeConfiguration : IEntityTypeConfiguration<AssetEmployee>
{
    public void Configure(EntityTypeBuilder<AssetEmployee> builder)
    {
        builder.ToTable("AssetEmployee000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.BranchId, "BranchGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Phone, "Phone", "nvarchar(250)", "''");
        builder.Column(x => x.Address, "Address", "nvarchar(250)", "''");
    }
}

public class AssetUsageContractConfiguration : IEntityTypeConfiguration<AssetUsageContract>
{
    public void Configure(EntityTypeBuilder<AssetUsageContract> builder)
    {
        builder.ToTable("AssetUtilizeContract000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Customer, "Customer", "uniqueidentifier", "0x00");
        builder.Column(x => x.Asset, "Asset", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.CloseDate, "CloseDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.IsCloseDateActive, "IsCloseDateActive", "bit", "(0)");
        builder.Column(x => x.SourceStore, "SourceStore", "uniqueidentifier", "0x00");
        builder.Column(x => x.DestinationStore, "DestinationStore", "uniqueidentifier", "0x00");
        builder.Column(x => x.Branch, "Branch", "uniqueidentifier", "0x00");
        builder.Column(x => x.OutBillType, "OutBillType", "uniqueidentifier", "0x00");
        builder.Column(x => x.InBillType, "InBillType", "uniqueidentifier", "0x00");
        builder.Column(x => x.OutBillId, "OutBillGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.InBillId, "InBillGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ClosureOutBillId, "ClosureOutBillGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ClosureInBillId, "ClosureInBillGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
    }
}
