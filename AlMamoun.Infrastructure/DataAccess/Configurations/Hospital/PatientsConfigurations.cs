using AlMamoun.Domain.Hospital.Patients;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Hospital/Patients مع جداولها.

public class GuestCompanionConfiguration : IEntityTypeConfiguration<GuestCompanion>
{
    public void Configure(EntityTypeBuilder<GuestCompanion> builder)
    {
        builder.ToTable("HosGuestCompanion000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Name, "Name", "nvarchar(100)", "''");
        builder.Column(x => x.BirthDate, "BirthDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.IdentityNumber, "Id", "nvarchar(100)", "''");
    }
}

public class HabitConfiguration : IEntityTypeConfiguration<Habit>
{
    public void Configure(EntityTypeBuilder<Habit> builder)
    {
        builder.ToTable("hosHabits000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(100)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(100)", "''");
    }
}

public class HospitalEmployeeConfiguration : IEntityTypeConfiguration<HospitalEmployee>
{
    public void Configure(EntityTypeBuilder<HospitalEmployee> builder)
    {
        builder.ToTable("hosEmployee000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.PersonId, "PersonGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Speciality, "Speciality", "nvarchar(100)", "''");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.WorkNature, "WorkNature", "int", "(0)");
        builder.Column(x => x.AccountId, "AccGUID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.Number, "hosEmployee000_ndx_383");
    }
}

public class HospitalLookupConfiguration : IEntityTypeConfiguration<HospitalLookup>
{
    public void Configure(EntityTypeBuilder<HospitalLookup> builder)
    {
        builder.ToTable("HosMiniCard000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(100)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(100)", "''");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.Type, "Type", "int", "(0)");
    }
}

public class HospitalPersonConfiguration : IEntityTypeConfiguration<HospitalPerson>
{
    public void Configure(EntityTypeBuilder<HospitalPerson> builder)
    {
        builder.ToTable("hosPerson000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.FatherName, "FatherName", "nvarchar(250)", "''");
        builder.Column(x => x.MotherName, "MotherName", "nvarchar(250)", "''");
        builder.Column(x => x.Nationality, "Nation", "nvarchar(250)", "''");
        builder.Column(x => x.Job, "Job", "nvarchar(250)", "''");
        builder.Column(x => x.Tel1, "Tel1", "nvarchar(250)", "''");
        builder.Column(x => x.Tel2, "Tel2", "nvarchar(250)", "''");
        builder.Column(x => x.Tel3, "Tel3", "nvarchar(250)", "''");
        builder.Column(x => x.Address, "Address", "nvarchar(250)", "''");
        builder.Column(x => x.IdentityCard, "IDCard", "nvarchar(250)", "''");
        builder.Column(x => x.IdentityDate, "IDDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.IdentityPlace, "IDPlace", "nvarchar(250)", "''");
        builder.Column(x => x.BirthDate, "BirthDay", "datetime", "'1/1/1980'");
        builder.Column(x => x.BirthPlace, "BirthPlace", "nvarchar(250)", "''");
        builder.Column(x => x.WebSite, "WebSite", "nvarchar(250)", "''");
        builder.Column(x => x.Email, "Email", "nvarchar(250)", "''");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Note, "Note", "nvarchar(250)", "''");

        builder.HasIndex(x => x.Number, "hosPerson000_ndx_380");
        builder.HasIndex(x => x.Code, "hosPerson000_ndx_381");
        builder.HasIndex(x => x.Name, "hosPerson000_ndx_382");
    }
}

public class InsuranceCategoryConfiguration : IEntityTypeConfiguration<InsuranceCategory>
{
    public void Configure(EntityTypeBuilder<InsuranceCategory> builder)
    {
        builder.ToTable("hosInsuranceCategoryCard000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.InsuranceId, "InsuranceGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaxAmount, "MaxAmount", "float", "(0)");
        builder.Column(x => x.Note, "Note", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");

        builder.HasIndex(x => x.Number, "hosInsuranceCategoryCard000_ndx_426");
        builder.HasIndex(x => x.Code, "hosInsuranceCategoryCard000_ndx_427");
        builder.HasIndex(x => x.Name, "hosInsuranceCategoryCard000_ndx_428");
    }
}

public class InsuranceCompanyConfiguration : IEntityTypeConfiguration<InsuranceCompany>
{
    public void Configure(EntityTypeBuilder<InsuranceCompany> builder)
    {
        builder.ToTable("hosInsuranceCard000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Address, "Address", "nvarchar(250)", "''");
        builder.Column(x => x.Phone, "Phone", "nvarchar(250)", "''");
        builder.Column(x => x.AccountId, "AccGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Security, "Security", "int", "(0)");

        builder.HasIndex(x => x.Number, "hosInsuranceCard000_ndx_423");
        builder.HasIndex(x => x.Code, "hosInsuranceCard000_ndx_424");
        builder.HasIndex(x => x.Name, "hosInsuranceCard000_ndx_425");
    }
}

public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.ToTable("hosPatient000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Weight, "weight", "int", "(0)");
        builder.Column(x => x.Length, "length", "int", "(0)");
        builder.Column(x => x.Skull, "skull", "int", "(0)");
        builder.Column(x => x.Blood, "Blood", "nvarchar(100)", "''");
        builder.Column(x => x.MedicineSens, "MedSens", "nvarchar(250)", "''");
        builder.Column(x => x.AlmSens, "AlmSens", "nvarchar(250)", "''");
        builder.Column(x => x.Brothers, "Brothers", "nvarchar(250)", "''");
        builder.Column(x => x.OtherRelations, "OtherRelations", "nvarchar(100)", "''");
        builder.Column(x => x.PreviousJob, "PrevJob", "nvarchar(100)", "''");
        builder.Column(x => x.Smoke, "Smoke", "int", "(0)");
        builder.Column(x => x.Drink, "Drink", "int", "(0)");
        builder.Column(x => x.Habits, "Habits", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.PersonId, "PersonGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Kind, "Kind", "nvarchar(100)", "''");
        builder.Column(x => x.Gender, "Gender", "int", "(0)");
        builder.Column(x => x.PictureId, "PictureGUID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.Number, "hosPatient000_ndx_389");
        builder.HasIndex(x => x.Code, "hosPatient000_ndx_390");
    }
}

public class PatientAccountConfiguration : IEntityTypeConfiguration<PatientAccount>
{
    public void Configure(EntityTypeBuilder<PatientAccount> builder)
    {
        builder.ToTable("hosPatientAccounts000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.PatientId, "PatientGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.AccountId, "AccGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Ratio, "Ratio", "float", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");

        builder.HasIndex(x => x.Number, "hosPatientAccounts000_ndx_391");
    }
}

public class PatientFileConfiguration : IEntityTypeConfiguration<PatientFile>
{
    public void Configure(EntityTypeBuilder<PatientFile> builder)
    {
        builder.ToTable("hosPFile000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.SiteId, "SiteGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Class, "Class", "uniqueidentifier", "0x00");
        builder.Column(x => x.PatientId, "PatientGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DoctorId, "DoctorGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MealType, "MealType", "nvarchar(100)", "''");
        builder.Column(x => x.DateIn, "DateIn", "datetime", "'1/1/1980'");
        builder.Column(x => x.DateOut, "DateOut", "datetime", "'1/1/1980'");
        builder.Column(x => x.InitialDiagnosis, "InitDiag", "nvarchar(250)", "''");
        builder.Column(x => x.EntranceType, "EntranceType", "bit", "(0)");
        builder.Column(x => x.Accompanying, "Accompanying", "bit", "(0)");
        builder.Column(x => x.PoliceNo, "PoliceNo", "nvarchar(100)", "''");
        builder.Column(x => x.PoliceDate, "PoliceDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.GuarantorId, "GuarantorGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.GRelation, "GRelation", "nvarchar(100)", "''");
        builder.Column(x => x.CostCenterId, "CostGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Status, "Status", "int", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.AccountId, "AccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MedicineConsEntryId, "MedConsEntryGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ConsumedBillId, "ConsumedBillGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BedId, "BedGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.FirstStayId, "FirstStayGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchId, "Branch", "uniqueidentifier", "0x00");
        builder.Column(x => x.ReservationId, "ReservationGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ClinicalTestSecurity, "ClinicalTestSecurity", "int", "(0)");
        builder.Column(x => x.StaySecurity, "StaySecurity", "int", "(0)");
        builder.Column(x => x.GeneralOperationSecurity, "GeneralOperationSecurity", "int", "(0)");
        builder.Column(x => x.MedicineConsSecurity, "MedConsSecurity", "int", "(0)");
        builder.Column(x => x.DoctorFollowingSecurity, "DoctorFollowingSecurity", "int", "(0)");
        builder.Column(x => x.NurseFollowingSecurity, "NurseFollowingSecurity", "int", "(0)");
        builder.Column(x => x.ConsumedSecurity, "ConsumedSecurity", "int", "(0)");
        builder.Column(x => x.FileType, "FileType", "int", "(0)");
        builder.Column(x => x.FileNotes, "FileNotes", "nvarchar(250)", "''");

        builder.HasIndex(x => x.Number, "hosPFile000_ndx_401");
        builder.HasIndex(x => x.Code, "hosPFile000_ndx_402");
    }
}

public class PatientHabitConfiguration : IEntityTypeConfiguration<PatientHabit>
{
    public void Configure(EntityTypeBuilder<PatientHabit> builder)
    {
        builder.ToTable("hosPatientHabits000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.PatientId, "PatientGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.HabitId, "HabitGUID", "uniqueidentifier", "0x00");
    }
}
