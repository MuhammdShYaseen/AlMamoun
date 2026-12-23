using AlMamoun.Domain.Exchange.BankTransfers;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Exchange/BankTransfers مع جداولها.

public class BankTransferConfiguration : IEntityTypeConfiguration<BankTransfer>
{
    public void Configure(EntityTypeBuilder<BankTransfer> builder)
    {
        builder.ToTable("TrnBankTrans000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.SenderName, "SenderName", "nvarchar(250)", "''");
        builder.Column(x => x.SenderAccountId, "SenderAccountGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.PayeeName, "PayeeName", "nvarchar(250)", "''");
        builder.Column(x => x.PayeeAccount, "PayeeAccount", "nvarchar(250)", "''");
        builder.Column(x => x.PayeeBankId, "PayeeBankGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Amount, "Amount", "float", "(0)");
        builder.Column(x => x.CurrencyId, "CurrencyGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.MediatorBankId, "MediatorBankGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.BranchId, "BranchGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.SecurityNumber, "SecurityNumber", "nvarchar(100)", "''");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.ExchangeId, "ExchangeGuid", "uniqueidentifier", "0x00");
    }
}

public class BankTransferOrderConfiguration : IEntityTypeConfiguration<BankTransferOrder>
{
    public void Configure(EntityTypeBuilder<BankTransferOrder> builder)
    {
        builder.ToTable("TrnTransferBankOrder000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.PayeeBankName, "PayeeBankName", "nvarchar(100)", "''");
        builder.Column(x => x.PayeeBankSwift, "PayeeBankSwift", "nvarchar(250)", "''");
        builder.Column(x => x.PayeeBankBranch, "PayeeBankBranch", "nvarchar(250)", "''");
        builder.Column(x => x.PayeeBankAddress, "PayeeBankAddress", "nvarchar(250)", "''");
        builder.Column(x => x.PayeeAccountNumber, "PayeeAccountNumber", "nvarchar(250)", "''");
        builder.Column(x => x.PayeeIban, "PayeeIBAN", "nvarchar(250)", "''");
        builder.Column(x => x.PayeeId, "PayeeGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.SenderId, "SenderGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MediatorAccountNumberId, "MediatorAccountNumberGUID", "uniqueidentifier", "0x00");
    }
}

public class ExchangeBankConfiguration : IEntityTypeConfiguration<ExchangeBank>
{
    public void Configure(EntityTypeBuilder<ExchangeBank> builder)
    {
        builder.ToTable("TrnBank000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Swift, "Swift", "nvarchar(250)", "''");
        builder.Column(x => x.Country, "Country", "nvarchar(250)", "''");
        builder.Column(x => x.Branch, "Branch", "nvarchar(250)", "''");
        builder.Column(x => x.AccountId, "AccountGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.DefaultBankAccount, "DefBankAccount", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.BranchMask, "BranchMask", "bigint", "(0)");
        builder.Column(x => x.PrintForm, "PrintForm", "nvarchar(250)", "''");
    }
}

public class ExchangeBankAccountConfiguration : IEntityTypeConfiguration<ExchangeBankAccount>
{
    public void Configure(EntityTypeBuilder<ExchangeBankAccount> builder)
    {
        builder.ToTable("TrnBankAccountNumber000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.AccountNumber, "AccountNumber", "nvarchar(100)", "''");
        builder.Column(x => x.AccountId, "AccountGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.BankId, "BankGuid", "uniqueidentifier", "0x00");
    }
}
