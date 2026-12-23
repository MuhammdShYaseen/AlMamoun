using AlMamoun.Domain.Inventory.PackingLists;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Inventory/PackingLists مع جداولها.

public class PackingListConfiguration : IEntityTypeConfiguration<PackingList>
{
    public void Configure(EntityTypeBuilder<PackingList> builder)
    {
        builder.ToTable("km000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.TotalCartons, "TotalCtn", "float", "(0)");
        builder.Column(x => x.TotalQuantity, "TotalQty", "float", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.Number1, "Num1", "float", "(0)");
        builder.Column(x => x.Number2, "Num2", "float", "(0)");
        builder.Column(x => x.Number3, "Num3", "float", "(0)");
        builder.Column(x => x.Number4, "Num4", "float", "(0)");
        builder.Column(x => x.Number5, "Num5", "float", "(0)");
        builder.Column(x => x.Str1, "Str1", "nvarchar(100)", "''");
        builder.Column(x => x.Str2, "Str2", "nvarchar(100)", "''");
        builder.Column(x => x.Str3, "Str3", "nvarchar(100)", "''");
        builder.Column(x => x.Str4, "Str4", "nvarchar(100)", "''");
        builder.Column(x => x.Date1, "Date1", "datetime", "'1/1/1980'");
        builder.Column(x => x.Date2, "Date2", "datetime", "'1/1/1980'");
        builder.Column(x => x.Date3, "Date3", "datetime", "'1/1/1980'");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.BillId, "BillGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchId, "BranchGUID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.Code, "km000_ndx_445");
        builder.HasIndex(x => x.Date, "km000_ndx_446");
        builder.HasIndex(x => x.BranchId, "km000_ndx_447");
        builder.Children(x => x.Items, x => x.ParentId);
    }
}

public class PackingListItemConfiguration : IEntityTypeConfiguration<PackingListItem>
{
    public void Configure(EntityTypeBuilder<PackingListItem> builder)
    {
        builder.ToTable("ki000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.FromNumber, "FromNum", "float", "(0)");
        builder.Column(x => x.ToNumber, "ToNum", "float", "(0)");
        builder.Column(x => x.Unit, "Unity", "int", "(0)");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Weight, "Weight", "float", "(0)");
        builder.Column(x => x.XDim, "XDim", "float", "(0)");
        builder.Column(x => x.YDim, "YDim", "float", "(0)");
        builder.Column(x => x.ZDim, "ZDim", "float", "(0)");
        builder.Column(x => x.Number1, "Num1", "float", "(0)");
        builder.Column(x => x.Number2, "Num2", "float", "(0)");
        builder.Column(x => x.Number3, "Num3", "float", "(0)");
        builder.Column(x => x.Number4, "Num4", "float", "(0)");
        builder.Column(x => x.Number5, "Num5", "float", "(0)");
        builder.Column(x => x.Number6, "Num6", "float", "(0)");
        builder.Column(x => x.Str1, "Str1", "nvarchar(100)", "''");
        builder.Column(x => x.Str2, "Str2", "nvarchar(100)", "''");
        builder.Column(x => x.Str3, "Str3", "nvarchar(100)", "''");
        builder.Column(x => x.Str4, "Str4", "nvarchar(100)", "''");
        builder.Column(x => x.Date1, "Date1", "datetime", "'1/1/1980'");
        builder.Column(x => x.Date2, "Date2", "datetime", "'1/1/1980'");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialId, "MatGUID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.ParentId, "ki000_ndx_448");
    }
}
