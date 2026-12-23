using AlMamoun.Domain.PointOfSale.Payments;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد PointOfSale/Payments مع جداولها.

public class PosCashVoucherConfiguration : IEntityTypeConfiguration<PosCashVoucher>
{
    public void Configure(EntityTypeBuilder<PosCashVoucher> builder)
    {
        builder.ToTable("POSPayRecieveTable000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyValue", "float", "(0)");
        builder.Column(x => x.FromAccountId, "FromAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ToAccountId, "ToAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Total, "Total", "float", "(0)");
        builder.Column(x => x.BranchId, "BranchGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.BillNumber, "BillNumber", "float", "(0)");
        builder.Column(x => x.BillName, "BillName", "nvarchar(250)", "''");
        builder.Column(x => x.PayId, "PayGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CheckNumber, "CheckNumber", "nvarchar(100)", "''");
        builder.Column(x => x.CostCenterId, "CostGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.InsertTime, "InsertTime", "datetime", "'1/1/1980'");
    }
}

public class PosChequeItemConfiguration : IEntityTypeConfiguration<PosChequeItem>
{
    public void Configure(EntityTypeBuilder<PosChequeItem> builder)
    {
        builder.ToTable("POSCheckItem000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.CheckId, "CheckID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Used, "Used", "int", "(0)");
        builder.Column(x => x.CurrencyId, "CurID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurVal", "float", "(0)");
        builder.Column(x => x.ParentId, "ParentID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.Id, "POSCheckItem000_ndx_206");
    }
}

public class PosPayReceiveConfiguration : IEntityTypeConfiguration<PosPayReceive>
{
    public void Configure(EntityTypeBuilder<PosPayReceive> builder)
    {
        builder.ToTable("ppr000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.FromAccountId, "FromAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ToAccountId, "ToAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Total, "Total", "float", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.BranchId, "BranchGUID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.Type, "ppr000_ndx_196");
        builder.HasIndex(x => x.Date, "ppr000_ndx_197");
    }
}

public class PosPaymentConfiguration : IEntityTypeConfiguration<PosPayment>
{
    public void Configure(EntityTypeBuilder<PosPayment> builder)
    {
        builder.ToTable("POSPaymentsPackage000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.DeferredAccount, "DeferredAccount", "uniqueidentifier", "0x00");
        builder.Column(x => x.DeferredAmount, "DeferredAmount", "float", "(0)");
        builder.Column(x => x.ReturnVoucherValue, "ReturnVoucherValue", "float", "(0)");
        builder.Column(x => x.ReturnVoucherNumber, "ReturnVoucherNumber", "nvarchar(250)", "''");
        builder.Column(x => x.ReturnVoucherId, "ReturnVoucherID", "uniqueidentifier", "0x00");
        builder.Column(x => x.RoundedValue, "RoundedValue", "float", "(0)");
        builder.Column(x => x.PayType, "PayType", "int", "(0)");
    }
}

public class PosPaymentChequeConfiguration : IEntityTypeConfiguration<PosPaymentCheque>
{
    public void Configure(EntityTypeBuilder<PosPaymentCheque> builder)
    {
        builder.ToTable("POSPaymentsPackageCheck000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.Paid, "Paid", "float", "(0)");
        builder.Column(x => x.Number, "Number", "nvarchar(250)", "''");
        builder.Column(x => x.Type, "Type", "uniqueidentifier", "0x00");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.CreditAccountId, "CreditAccID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DebitAccountId, "DebitAccID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyValue", "float", "(0)");
        builder.Column(x => x.NewVoucher, "NewVoucher", "int", "(0)");
        builder.Column(x => x.ChildId, "ChildID", "uniqueidentifier", "0x00");
    }
}

public class PosPaymentCurrencyConfiguration : IEntityTypeConfiguration<PosPaymentCurrency>
{
    public void Configure(EntityTypeBuilder<PosPaymentCurrency> builder)
    {
        builder.ToTable("POSPaymentsPackageCurrency000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.Equal, "Equal", "float", "(0)");
        builder.Column(x => x.Value, "Value", "float", "(0)");
        builder.Column(x => x.Paid, "Paid", "float", "(0)");
        builder.Column(x => x.Remainder, "Remainder", "float", "(0)");
        builder.Column(x => x.Returned, "Returned", "float", "(0)");
    }
}

public class PosPaymentEntryLinkConfiguration : IEntityTypeConfiguration<PosPaymentEntryLink>
{
    public void Configure(EntityTypeBuilder<PosPaymentEntryLink> builder)
    {
        builder.ToTable("POSPaymentLink000");
        builder.HasKey(x => x.EntryId).IsClustered(true);
        builder.Ignore(x => x.Id);

        builder.Column(x => x.EntryId, "EntryGuid", "uniqueidentifier", "0x00", nullable: false);
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Type, "Type", "int", "(0)");
    }
}
