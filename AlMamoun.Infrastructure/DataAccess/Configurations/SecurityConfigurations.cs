using AlMamoun.Domain.Security;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Security مع جداولها.

public class BranchPermissionConfiguration : IEntityTypeConfiguration<BranchPermission>
{
    public void Configure(EntityTypeBuilder<BranchPermission> builder)
    {
        builder.ToTable("isx000");
        builder.HasKey(x => x.ObjectId).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ObjectId, "ObjGuid", "uniqueidentifier", "0x00", nullable: false);
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Mask1, "Mask1", "bigint", "(0)");
        builder.Column(x => x.Mask2, "Mask2", "bigint", "(0)");
        builder.Column(x => x.Mask3, "Mask3", "bigint", "(0)");
        builder.Column(x => x.Mask4, "Mask4", "bigint", "(0)");

        builder.HasIndex(x => x.ObjectId, "isx000_ndx_298");
        builder.HasIndex(x => x.Type, "isx000_ndx_299");
        builder.HasIndex(x => x.Mask1, "isx000_ndx_300");
        builder.HasIndex(x => x.Mask2, "isx000_ndx_301");
        builder.HasIndex(x => x.Mask3, "isx000_ndx_302");
        builder.HasIndex(x => x.Mask4, "isx000_ndx_303");
    }
}

public class ReportCheckConfiguration : IEntityTypeConfiguration<ReportCheck>
{
    public void Configure(EntityTypeBuilder<ReportCheck> builder)
    {
        builder.ToTable("rch000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ObjectId, "ObjGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.UserId, "UserGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CheckDate, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Report, "Type", "float", "(0)");

        builder.HasIndex(x => x.UserId, "rch000_ndx_183");
        builder.HasIndex(x => x.Report, "rch000_ndx_184");
    }
}

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("us000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.LoginName, "LoginName", "nvarchar(250)", "''");
        builder.Column(x => x.Password, "Password", "nvarchar(250)", "''");
        builder.Column(x => x.PosPassword, "POSPassword", "nvarchar(250)", "''");
        builder.Column(x => x.Admin, "bAdmin", "bit", "(0)");
        builder.Column(x => x.MaxDiscount, "MaxDiscount", "float", "(0)");
        builder.Column(x => x.MinPrice, "MinPrice", "int", "(0)");
        builder.Column(x => x.Active, "bActive", "bit", "(0)");
        builder.Column(x => x.FirstName, "FirstName", "nvarchar(250)", "''");
        builder.Column(x => x.LastName, "LastName", "nvarchar(250)", "''");
        builder.Column(x => x.Email, "EMail", "nvarchar(250)", "''");
        builder.Column(x => x.WebSite, "WebSite", "nvarchar(250)", "''");
        builder.Column(x => x.Organization, "Organization", "nvarchar(250)", "''");
        builder.Column(x => x.Department, "Department", "nvarchar(250)", "''");
        builder.Column(x => x.Responsibility, "Responsibility", "nvarchar(250)", "''");
        builder.Column(x => x.Address, "Address", "nvarchar(250)", "''");
        builder.Column(x => x.Phone1, "Phone1", "nvarchar(250)", "''");
        builder.Column(x => x.Phone2, "Phone2", "nvarchar(250)", "''");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.IsDirty, "Dirty", "bit", "(0)");
        builder.Column(x => x.FixedDate, "FixedDate", "datetime", "'1/1/1980'");

        builder.HasIndex(x => x.LoginName, "us000_ndx_117");
        builder.HasIndex(x => x.Admin, "us000_ndx_118");
    }
}

public class UserLogConfiguration : IEntityTypeConfiguration<UserLog>
{
    public void Configure(EntityTypeBuilder<UserLog> builder)
    {
        builder.ToTable("lg000");
        builder.HasKey(x => x.Id).IsClustered(false);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.LogTime, "LogTime", "datetime", "getdate()");
        builder.Column(x => x.UserId, "UserGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Computer, "Computer", "nvarchar(250)", "''");
        builder.Column(x => x.Operation, "Operation", "int", "(0)");
        builder.Column(x => x.ReportId, "RepId", "float", "(0)");
        builder.Column(x => x.RecordId, "RecGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AccountId, "AccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CustomerId, "CustGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialId, "MatGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.GroupId, "GrpGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.StoreId, "StoreGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CostCenterId, "CostGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchId, "Branch", "uniqueidentifier", "0x00");
        builder.Column(x => x.OtherId, "OtherGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.StartDate, "StartDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.EndDate, "EndDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.MaterialConditionNumber, "MatCondId", "int", "(0)");
        builder.Column(x => x.CustomerConditionNumber, "CustCondId", "int", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(300)", "''");
        builder.Column(x => x.Category, "Category", "int", "(0)");
        builder.Column(x => x.SubId, "SubGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.RecordNumber, "RecNum", "int", "(0)");
        builder.Column(x => x.OperationType, "OperationType", "int", "(0)");

        builder.HasIndex(x => x.UserId, "lg000_ndx_82").IsClustered();
        builder.HasIndex(x => x.LogTime, "lg000_ndx_83");
        builder.HasIndex(x => x.Operation, "lg000_ndx_84");
        builder.HasIndex(x => x.RecordId, "lg000_ndx_85");
        builder.HasIndex(x => x.BranchId, "lg000_ndx_86");
    }
}

public class UserPermissionConfiguration : IEntityTypeConfiguration<UserPermission>
{
    public void Configure(EntityTypeBuilder<UserPermission> builder)
    {
        builder.ToTable("ui000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.UserId, "UserGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ReportId, "ReportId", "float", "(0)");
        builder.Column(x => x.SubId, "SubId", "uniqueidentifier", "0x00");
        builder.Column(x => x.System, "System", "int", "(0)");
        builder.Column(x => x.PermType, "PermType", "int", "(0)");
        builder.Column(x => x.Permission, "Permission", "int", "(0)");

        builder.HasIndex(x => x.System, "ui000_ndx_119");
        builder.HasIndex(x => x.ReportId, "ui000_ndx_120");
        builder.HasIndex(x => x.SubId, "ui000_ndx_121");
        builder.HasIndex(x => x.UserId, "ui000_ndx_122");
        builder.HasIndex(x => x.PermType, "ui000_ndx_123");
    }
}

public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.ToTable("rt000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.UserId, "ChildGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.RoleId, "ParentGUID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.UserId, "rt000_ndx_130");
        builder.HasIndex(x => x.RoleId, "rt000_ndx_131");
    }
}
