using AlMamoun.Domain.Settings;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Settings مع جداولها.

public class ComputerOptionConfiguration : IEntityTypeConfiguration<ComputerOption>
{
    public void Configure(EntityTypeBuilder<ComputerOption> builder)
    {
        builder.ToTable("PcOP000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.CompName, "CompName", "nvarchar(250)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.Value, "Value", "nvarchar(250)", "''");

        builder.HasIndex(x => x.Id, "PcOP000_ndx_297");
    }
}

public class DatabaseGroupConfiguration : IEntityTypeConfiguration<DatabaseGroup>
{
    public void Configure(EntityTypeBuilder<DatabaseGroup> builder)
    {
        builder.ToTable("dbc");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false);
        builder.Column(x => x.Name, "Name", "nvarchar(128)", "''", nullable: false);
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(128)", "''", nullable: false);
        builder.Column(x => x.Description, "Description", "nvarchar(2000)", "''", nullable: false);
        builder.Column(x => x.LatinDescription, "LatinDescription", "nvarchar(2000)", "''", nullable: false);
    }
}

public class DatabaseGroupExcludedEntryConfiguration : IEntityTypeConfiguration<DatabaseGroupExcludedEntry>
{
    public void Configure(EntityTypeBuilder<DatabaseGroupExcludedEntry> builder)
    {
        builder.ToTable("dbcdd");
        builder.HasKey(x => new { x.ParentId, x.JournalEntryId }).IsClustered(true);
        builder.Ignore(x => x.Id);

        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", nullable: false);
        builder.Column(x => x.JournalEntryId, "EntryGUID", "uniqueidentifier", nullable: false);

        builder.HasOne<DatabaseGroupItem>().WithMany().HasForeignKey(x => x.ParentId)
            .HasConstraintName("FK_dbcdd_dbcd").OnDelete(DeleteBehavior.Cascade).HasAnnotation(SchemaMapping.RealForeignKey, true);
    }
}

public class DatabaseGroupItemConfiguration : IEntityTypeConfiguration<DatabaseGroupItem>
{
    public void Configure(EntityTypeBuilder<DatabaseGroupItem> builder)
    {
        builder.ToTable("dbcd");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.DatabaseGroupId, "ParentGUID", "uniqueidentifier", nullable: false);
        builder.Column(x => x.DatabaseId, "dbid", "int", nullable: false);
        builder.Column(x => x.Order, "order", "int", "(0)", nullable: false);
        builder.Column(x => x.ExcludeEntries, "ExcludeEntries", "bit", "(0)", nullable: false);
        builder.Column(x => x.ExcludeFirstPeriodBills, "ExcludeFPBills", "bit", "(0)", nullable: false);

        builder.HasOne<DatabaseGroup>().WithMany().HasForeignKey(x => x.DatabaseGroupId)
            .HasConstraintName("FK_dbcd_dbc").OnDelete(DeleteBehavior.Cascade).HasAnnotation(SchemaMapping.RealForeignKey, true);
    }
}

