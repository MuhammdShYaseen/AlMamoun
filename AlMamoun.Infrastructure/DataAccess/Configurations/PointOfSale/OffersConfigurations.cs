using AlMamoun.Domain.PointOfSale.Offers;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد PointOfSale/Offers مع جداولها.

public class PosOfferedItemConfiguration : IEntityTypeConfiguration<PosOfferedItem>
{
    public void Configure(EntityTypeBuilder<PosOfferedItem> builder)
    {
        builder.ToTable("OfferedItems000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialId, "MatID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
        builder.Column(x => x.Unit, "Unit", "int", "(0)");
        builder.Column(x => x.Price, "Price", "float", "(0)");
        builder.Column(x => x.PriceType, "PriceType", "int", "(0)");
        builder.Column(x => x.Discount, "Discount", "float", "(0)");
    }
}

public class PosSpecialOfferConfiguration : IEntityTypeConfiguration<PosSpecialOffer>
{
    public void Configure(EntityTypeBuilder<PosSpecialOffer> builder)
    {
        builder.ToTable("SpecialOffer000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.CustomersAccountId, "CustomersAccountID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AccountId, "AccountID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialAccountId, "MatAccountID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DiscountAccountId, "DiscountAccountID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DivDiscount, "DivDiscount", "int", "(0)");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Condition, "Condition", "int", "(0)");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
        builder.Column(x => x.StartDate, "StartDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.EndDate, "EndDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Discount, "Discount", "float", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.Active, "Active", "int", "(0)");
        builder.Column(x => x.DiscountType, "DiscountType", "int", "(0)");
        builder.Column(x => x.BranchMask, "BranchMask", "bigint", "(0)");
        builder.Column(x => x.CustomerConditionId, "CustCondID", "uniqueidentifier", "0x00");

        builder.Children(x => x.Items, x => x.ParentId);
        builder.Children(x => x.OfferedItems, x => x.ParentId);
    }
}

public class PosSpecialOfferItemConfiguration : IEntityTypeConfiguration<PosSpecialOfferItem>
{
    public void Configure(EntityTypeBuilder<PosSpecialOfferItem> builder)
    {
        builder.ToTable("SpecialOfferDetails000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialId, "MatID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
        builder.Column(x => x.Unit, "Unit", "int", "(0)");
        builder.Column(x => x.Group, "Group", "int", "(0)");
    }
}
