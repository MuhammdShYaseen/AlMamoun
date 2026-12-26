using AlMamoun.Domain.Billing.Discounts;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Billing/Discounts مع جداولها.

public class DiscountCardConfiguration : IEntityTypeConfiguration<DiscountCard>
{
    public void Configure(EntityTypeBuilder<DiscountCard> builder)
    {
        builder.ToTable("DiscountCard000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.CardTypeId, "Type", "uniqueidentifier", "0x00");
        builder.Column(x => x.CustomerId, "CustomerGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.StartDate, "StartDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.EndDate, "EndDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.StatusId, "State", "uniqueidentifier", "0x00");
        builder.Column(x => x.Notes, "Notes", "nvarchar(100)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.BranchMask, "BranchMask", "bigint", "(0)");
        builder.Column(x => x.IsLocked, "Locked", "int", "(0)");
        builder.Column(x => x.BranchId, "BranchGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Password, "Password", "nvarchar(250)", "''");
        builder.Column(x => x.Point, "Point", "float", "(0)");
        builder.Column(x => x.CardNumber, "ID", "int", "(0)");
        builder.Column(x => x.TotalBuy, "TotalBuy", "float", "(0)");
        builder.Column(x => x.TotalPoints, "TotalPoints", "float", "(0)");
    }
}

public class DiscountCardStatusConfiguration : IEntityTypeConfiguration<DiscountCardStatus>
{
    public void Configure(EntityTypeBuilder<DiscountCardStatus> builder)
    {
        builder.ToTable("DiscountCardStatus000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.State, "State", "int", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.BranchMask, "BranchMask", "bigint", "(0)");
    }
}

public class DiscountCardTypeConfiguration : IEntityTypeConfiguration<DiscountCardType>
{
    public void Configure(EntityTypeBuilder<DiscountCardType> builder)
    {
        builder.ToTable("DiscountTypesCard000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Name, "Name", "nvarchar(100)", "''");
        builder.Column(x => x.MinimumPurchases, "DonateCond", "float", "(0)");
        builder.Column(x => x.Period, "Period", "int", "(0)");
        builder.Column(x => x.CurrencyId, "CurrencyGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.DiscountTypeId, "DiscType", "uniqueidentifier", "0x00");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.BranchMask, "BranchMask", "bigint", "(0)");
        builder.Column(x => x.UsesPoints, "UsePoint", "int", "(0)");
        builder.Column(x => x.CollectPoint, "CollectPoint", "float", "(0)");
        builder.Column(x => x.SpendPoint, "SpendPoint", "float", "(0)");
        builder.Column(x => x.IsFinishedDate, "IsFinishedDate", "float", "(0)");
    }
}

public class DiscountTypeItemConfiguration : IEntityTypeConfiguration<DiscountTypeItem>
{
    public void Configure(EntityTypeBuilder<DiscountTypeItem> builder)
    {
        builder.ToTable("DiscountTypesItems000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Target, "Type", "int", "(0)");
        builder.Column(x => x.ItemId, "ItemGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Value, "Value", "float", "(0)");
        builder.Column(x => x.Kind, "DiscountType", "int", "(0)");
    }
}

public class DiscountRangeConfiguration : IEntityTypeConfiguration<DiscountRange>
{
    public void Configure(EntityTypeBuilder<DiscountRange> builder)
    {
        builder.ToTable("DiscountRange000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.From, "From", "float", "(0)");
        builder.Column(x => x.To, "To", "float", "(0)");
        builder.Column(x => x.Kind, "Type", "int", "(0)");
        builder.Column(x => x.Value, "Value", "float", "(0)");
        builder.Column(x => x.ParentId, "ParentID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.Id, "DiscountRange000_ndx_209");
    }
}

public class DiscountTypeConfiguration : IEntityTypeConfiguration<DiscountType>
{
    public void Configure(EntityTypeBuilder<DiscountType> builder)
    {
        builder.ToTable("DiscountTypes000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.SortNumber, "SortNum", "int", "(0)");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.Abbreviation, "Abbrev", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.LatinAbbreviation, "LatinAbbrev", "nvarchar(250)", "''");
        builder.Column(x => x.MinimumTotal, "DonateCond", "float", "(0)");
        builder.Column(x => x.BeginDate, "BeginDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.EndDate, "EndDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.AccountId, "Account", "uniqueidentifier", "0x00");
        builder.Column(x => x.Kind, "Type", "int", "(0)");
        builder.Column(x => x.Value, "Value", "float", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.IsDetailed, "Detailed", "int", "(0)");
        builder.Column(x => x.BranchMask, "BranchMask", "bigint", "(0)");

        builder.Children(x => x.Ranges, x => x.ParentId);
        builder.Children(x => x.Items, x => x.ParentId);
    }
}

public class UserDiscountLimitConfiguration : IEntityTypeConfiguration<UserDiscountLimit>
{
    public void Configure(EntityTypeBuilder<UserDiscountLimit> builder)
    {
        builder.ToTable("UserMaxDiscounts000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.UserId, "UserGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BillTypeId, "BillTypeGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Discount, "Discount", "float", "(0)");
        builder.Column(x => x.MinPrice, "MinPrice", "int", "(0)");

        builder.HasIndex(x => x.UserId, "UserMaxDiscounts000_ndx_170");
        builder.HasIndex(x => x.BillTypeId, "UserMaxDiscounts000_ndx_171");
        builder.HasIndex(x => x.Discount, "UserMaxDiscounts000_ndx_172");
        builder.HasIndex(x => x.MinPrice, "UserMaxDiscounts000_ndx_173");
    }
}
