using AlMamoun.Domain.Accounting.Payments;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Accounting/Payments مع جداولها.

public class DebtSettlementConfiguration : IEntityTypeConfiguration<DebtSettlement>
{
    public void Configure(EntityTypeBuilder<DebtSettlement> builder)
    {
        builder.ToTable("bp000");
        builder.HasKey(x => x.Id).IsClustered(false);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.DebtLineId, "DebtGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.PaymentLineId, "PayGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.PayType, "PayType", "int", "(0)");
        builder.Column(x => x.Value, "Val", "float", "(0)");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.PaymentCategory, "RecType", "int", "(0)");
        builder.Column(x => x.DebitType, "DebitType", "int", "(0)");
        builder.Column(x => x.ParentDebitId, "ParentDebitGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ParentPayId, "ParentPayGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.PayValue, "PayVal", "float", "(0)");
        builder.Column(x => x.PayCurrencyRate, "PayCurVal", "float", "(0)");

        builder.HasIndex(x => x.DebtLineId, "bp000_ndx_128").IsClustered();
        builder.HasIndex(x => x.PaymentLineId, "bp000_ndx_129");
    }
}

public class PaymentVoucherConfiguration : IEntityTypeConfiguration<PaymentVoucher>
{
    public void Configure(EntityTypeBuilder<PaymentVoucher> builder)
    {
        builder.ToTable("py000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Notes, "Notes", "nvarchar(1000)", "''");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.Skip, "Skip", "int", "(0)");
        builder.Column(x => x.Security, "Security", "float", "(0)");
        builder.Column(x => x.Number1, "Num1", "float", "(0)");
        builder.Column(x => x.Number2, "Num2", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.TypeId, "TypeGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AccountId, "AccountGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchId, "BranchGUID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.Number, "py000_ndx_29");
        builder.HasIndex(x => x.Date, "py000_ndx_30");
        builder.HasIndex(x => x.BranchId, "py000_ndx_31");
        builder.HasIndex(x => new { x.TypeId, x.Number, x.BranchId }, "py000_Key_0").IsUnique().HasFilter(null);
    }
}
