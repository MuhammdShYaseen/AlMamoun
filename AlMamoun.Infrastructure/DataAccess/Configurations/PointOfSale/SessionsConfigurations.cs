using AlMamoun.Domain.PointOfSale.Sessions;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد PointOfSale/Sessions مع جداولها.

public class PosDisplaySettingConfiguration : IEntityTypeConfiguration<PosDisplaySetting>
{
    public void Configure(EntityTypeBuilder<PosDisplaySetting> builder)
    {
        builder.ToTable("POSInfos000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ConfigId, "ConfigID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ValueIndex, "ValueIndex", "int", "(0)");
        builder.Column(x => x.Value, "Value", "nvarchar(256)", "''");
        builder.Column(x => x.UpperMargin, "UpperMargin", "int", "(0)");
        builder.Column(x => x.Width, "Width", "int", "(0)");
        builder.Column(x => x.FontSize, "FontSize", "int", "(0)");
        builder.Column(x => x.ForegroundColor, "ForegroundColor", "int", "(0)");
        builder.Column(x => x.BackgroundColor, "BackgroundColor", "int", "(0)");
        builder.Column(x => x.BorderColor, "BorderColor", "int", "(0)");
        builder.Column(x => x.RowIndex, "RowIndex", "int", "(0)");
        builder.Column(x => x.ColumnIndex, "ColumnIndex", "int", "(0)");
        builder.Column(x => x.FontStyle, "FontStyle", "int", "(0)");
        builder.Column(x => x.IsBordered, "IsBordered", "bit", "(0)");
    }
}

public class PosDrawerResetConfiguration : IEntityTypeConfiguration<PosDrawerReset>
{
    public void Configure(EntityTypeBuilder<PosDrawerReset> builder)
    {
        builder.ToTable("POSResetDrawer000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.User, "User", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.EntryNumber, "EntryNumber", "bigint", "(0)");
        builder.Column(x => x.DrawerId, "DrawerID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Recycled, "Recycled", "float", "(0)");
        builder.Column(x => x.Cashed, "Cashed", "float", "(0)");

        builder.HasIndex(x => x.Id, "POSResetDrawer000_ndx_204");
        builder.Children(x => x.Items, x => x.ParentId);
    }
}

public class PosDrawerResetItemConfiguration : IEntityTypeConfiguration<PosDrawerResetItem>
{
    public void Configure(EntityTypeBuilder<PosDrawerResetItem> builder)
    {
        builder.ToTable("POSResetDrawerItem000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Value, "Value", "float", "(0)");
        builder.Column(x => x.Paid, "Paid", "float", "(0)");
        builder.Column(x => x.Recycled, "Recycled", "float", "(0)");
        builder.Column(x => x.CurrencyId, "CurrencyID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyValue", "float", "(0)");

        builder.HasIndex(x => x.Id, "POSResetDrawerItem000_ndx_205");
    }
}

public class PosSalesmanConfiguration : IEntityTypeConfiguration<PosSalesman>
{
    public void Configure(EntityTypeBuilder<PosSalesman> builder)
    {
        builder.ToTable("Salesman000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.StartTime, "StartTime", "datetime", "'1/1/1980'");
        builder.Column(x => x.EndTime, "EndTime", "datetime", "'1/1/1980'");
        builder.Column(x => x.DepartmentId, "DepartmentID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.FinishInNextDay, "FinishInNextDay", "int", "(0)");
        builder.Column(x => x.InWork, "InWork", "int", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
    }
}

public class PosStationConfiguration : IEntityTypeConfiguration<PosStation>
{
    public void Configure(EntityTypeBuilder<PosStation> builder)
    {
        builder.ToTable("PosConfig000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.HostName, "HostName", "nvarchar(256)", "''");
        builder.Column(x => x.ZeroDate, "ZeroDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.SalesBillTypeId, "SalesBT", "uniqueidentifier", "0x00");
        builder.Column(x => x.SalesReturnBillTypeId, "RSalesBT", "uniqueidentifier", "0x00");
        builder.Column(x => x.ExternalSalesBillTypeId, "ExSalesBT", "uniqueidentifier", "0x00");
        builder.Column(x => x.ExternalSalesReturnBillTypeId, "ExRSalesBT", "uniqueidentifier", "0x00");
        builder.Column(x => x.CashAccountId, "CashAccID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MediatorAccountId, "MediatorAccID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ZeroCashAccountId, "ZeroCashAccID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AdjustAccountId, "AdjustAccID", "uniqueidentifier", "0x00");
        builder.Column(x => x.EarnestReceiveAccountId, "EarnestReceiveAccID", "uniqueidentifier", "0x00");
        builder.Column(x => x.EarnestRetrieveAccountId, "EarnestRetrieveAccID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ZeroCashEntryId, "ZeroCashEntryID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ExceedAdjustEntryId, "ExceedAdjustEntryID", "uniqueidentifier", "0x00");
        builder.Column(x => x.LossAdjustEntryId, "LossAdjustEntryID", "uniqueidentifier", "0x00");
        builder.Column(x => x.EarnestReceiveEntryId, "EarnestReceiveEntryID", "uniqueidentifier", "0x00");
        builder.Column(x => x.EarnestRetrieveEntryId, "EarnestRetrieveEntryID", "uniqueidentifier", "0x00");
        builder.Column(x => x.TransferType, "TransferType", "uniqueidentifier", "0x00");
        builder.Column(x => x.ReserveStore, "ReserveStore", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchId, "BranchID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ReturnVoucherType, "ReturnVoucherType", "uniqueidentifier", "0x00");
        builder.Column(x => x.TaxType, "TaxType", "uniqueidentifier", "0x00");
        builder.Column(x => x.Password, "Password", "nvarchar(256)", "''");
        builder.Column(x => x.UseGroupsBillTypes, "UseGroupsBT", "int", "(0)");
        builder.Column(x => x.UseExclusiveBillTypes, "UseExclusiveBT", "int", "(0)");
        builder.Column(x => x.ExtBranchId, "ExtBranchID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CeNumber, "CeNumber", "float", "(0)");
    }
}

public class PosUserSettingsConfiguration : IEntityTypeConfiguration<PosUserSettings>
{
    public void Configure(EntityTypeBuilder<PosUserSettings> builder)
    {
        builder.ToTable("POSUserBills000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.UserId, "UserID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ConfigId, "ConfigID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.SalesId, "SalesID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ReturnedId, "ReturnedID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchId, "BranchID", "uniqueidentifier", "0x00");
        builder.Column(x => x.UsePoint, "UsePoint", "int", "(0)");
        builder.Column(x => x.PrintId, "PrintID", "uniqueidentifier", "0x00");
        builder.Column(x => x.PrintCopy, "PrintCopy", "int", "(0)");
        builder.Column(x => x.EntryNumber, "EntryNumber", "float", "(0)");
        builder.Column(x => x.ZeroingDate, "ZeroingDate", "datetime", "'1/1/1980'");
    }
}
