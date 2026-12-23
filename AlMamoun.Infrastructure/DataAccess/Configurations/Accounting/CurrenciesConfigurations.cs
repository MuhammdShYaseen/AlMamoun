using AlMamoun.Domain.Accounting.Currencies;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Accounting/Currencies مع جداولها.

public class CurrencyConfiguration : IEntityTypeConfiguration<Currency>
{
    public void Configure(EntityTypeBuilder<Currency> builder)
    {
        builder.ToTable("my000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.Rate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.PartName, "PartName", "nvarchar(250)", "''");
        builder.Column(x => x.PartPrecision, "PartPrecision", "int", "(0)");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.LatinPartName, "LatinPartName", "nvarchar(250)", "''");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.BranchMask, "branchMask", "bigint", "(0)");

        builder.HasIndex(x => x.Code, "my000_ndx_19");
        builder.HasIndex(x => x.Name, "my000_ndx_20");
        builder.HasIndex(x => x.BranchMask, "my000_ndx_21");
        builder.HasIndex(x => new { x.Number, x.Id, x.BranchMask }, "my000_Key_0");
    }
}

public class CurrencyRateConfiguration : IEntityTypeConfiguration<CurrencyRate>
{
    public void Configure(EntityTypeBuilder<CurrencyRate> builder)
    {
        builder.ToTable("mh000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Rate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");

        builder.HasIndex(x => x.CurrencyId, "mh000_ndx_138");
        builder.HasIndex(x => x.Date, "mh000_ndx_139");
    }
}
