using AlMamoun.Domain.Restaurant.Setup;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Restaurant/Setup مع جداولها.

public class RestaurantCommandConfiguration : IEntityTypeConfiguration<RestaurantCommand>
{
    public void Configure(EntityTypeBuilder<RestaurantCommand> builder)
    {
        builder.ToTable("RestCommand000");
        builder.HasKey(x => x.Number).IsClustered(true);
        builder.Ignore(x => x.Id);

        builder.Column(x => x.Number, "Number", "bigint", "(0)", nullable: false);
        builder.Column(x => x.Department, "Department", "uniqueidentifier", "0x00");
        builder.Column(x => x.User, "User", "uniqueidentifier", "0x00");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Command, "Command", "int", "(0)");
        builder.Column(x => x.TargetId, "ID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Value, "Value", "float", "(0)");

        builder.HasIndex(x => x.Number, "RestCommand000_ndx_290");
    }
}

public class RestaurantDepartmentConfiguration : IEntityTypeConfiguration<RestaurantDepartment>
{
    public void Configure(EntityTypeBuilder<RestaurantDepartment> builder)
    {
        builder.ToTable("RestDepartment000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.GuestId, "GuestID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DriverId, "DriverID", "uniqueidentifier", "0x00");
        builder.Column(x => x.TableDesignId, "TableDesignID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.BranchMask, "BranchMask", "bigint", "(0)");

        builder.HasIndex(x => x.Number, "RestDepartment000_ndx_275");
        builder.HasIndex(x => x.Code, "RestDepartment000_ndx_276");
        builder.HasIndex(x => x.Name, "RestDepartment000_ndx_277");
    }
}

public class RestaurantKitchenConfiguration : IEntityTypeConfiguration<RestaurantKitchen>
{
    public void Configure(EntityTypeBuilder<RestaurantKitchen> builder)
    {
        builder.ToTable("RestKitchen000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Chief, "Chief", "nvarchar(250)", "''");
        builder.Column(x => x.Work, "Work", "nvarchar(250)", "''");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.PrinterId, "PrinterID", "int", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.BranchMask, "BranchMask", "bigint", "(0)");

        builder.HasIndex(x => x.Number, "RestKitchen000_ndx_280");
        builder.HasIndex(x => x.Code, "RestKitchen000_ndx_281");
    }
}

public class RestaurantKitchenGroupConfiguration : IEntityTypeConfiguration<RestaurantKitchenGroup>
{
    public void Configure(EntityTypeBuilder<RestaurantKitchenGroup> builder)
    {
        builder.ToTable("RestKGR000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.GroupId, "GroupID", "uniqueidentifier", "0x00");
        builder.Column(x => x.KitchenId, "KitchenID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Type, "Type", "int", "(0)");

        builder.HasIndex(x => x.Id, "RestKGR000_ndx_282");
    }
}

public class RestaurantStaffConfiguration : IEntityTypeConfiguration<RestaurantStaff>
{
    public void Configure(EntityTypeBuilder<RestaurantStaff> builder)
    {
        builder.ToTable("RestVendor000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Phone, "Phone", "nvarchar(100)", "''");
        builder.Column(x => x.Address, "Address", "nvarchar(250)", "''");
        builder.Column(x => x.Certificate, "Certificate", "nvarchar(250)", "''");
        builder.Column(x => x.BirthDate, "BirthDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Work, "Work", "nvarchar(250)", "''");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.AccountId, "AccountGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchMask, "BranchMask", "bigint", "(0)");
        builder.Column(x => x.DepartmentId, "DepartID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.Number, "RestVendor000_ndx_269");
        builder.HasIndex(x => x.Code, "RestVendor000_ndx_270");
        builder.HasIndex(x => x.Name, "RestVendor000_ndx_271");
        builder.HasIndex(x => x.LatinName, "RestVendor000_ndx_272");
        builder.HasIndex(x => x.Type, "RestVendor000_ndx_273");
        builder.HasIndex(x => x.AccountId, "RestVendor000_ndx_274");
    }
}

public class RestaurantStationConfiguration : IEntityTypeConfiguration<RestaurantStation>
{
    public void Configure(EntityTypeBuilder<RestaurantStation> builder)
    {
        builder.ToTable("RestConfig000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.HostName, "HostName", "nvarchar(250)", "''");
        builder.Column(x => x.UserId, "UserGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.DeliveryBillType, "DeliveryBillType", "uniqueidentifier", "0x00");
        builder.Column(x => x.OuterBillType, "OuterBillType", "uniqueidentifier", "0x00");
        builder.Column(x => x.TableBillType, "TableBillType", "uniqueidentifier", "0x00");
        builder.Column(x => x.OutBillType, "OutBillType", "uniqueidentifier", "0x00");
        builder.Column(x => x.InputBillType, "InputBillType", "uniqueidentifier", "0x00");
        builder.Column(x => x.OutBillAccount, "OutBillAcc", "uniqueidentifier", "0x00");
        builder.Column(x => x.InputBillAccount, "InputBillAcc", "uniqueidentifier", "0x00");
        builder.Column(x => x.MediatorAccountName, "MediatorAccName", "nvarchar(250)", "''");
        builder.Column(x => x.ZeroCashAccountName, "ZeroCashAccName", "nvarchar(250)", "''");
        builder.Column(x => x.AdjustAccountName, "AdjustAccName", "nvarchar(250)", "''");
        builder.Column(x => x.MediatorAccountId, "MediatorAccID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ZeroCashAccountId, "ZeroCashAccID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AdjustAccountId, "AdjustAccID", "uniqueidentifier", "0x00");
        builder.Column(x => x.EarnReceiveAccountId, "EarnReceiveAccID", "uniqueidentifier", "0x00");
        builder.Column(x => x.EarnRetrieveAccountId, "EarnRetrieveAccID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchId, "BranchID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Password, "Password", "nvarchar(250)", "''");

        builder.HasIndex(x => x.Id, "RestConfig000_ndx_268");
    }
}

public class RestaurantTableConfiguration : IEntityTypeConfiguration<RestaurantTable>
{
    public void Configure(EntityTypeBuilder<RestaurantTable> builder)
    {
        builder.ToTable("RestTable000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Cover, "Cover", "int", "(0)");
        builder.Column(x => x.DepartmentId, "DepartmentID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.BranchMask, "BranchMask", "bigint", "(0)");

        builder.HasIndex(x => x.Number, "RestTable000_ndx_278");
        builder.HasIndex(x => x.Code, "RestTable000_ndx_279");
    }
}

public class RestaurantTaxConfiguration : IEntityTypeConfiguration<RestaurantTax>
{
    public void Configure(EntityTypeBuilder<RestaurantTax> builder)
    {
        builder.ToTable("RestTaxes000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.IsPercent, "IsPercent", "int", "(0)");
        builder.Column(x => x.Value, "Value", "float", "(0)");
        builder.Column(x => x.AccountId, "AccountID", "uniqueidentifier", "0x00");
        builder.Column(x => x.OrderType, "OrderType", "int", "(0)");
        builder.Column(x => x.DepartmentId, "DepartmentID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.Id, "RestTaxes000_ndx_285");
    }
}
