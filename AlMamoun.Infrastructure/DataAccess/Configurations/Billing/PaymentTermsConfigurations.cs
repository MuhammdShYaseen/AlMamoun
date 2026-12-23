using AlMamoun.Domain.Billing.PaymentTerms;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Billing/PaymentTerms مع جداولها.

public class PaymentTermConfiguration : IEntityTypeConfiguration<PaymentTerm>
{
    public void Configure(EntityTypeBuilder<PaymentTerm> builder)
    {
        builder.ToTable("pt000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.OwnerType, "Type", "int", "(0)");
        builder.Column(x => x.OwnerId, "RefGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Term, "Term", "int", "(0)");
        builder.Column(x => x.Days, "Days", "int", "(0)");
        builder.Column(x => x.IsDisabled, "Disable", "bit", "(0)");
        builder.Column(x => x.CalculationOptions, "CalcOptions", "bigint", "(0)");
        builder.Column(x => x.CustomerAccountId, "CustAcc", "uniqueidentifier", "0x00");
        builder.Column(x => x.Debit, "Debit", "float", "(0)");
        builder.Column(x => x.Credit, "Credit", "float", "(0)");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.DueDate, "DueDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.IsTransferred, "IsTransfered", "bit", "(0)");
        builder.Column(x => x.TypeId, "TypeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.OriginDate, "OriginDate", "datetime", "'1/1/1980'");

        builder.HasIndex(x => x.OwnerId, "pt000_ndx_126");
        builder.Children(x => x.Installments, x => x.ParentId);
    }
}

public class PaymentTermInstallmentConfiguration : IEntityTypeConfiguration<PaymentTermInstallment>
{
    public void Configure(EntityTypeBuilder<PaymentTermInstallment> builder)
    {
        builder.ToTable("ti000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Days, "Days", "int", "(0)");
        builder.Column(x => x.DiscountRatio, "DiscountRatio", "float", "(0)");
        builder.Column(x => x.DiscountValue, "DiscountVal", "float", "(0)");
        builder.Column(x => x.DiscountAccountId, "DiscountAccGUID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.ParentId, "ti000_ndx_127");
    }
}
