using AlMamoun.Domain.Manufacturing.Forms;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Manufacturing/Forms مع جداولها.

public class FormAlternativeMaterialConfiguration : IEntityTypeConfiguration<FormAlternativeMaterial>
{
    public void Configure(EntityTypeBuilder<FormAlternativeMaterial> builder)
    {
        builder.ToTable("AltMat000");
        builder.HasKey(x => new { x.AlternativeMaterialId, x.MaterialId, x.FormId }).IsClustered(true);
        builder.Ignore(x => x.Id);

        builder.Column(x => x.AlternativeMaterialId, "AltMatGuid", "uniqueidentifier", "0x00", nullable: false);
        builder.Column(x => x.MaterialId, "MatGuid", "uniqueidentifier", "0x00", nullable: false);
        builder.Column(x => x.FormId, "FormGuid", "uniqueidentifier", "0x00", nullable: false);

        builder.HasIndex(x => x.FormId, "AltMat000_ndx_360");
    }
}

public class FormMachineConfiguration : IEntityTypeConfiguration<FormMachine>
{
    public void Configure(EntityTypeBuilder<FormMachine> builder)
    {
        builder.ToTable("ManMachines000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.MachineId, "MachineGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ExecutionTime, "ExcutionTime", "float", "(0)");
        builder.Column(x => x.CostPerHour, "CostPerHour", "float", "(0)");
        builder.Column(x => x.Note, "Note", "nvarchar(250)", "''");
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.MachineName, "MachineName", "nvarchar(250)", "''");

        builder.HasIndex(x => x.MachineId, "ManMachines000_ndx_361");
    }
}

public class FormWorkerConfiguration : IEntityTypeConfiguration<FormWorker>
{
    public void Configure(EntityTypeBuilder<FormWorker> builder)
    {
        builder.ToTable("ManWorker000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.WorkerId, "WorkerGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.RequiredTime, "ReqTime", "float", "(0)");
        builder.Column(x => x.Cost, "Cost", "float", "(0)");
        builder.Column(x => x.CurrencyId, "CurGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Note, "Note", "nvarchar(250)", "''");
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.WorkerId, "ManWorker000_ndx_362");
    }
}

public class ManufacturingFormConfiguration : IEntityTypeConfiguration<ManufacturingForm>
{
    public void Configure(EntityTypeBuilder<ManufacturingForm> builder)
    {
        builder.ToTable("FM000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.Designer, "Designer", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.BranchMask, "branchMask", "bigint", "(0)");
        builder.Column(x => x.ParentForm, "ParentForm", "uniqueidentifier", "0x00");
        builder.Column(x => x.StandardTime, "StandardTime", "float", "(0)");
        builder.Column(x => x.IsHideForm, "IsHideForm", "int", "(0)");

        builder.HasIndex(x => x.Number, "FM000_ndx_337");
        builder.HasIndex(x => x.Code, "FM000_ndx_338");
        builder.HasIndex(x => x.Name, "FM000_ndx_339");
        builder.Children(x => x.Machines, x => x.ParentId);
        builder.Children(x => x.Workers, x => x.ParentId);
    }
}

public class WorkerConfiguration : IEntityTypeConfiguration<Worker>
{
    public void Configure(EntityTypeBuilder<Worker> builder)
    {
        builder.ToTable("Workers000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Code, "Code", "nvarchar(250)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.CostPerHour, "CostPerHour", "float", "(0)");
        builder.Column(x => x.SecLevel, "SecLevel", "int", "(0)");

        builder.HasIndex(x => x.Number, "Workers000_ndx_363");
    }
}
