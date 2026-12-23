using AlMamoun.Domain.FixedAssets.Transfers;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد FixedAssets/Transfers مع جداولها.

public class AssetDisposalConfiguration : IEntityTypeConfiguration<AssetDisposal>
{
    public void Configure(EntityTypeBuilder<AssetDisposal> builder)
    {
        builder.ToTable("assetExclude000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.AccountId, "AccGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.BranchId, "BranchGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.StoreId, "StoreGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Notes, "Notes", "nvarchar(100)", "''");
        builder.Column(x => x.BillId, "BillGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CostCenterId, "CostGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CustomerId, "CustomerGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.EntryId, "EntryGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.BillTypeId, "BillTypeGuid", "uniqueidentifier", "0x00");

        builder.Children(x => x.Items, x => x.ParentId);
    }
}

public class AssetDisposalItemConfiguration : IEntityTypeConfiguration<AssetDisposalItem>
{
    public void Configure(EntityTypeBuilder<AssetDisposalItem> builder)
    {
        builder.ToTable("assetExcludeDetails000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.AssetItemId, "adGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CostCenterId, "costGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.StoreId, "storeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.Price, "Price", "float", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(100)", "''");
    }
}

public class AssetTransferConfiguration : IEntityTypeConfiguration<AssetTransfer>
{
    public void Configure(EntityTypeBuilder<AssetTransfer> builder)
    {
        builder.ToTable("assTransferHeader000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.BranchSource, "BranchSource", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchDestination, "BranchDestination", "uniqueidentifier", "0x00");
        builder.Column(x => x.CostCenterSource, "CostCenterSource", "uniqueidentifier", "0x00");
        builder.Column(x => x.CostCenterDestination, "CostCenterDestination", "uniqueidentifier", "0x00");
        builder.Column(x => x.DateOut, "DateOut", "datetime", "'1/1/1980'");
        builder.Column(x => x.DateIn, "DateIn", "datetime", "'1/1/1980'");
        builder.Column(x => x.StoreDestination, "StoreDestination", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.Note, "Note", "nvarchar(100)", "''");
        builder.Column(x => x.OutBillId, "OutbuGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.OutBillTypeId, "OutbuTypeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.InBillId, "InbuGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.InBillTypeId, "InbuTypeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.OutEntryId, "EntryGuidOut", "uniqueidentifier", "0x00");
        builder.Column(x => x.InEntryId, "EntryGuidIn", "uniqueidentifier", "0x00");
        builder.Column(x => x.MediatorAccountId, "MidAccGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CustomerAccount, "CustemerAccount", "uniqueidentifier", "0x00");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.SourceEntryType, "SrcEntryType", "uniqueidentifier", "0x00");
        builder.Column(x => x.DestinationEntryType, "DesEntryType", "uniqueidentifier", "0x00");
        builder.Column(x => x.SourceEntryParent, "SrcEntryParent", "uniqueidentifier", "0x00");
        builder.Column(x => x.DestinationEntryParent, "DesEntryParent", "uniqueidentifier", "0x00");

        builder.Children(x => x.Items, x => x.ParentId);
    }
}

public class AssetTransferItemConfiguration : IEntityTypeConfiguration<AssetTransferItem>
{
    public void Configure(EntityTypeBuilder<AssetTransferItem> builder)
    {
        builder.ToTable("assTransferDetails000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AssetItemId, "adGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.SourceStore, "SourceStore", "uniqueidentifier", "0x00");
        builder.Column(x => x.DestinationStore, "DestinationStore", "uniqueidentifier", "0x00");
        builder.Column(x => x.SourceCost, "SourceCost", "uniqueidentifier", "0x00");
        builder.Column(x => x.DestinationCost, "DestinationCost", "uniqueidentifier", "0x00");
        builder.Column(x => x.AssetValue, "AssVal", "float", "(0)");
        builder.Column(x => x.AssetDepreciation, "AssDep", "float", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(100)", "''");
    }
}

public class AssetTransferReportConfiguration : IEntityTypeConfiguration<AssetTransferReport>
{
    public void Configure(EntityTypeBuilder<AssetTransferReport> builder)
    {
        builder.ToTable("assTransferReportHeader000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.AssetId, "AssGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.SourceBranch, "SourceBranch", "uniqueidentifier", "0x00");
        builder.Column(x => x.SourceStore, "SourceStore", "uniqueidentifier", "0x00");
        builder.Column(x => x.DestinationBranch, "DestinationBranch", "uniqueidentifier", "0x00");
        builder.Column(x => x.DestinationStore, "DestinationStore", "uniqueidentifier", "0x00");
        builder.Column(x => x.FromDate, "FromDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.ToDate, "ToDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.MediatorAccountId, "MidAccGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.DestinationMediatorAccountId, "MidAccDesGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.IncludeAllCostCenters, "IncludeAllCostCenters", "int", "(0)");
        builder.Column(x => x.EntryTypeId, "EntryTypeGuid", "uniqueidentifier", "0x00");
    }
}

public class AssetTransferReportEntryConfiguration : IEntityTypeConfiguration<AssetTransferReportEntry>
{
    public void Configure(EntityTypeBuilder<AssetTransferReportEntry> builder)
    {
        builder.ToTable("assTransferReportEntries000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.SourceEntryId, "EntryGuidSource", "uniqueidentifier", "0x00");
        builder.Column(x => x.SourceBranchId, "BranchGuidSource", "uniqueidentifier", "0x00");
        builder.Column(x => x.DestinationEntryId, "EntryGuidDestination", "uniqueidentifier", "0x00");
        builder.Column(x => x.DestinationBranchId, "BranchGuidDestination", "uniqueidentifier", "0x00");
    }
}

public class AssetTransferReportItemConfiguration : IEntityTypeConfiguration<AssetTransferReportItem>
{
    public void Configure(EntityTypeBuilder<AssetTransferReportItem> builder)
    {
        builder.ToTable("assTransferReportDetails000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AssetId, "AssGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.SourceBranch, "SourceBranch", "uniqueidentifier", "0x00");
        builder.Column(x => x.SourceStore, "SourceStore", "uniqueidentifier", "0x00");
        builder.Column(x => x.DestinationStore, "DestinationStore", "uniqueidentifier", "0x00");
        builder.Column(x => x.DestinationBranch, "DestinationBranch", "uniqueidentifier", "0x00");
        builder.Column(x => x.AssetDepreciation, "AssDep", "float", "(0)");
        builder.Column(x => x.LastDepreciationDate, "LastDepDate", "datetime", "'1/1/1980'");
    }
}
