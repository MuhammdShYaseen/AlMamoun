using AlMamoun.Domain.Settings.Customization;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Settings/Customization مع جداولها.

public class AnalyticalReportConfiguration : IEntityTypeConfiguration<AnalyticalReport>
{
    public void Configure(EntityTypeBuilder<AnalyticalReport> builder)
    {
        builder.ToTable("re000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.GroupId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.LatinNotes, "LatinNotes", "nvarchar(250)", "''");
        builder.Column(x => x.Number, "Number", "int", "(0)");

        builder.HasIndex(x => x.GroupId, "re000_ndx_132");
        builder.Children(x => x.Items, x => x.ParentId);
    }
}

public class AnalyticalReportGroupConfiguration : IEntityTypeConfiguration<AnalyticalReportGroup>
{
    public void Configure(EntityTypeBuilder<AnalyticalReportGroup> builder)
    {
        builder.ToTable("rg000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Number, "Number", "int", "(0)");
    }
}

public class AnalyticalReportItemConfiguration : IEntityTypeConfiguration<AnalyticalReportItem>
{
    public void Configure(EntityTypeBuilder<AnalyticalReportItem> builder)
    {
        builder.ToTable("ei000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.SubType, "SubType", "int", "(0)");
        builder.Column(x => x.ObjectId, "ObjGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.StoreId, "StoreGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CostCenterId, "CostGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ConstantValue, "ConstantValue", "float", "(0)");
        builder.Column(x => x.Number, "Number", "int", "(0)");

        builder.HasIndex(x => x.ParentId, "ei000_ndx_133");
        builder.Children(x => x.Sources, x => x.ParentId);
    }
}

public class AnalyticalReportItemSourceConfiguration : IEntityTypeConfiguration<AnalyticalReportItemSource>
{
    public void Configure(EntityTypeBuilder<AnalyticalReportItemSource> builder)
    {
        builder.ToTable("es000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.SourceId, "SrcGUID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.ParentId, "es000_ndx_134");
    }
}

public class BillTypeReportOrderConfiguration : IEntityTypeConfiguration<BillTypeReportOrder>
{
    public void Configure(EntityTypeBuilder<BillTypeReportOrder> builder)
    {
        builder.ToTable("BillNumberOrder000");
        builder.HasKey(x => new { x.BillTypeId, x.ReportName, x.Category });
        builder.WithoutPrimaryKey();
        builder.Ignore(x => x.Id);

        builder.Column(x => x.BillTypeId, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Position, "orderindex", "int", "(0)");
        builder.Column(x => x.Category, "BillType", "nvarchar(250)", "''");
        builder.Column(x => x.ReportName, "ReportName", "nvarchar(250)", "''");
    }
}

public class CustomReportConfiguration : IEntityTypeConfiguration<CustomReport>
{
    public void Configure(EntityTypeBuilder<CustomReport> builder)
    {
        builder.ToTable("CustomReport000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Abbreviation, "Abbrev", "nvarchar(100)", "''");
        builder.Column(x => x.LatinAbbreviation, "LatinAbbrev", "nvarchar(100)", "''");
        builder.Column(x => x.FileName, "FileName", "nvarchar(250)", "''");
        builder.Column(x => x.Template, "FrxFile", "ntext", "''");
        builder.Column(x => x.MainMenu, "MainMenu", "int", "(0)");
        builder.Column(x => x.SubMenu, "SubMenu", "int", "(0)");
        builder.Column(x => x.MenuGroup, "MenuGroup", "int", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.ApplyStyle, "ApplyStyle", "bit", "(0)");

        builder.HasIndex(x => x.Id, "CustomReport000_ndx_310");
        builder.HasIndex(x => x.Number, "CustomReport000_ndx_311");
    }
}

public class DesktopScheduleConfiguration : IEntityTypeConfiguration<DesktopSchedule>
{
    public void Configure(EntityTypeBuilder<DesktopSchedule> builder)
    {
        builder.ToTable("DesktopSchedule000");
        builder.HasKey(x => x.Id).IsClustered(false);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.UserId, "UserGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Name, "Name", "nvarchar(200)", "''");
        builder.Column(x => x.Period, "Period", "int", "(5)");
        builder.Column(x => x.IsActive, "IsActive", "bit", "(0)");

        builder.Children(x => x.Panels, x => x.ParentId);
    }
}

public class DesktopSchedulePanelConfiguration : IEntityTypeConfiguration<DesktopSchedulePanel>
{
    public void Configure(EntityTypeBuilder<DesktopSchedulePanel> builder)
    {
        builder.ToTable("DesktopSchedulePanels000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Order, "PanelOrder", "int", "(0)");
        builder.Column(x => x.Name, "PanelName", "nvarchar(200)", "''");
    }
}

public class OrderAlertSettingsConfiguration : IEntityTypeConfiguration<OrderAlertSettings>
{
    public void Configure(EntityTypeBuilder<OrderAlertSettings> builder)
    {
        builder.ToTable("OrdersDelaysPanelCustomization000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.UserId, "UserGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.PartiallyPosted, "PartiallyPosted", "bit", "(0)");
        builder.Column(x => x.NeverPosted, "NeverPostedFrom", "bit", "(0)");
        builder.Column(x => x.CalculationIntervalDays, "DelayCalcIntervalInDays", "float", "(0)");
        builder.Column(x => x.SoundEnabled, "SoundAlertsEnabled", "bit", "(0)");
        builder.Column(x => x.SoundForNew, "SoundAlertForNew", "bit", "(0)");
        builder.Column(x => x.SoundForUpdated, "SoundAlertForUpdated", "bit", "(0)");
        builder.Column(x => x.SoundReminderHours, "SoundReminderIntervalHours", "float", "(0)");
    }
}

public class ReportLayoutConfiguration : IEntityTypeConfiguration<ReportLayout>
{
    public void Configure(EntityTypeBuilder<ReportLayout> builder)
    {
        builder.ToTable("ReportLayout000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.Content, "Value", "ntext", "''");
        builder.Column(x => x.ReportId, "ReportID", "int", "(0)");
        builder.Column(x => x.UserId, "UserGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Index, "Index", "int", "(0)");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.CreatedAt, "CreateDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.IsShared, "IsShared", "bit", "(0)");
        builder.Column(x => x.IsDefault, "IsDefault", "bit", "(0)");
        builder.Column(x => x.IsDeletable, "IsDeletable", "bit", "(0)");
    }
}

public class ReportStateConfiguration : IEntityTypeConfiguration<ReportState>
{
    public void Configure(EntityTypeBuilder<ReportState> builder)
    {
        builder.ToTable("rvState000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.UserId, "UserGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.SourceId, "TypeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ReportId, "ReportId", "int", "(0)");
        builder.Column(x => x.State, "State", "nvarchar(1000)", "''");
    }
}

public class ShortcutConfiguration : IEntityTypeConfiguration<Shortcut>
{
    public void Configure(EntityTypeBuilder<Shortcut> builder)
    {
        builder.ToTable("sh000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Key, "Key", "float", "(0)");
        builder.Column(x => x.Text, "Text", "nvarchar(250)", "''");
        builder.Column(x => x.MenuCommand, "Cmd16", "int", "(0)");
        builder.Column(x => x.CommandParameter, "Cmd32", "float", "(0)");
        builder.Column(x => x.CommandId, "CmdGuid", "uniqueidentifier", "0x00");
    }
}
