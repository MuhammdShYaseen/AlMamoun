using AlMamoun.Domain.Hospital.Surgery;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Hospital/Surgery مع جداولها.

public class SurgeryConfiguration : IEntityTypeConfiguration<Surgery>
{
    public void Configure(EntityTypeBuilder<Surgery> builder)
    {
        builder.ToTable("hosFSurgery000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.FileId, "FileGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BeginDate, "BeginDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.EndDate, "EndDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Description, "Desc", "nvarchar(250)", "''");
        builder.Column(x => x.Temperature, "Tempreture", "float", "(0)");
        builder.Column(x => x.Pressure, "Pressure", "float", "(0)");
        builder.Column(x => x.AnesthesiaStartWay, "NarStartWay", "nvarchar(250)", "''");
        builder.Column(x => x.AnesthesiaTanbeeb, "NarTanbeeb", "nvarchar(250)", "''");
        builder.Column(x => x.AnesthesiaFollowing, "NarFollowing", "nvarchar(250)", "''");
        builder.Column(x => x.AnesthesiaBreathing, "NarBreathing", "int", "(0)");
        builder.Column(x => x.AnesthesiaLiquids, "NarLiquids", "nvarchar(250)", "''");
        builder.Column(x => x.AnesthesiaBlood, "NarBlood", "nvarchar(250)", "''");
        builder.Column(x => x.AnesthesiaStartDate, "NarStartDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.AnesthesiaEndDate, "NarEndDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.Name, "Name", "nvarchar(100)", "''");
        builder.Column(x => x.SiteId, "SiteGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.RoomCost, "RoomCost", "float", "(0)");
        builder.Column(x => x.PatientBillId, "PatientBillGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.SurgeryBillId, "SurgeryBillGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.RoomCostEntryId, "RoomCostEntryGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.WorkersEntryId, "WorkersEntryGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.OperationId, "OperationGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AnesthetistEntryId, "AnesthetistEntryGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");

        builder.HasIndex(x => x.Number, "hosFSurgery000_ndx_387");
        builder.HasIndex(x => x.Name, "hosFSurgery000_ndx_388");
        builder.Children(x => x.Staff, x => x.ParentId);
        builder.Children(x => x.Materials, x => x.ParentId);
    }
}

public class SurgeryMaterialConfiguration : IEntityTypeConfiguration<SurgeryMaterial>
{
    public void Configure(EntityTypeBuilder<SurgeryMaterial> builder)
    {
        builder.ToTable("HosSurgeryMat000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialId, "MatGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Price, "Price", "float", "(0)");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
        builder.Column(x => x.Discount, "Discount", "float", "(0)");
        builder.Column(x => x.Description, "Desc", "nvarchar(250)", "''");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Unit, "Unity", "float", "(0)");
        builder.Column(x => x.CurrencyId, "CurrencyGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.StoreId, "StoreGUID", "uniqueidentifier", "0x00");
    }
}

public class SurgeryStaffConfiguration : IEntityTypeConfiguration<SurgeryStaff>
{
    public void Configure(EntityTypeBuilder<SurgeryStaff> builder)
    {
        builder.ToTable("HosSurgeryWorker000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.WorkerId, "WorkerGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.WorkNature, "WorkNature", "nvarchar(250)", "''");
        builder.Column(x => x.Ratio, "Ratio", "float", "(0)");
        builder.Column(x => x.Income, "Income", "float", "(0)");
        builder.Column(x => x.Description, "Desc", "nvarchar(250)", "''");
    }
}

public class SurgeryTimeCostConfiguration : IEntityTypeConfiguration<SurgeryTimeCost>
{
    public void Configure(EntityTypeBuilder<SurgeryTimeCost> builder)
    {
        builder.ToTable("HosSurgeryTimeCost000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Period, "Period", "float", "(0)");
        builder.Column(x => x.Cost, "Cost", "float", "(0)");
        builder.Column(x => x.TypeId, "TypeGuid", "uniqueidentifier", "0x00");
    }
}

public class SurgeryTypeConfiguration : IEntityTypeConfiguration<SurgeryType>
{
    public void Configure(EntityTypeBuilder<SurgeryType> builder)
    {
        builder.ToTable("hosOperation000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(100)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(100)", "''");
        builder.Column(x => x.Cost, "Cost", "float", "(0)");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.CurrencyId, "CurrencyGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.AccountId, "AccGuid", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.Number, "hosOperation000_ndx_392");
        builder.HasIndex(x => x.Code, "hosOperation000_ndx_393");
        builder.HasIndex(x => x.Name, "hosOperation000_ndx_394");
        builder.HasIndex(x => x.LatinName, "hosOperation000_ndx_395");
    }
}
