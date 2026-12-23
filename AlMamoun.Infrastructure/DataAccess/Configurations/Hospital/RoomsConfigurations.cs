using AlMamoun.Domain.Hospital.Rooms;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Hospital/Rooms مع جداولها.

public class PatientStayConfiguration : IEntityTypeConfiguration<PatientStay>
{
    public void Configure(EntityTypeBuilder<PatientStay> builder)
    {
        builder.ToTable("hosStay000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.FileId, "FileGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.StartDate, "StartDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.EndDate, "EndDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Cost, "Cost", "float", "(0)");
        builder.Column(x => x.OtherCost, "OtherCost", "float", "(0)");
        builder.Column(x => x.Discount, "Discount", "float", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.SiteId, "SiteGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.AccountId, "AccGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.IsAuto, "IsAuto", "bit", "(0)");
        builder.Column(x => x.BedId, "BedGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.EntryId, "EntryGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.PersonCount, "PersonCount", "int", "(0)");
    }
}

public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.ToTable("hosReservation000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.AccountId, "AccGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Notes, "Notes", "nvarchar(100)", "''");
        builder.Column(x => x.Status, "Status", "uniqueidentifier", "0x00");
        builder.Column(x => x.State, "State", "int", "(0)");
    }
}

public class ReservationItemConfiguration : IEntityTypeConfiguration<ReservationItem>
{
    public void Configure(EntityTypeBuilder<ReservationItem> builder)
    {
        builder.ToTable("HosReservationDetails000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.SiteId, "SiteGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.PatientId, "PatientGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.FromDate, "FromDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.ToDate, "ToDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Pay, "Pay", "float", "(0)");
        builder.Column(x => x.Discount, "Discount", "float", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(100)", "''");
        builder.Column(x => x.FileId, "FileGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.PayId, "PayGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.IsConfirm, "IsConfirm", "int", "(0)");
        builder.Column(x => x.CancelDate, "CancleDate", "datetime", "'1/1/1980'");
    }
}

public class ReservationStatusConfiguration : IEntityTypeConfiguration<ReservationStatus>
{
    public void Configure(EntityTypeBuilder<ReservationStatus> builder)
    {
        builder.ToTable("HosReservationStatus000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(100)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(100)", "''");
        builder.Column(x => x.SiteStatusId, "SiteStatusGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Notes, "Notes", "nvarchar(100)", "''");
        builder.Column(x => x.Color, "Color", "float", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
    }
}

public class RoomConfiguration : IEntityTypeConfiguration<Room>
{
    public void Configure(EntityTypeBuilder<Room> builder)
    {
        builder.ToTable("hosSite000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.TypeId, "TypeGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.State, "State", "int", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.Status, "Status", "uniqueidentifier", "0x00");
        builder.Column(x => x.Description, "Desc", "nvarchar(100)", "''");

        builder.HasIndex(x => x.Number, "hosSite000_ndx_378");
        builder.HasIndex(x => x.Code, "hosSite000_ndx_379");
    }
}

public class RoomGroupConfiguration : IEntityTypeConfiguration<RoomGroup>
{
    public void Configure(EntityTypeBuilder<RoomGroup> builder)
    {
        builder.ToTable("HosGroupSite000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.Description, "Desc", "nvarchar(100)", "''");
    }
}

public class RoomMaterialConfiguration : IEntityTypeConfiguration<RoomMaterial>
{
    public void Configure(EntityTypeBuilder<RoomMaterial> builder)
    {
        builder.ToTable("hosSiteDetail000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Cost, "Cost", "float", "(0)");
        builder.Column(x => x.MaterialId, "MatGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
    }
}

public class RoomOutOfServiceConfiguration : IEntityTypeConfiguration<RoomOutOfService>
{
    public void Configure(EntityTypeBuilder<RoomOutOfService> builder)
    {
        builder.ToTable("hosSiteOut000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.SiteId, "SiteGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.StartDate, "StartDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.EndDate, "EndDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
    }
}

public class RoomPriceConfiguration : IEntityTypeConfiguration<RoomPrice>
{
    public void Configure(EntityTypeBuilder<RoomPrice> builder)
    {
        builder.ToTable("HosSitePrices000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.SiteTypeId, "SiteTypeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.PeriodId, "PeriodGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Price, "Price", "float", "(0)");
    }
}

public class RoomStatusConfiguration : IEntityTypeConfiguration<RoomStatus>
{
    public void Configure(EntityTypeBuilder<RoomStatus> builder)
    {
        builder.ToTable("HosSiteStatus000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(100)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(100)", "''");
        builder.Column(x => x.Notes, "Notes", "nvarchar(100)", "''");
        builder.Column(x => x.Color, "Color", "float", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.CanUse, "CanUse", "int", "(0)");
        builder.Column(x => x.Type, "Type", "int", "(0)");
    }
}

public class RoomTypeConfiguration : IEntityTypeConfiguration<RoomType>
{
    public void Configure(EntityTypeBuilder<RoomType> builder)
    {
        builder.ToTable("hosSiteType000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.ReservationPer, "ResPer", "nvarchar(250)", "''");
        builder.Column(x => x.Price, "Price", "float", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.MultiPatient, "bMultiPatient", "int", "(0)");
        builder.Column(x => x.PricePolicy, "PricePolicy", "int", "(0)");

        builder.HasIndex(x => x.Number, "hosSiteType000_ndx_375");
        builder.HasIndex(x => x.Code, "hosSiteType000_ndx_376");
        builder.HasIndex(x => x.Name, "hosSiteType000_ndx_377");
    }
}
