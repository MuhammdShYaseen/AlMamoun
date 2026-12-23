using AlMamoun.Domain.Manufacturing.JobOrders;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Manufacturing/JobOrders مع جداولها.

public class DirectLaborAllocationConfiguration : IEntityTypeConfiguration<DirectLaborAllocation>
{
    public void Configure(EntityTypeBuilder<DirectLaborAllocation> builder)
    {
        builder.ToTable("DirectLaborAllocation000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.JobOrder, "JobOrder", "uniqueidentifier", "0x00");
        builder.Column(x => x.Entry, "Entry", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");

        builder.HasIndex(x => x.Number, "DirectLaborAllocation000_ndx_366");
    }
}

public class DirectLaborAllocationItemConfiguration : IEntityTypeConfiguration<DirectLaborAllocationItem>
{
    public void Configure(EntityTypeBuilder<DirectLaborAllocationItem> builder)
    {
        builder.ToTable("DirectLaborAllocationDetail000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.JobOrderDistributedCost, "JobOrderDistributedCost", "uniqueidentifier", "0x00");
        builder.Column(x => x.Employee, "Employee", "uniqueidentifier", "0x00");
        builder.Column(x => x.WorkingHours, "WorkingHours", "float", "(0)");
        builder.Column(x => x.WorkingHourCost, "WorkingHourCost", "float", "(0)");

        builder.HasIndex(x => x.Number, "DirectLaborAllocationDetail000_ndx_367");
    }
}

public class JobOrderConfiguration : IEntityTypeConfiguration<JobOrder>
{
    public void Configure(EntityTypeBuilder<JobOrder> builder)
    {
        builder.ToTable("JobOrder000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.FormId, "FormGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ProductionLine, "ProductionLine", "uniqueidentifier", "0x00");
        builder.Column(x => x.Account, "Account", "uniqueidentifier", "0x00");
        builder.Column(x => x.Store, "Store", "uniqueidentifier", "0x00");
        builder.Column(x => x.PlannedProductionQuantity, "PlannedProductionQty", "float", "(0)");
        builder.Column(x => x.StartDate, "StartDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.EndDate, "EndDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.OperatingMachinesHours, "OperatingMachinesHours", "float", "(0)");
        builder.Column(x => x.ActualProductionQuantity, "ActualProductionQty", "float", "(0)");
        builder.Column(x => x.IsActive, "IsActive", "float", "(0)");
        builder.Column(x => x.Security, "Security", "float", "(0)");
        builder.Column(x => x.InBillId, "InBillGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.GlobalCostsEntry, "GlobalCostsEntry", "uniqueidentifier", "0x00");
        builder.Column(x => x.Branch, "Branch", "uniqueidentifier", "0x00");
        builder.Column(x => x.CostCenterId, "CostCenter", "uniqueidentifier", "0x00");
        builder.Column(x => x.DerivationEntryId, "DerivationEntryGuid", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.Number, "JobOrder000_ndx_365");
    }
}

public class JobOrderTransferConfiguration : IEntityTypeConfiguration<JobOrderTransfer>
{
    public void Configure(EntityTypeBuilder<JobOrderTransfer> builder)
    {
        builder.ToTable("JocTrans000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Security, "Security", "float", "(0)");
        builder.Column(x => x.Source, "Src", "uniqueidentifier", "0x00");
        builder.Column(x => x.Destination, "Dest", "uniqueidentifier", "0x00");
        builder.Column(x => x.Store, "Store", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.InBill, "InBill", "uniqueidentifier", "0x00");
        builder.Column(x => x.InBillType, "InBillType", "uniqueidentifier", "0x00");
        builder.Column(x => x.OutBill, "OutBill", "uniqueidentifier", "0x00");
        builder.Column(x => x.OutBillType, "OutBillType", "uniqueidentifier", "0x00");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");

        builder.HasIndex(x => x.Number, "JocTrans000_ndx_369");
    }
}

public class JobOrderTransferItemConfiguration : IEntityTypeConfiguration<JobOrderTransferItem>
{
    public void Configure(EntityTypeBuilder<JobOrderTransferItem> builder)
    {
        builder.ToTable("JocTransItems000");
        builder.HasKey(x => new { x.TransId, x.MaterialId });
        builder.WithoutPrimaryKey();
        builder.Ignore(x => x.Id);

        builder.Column(x => x.TransId, "TransGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialId, "MatGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
    }
}
