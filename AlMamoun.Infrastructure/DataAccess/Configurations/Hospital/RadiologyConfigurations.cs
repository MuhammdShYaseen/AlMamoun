using AlMamoun.Domain.Hospital.Radiology;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Hospital/Radiology مع جداولها.

public class RadiographyConfiguration : IEntityTypeConfiguration<Radiography>
{
    public void Configure(EntityTypeBuilder<Radiography> builder)
    {
        builder.ToTable("hosRadioGraphy000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(100)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(100)", "''");
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Type, "type", "int", "(0)");
        builder.Column(x => x.Price, "Price", "float", "(0)");
        builder.Column(x => x.Unit, "Unit", "nvarchar(100)", "''");
        builder.Column(x => x.Notes, "Notes", "nvarchar(100)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.CurrencyId, "CurrencyGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.TypeId, "TypeGUID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.Number, "hosRadioGraphy000_ndx_412");
        builder.HasIndex(x => x.Code, "hosRadioGraphy000_ndx_413");
        builder.HasIndex(x => x.Name, "hosRadioGraphy000_ndx_414");
        builder.Children(x => x.Materials, x => x.ParentId);
    }
}

public class RadiographyMaterialConfiguration : IEntityTypeConfiguration<RadiographyMaterial>
{
    public void Configure(EntityTypeBuilder<RadiographyMaterial> builder)
    {
        builder.ToTable("HosRadioGraphyMats000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialId, "MatGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Price, "Price", "float", "(0)");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
        builder.Column(x => x.Description, "Desc", "nvarchar(100)", "''");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Unit, "Unity", "float", "(0)");
        builder.Column(x => x.StoreId, "StoreGUID", "uniqueidentifier", "0x00");
    }
}

public class RadiographyOrderConfiguration : IEntityTypeConfiguration<RadiographyOrder>
{
    public void Configure(EntityTypeBuilder<RadiographyOrder> builder)
    {
        builder.ToTable("hosRadioGraphyOrder000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.FileId, "FileGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.PatientId, "PatientGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AccountId, "AccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Status, "Status", "int", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.PayId, "PayGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DoctorId, "DoctorGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BillId, "BillGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.StatusId, "StatusGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "int", "(0)");
        builder.Column(x => x.BranchId, "Branch", "uniqueidentifier", "0x00");
        builder.Column(x => x.EntryId, "EntryGuid", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.Number, "hosRadioGraphyOrder000_ndx_418");
        builder.HasIndex(x => x.Code, "hosRadioGraphyOrder000_ndx_419");
        builder.Children(x => x.Items, x => x.ParentId);
        builder.Children(x => x.Staff, x => x.ParentId);
    }
}

public class RadiographyOrderItemConfiguration : IEntityTypeConfiguration<RadiographyOrderItem>
{
    public void Configure(EntityTypeBuilder<RadiographyOrderItem> builder)
    {
        builder.ToTable("hosRadioGraphyOrderDetail000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.RadioGraphyId, "RadioGraphyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Result, "Result", "nvarchar(1000)", "''");
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MainRadioGraphy, "MainRadioGraphy", "uniqueidentifier", "0x00");
        builder.Column(x => x.State, "State", "nvarchar(100)", "''");
        builder.Column(x => x.Price, "Price", "float", "(0)");
        builder.Column(x => x.Discount, "Discount", "float", "(0)");

        builder.HasIndex(x => x.Number, "hosRadioGraphyOrderDetail000_ndx_420");
    }
}

public class RadiographyOrderStaffConfiguration : IEntityTypeConfiguration<RadiographyOrderStaff>
{
    public void Configure(EntityTypeBuilder<RadiographyOrderStaff> builder)
    {
        builder.ToTable("HosRadioOrderWorker000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.WorkerId, "WorkerGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Wages, "Wages", "float", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
    }
}

public class RadiographyTemplateConfiguration : IEntityTypeConfiguration<RadiographyTemplate>
{
    public void Configure(EntityTypeBuilder<RadiographyTemplate> builder)
    {
        builder.ToTable("HosRadioGraphyTemplate000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Template, "Template", "nvarchar(1000)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
    }
}

public class RadiographyTypeConfiguration : IEntityTypeConfiguration<RadiographyType>
{
    public void Configure(EntityTypeBuilder<RadiographyType> builder)
    {
        builder.ToTable("hosRadioGraphyType000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(100)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(100)", "''");
        builder.Column(x => x.Notes, "Notes", "nvarchar(100)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");

        builder.HasIndex(x => x.Number, "hosRadioGraphyType000_ndx_415");
        builder.HasIndex(x => x.Code, "hosRadioGraphyType000_ndx_416");
        builder.HasIndex(x => x.Name, "hosRadioGraphyType000_ndx_417");
    }
}
