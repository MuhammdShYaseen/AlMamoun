using AlMamoun.Domain.Exchange.Statements;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Exchange/Statements مع جداولها.

public class StatementConfiguration : IEntityTypeConfiguration<Statement>
{
    public void Configure(EntityTypeBuilder<Statement> builder)
    {
        builder.ToTable("TrnStatement000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.TypeId, "TypeGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.IncomingStatement, "IncomingStatement", "nvarchar(100)", "''");
        builder.Column(x => x.FaxNo, "FaxNo", "nvarchar(100)", "''");
        builder.Column(x => x.SignerName, "SignerName", "nvarchar(100)", "''");
        builder.Column(x => x.Total, "Total", "float", "(0)");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.CurrencyId2, "CurrencyGUID2", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate2, "CurrencyVal2", "float", "(0)");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.CustomerId, "CustomerGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.DueDate, "DueDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Notes, "Notes", "nvarchar(100)", "''");
        builder.Column(x => x.BranchMask, "branchMask", "bigint", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.TotalInCurrency2, "TotalInCur2", "float", "(0)");
        builder.Column(x => x.Branch, "Branch", "uniqueidentifier", "0x00");
        builder.Column(x => x.IsGenerated, "IsGeneratd", "int", "(0)");
        builder.Column(x => x.SourceAccount, "SourceAcc", "uniqueidentifier", "0x00");
        builder.Column(x => x.DestinationAccount, "DestAcc", "uniqueidentifier", "0x00");
        builder.Column(x => x.CheckKey, "CheckKey", "nvarchar(250)", "''");
        builder.Column(x => x.OfficeId, "OfficeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ReceiverOffice, "RecieverOffice", "uniqueidentifier", "0x00");
        builder.Column(x => x.OutStatementType, "OutStatementType", "uniqueidentifier", "0x00");
        builder.Column(x => x.OutStatementNumber, "OutStatementNumber", "int", "(0)");
        builder.Column(x => x.TransferCurrencyId, "TransferCurrencyGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.TransferCurrencyRate, "TransferCurrencyVal", "float", "(0)");

        builder.HasIndex(x => x.Number, "TrnStatement000_ndx_453");
        builder.HasIndex(x => x.TypeId, "TrnStatement000_ndx_454");
        builder.Children(x => x.Items, x => x.ParentId);
    }
}

