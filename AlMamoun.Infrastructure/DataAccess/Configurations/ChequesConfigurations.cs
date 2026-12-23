using AlMamoun.Domain.Cheques;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Cheques مع جداولها.

public class BankConfiguration : IEntityTypeConfiguration<Bank>
{
    public void Configure(EntityTypeBuilder<Bank> builder)
    {
        builder.ToTable("Bank000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.BankName, "BankName", "nvarchar(250)", "''");
        builder.Column(x => x.BankLatinName, "BankLatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
    }
}

public class ChequeConfiguration : IEntityTypeConfiguration<Cheque>
{
    public void Configure(EntityTypeBuilder<Cheque> builder)
    {
        builder.ToTable("ch000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Direction, "Dir", "int", "(0)");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.DueDate, "DueDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.CollectionDate, "ColDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.ChequeNumber, "Num", "nvarchar(250)", "''");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Value, "Val", "float", "(0)");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.State, "State", "int", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.PreviousNumber, "PrevNum", "float", "(0)");
        builder.Column(x => x.InternalNumber, "IntNumber", "nvarchar(100)", "''");
        builder.Column(x => x.InternalFile, "FileInt", "nvarchar(100)", "''");
        builder.Column(x => x.ExternalFile, "FileExt", "nvarchar(100)", "''");
        builder.Column(x => x.FileDate, "FileDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.IssuerName, "OrgName", "nvarchar(250)", "''");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ChequeTypeId, "TypeGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AccountId, "AccountGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CostCenter1Id, "Cost1GUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CostCenter2Id, "Cost2GUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Account2Id, "Account2GUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchId, "BranchGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Notes2, "Notes2", "nvarchar(250)", "''");
        builder.Column(x => x.CollectedValue, "CollectedVal", "float", "(0)");
        builder.Column(x => x.IsTransferred, "TransferCheck", "bit", "(0)");
        builder.Column(x => x.IsPrinted, "IsPrinted", "bit", "(0)");
        builder.Column(x => x.TransferState, "TransferState", "float", "(0)");
        builder.Column(x => x.BankId, "BankGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.EndorseAccountId, "EndorseAccGUID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.Number, "ch000_ndx_22");
        builder.HasIndex(x => x.Direction, "ch000_ndx_23");
        builder.HasIndex(x => x.AccountId, "ch000_ndx_24");
        builder.HasIndex(x => x.Date, "ch000_ndx_25");
        builder.HasIndex(x => x.DueDate, "ch000_ndx_26");
        builder.HasIndex(x => x.CollectionDate, "ch000_ndx_27");
        builder.HasIndex(x => x.BranchId, "ch000_ndx_28");
        builder.HasIndex(x => new { x.ChequeTypeId, x.Number, x.BranchId }, "ch000_Key_0").IsUnique().HasFilter(null);
        builder.Children(x => x.Collections, x => x.ChequeId);
        builder.Children(x => x.History, x => x.ChequeId);
    }
}

public class ChequeCollectionConfiguration : IEntityTypeConfiguration<ChequeCollection>
{
    public void Configure(EntityTypeBuilder<ChequeCollection> builder)
    {
        builder.ToTable("ColCh000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ChequeId, "ChGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.EntryId, "EntryGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Value, "Val", "float", "(0)");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.UserId, "UserGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrentCurrencyRate, "CurrentCurVal", "float", "(0)");

        builder.HasIndex(x => x.ChequeId, "ColCh000_ndx_168");
        builder.HasIndex(x => x.EntryId, "ColCh000_ndx_169");
    }
}

public class ChequeHistoryEntryConfiguration : IEntityTypeConfiguration<ChequeHistoryEntry>
{
    public void Configure(EntityTypeBuilder<ChequeHistoryEntry> builder)
    {
        builder.ToTable("ChequeHistory000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ChequeId, "ChequeGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.State, "State", "int", "(0)");
        builder.Column(x => x.EventNumber, "EventNumber", "int", "(0)");
        builder.Column(x => x.EntryNumber, "EntryNumber", "int", "(0)");
        builder.Column(x => x.DebitAccount, "DebitAccount", "uniqueidentifier", "0x00");
        builder.Column(x => x.CreditAccount, "CreditAccount", "uniqueidentifier", "0x00");
        builder.Column(x => x.EventValue, "EventVal", "float", "(0)");
        builder.Column(x => x.EntryRelationType, "EntryRelType ", "int", "(0)");
        builder.Column(x => x.EntryId, "EntryGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.ChequeCollectionId, "ColChGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ExchangeRatesValue, "ExchangeRatesValue", "float", "(0)");
        builder.Column(x => x.CostDebit, "CostDebit", "uniqueidentifier", "0x00");
        builder.Column(x => x.CostCredit, "CostCredit", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.ChequeId, "ChequeHistory000_ndx_164");
        builder.HasIndex(x => x.Date, "ChequeHistory000_ndx_165");
        builder.HasIndex(x => x.State, "ChequeHistory000_ndx_166");
        builder.HasIndex(x => x.EventNumber, "ChequeHistory000_ndx_167");
    }
}

public class ChequePortfolioConfiguration : IEntityTypeConfiguration<ChequePortfolio>
{
    public void Configure(EntityTypeBuilder<ChequePortfolio> builder)
    {
        builder.ToTable("ChequesPortfolio000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ReceiveAccountId, "ReceiveAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.PayAccountId, "PayAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ReceivePayAccountId, "ReceivePayAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.EndorsementAccountId, "EndorsementAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CollectionAccountId, "CollectionAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.UnderDiscountingAccountId, "UnderDiscountingAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DiscountingAccountId, "DiscountingAccGUID", "uniqueidentifier", "0x00");
    }
}

public class ChequeTypeConfiguration : IEntityTypeConfiguration<ChequeType>
{
    public void Configure(EntityTypeBuilder<ChequeType> builder)
    {
        builder.ToTable("nt000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.SortNumber, "SortNum", "int", "(0)");
        builder.Column(x => x.NoteGroup, "NoteGroup", "int", "(0)");
        builder.Column(x => x.NoteType, "NoteType", "int", "(0)");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Abbreviation, "Abbrev", "nvarchar(100)", "''");
        builder.Column(x => x.LatinAbbreviation, "LatinAbbrev", "nvarchar(100)", "''");
        builder.Column(x => x.DefaultCollectionRatio, "DefColRatio", "float", "(0)");
        builder.Column(x => x.NoEntry, "bNoEntry", "bit", "(0)");
        builder.Column(x => x.AutoEntry, "bAutoEntry", "bit", "(0)");
        builder.Column(x => x.AutoPost, "bAutoPost", "bit", "(0)");
        builder.Column(x => x.IsActiveState, "State", "bit", "(0)");
        builder.Column(x => x.DefaultPayAccountId, "DefPayAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DefaultReceiveAccountId, "DefRecAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DefaultCollectionAccountId, "DefColAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CostCenterId, "CostGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CanCollect, "bCanCollect", "bit", "(0)");
        builder.Column(x => x.CanEndorse, "bCanEndorse", "bit", "(0)");
        builder.Column(x => x.CanReturn, "bCanReturn", "bit", "(0)");
        builder.Column(x => x.IsTransfer, "bTransfer", "bit", "(0)");
        builder.Column(x => x.IsPayable, "bPayable", "bit", "(0)");
        builder.Column(x => x.IsReceivable, "bReceivable", "bit", "(0)");
        builder.Column(x => x.BranchMask, "branchMask", "bigint", "(0)");
        builder.Column(x => x.CanGenerateCollectionEntry, "bCanGenColEnt", "bit", "(0)");
        builder.Column(x => x.CanGenerateEndorsementEntry, "bCanGenEndEnt", "bit", "(0)");
        builder.Column(x => x.CanGenerateDiscountEntry, "bCanGenDisEnt", "bit", "(0)");
        builder.Column(x => x.ManualCollect, "bManualCollect", "bit", "(0)");
        builder.Column(x => x.ManualEndorse, "bManualEndorse", "bit", "(0)");
        builder.Column(x => x.ManualDiscount, "bManualDiscount", "bit", "(0)");
        builder.Column(x => x.ManualGenerateEntry, "bManualGenEntry", "bit", "(0)");
        builder.Column(x => x.MenuName, "MenuName", "nvarchar(250)", "''");
        builder.Column(x => x.MenuLatinName, "MenuLatinName", "nvarchar(250)", "''");
        builder.Column(x => x.AutoGenerateNote, "bAutoGenerateNote", "bit", "(0)");
        builder.Column(x => x.AutoGenerateContraNote, "bAutoGenerateContraNote", "bit", "(0)");
        builder.Column(x => x.AutoPrintAfterAdd, "bAutoPrintAfterAdd", "bit", "(0)");
        builder.Column(x => x.AutoPrintAfterCollect, "bAutoPrintAfterCollect", "bit", "(0)");
        builder.Column(x => x.RepeatedPhrase, "bRepeatedPhrase", "bit", "(0)");
        builder.Column(x => x.DefaultCostCenterId, "DefaultCostcenter", "uniqueidentifier", "0x00");
        builder.Column(x => x.ForceInCostcenter, "bFoceInCostcenter", "bit", "(0)");
        builder.Column(x => x.ManualReceiveOrPay, "bManualRecOrPay", "bit", "(0)");
        builder.Column(x => x.CanReceiveOrPay, "bCanRecOrPay", "bit", "(0)");
        builder.Column(x => x.CanGenerateReceiveOrPayEntry, "bCanGenRecOrPayEnt", "bit", "(0)");
        builder.Column(x => x.DefaultReceiveOrPayAccountId, "DefRecOrPayAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DefaultUnderDiscountAccountId, "DefUnderDisAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DefaultCommissionAccountId, "DefComAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DefaultChargeAccountId, "DefChargAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DefaultEndorseAccountId, "DefEndorseAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CanDiscount, "bCanDiscount", "bit", "(0)");
        builder.Column(x => x.CanGenerateReturnEntry, "bCanGenReturnEnt", "bit", "(0)");
        builder.Column(x => x.GenerateEntryOnDelivery, "bPayDeliveryGenEnt", "bit", "(0)");
        builder.Column(x => x.CanFinish, "bCanFinishing", "bit", "(0)");
        builder.Column(x => x.ForceDestinationBank, "ForceDistenationBank", "bit", "(0)");
        builder.Column(x => x.ForceDefaultAccounts, "ForceDefaultAccounts", "bit", "(0)");
        builder.Column(x => x.DefaultDiscountAccountId, "DefDisAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BankId, "BankGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ExchangeRatesAccountId, "ExchangeRatesAccGUID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.SortNumber, "nt000_ndx_115");
        builder.HasIndex(x => x.BranchMask, "nt000_ndx_116");
        builder.HasIndex(x => new { x.SortNumber, x.Id, x.BranchMask }, "nt000_Key_0");
    }
}
