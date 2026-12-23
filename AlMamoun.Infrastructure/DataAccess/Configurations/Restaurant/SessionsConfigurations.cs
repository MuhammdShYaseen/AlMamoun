using AlMamoun.Domain.Restaurant.Sessions;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Restaurant/Sessions مع جداولها.

public class RestaurantCashEntryConfiguration : IEntityTypeConfiguration<RestaurantCashEntry>
{
    public void Configure(EntityTypeBuilder<RestaurantCashEntry> builder)
    {
        builder.ToTable("RestEntry000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.AccountId, "AccID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CashId, "CashID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Equal, "Equal", "float", "(0)");
        builder.Column(x => x.Value, "Value", "float", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Note, "Note", "nvarchar(250)", "''");

        builder.HasIndex(x => x.Id, "RestEntry000_ndx_294");
    }
}

public class RestaurantDrawerResetConfiguration : IEntityTypeConfiguration<RestaurantDrawerReset>
{
    public void Configure(EntityTypeBuilder<RestaurantDrawerReset> builder)
    {
        builder.ToTable("RestResetDrawer000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.User, "User", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.EntryNumber, "EntryNumber", "bigint", "(0)");
        builder.Column(x => x.DrawerId, "DrawerID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Recycled, "Recycled", "float", "(0)");
        builder.Column(x => x.Cashed, "Cashed", "float", "(0)");

        builder.HasIndex(x => x.Id, "RestResetDrawer000_ndx_288");
        builder.Children(x => x.Items, x => x.ParentId);
    }
}

public class RestaurantDrawerResetItemConfiguration : IEntityTypeConfiguration<RestaurantDrawerResetItem>
{
    public void Configure(EntityTypeBuilder<RestaurantDrawerResetItem> builder)
    {
        builder.ToTable("RestResetDrawerItem000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Value, "Value", "float", "(0)");
        builder.Column(x => x.Paid, "Paid", "float", "(0)");
        builder.Column(x => x.Recycled, "Recycled", "float", "(0)");
        builder.Column(x => x.CurrencyId, "CurrencyID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyValue", "float", "(0)");

        builder.HasIndex(x => x.Id, "RestResetDrawerItem000_ndx_289");
    }
}

public class RestaurantPeriodConfiguration : IEntityTypeConfiguration<RestaurantPeriod>
{
    public void Configure(EntityTypeBuilder<RestaurantPeriod> builder)
    {
        builder.ToTable("RestPeriod000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "bigint", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.UserId, "UserID", "uniqueidentifier", "0x00");
        builder.Column(x => x.IsClosed, "IsClosed", "int", "(0)");
        builder.Column(x => x.IsOpened, "IsOpend", "int", "(0)");
        builder.Column(x => x.StartTime, "StartTime", "datetime", "'1/1/1980'");
        builder.Column(x => x.ClosedTime, "ClosedTime", "datetime", "'1/1/1980'");

        builder.HasIndex(x => x.Id, "RestPeriod000_ndx_291");
    }
}