public class StatementItemConfiguration : IEntityTypeConfiguration<StatementItem>
{
    public void Configure(EntityTypeBuilder<StatementItem> builder)
    {
        builder.ToTable("TrnStatementItems000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.OriginalCode, "OriginalCode", "nvarchar(100)", "''");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.DueDate, "DueDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.StatementNumber, "StatementNumber", "nvarchar(100)", "''");
        builder.Column(x => x.SenderId, "SenderGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Receiver1Id, "Receiver1_GUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Receiver2Id, "Receiver2_GUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Receiver3Id, "Receiver3_GUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.PayType, "PayType", "int", "(0)");
        builder.Column(x => x.AccountId, "AccountGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Amount, "Amount", "float", "(0)");
        builder.Column(x => x.Wages, "Wages", "float", "(0)");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.WagesType, "WagesType", "int", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(100)", "''");
        builder.Column(x => x.BranchMask, "branchMask", "bigint", "(0)");
        builder.Column(x => x.Discount, "Discount", "float", "(0)");
        builder.Column(x => x.MustCashedAmount, "MustCashedAmount", "float", "(0)");
        builder.Column(x => x.MustPaidAmount, "MustPaidAmount", "float", "(0)");
        builder.Column(x => x.IsVoucherGenerated, "IsVoucherGenerated", "int", "(0)");
        builder.Column(x => x.VoucherState, "VoucherState", "int", "(0)");
        builder.Column(x => x.TransferVoucherId, "TransferVoucherGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CreditAccount, "CreditAcc", "uniqueidentifier", "0x00");
        builder.Column(x => x.NetWages, "NetWages", "float", "(0)");
        builder.Column(x => x.Amount2, "Amount2", "float", "(0)");
        builder.Column(x => x.CurrencyId2, "CurrencyGUID2", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate2, "CurrencyVal2", "float", "(0)");
        builder.Column(x => x.WagesCost, "WagesCost", "float", "(0)");
        builder.Column(x => x.DestinationId, "DestinationGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.SourceBranch, "SourceBranch", "uniqueidentifier", "0x00");
        builder.Column(x => x.DestinationBranch, "DestinationBranch", "uniqueidentifier", "0x00");
        builder.Column(x => x.DestinationType, "DestinationType", "int", "(0)");
        builder.Column(x => x.Reason, "Reason", "nvarchar(250)", "''");
    }
}

public class StatementTypeConfiguration : IEntityTypeConfiguration<StatementType>
{
    public void Configure(EntityTypeBuilder<StatementType> builder)
    {
        builder.ToTable("TrnStatementTypes000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.SortNumber, "SortNum", "int", "(0)");
        builder.Column(x => x.Name, "Name", "nvarchar(100)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(100)", "''");
        builder.Column(x => x.Abbreviation, "Abbrev", "nvarchar(100)", "''");
        builder.Column(x => x.LatinAbbreviation, "LatinAbbrev", "nvarchar(100)", "''");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.SourceAccount, "SourceAcc", "uniqueidentifier", "0x00");
        builder.Column(x => x.DestinationAccount, "DestAcc", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchMask, "BranchMask", "bigint", "(0)");
        builder.Column(x => x.ExchangeCurrency, "ExchangeCurrency", "uniqueidentifier", "0x00");
        builder.Column(x => x.PayCurrency, "PayCurrency", "uniqueidentifier", "0x00");
        builder.Column(x => x.GenerateVoucher, "bGenerateVoucher", "int", "(0)");
        builder.Column(x => x.CreditAccount, "CreditAcc", "uniqueidentifier", "0x00");
        builder.Column(x => x.MenuName, "MenuName", "nvarchar(100)", "''");
        builder.Column(x => x.MenuLatinName, "MenuLatinName", "nvarchar(100)", "''");
        builder.Column(x => x.CodedKey, "CodedKey", "nvarchar(250)", "''");
        builder.Column(x => x.IsOut, "IsOut", "int", "(0)");
        builder.Column(x => x.BriefEntry, "bBriefEntry", "int", "(0)");
        builder.Column(x => x.Office, "bOffice", "int", "(0)");
        builder.Column(x => x.OfficeId, "OfficeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ExchangeRatesAccountId, "ExcahngeRatesAccGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ChangeDestinationOffice, "bChangeDestOffice", "int", "(0)");
        builder.Column(x => x.ForBankTransfer, "bForBankTransfer", "int", "(0)");
        builder.Column(x => x.WagesAccountId, "WagesAccGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.WagesRatio, "WagesRatio", "float", "(0)");
        builder.Column(x => x.ValueBaseField, "bValBaseField", "bit", "(0)");
        builder.Column(x => x.ExchangeCurrencyRate, "ExchangeCurrencyVal", "float", "(0)");
        builder.Column(x => x.PayCurrencyRate, "PayCurrencyVal", "float", "(0)");
        builder.Column(x => x.AutoGenerateVoucher, "bAutoGenerateVoucher", "bit", "(0)");
        builder.Column(x => x.AutoPaid, "bAutoPaied", "bit", "(0)");
        builder.Column(x => x.DiscountAllWages, "bDiscountAllWages", "bit", "(0)");
        builder.Column(x => x.LocalCurrencyWages, "bLocalCurrencyWages", "bit", "(0)");
        builder.Column(x => x.AutoGenerateOutStatement, "bAutoGenOutStatement", "bit", "(0)");
        builder.Column(x => x.ReceiverOfficeId, "RecieverOfficeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ReceiverOfficeWagesRatio, "RecieverOfficeWagesRatio", "float", "(0)");
        builder.Column(x => x.OutStatementType, "OutStatementType", "uniqueidentifier", "0x00");
        builder.Column(x => x.TransferCurrencyId, "TransferCurrencyGuid", "uniqueidentifier", "0x00");
    }
}
