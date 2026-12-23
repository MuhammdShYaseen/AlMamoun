using AlMamoun.Domain.Exchange.Transfers;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Exchange/Transfers مع جداولها.

public class AgentTransferPaymentConfiguration : IEntityTypeConfiguration<AgentTransferPayment>
{
    public void Configure(EntityTypeBuilder<AgentTransferPayment> builder)
    {
        builder.ToTable("TrnAgentVoucherPay000");
        builder.HasKey(x => x.VoucherId).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.VoucherId, "VoucherGuid", "uniqueidentifier", "0x00", nullable: false);
        builder.Column(x => x.AgentName, "AgentName", "nvarchar(250)", "''");
        builder.Column(x => x.Wages, "Wages", "float", "(0)");
        builder.Column(x => x.CurrencyId, "CurrencyGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.Destination, "Destination", "nvarchar(250)", "''");
        builder.Column(x => x.AgentVoucherCode, "AgentVoucherCode", "nvarchar(250)", "''");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
    }
}

public class BlacklistedCustomerConfiguration : IEntityTypeConfiguration<BlacklistedCustomer>
{
    public void Configure(EntityTypeBuilder<BlacklistedCustomer> builder)
    {
        builder.ToTable("TrnBlackList000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.CustomerName, "CustomerName", "nvarchar(250)", "''");
        builder.Column(x => x.CustomerNumber, "CustomerNumber", "nvarchar(250)", "''");
        builder.Column(x => x.AddingDate, "AddingDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.LastModifyingDate, "LastModifyingDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.IsActivated, "bIsActivated", "bit", "(0)");
    }
}

public class CompanyTransferCardConfiguration : IEntityTypeConfiguration<CompanyTransferCard>
{
    public void Configure(EntityTypeBuilder<CompanyTransferCard> builder)
    {
        builder.ToTable("TrnTransferCompanyCard000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.IsOut, "IsOut", "bit", "(0)");
        builder.Column(x => x.BranchId, "BranchID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Time, "Time", "datetime", "'1/1/1980'");
        builder.Column(x => x.InternalNumber, "InternalNumber", "int", "(0)");
        builder.Column(x => x.Note, "Note", "nvarchar(250)", "''");
        builder.Column(x => x.TransferNumber, "TrnNumber", "nvarchar(100)", "''");
        builder.Column(x => x.Source, "Source", "nvarchar(250)", "''");
        builder.Column(x => x.CountryCode, "CountryCode", "nvarchar(250)", "''");
        builder.Column(x => x.ReceiveDate, "ReciveDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.FirstPersonName, "FirstPersonName", "nvarchar(250)", "''");
        builder.Column(x => x.FirstPersonFather, "FirstPersonFather", "nvarchar(250)", "''");
        builder.Column(x => x.FirstPersonLastName, "FirstPersonLastName", "nvarchar(250)", "''");
        builder.Column(x => x.InCardCurrencyId, "InCardCurrencyID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ValueInCardCurrency, "ValueInCardCurrency", "float", "(0)");
        builder.Column(x => x.CardCurrencyRate, "CardCurrencyValue", "float", "(0)");
        builder.Column(x => x.Wages, "Wags", "float", "(0)");
        builder.Column(x => x.ValueInDefaultCurrency, "ValueInDefaultCurrency", "float", "(0)");
        builder.Column(x => x.ActualCurrencyRate, "ActualCurrencyValue", "float", "(0)");
        builder.Column(x => x.DocumentTypeId, "DocumentTypeId", "uniqueidentifier", "0x00");
        builder.Column(x => x.Address, "Address", "nvarchar(250)", "''");
        builder.Column(x => x.SecondPersonName, "SecondPersonName", "nvarchar(250)", "''");
        builder.Column(x => x.SecondPersonFather, "SecondPersonFather", "nvarchar(250)", "''");
        builder.Column(x => x.SecondPersonLastName, "SecondPersonLastName", "nvarchar(250)", "''");
        builder.Column(x => x.TransferCause, "TrnCause", "nvarchar(250)", "''");
        builder.Column(x => x.DocumentNumber, "DocumentNumber", "nvarchar(250)", "''");
        builder.Column(x => x.UserId, "UserId", "uniqueidentifier", "0x00");
        builder.Column(x => x.UserCenterId, "UserCenterGuid", "uniqueidentifier", "0x00");
    }
}

public class TransferFeeConfiguration : IEntityTypeConfiguration<TransferFee>
{
    public void Configure(EntityTypeBuilder<TransferFee> builder)
    {
        builder.ToTable("TrnWages000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Name, "Name", "nvarchar(100)", "''");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.UseRange, "UseRange", "bit", "(0)");
        builder.Column(x => x.UsePercent, "UsePercent", "bit", "(0)");
        builder.Column(x => x.LowWages, "LowWages", "float", "(0)");
        builder.Column(x => x.Ratio, "Ratio", "float", "(0)");
        builder.Column(x => x.RatioType, "RatioType", "int", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.BranchMask, "BranchMask", "bigint", "(0)");

        builder.Children(x => x.Ranges, x => x.ParentId);
    }
}

public class TransferFeeRangeConfiguration : IEntityTypeConfiguration<TransferFeeRange>
{
    public void Configure(EntityTypeBuilder<TransferFeeRange> builder)
    {
        builder.ToTable("TrnWagesItem000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MinAmount, "MinAmount", "float", "(0)");
        builder.Column(x => x.MaxAmount, "MaxAmount", "float", "(0)");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.Wage, "Wage", "float", "(0)");
        builder.Column(x => x.WageCurrencyId, "WageCurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.WageCurrencyRate, "WageCurrencyVal", "float", "(0)");
        builder.Column(x => x.Ratio, "Ratio", "float", "(0)");
    }
}

public class TransferFeeShareConfiguration : IEntityTypeConfiguration<TransferFeeShare>
{
    public void Configure(EntityTypeBuilder<TransferFeeShare> builder)
    {
        builder.ToTable("TrnRatio000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.SourceAccountRatio, "SourceAccRatio", "float", "(0)");
        builder.Column(x => x.DestinationAccountRatio, "DestAccRatio", "float", "(0)");
        builder.Column(x => x.GeneralAccountRatio, "GeneralAccRatio", "float", "(0)");
        builder.Column(x => x.BranchMask, "BranchMask", "bigint", "(0)");
    }
}

public class TransferHistoryEntryConfiguration : IEntityTypeConfiguration<TransferHistoryEntry>
{
    public void Configure(EntityTypeBuilder<TransferHistoryEntry> builder)
    {
        builder.ToTable("TrnVoucherProc000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.VoucherId, "VoucherGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Branch, "Branch", "uniqueidentifier", "0x00");
        builder.Column(x => x.DateTime, "DateTime", "datetime", "'1/1/1980'");
        builder.Column(x => x.StateBefore, "StateBefore", "int", "(0)");
        builder.Column(x => x.StateAfter, "StateAfter", "int", "(0)");
        builder.Column(x => x.ProcType, "ProcType", "int", "(0)");
        builder.Column(x => x.Object, "Object", "uniqueidentifier", "0x00");
        builder.Column(x => x.ObjectType, "ObjectType", "int", "(0)");
        builder.Column(x => x.UserId, "UserGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CenterId, "CenterGuid", "uniqueidentifier", "0x00");
    }
}

public class TransferLimitConfiguration : IEntityTypeConfiguration<TransferLimit>
{
    public void Configure(EntityTypeBuilder<TransferLimit> builder)
    {
        builder.ToTable("TransferConditions000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.FromDate, "FromDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.ToDate, "ToDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Amount, "Amount", "float", "(0)");
        builder.Column(x => x.TotalAmount, "SumAmount", "float", "(0)");
        builder.Column(x => x.TotalCount, "TotalCnt", "int", "(0)");
        builder.Column(x => x.BranchId, "BranchGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CenterId, "CenterGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.AppliesTo, "TransferType", "int", "(0)");
    }
}

public class TransferNotificationConfiguration : IEntityTypeConfiguration<TransferNotification>
{
    public void Configure(EntityTypeBuilder<TransferNotification> builder)
    {
        builder.ToTable("TrnNotify000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.VoucherId, "VoucherGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AmeenUserId, "AmnUserGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.PersonNotified, "PersonNotified", "nvarchar(100)", "''");
        builder.Column(x => x.DateTime, "DateTime", "datetime", "'1/1/1980'");
        builder.Column(x => x.Result, "Result", "int", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(100)", "''");
        builder.Column(x => x.Time, "Time", "datetime", "'1/1/1980'");
        builder.Column(x => x.PersonKind, "PersonKind", "int", "(0)");
    }
}

public class TransferPartialPaymentConfiguration : IEntityTypeConfiguration<TransferPartialPayment>
{
    public void Configure(EntityTypeBuilder<TransferPartialPayment> builder)
    {
        builder.ToTable("TrnVoucherPayeds000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ReceiverId, "RecieverGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.DestinationBranch, "DestBranch", "uniqueidentifier", "0x00");
        builder.Column(x => x.Amount, "Amount", "float", "(0)");
        builder.Column(x => x.CurrencyId, "CurrencyGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Paid, "bPayed", "bit", "(0)");
        builder.Column(x => x.PayerUserId, "PayerUserGuid", "uniqueidentifier", "0x00");
    }
}

public class TransferPartyConfiguration : IEntityTypeConfiguration<TransferParty>
{
    public void Configure(EntityTypeBuilder<TransferParty> builder)
    {
        builder.ToTable("TrnSenderReceiver000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Name, "Name", "nvarchar(100)", "''");
        builder.Column(x => x.MotherName, "MotherName", "nvarchar(100)", "''");
        builder.Column(x => x.FatherName, "FatherName", "nvarchar(100)", "''");
        builder.Column(x => x.LastName, "LastName", "nvarchar(100)", "''");
        builder.Column(x => x.IdentityNo, "IdentityNo", "nvarchar(100)", "''");
        builder.Column(x => x.IdentityType, "IdentityType", "nvarchar(100)", "''");
        builder.Column(x => x.IdentityDate, "IdentityDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Phone1, "Phone1", "nvarchar(100)", "''");
        builder.Column(x => x.Phone2, "Phone2", "nvarchar(100)", "''");
        builder.Column(x => x.Fax, "Fax", "nvarchar(100)", "''");
        builder.Column(x => x.Address, "Address", "nvarchar(100)", "''");
        builder.Column(x => x.Country, "Country", "nvarchar(100)", "''");
        builder.Column(x => x.BranchId, "BranchGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Notes, "Notes", "nvarchar(100)", "''");
        builder.Column(x => x.Email, "EMail", "nvarchar(100)", "''");
        builder.Column(x => x.AccountId, "AccountGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.BranchMask, "branchMask", "bigint", "(0)");
        builder.Column(x => x.DiscountRatio, "DiscountRatio", "float", "(0)");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Mobile, "Mobile", "nvarchar(100)", "''");
        builder.Column(x => x.WarnOnUse, "WarnOnUse", "int", "(0)");
        builder.Column(x => x.BlockOnUse, "BlockOnUse", "int", "(0)");
        builder.Column(x => x.UserName, "UserName", "nvarchar(250)", "''");
        builder.Column(x => x.Password, "Password", "nvarchar(250)", "''");
        builder.Column(x => x.PictureId, "PictureGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Nationality, "Nation", "nvarchar(100)", "''");
        builder.Column(x => x.DocumentExpiryDate, "DocumentExpiryDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.ActualName, "ActualName", "nvarchar(250)", "''");
    }
}

public class TransferPaymentInfoConfiguration : IEntityTypeConfiguration<TransferPaymentInfo>
{
    public void Configure(EntityTypeBuilder<TransferPaymentInfo> builder)
    {
        builder.ToTable("TrnVoucherPayInfo000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.VoucherId, "VoucherGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Receiver1Id, "Receiver1Guid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Receiver2Id, "Receiver2Guid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Receiver3Id, "Receiver3Guid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ActualReceiver, "ActualReceiver", "nvarchar(100)", "''");
        builder.Column(x => x.IdentityCard, "IdentityCard", "nvarchar(100)", "''");
        builder.Column(x => x.IdentityCardType, "IdentityCardType", "nvarchar(100)", "''");
        builder.Column(x => x.IdentityDate, "IdentityDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.IdentityPlace, "IdentityPlace", "nvarchar(100)", "''");
        builder.Column(x => x.IdentityIssuedBy, "IdentityIssuedBy", "nvarchar(100)", "''");
        builder.Column(x => x.Notes, "Notes", "nvarchar(100)", "''");
        builder.Column(x => x.Branch, "Branch", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.ActualReceiverId, "ActualReceiverGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.ActualReceiverNationality, "ActualReceiverNation", "nvarchar(250)", "''");
        builder.Column(x => x.ActualReceiverAddress, "ActualReceiverAddress", "nvarchar(250)", "''");
        builder.Column(x => x.MotherName, "MotherName", "nvarchar(250)", "''");
        builder.Column(x => x.BirthPlace, "BirthPlace", "nvarchar(250)", "''");
        builder.Column(x => x.BirthDate, "BirthDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.PayNotes, "PayNotes", "nvarchar(250)", "''");
        builder.Column(x => x.PayAccount, "PayAccount", "uniqueidentifier", "0x00");
        builder.Column(x => x.PayReceiptCode, "PayRecieptCode", "nvarchar(100)", "''");
        builder.Column(x => x.PaymentId, "PaymentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.PaidAmount, "PaidAmount", "float", "(0)");
        builder.Column(x => x.PaidCurrencyId, "PaidCurrencyGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ExchangeDiff, "ExchangeDiff", "float", "(0)");
        builder.Column(x => x.PaidCurrencyRate, "PaidCurrencyVal", "float", "(0)");
        builder.Column(x => x.PaidRoundAmount, "PaidRoundAmount", "float", "(0)");
        builder.Column(x => x.DocumentExpiryDate, "DocumentExpiryDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.ActualReceiverFatherName, "ActualRecieverFatherName", "nvarchar(250)", "''");
        builder.Column(x => x.ActualReceiverLastName, "ActualRecieverLastName", "nvarchar(250)", "''");
    }
}

public class TransferVoucherConfiguration : IEntityTypeConfiguration<TransferVoucher>
{
    public void Configure(EntityTypeBuilder<TransferVoucher> builder)
    {
        builder.ToTable("TrnTransferVoucher000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.OriginalCode, "OriginalCode", "nvarchar(100)", "''");
        builder.Column(x => x.SourceBranch, "SourceBranch", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.DueDate, "DueDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.StatementNumber, "StatementNumber", "nvarchar(100)", "''");
        builder.Column(x => x.DestinationBranch, "DestinationBranch", "uniqueidentifier", "0x00");
        builder.Column(x => x.SenderId, "SenderGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Receiver1Id, "Receiver1_GUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Receiver2Id, "Receiver2_GUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Receiver3Id, "Receiver3_GUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.PayType, "PayType", "int", "(0)");
        builder.Column(x => x.AccountId, "AccountGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.State, "State", "int", "(0)");
        builder.Column(x => x.Amount, "Amount", "float", "(0)");
        builder.Column(x => x.MustPaidAmount, "MustPaidAmount", "float", "(0)");
        builder.Column(x => x.Wages, "Wages", "float", "(0)");
        builder.Column(x => x.PaidWages, "PaidWages", "float", "(0)");
        builder.Column(x => x.WagesDiscount, "WagesDisc", "float", "(0)");
        builder.Column(x => x.WagesExtra, "WagesExtra", "float", "(0)");
        builder.Column(x => x.ReturnWages, "ReturnWages", "float", "(0)");
        builder.Column(x => x.NotPaidWages, "NotPaidWages", "float", "(0)");
        builder.Column(x => x.NetWages, "NetWages", "float", "(0)");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.WagesType, "WagesType", "int", "(0)");
        builder.Column(x => x.SendDate, "SendDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Approved, "Approved", "int", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(100)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.InternalNumber, "InternalNum", "float", "(0)");
        builder.Column(x => x.BranchMask, "branchMask", "bigint", "(0)");
        builder.Column(x => x.Cashed, "Cashed", "int", "(0)");
        builder.Column(x => x.Paid, "paid", "int", "(0)");
        builder.Column(x => x.Notified, "Notified", "int", "(0)");
        builder.Column(x => x.MustCashedAmount, "MustCashedAmount", "float", "(0)");
        builder.Column(x => x.IsFromStatement, "IsFromStatement", "int", "(0)");
        builder.Column(x => x.StatementId, "StatementGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.PreviousState, "PreviousState", "int", "(0)");
        builder.Column(x => x.IncomingStatementPaidId, "InStatementPayedGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.IsReturned, "IsReturned", "int", "(0)");
        builder.Column(x => x.CashAccountId, "CashAccGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.IsFromReturned, "IsFromReturned", "int", "(0)");
        builder.Column(x => x.TransferTime, "TrnTime", "datetime", "'1/1/1980'");
        builder.Column(x => x.LockFlag, "LockFlag", "int", "(0)");
        builder.Column(x => x.PayCurrency, "PayCurrency", "uniqueidentifier", "0x00");
        builder.Column(x => x.PayCurrencyRate, "PayCurrencyVal", "float", "(0)");
        builder.Column(x => x.ExchangeCurrency, "exchangeCurrency", "uniqueidentifier", "0x00");
        builder.Column(x => x.ExchangeCurrencyRate, "exchangeCurrencyVal", "float", "(0)");
        builder.Column(x => x.DestinationBranchWages, "DestBranchWages", "float", "(0)");
        builder.Column(x => x.DestinationRecordedAmount, "DestRecordedAmount", "float", "(0)");
        builder.Column(x => x.WagesTypeId, "WagesTypeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.OutStatementId, "OutStatementGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.AgentPaid, "AgentPaid", "int", "(0)");
        builder.Column(x => x.SourceType, "SourceType", "int", "(0)");
        builder.Column(x => x.DestinationType, "DestinationType", "int", "(0)");
        builder.Column(x => x.AgentBranch, "AgentBranch", "uniqueidentifier", "0x00");
        builder.Column(x => x.WagesCost, "WagesCost", "float", "(0)");
        builder.Column(x => x.PayVoucherCode, "PayVoucherCode", "nvarchar(100)", "''");
        builder.Column(x => x.DestinationId, "DestinationGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Number2, "Number2", "int", "(0)");
        builder.Column(x => x.Reason, "Reason", "nvarchar(250)", "''");
        builder.Column(x => x.Closed, "Closed", "int", "(0)");
        builder.Column(x => x.SenderUserId, "SenderUserGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ReceiverUserId, "RecieverUserGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.PrintTimes, "PrintTimes", "int", "(0)");
        builder.Column(x => x.CashReceiptCode, "CashRecieptCode", "nvarchar(100)", "''");
        builder.Column(x => x.UpdatedReceiver1, "UpdatedReciever1", "uniqueidentifier", "0x00");
        builder.Column(x => x.UpdatedReceiver2, "UpdatedReciever2", "uniqueidentifier", "0x00");
        builder.Column(x => x.SenderCenterId, "SenderCenterGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ReceiverCenterId, "RecieverCenterGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.PayPrintTimes, "PayPrintTimes", "int", "(0)");
        builder.Column(x => x.IsRecycled, "IsRecycled", "bit", "(0)");
        builder.Column(x => x.RoundAmount, "RoundAmount", "float", "(0)");
        builder.Column(x => x.ReturnAmount, "ReturnAmount", "float", "(0)");
        builder.Column(x => x.LocalCurrencyWages, "bLocalCurrencyWages", "bit", "(0)");
        builder.Column(x => x.DiscountAllWages, "bDiscountAllWages", "bit", "(0)");
        builder.Column(x => x.WagesRatio, "WagesRatio", "float", "(0)");
        builder.Column(x => x.InverseExchangeCurrencyRate, "InverseExchangeCurrencyVal", "bit", "(0)");
        builder.Column(x => x.InverseCashCurrencyRate, "InverseCashCurrencyVal", "bit", "(0)");
        builder.Column(x => x.BankOrderId, "BankOrderGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CommissionCurrencyId, "CommissionCurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CanBePaidAtDestinationBranchOnly, "CanBePayidAtDistBranchOnly", "int", "(0)");

        builder.HasIndex(x => x.Number, "TrnTransferVoucher000_ndx_449");
        builder.HasIndex(x => x.SourceBranch, "TrnTransferVoucher000_ndx_450");
        builder.HasIndex(x => x.DestinationBranch, "TrnTransferVoucher000_ndx_451");
        builder.HasIndex(x => x.Number2, "TrnTransferVoucher000_ndx_452");
        builder.Children(x => x.PartialPayments, x => x.ParentId);
        builder.Children(x => x.History, x => x.VoucherId);
    }
}
