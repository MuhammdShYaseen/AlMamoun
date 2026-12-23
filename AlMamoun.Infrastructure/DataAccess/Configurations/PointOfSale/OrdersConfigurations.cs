using AlMamoun.Domain.PointOfSale.Orders;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد PointOfSale/Orders مع جداولها.

public class PosOfferDiscountConfiguration : IEntityTypeConfiguration<PosOfferDiscount>
{
    public void Configure(EntityTypeBuilder<PosOfferDiscount> builder)
    {
        builder.ToTable("POSOfferDiscount000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.StartDate, "StartDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.OfferDiscountName, "OfferDiscName", "nvarchar(250)", "''");
        builder.Column(x => x.OfferLatinName, "OfferLatinName", "nvarchar(250)", "''");
        builder.Column(x => x.EndDate, "EndDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.BeginValue, "BeginValue", "float", "(0)");
        builder.Column(x => x.EndValue, "EndValue", "float", "(0)");
        builder.Column(x => x.DiscountType, "DiscType", "int", "(0)");
        builder.Column(x => x.DiscountValue, "DiscValue", "float", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");

        builder.HasIndex(x => x.Id, "POSOfferDiscount000_ndx_210");
    }
}

public class PosOrderConfiguration : IEntityTypeConfiguration<PosOrder>
{
    public void Configure(EntityTypeBuilder<PosOrder> builder)
    {
        builder.ToTable("POSOrder000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Serial, "Serial", "float", "(0)");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.CashierId, "CashierID", "uniqueidentifier", "0x00");
        builder.Column(x => x.FinishCashierId, "FinishCashierID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchId, "BranchID", "uniqueidentifier", "0x00");
        builder.Column(x => x.State, "State", "int", "(0)");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Payment, "Payment", "float", "(0)");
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
        builder.Column(x => x.PaymentsPackageId, "PaymentsPackageID", "uniqueidentifier", "0x00");
        builder.Column(x => x.UserBillsId, "UserBillsID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.Serial, "POSOrder000_ndx_187");
        builder.HasIndex(x => x.Type, "POSOrder000_ndx_188");
        builder.HasIndex(x => x.CashierId, "POSOrder000_ndx_189");
        builder.Children(x => x.Items, x => x.ParentId);
        builder.Children(x => x.Additions, x => x.ParentId);
        builder.Children(x => x.Discounts, x => x.ParentId);
        builder.Children(x => x.DiscountCards, x => x.ParentId);
    }
}

public class PosOrderAdditionConfiguration : IEntityTypeConfiguration<PosOrderAddition>
{
    public void Configure(EntityTypeBuilder<PosOrderAddition> builder)
    {
        builder.ToTable("POSOrderAdded000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Value, "Value", "float", "(0)");
        builder.Column(x => x.AccountId, "AccountID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.OrderType, "OrderType", "int", "(0)");
    }
}

public class PosOrderDiscountConfiguration : IEntityTypeConfiguration<PosOrderDiscount>
{
    public void Configure(EntityTypeBuilder<PosOrderDiscount> builder)
    {
        builder.ToTable("POSOrderDiscount000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.ParentId, "ParentID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Value, "Value", "float", "(0)");
        builder.Column(x => x.AccountId, "AccountID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.OrderType, "OrderType", "int", "(0)");
        builder.Column(x => x.SpecialOffer, "SpecialOffer", "int", "(0)");
    }
}

public class PosOrderDiscountCardConfiguration : IEntityTypeConfiguration<PosOrderDiscountCard>
{
    public void Configure(EntityTypeBuilder<PosOrderDiscountCard> builder)
    {
        builder.ToTable("POSOrderDiscountCard000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.DiscountCardId, "DiscountCardID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CustomerId, "CustomerID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CustomerName, "CustomerName", "nvarchar(250)", "''");
        builder.Column(x => x.CustomerNumber, "CustomerNumber", "int", "(0)");
        builder.Column(x => x.UseDiscount, "UseDiscount", "int", "(0)");
        builder.Column(x => x.PayByPoint, "PayByPoint", "int", "(0)");
        builder.Column(x => x.ParentId, "ParentID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.Id, "POSOrderDiscountCard000_ndx_207");
    }
}

public class PosOrderItemConfiguration : IEntityTypeConfiguration<PosOrderItem>
{
    public void Configure(EntityTypeBuilder<PosOrderItem> builder)
    {
        builder.ToTable("POSOrderItems000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.MaterialId, "MatID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
        builder.Column(x => x.MaterialPrice, "MatPrice", "float", "(0)");
        builder.Column(x => x.VatValue, "VATValue", "float", "(0)");
        builder.Column(x => x.Price, "Price", "float", "(0)");
        builder.Column(x => x.PriceType, "PriceType", "int", "(0)");
        builder.Column(x => x.Unit, "Unity", "int", "(0)");
        builder.Column(x => x.State, "State", "int", "(0)");
        builder.Column(x => x.Discount, "Discount", "float", "(0)");
        builder.Column(x => x.Added, "Added", "float", "(0)");
        builder.Column(x => x.Tax, "Tax", "float", "(0)");
        builder.Column(x => x.ParentId, "ParentID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ItemParentId, "ItemParentID", "uniqueidentifier", "0x00");
        builder.Column(x => x.SalesmanId, "SalesmanID", "uniqueidentifier", "0x00");
        builder.Column(x => x.PrinterId, "PrinterID", "int", "(0)");
        builder.Column(x => x.ExpirationDate, "ExpirationDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.ProductionDate, "ProductionDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.AccountId, "AccountID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BillType, "BillType", "uniqueidentifier", "0x00");
        builder.Column(x => x.Note, "Note", "nvarchar(250)", "''");
        builder.Column(x => x.SpecialOfferId, "SpecialOfferID", "uniqueidentifier", "0x00");
        builder.Column(x => x.SpecialOfferIndex, "SpecialOfferIndex", "int", "(0)");
        builder.Column(x => x.OfferedItem, "OfferedItem", "int", "(0)");
        builder.Column(x => x.IsPrinted, "IsPrinted", "int", "(0)");
        builder.Column(x => x.SerialNumber, "SerialNumber", "nvarchar(100)", "''");
        builder.Column(x => x.DiscountType, "DiscountType", "int", "(0)");
        builder.Column(x => x.ClassNumber, "ClassPtr", "nvarchar(250)", "''");

        builder.HasIndex(x => x.SalesmanId, "POSOrderItems000_ndx_190");
        builder.HasIndex(x => x.ParentId, "POSOrderItems000_ndx_191");
        builder.HasIndex(x => x.BillType, "POSOrderItems000_ndx_192");
    }
}
