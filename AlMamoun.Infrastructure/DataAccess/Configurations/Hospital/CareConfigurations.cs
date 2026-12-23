using AlMamoun.Domain.Hospital.Care;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Hospital/Care مع جداولها.

public class ClinicalTestConfiguration : IEntityTypeConfiguration<ClinicalTest>
{
    public void Configure(EntityTypeBuilder<ClinicalTest> builder)
    {
        builder.ToTable("hosClinicalTests000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.FileId, "FileGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.TestId, "TestGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.DoctorId, "DoctorGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Result, "Result", "nvarchar(250)", "''");
    }
}

public class ConsultationConfiguration : IEntityTypeConfiguration<Consultation>
{
    public void Configure(EntityTypeBuilder<Consultation> builder)
    {
        builder.ToTable("hosCons000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.FileId, "FileGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DoctorId, "DoctorGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Cost, "Cost", "float", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");

        builder.HasIndex(x => x.Number, "hosCons000_ndx_384");
    }
}

public class DailyFollowUpConfiguration : IEntityTypeConfiguration<DailyFollowUp>
{
    public void Configure(EntityTypeBuilder<DailyFollowUp> builder)
    {
        builder.ToTable("hosFDailyFollowing000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.FileId, "FileGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.WorkerId, "WorkerGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Therapy, "Therapy", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.Type, "Type", "int", "(0)");

        builder.HasIndex(x => x.Number, "hosFDailyFollowing000_ndx_400");
    }
}

public class MedicalServiceConfiguration : IEntityTypeConfiguration<MedicalService>
{
    public void Configure(EntityTypeBuilder<MedicalService> builder)
    {
        builder.ToTable("hosGeneralOperation000");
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
        builder.Column(x => x.AccountId, "AccGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.WorkerFee, "WorkerFee", "float", "(0)");

        builder.HasIndex(x => x.Number, "hosGeneralOperation000_ndx_396");
        builder.HasIndex(x => x.Code, "hosGeneralOperation000_ndx_397");
        builder.HasIndex(x => x.Name, "hosGeneralOperation000_ndx_398");
        builder.HasIndex(x => x.LatinName, "hosGeneralOperation000_ndx_399");
    }
}

public class PatientConsumptionConfiguration : IEntityTypeConfiguration<PatientConsumption>
{
    public void Configure(EntityTypeBuilder<PatientConsumption> builder)
    {
        builder.ToTable("hosConsumedMaster000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.FileId, "FileGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(100)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.BillId, "BillGuid", "uniqueidentifier", "0x00");

        builder.Children(x => x.Items, x => x.ParentId);
    }
}

public class PatientConsumptionItemConfiguration : IEntityTypeConfiguration<PatientConsumptionItem>
{
    public void Configure(EntityTypeBuilder<PatientConsumptionItem> builder)
    {
        builder.ToTable("hosConsumed000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.FileId, "FileGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialId, "MatGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.Price, "Price", "float", "(0)");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
        builder.Column(x => x.Discount, "Discount", "float", "(0)");
        builder.Column(x => x.StoreId, "StoreGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Unit, "Unity", "float", "(0)");
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
    }
}

public class PatientServiceConfiguration : IEntityTypeConfiguration<PatientService>
{
    public void Configure(EntityTypeBuilder<PatientService> builder)
    {
        builder.ToTable("hosGeneralTest000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.FileId, "FileGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.OperationId, "OperationGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Cost, "Cost", "float", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.Discount, "Discount", "float", "(0)");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Result, "Result", "nvarchar(250)", "''");
        builder.Column(x => x.AccountId, "AccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.EntryId, "EntryGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.WorkerId, "WorkerGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.WorkerFee, "WorkerFee", "float", "(0)");
        builder.Column(x => x.CurrencyId, "CurrencyGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");

        builder.HasIndex(x => x.Number, "hosGeneralTest000_ndx_385");
    }
}

public class TreatmentDoseConfiguration : IEntityTypeConfiguration<TreatmentDose>
{
    public void Configure(EntityTypeBuilder<TreatmentDose> builder)
    {
        builder.ToTable("HosTreatmentPlanDetails000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.StoreId, "StoreGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialId, "MatGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
        builder.Column(x => x.WorkerId, "WorkerGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.DoseTime, "DoseTime", "datetime", "'1/1/1980'");
        builder.Column(x => x.ActualDoseTime, "ActualDoseTime", "datetime", "'1/1/1980'");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Status, "Status", "int", "(0)");
        builder.Column(x => x.Dose, "Dose", "float", "(0)");
        builder.Column(x => x.Unit, "unity", "int", "(0)");
    }
}

public class TreatmentPlanConfiguration : IEntityTypeConfiguration<TreatmentPlan>
{
    public void Configure(EntityTypeBuilder<TreatmentPlan> builder)
    {
        builder.ToTable("HosTreatmentPlan000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.FileId, "FileGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialId, "MatGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Dose, "Dose", "float", "(0)");
        builder.Column(x => x.Every, "Every", "float", "(0)");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
        builder.Column(x => x.StartTime, "StartTime", "datetime", "'1/1/1980'");
        builder.Column(x => x.Priority, "Priority", "int", "(0)");
        builder.Column(x => x.Status, "Status", "int", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.DoseTime, "DoseTime", "datetime", "'1/1/1980'");
        builder.Column(x => x.StoreId, "StoreGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Branch, "Branch", "uniqueidentifier", "0x00");
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.BillId, "BillGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Unit, "unity", "int", "(0)");

        builder.HasIndex(x => x.Number, "HosTreatmentPlan000_ndx_429");
        builder.Children(x => x.Doses, x => x.ParentId);
    }
}

public class VitalObservationConfiguration : IEntityTypeConfiguration<VitalObservation>
{
    public void Configure(EntityTypeBuilder<VitalObservation> builder)
    {
        builder.ToTable("hosObservation000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.FileId, "FileGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Bp, "Bp", "nvarchar(100)", "''");
        builder.Column(x => x.Pulse, "Pulse", "nvarchar(100)", "''");
        builder.Column(x => x.Temperature, "Tempreture", "float", "(0)");
        builder.Column(x => x.Water, "Water", "float", "(0)");
        builder.Column(x => x.Serum, "Serum", "float", "(0)");
        builder.Column(x => x.Exp, "Exp", "float", "(0)");
        builder.Column(x => x.Dejection, "Dejection", "nvarchar(100)", "''");
        builder.Column(x => x.Vomit, "Vomit", "nvarchar(100)", "''");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.NurseId, "NurseGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Security, "Security", "int", "(0)");

        builder.HasIndex(x => x.Number, "hosObservation000_ndx_386");
    }
}