public class FileOptionConfiguration : IEntityTypeConfiguration<FileOption>
{
    public void Configure(EntityTypeBuilder<FileOption> builder)
    {
        builder.ToTable("FileOP000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.Value, "Value", "nvarchar(250)", "''");

        builder.HasIndex(x => x.Id, "FileOP000_ndx_295");
    }
}

public class FontConfiguration : IEntityTypeConfiguration<Font>
{
    public void Configure(EntityTypeBuilder<Font> builder)
    {
        builder.ToTable("fn000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.Height, "Height", "int", "(0)");
        builder.Column(x => x.Width, "Width", "int", "(0)");
        builder.Column(x => x.Escapement, "Escapement", "int", "(0)");
        builder.Column(x => x.Orientation, "Orientation", "int", "(0)");
        builder.Column(x => x.Weight, "Weight", "int", "(0)");
        builder.Column(x => x.Italic, "Italic", "int", "(0)");
        builder.Column(x => x.Underline, "Underline", "int", "(0)");
        builder.Column(x => x.StrikeOut, "StrikeOut", "int", "(0)");
        builder.Column(x => x.CharSet, "CharSet", "int", "(0)");
        builder.Column(x => x.OutPrecision, "OutPrecision", "int", "(0)");
        builder.Column(x => x.ClipPrecision, "ClipPrecision", "int", "(0)");
        builder.Column(x => x.Quality, "Quality", "int", "(0)");
        builder.Column(x => x.PitchAndFamily, "PitchAndFamily", "int", "(0)");
        builder.Column(x => x.Color, "Color", "int", "(0)");
    }
}

public class LinkedFileConfiguration : IEntityTypeConfiguration<LinkedFile>
{
    public void Configure(EntityTypeBuilder<LinkedFile> builder)
    {
        builder.ToTable("MultiFiles000");
        builder.HasKey(x => x.DatabaseId).IsClustered(true);
        builder.Ignore(x => x.Id);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.DatabaseId, "dbID", "int", "(0)", nullable: false);
        builder.Column(x => x.DbName, "DBName", "nvarchar(100)", "''");
        builder.Column(x => x.StartDate, "StartDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.EndDate, "EndDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.FileName, "FileName", "nvarchar(100)", "''");
        builder.Column(x => x.FileLatinName, "FileLatinName", "nvarchar(100)", "''");
        builder.Column(x => x.ServerName, "ServerName", "nvarchar(100)", "''");
    }
}

public class MaintenanceLogConfiguration : IEntityTypeConfiguration<MaintenanceLog>
{
    public void Configure(EntityTypeBuilder<MaintenanceLog> builder)
    {
        builder.ToTable("MaintenanceLog000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.StartLogTime, "StartLogTime", "datetime", "getdate()");
        builder.Column(x => x.EndLogTime, "EndLogTime", "datetime", "'1/1/1980'");
        builder.Column(x => x.SequenceNumber, "Id", "int", "(0)");
        builder.Column(x => x.Parameters, "Parameters", "ntext", "''");
        builder.Column(x => x.UserId, "UserGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Computer, "Computer", "nvarchar(250)", "host_name()");
        builder.Column(x => x.CloseReason, "CloseReason", "nvarchar(250)", "''");

        builder.Children(x => x.Items, x => x.ParentId);
    }
}

public class MaintenanceLogItemConfiguration : IEntityTypeConfiguration<MaintenanceLogItem>
{
    public void Configure(EntityTypeBuilder<MaintenanceLogItem> builder)
    {
        builder.ToTable("MaintenanceLogItem000");
        builder.HasKey(x => x.Id).IsClustered(false);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Severity, "Severity", "tinyint", "(0)");
        builder.Column(x => x.LogTime, "LogTime", "datetime", "'1/1/1980'");
        builder.Column(x => x.ErrorSourceId1, "ErrorSourceGUID1", "uniqueidentifier", "0x00");
        builder.Column(x => x.ErrorSourceType1, "ErrorSourceType1", "int", "(0)");
        builder.Column(x => x.ErrorSourceId2, "ErrorSourceGUID2", "uniqueidentifier", "0x00");
        builder.Column(x => x.ErrorSourceType2, "ErrorSourceType2", "int", "(0)");
        builder.Column(x => x.Notes, "Notes", "ntext", "''");
    }
}

public class OptionConfiguration : IEntityTypeConfiguration<Option>
{
    public void Configure(EntityTypeBuilder<Option> builder)
    {
        builder.ToTable("op000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.Value, "Value", "nvarchar(2000)", "''");
        builder.Column(x => x.PreviousValue, "PrevValue", "nvarchar(2000)", "''");
        builder.Column(x => x.Computer, "Computer", "nvarchar(250)", "''");
        builder.Column(x => x.Time, "Time", "datetime", "'1/1/1980'");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.OwnerId, "OwnerGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.UserId, "UserGUID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.Name, "op000_ndx_109");
    }
}

public class PictureConfiguration : IEntityTypeConfiguration<Picture>
{
    public void Configure(EntityTypeBuilder<Picture> builder)
    {
        builder.ToTable("bm000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Path, "Name", "nvarchar(260)", "''");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
    }
}

public class TypeGroupConfiguration : IEntityTypeConfiguration<TypeGroup>
{
    public void Configure(EntityTypeBuilder<TypeGroup> builder)
    {
        builder.ToTable("TypesGroup000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.Kind, "Type", "int", "(0)");
    }
}

public class TypeGroupItemConfiguration : IEntityTypeConfiguration<TypeGroupItem>
{
    public void Configure(EntityTypeBuilder<TypeGroupItem> builder)
    {
        builder.ToTable("TypesGroupRepSrcs000");
        builder.HasKey(x => new { x.GroupId, x.MemberId, x.Kind }).IsClustered(true);
        builder.Ignore(x => x.Id);

        builder.Column(x => x.GroupId, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.MemberId, "TypeGuid", "uniqueidentifier", "0x00", nullable: false);
        builder.Column(x => x.Kind, "Type", "int", "(0)", nullable: false);
    }
}

public class UserOptionConfiguration : IEntityTypeConfiguration<UserOption>
{
    public void Configure(EntityTypeBuilder<UserOption> builder)
    {
        builder.ToTable("UserOP000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.UserId, "UserID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.Value, "Value", "nvarchar(250)", "''");

        builder.HasIndex(x => x.Id, "UserOP000_ndx_296");
    }
}

public class GeneralRecordConfiguration : IEntityTypeConfiguration<GeneralRecord>
{
    public void Configure(EntityTypeBuilder<GeneralRecord> builder)
    {
        builder.ToTable("mc000");
        builder.HasKey(x => new { x.Type, x.Number, x.Item }).IsClustered(true);
        builder.Ignore(x => x.Id);

        builder.Column(x => x.Type, "Type", "int", "(0)", nullable: false);
        builder.Column(x => x.Number, "Number", "float", "(0)", nullable: false);
        builder.Column(x => x.Item, "Item", "float", "(0)", nullable: false);
        builder.Column(x => x.ParentType, "ParentType", "float", "(0)");
        builder.Column(x => x.ParentNumber, "ParentNumber", "float", "(0)");
        builder.Column(x => x.Text1, "Asc1", "nvarchar(250)", "''");
        builder.Column(x => x.Text2, "Asc2", "nvarchar(250)", "''");
        builder.Column(x => x.Text3, "Asc3", "nvarchar(250)", "''");
        builder.Column(x => x.Text4, "Asc4", "nvarchar(250)", "''");
        builder.Column(x => x.Text5, "Asc5", "nvarchar(250)", "''");
        builder.Column(x => x.Value1, "Num1", "float", "(0)");
        builder.Column(x => x.Value2, "Num2", "float", "(0)");
        builder.Column(x => x.Value3, "Num3", "float", "(0)");
        builder.Column(x => x.Value4, "Num4", "float", "(0)");
        builder.Column(x => x.Value5, "Num5", "float", "(0)");
        builder.Column(x => x.Value6, "Num6", "float", "(0)");
        builder.Column(x => x.Value7, "Num7", "float", "(0)");
        builder.Column(x => x.Value8, "Num8", "float", "(0)");
        builder.Column(x => x.Date1, "Date1", "datetime", "'1/1/1980'");
        builder.Column(x => x.Date2, "Date2", "datetime", "'1/1/1980'");
        builder.Column(x => x.Date3, "Date3", "datetime", "'1/1/1980'");

        builder.HasIndex(x => x.Text1, "mc000_ndx_0");
        builder.HasIndex(x => x.Value1, "mc000_ndx_1");
        builder.HasIndex(x => x.Date1, "mc000_ndx_2");
    }
}
