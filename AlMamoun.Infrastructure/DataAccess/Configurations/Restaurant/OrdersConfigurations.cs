using AlMamoun.Domain.Restaurant.Orders;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Restaurant/Orders مع جداولها.

public class RestaurantCallLogConfiguration : IEntityTypeConfiguration<RestaurantCallLog>
{
    public void Configure(EntityTypeBuilder<RestaurantCallLog> builder)
    {
        builder.ToTable("RestCallsLog000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.CallerId, "CallerID", "nvarchar(50)", "''");
        builder.Column(x => x.CustomerId, "CustomerID", "uniqueidentifier", "0x00");
        builder.Column(x => x.OrderId, "OrderID", "uniqueidentifier", "0x00");
        builder.Column(x => x.UserId, "UserID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Status, "Status", "int", "(0)");
    }
}

public class RestaurantCanceledOrderConfiguration : IEntityTypeConfiguration<RestaurantCanceledOrder>
{
    public void Configure(EntityTypeBuilder<RestaurantCanceledOrder> builder)
    {
        builder.ToTable("RestDeletedOrders000");
        builder.HasKey(x => x.Id).IsClustered(false);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.State, "State", "int", "(0)");
        builder.Column(x => x.CashierId, "CashierID", "uniqueidentifier", "0x00");
        builder.Column(x => x.FinishCashierId, "FinishCashierID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchId, "BranchID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Cashed, "Cashed", "float", "(0)");
        builder.Column(x => x.Discount, "Discount", "float", "(0)");
        builder.Column(x => x.Added, "Added", "float", "(0)");
        builder.Column(x => x.Tax, "Tax", "float", "(0)");
        builder.Column(x => x.SubTotal, "SubTotal", "float", "(0)");
        builder.Column(x => x.CustomerId, "CustomerID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DeferredAccountId, "DeferredAccountID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyID", "uniqueidentifier", "0x00");
        builder.Column(x => x.IsPrinted, "IsPrinted", "int", "(0)");
        builder.Column(x => x.HostName, "HostName", "nvarchar(250)", "''");
        builder.Column(x => x.BillNumber, "BillNumber", "float", "(0)");
        builder.Column(x => x.DepartmentId, "DepartmentID", "uniqueidentifier", "0x00");
        builder.Column(x => x.GuestId, "GuestID", "uniqueidentifier", "0x00");
        builder.Column(x => x.PaymentsPackageId, "PaymentsPackageID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Opening, "Opening", "datetime", "'1/1/1980'");
        builder.Column(x => x.Preparing, "Preparing", "datetime", "'1/1/1980'");
        builder.Column(x => x.Receipting, "Receipting", "datetime", "'1/1/1980'");
        builder.Column(x => x.Closing, "Closing", "datetime", "'1/1/1980'");
        builder.Column(x => x.Version, "Version", "bigint", "(0)");
        builder.Column(x => x.Period, "Period", "bigint", "(0)");
        builder.Column(x => x.ExternalcustomerName, "ExternalcustomerName", "nvarchar(100)", "''");
        builder.Column(x => x.UserId, "UserGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CancelationDate, "CancelationDate", "datetime", "getdate()");

        builder.HasIndex(x => x.Number, "RestDeletedOrders000_ndx_261").IsClustered();
        builder.HasIndex(x => x.Type, "RestDeletedOrders000_ndx_262");
        builder.HasIndex(x => x.CashierId, "RestDeletedOrders000_ndx_263");
        builder.HasIndex(x => x.UserId, "RestDeletedOrders000_ndx_264");
        builder.Children(x => x.Items, x => x.ParentId);
    }
}

public class RestaurantCanceledOrderItemConfiguration : IEntityTypeConfiguration<RestaurantCanceledOrderItem>
{
    public void Configure(EntityTypeBuilder<RestaurantCanceledOrderItem> builder)
    {
        builder.ToTable("RestDeletedOrderItems000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.State, "State", "int", "(0)");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
        builder.Column(x => x.MaterialPrice, "MatPrice", "float", "(0)");
        builder.Column(x => x.Price, "Price", "float", "(0)");
        builder.Column(x => x.PriceType, "PriceType", "int", "(0)");
        builder.Column(x => x.Unit, "Unity", "int", "(0)");
        builder.Column(x => x.MaterialId, "MatID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Discount, "Discount", "float", "(0)");
        builder.Column(x => x.Added, "Added", "float", "(0)");
        builder.Column(x => x.Tax, "Tax", "float", "(0)");
        builder.Column(x => x.ParentId, "ParentID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ItemParentId, "ItemParentID", "uniqueidentifier", "0x00");
        builder.Column(x => x.KitchenId, "KitchenID", "uniqueidentifier", "0x00");
        builder.Column(x => x.PrinterId, "PrinterID", "int", "(0)");
        builder.Column(x => x.AccountId, "AccountID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Note, "Note", "nvarchar(250)", "''");
        builder.Column(x => x.SpecialOfferId, "SpecialOfferID", "uniqueidentifier", "0x00");
        builder.Column(x => x.SpecialOfferIndex, "SpecialOfferIndex", "int", "(0)");
        builder.Column(x => x.OfferedItem, "OfferedItem", "int", "(0)");
        builder.Column(x => x.IsPrinted, "IsPrinted", "int", "(0)");
        builder.Column(x => x.BillType, "BillType", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.ParentId, "RestDeletedOrderItems000_ndx_266");
    }
}

public class RestaurantOrderConfiguration : IEntityTypeConfiguration<RestaurantOrder>
{
    public void Configure(EntityTypeBuilder<RestaurantOrder> builder)
    {
        builder.ToTable("RestOrder000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.State, "State", "int", "(0)");
        builder.Column(x => x.CashierId, "CashierID", "uniqueidentifier", "0x00");
        builder.Column(x => x.FinishCashierId, "FinishCashierID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchId, "BranchID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Cashed, "Cashed", "float", "(0)");
        builder.Column(x => x.Discount, "Discount", "float", "(0)");
        builder.Column(x => x.Added, "Added", "float", "(0)");
        builder.Column(x => x.Tax, "Tax", "float", "(0)");
        builder.Column(x => x.SubTotal, "SubTotal", "float", "(0)");
        builder.Column(x => x.CustomerId, "CustomerID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DeferredAccountId, "DeferredAccountID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyID", "uniqueidentifier", "0x00");
        builder.Column(x => x.IsPrinted, "IsPrinted", "int", "(0)");
        builder.Column(x => x.HostName, "HostName", "nvarchar(250)", "''");
        builder.Column(x => x.BillNumber, "BillNumber", "float", "(0)");
        builder.Column(x => x.DepartmentId, "DepartmentID", "uniqueidentifier", "0x00");
        builder.Column(x => x.GuestId, "GuestID", "uniqueidentifier", "0x00");
        builder.Column(x => x.PaymentsPackageId, "PaymentsPackageID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Opening, "Opening", "datetime", "'1/1/1980'");
        builder.Column(x => x.Preparing, "Preparing", "datetime", "'1/1/1980'");
        builder.Column(x => x.Receipting, "Receipting", "datetime", "'1/1/1980'");
        builder.Column(x => x.Closing, "Closing", "datetime", "'1/1/1980'");
        builder.Column(x => x.Version, "Version", "bigint", "(0)");
        builder.Column(x => x.Period, "Period", "bigint", "(0)");
        builder.Column(x => x.PrintTimes, "PrintTimes", "bigint", "(0)");
        builder.Column(x => x.ExternalcustomerName, "ExternalcustomerName", "nvarchar(100)", "''");
        builder.Column(x => x.Ordernumber, "Ordernumber", "float", "(0)");

        builder.HasIndex(x => x.Number, "RestOrder000_ndx_258");
        builder.HasIndex(x => x.Type, "RestOrder000_ndx_259");
        builder.HasIndex(x => x.CashierId, "RestOrder000_ndx_260");
        builder.Children(x => x.Items, x => x.ParentId);
        builder.Children(x => x.Tables, x => x.ParentId);
        builder.Children(x => x.DiscountCards, x => x.ParentId);
        builder.Children(x => x.Adjustments, x => x.ParentId);
    }
}

public class RestaurantOrderAdjustmentConfiguration : IEntityTypeConfiguration<RestaurantOrderAdjustment>
{
    public void Configure(EntityTypeBuilder<RestaurantOrderAdjustment> builder)
    {
        builder.ToTable("RestDiscTax000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.IsPercent, "IsPercent", "int", "(0)");
        builder.Column(x => x.Value, "Value", "float", "(0)");
        builder.Column(x => x.AccountId, "AccountID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.OfferIndex, "OfferIndex", "int", "(0)");
        builder.Column(x => x.DepartmentId, "DepartmentID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ParentTaxId, "ParentTaxID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.Id, "RestDiscTax000_ndx_283");
    }
}

public class RestaurantOrderDiscountCardConfiguration : IEntityTypeConfiguration<RestaurantOrderDiscountCard>
{
    public void Configure(EntityTypeBuilder<RestaurantOrderDiscountCard> builder)
    {
        builder.ToTable("RestOrderDiscountCard000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.DiscountCardId, "DiscountCardID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CustomerId, "CustomerID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CustomerName, "CustomerName", "nvarchar(250)", "''");
        builder.Column(x => x.CustomerNumber, "CustomerNumber", "int", "(0)");
        builder.Column(x => x.UseDiscount, "UseDiscount", "int", "(0)");
        builder.Column(x => x.PayByPoint, "PayByPoint", "int", "(0)");
        builder.Column(x => x.ParentId, "ParentID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.Id, "RestOrderDiscountCard000_ndx_292");
    }
}

public class RestaurantOrderItemConfiguration : IEntityTypeConfiguration<RestaurantOrderItem>
{
    public void Configure(EntityTypeBuilder<RestaurantOrderItem> builder)
    {
        builder.ToTable("RestOrderItem000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.State, "State", "int", "(0)");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
        builder.Column(x => x.MaterialPrice, "MatPrice", "float", "(0)");
        builder.Column(x => x.Price, "Price", "float", "(0)");
        builder.Column(x => x.PriceType, "PriceType", "int", "(0)");
        builder.Column(x => x.Unit, "Unity", "int", "(0)");
        builder.Column(x => x.MaterialId, "MatID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Discount, "Discount", "float", "(0)");
        builder.Column(x => x.Added, "Added", "float", "(0)");
        builder.Column(x => x.Tax, "Tax", "float", "(0)");
        builder.Column(x => x.ParentId, "ParentID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ItemParentId, "ItemParentID", "uniqueidentifier", "0x00");
        builder.Column(x => x.KitchenId, "KitchenID", "uniqueidentifier", "0x00");
        builder.Column(x => x.PrinterId, "PrinterID", "int", "(0)");
        builder.Column(x => x.AccountId, "AccountID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Note, "Note", "nvarchar(250)", "''");
        builder.Column(x => x.SpecialOfferId, "SpecialOfferID", "uniqueidentifier", "0x00");
        builder.Column(x => x.SpecialOfferIndex, "SpecialOfferIndex", "int", "(0)");
        builder.Column(x => x.OfferedItem, "OfferedItem", "int", "(0)");
        builder.Column(x => x.IsPrinted, "IsPrinted", "int", "(0)");
        builder.Column(x => x.BillType, "BillType", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.ParentId, "RestOrderItem000_ndx_265");
    }
}

public class RestaurantOrderLogConfiguration : IEntityTypeConfiguration<RestaurantOrderLog>
{
    public void Configure(EntityTypeBuilder<RestaurantOrderLog> builder)
    {
        builder.ToTable("olg000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.UserId, "UserGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.LogTime, "LogTime", "datetime", "'1/1/1980'");
        builder.Column(x => x.Computer, "Computer", "nvarchar(250)", "''");
        builder.Column(x => x.OperationType, "OperationType", "int", "(0)");
        builder.Column(x => x.Operation, "Operation", "int", "(0)");
        builder.Column(x => x.OrderNumber, "OrderNum", "int", "(0)");
        builder.Column(x => x.OrderDate, "OrderDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.CaptainId, "CaptainGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.TableId, "TableGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DriverId, "DriverGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CustomerId, "CustGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");

        builder.HasIndex(x => x.UserId, "olg000_ndx_201");
        builder.HasIndex(x => x.OrderDate, "olg000_ndx_202");
        builder.HasIndex(x => x.OrderNumber, "olg000_ndx_203");
    }
}

public class RestaurantOrderTableConfiguration : IEntityTypeConfiguration<RestaurantOrderTable>
{
    public void Configure(EntityTypeBuilder<RestaurantOrderTable> builder)
    {
        builder.ToTable("RestOrderTable000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentID", "uniqueidentifier", "0x00");
        builder.Column(x => x.TableId, "TableID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Code, "Code", "nvarchar(250)", "''");
        builder.Column(x => x.Cover, "Cover", "int", "(0)");

        builder.HasIndex(x => x.Id, "RestOrderTable000_ndx_286");
    }
}
