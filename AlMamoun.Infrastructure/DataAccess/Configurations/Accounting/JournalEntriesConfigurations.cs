using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Accounting/JournalEntries مع جداولها.

public class JournalEntryConfiguration : IEntityTypeConfiguration<JournalEntry>
{
    public void Configure(EntityTypeBuilder<JournalEntry> builder)
    {
        builder.ToTable("ce000");
        builder.HasKey(x => x.Id).IsClustered(false);

        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Debit, "Debit", "float", "(0)");
        builder.Column(x => x.Credit, "Credit", "float", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(1000)", "''");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.IsPosted, "IsPosted", "int", "(0)");
        builder.Column(x => x.State, "State", "int", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.Number1, "Num1", "float", "(0)");
        builder.Column(x => x.Number2, "Num2", "float", "(0)");
        builder.Column(x => x.BranchId, "Branch", "uniqueidentifier", "0x00");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.JournalEntryTypeId, "TypeGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.IsPrinted, "IsPrinted", "bit", "(0)");
        builder.Column(x => x.PostedDate, "PostDate", "datetime", "((1980)-(1))-(1)");

        builder.HasIndex(x => x.Number, "ce000_ndx_16").IsClustered();
        builder.HasIndex(x => x.Date, "ce000_ndx_17");
        builder.HasIndex(x => x.BranchId, "ce000_ndx_18");
        builder.HasIndex(x => new { x.Type, x.Number, x.BranchId }, "ce000_Key_0").IsUnique().HasFilter(null);
        builder.Children(x => x.Lines, x => x.JournalEntryId);
    }
}

public class JournalEntryLineConfiguration : IEntityTypeConfiguration<JournalEntryLine>
{
    public void Configure(EntityTypeBuilder<JournalEntryLine> builder)
    {
        builder.ToTable("en000");
        builder.HasKey(x => x.Id).IsClustered(false);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Debit, "Debit", "float", "(0)");
        builder.Column(x => x.Credit, "Credit", "float", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(1000)", "''");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.Class, "Class", "nvarchar(250)", "''");
        builder.Column(x => x.Number1, "Num1", "float", "(0)");
        builder.Column(x => x.Number2, "Num2", "float", "(0)");
        builder.Column(x => x.VendorNumber, "Vendor", "float", "(0)");
        builder.Column(x => x.SalesmanNumber, "SalesMan", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.JournalEntryId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AccountId, "AccountGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CostCenterId, "CostGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ContraAccountId, "ContraAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AddedValue, "AddedValue", "float", "(0)");
        builder.Column(x => x.ParentVatLineId, "ParentVATGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.BillItemId, "BiGUID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.JournalEntryId, "en000_ndx_10").IsClustered();
        builder.HasIndex(x => x.Number, "en000_ndx_11");
        builder.HasIndex(x => x.AccountId, "en000_ndx_12");
        builder.HasIndex(x => x.Date, "en000_ndx_13");
        builder.HasIndex(x => x.CostCenterId, "en000_ndx_14");
        builder.HasIndex(x => x.Class, "en000_ndx_15");
        builder.HasIndex(x => new { x.AccountId, x.Date }, "en000_Key_0");
        builder.HasIndex(x => new { x.AccountId, x.Date, x.Class, x.CostCenterId, x.JournalEntryId, x.CurrencyId, x.CurrencyRate }, "en000_Key_1");
    }
}

public class JournalEntrySourceConfiguration : IEntityTypeConfiguration<JournalEntrySource>
{
    public void Configure(EntityTypeBuilder<JournalEntrySource> builder)
    {
        builder.ToTable("er000");
        builder.HasKey(x => x.Id).IsClustered(false);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.JournalEntryId, "EntryGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.SourceId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.SourceType, "ParentType", "int", "(0)");
        builder.Column(x => x.SourceNumber, "ParentNumber", "int", "(0)");

        builder.HasIndex(x => x.JournalEntryId, "er000_ndx_124").IsClustered();
        builder.HasIndex(x => x.SourceId, "er000_ndx_125");
    }
}

public class JournalEntryTypeConfiguration : IEntityTypeConfiguration<JournalEntryType>
{
    public void Configure(EntityTypeBuilder<JournalEntryType> builder)
    {
        builder.ToTable("et000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.SortNumber, "SortNum", "int", "(0)");
        builder.Column(x => x.EntryGroup, "EntryGroup", "int", "(0)");
        builder.Column(x => x.EntryType, "EntryType", "int", "(0)");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Abbreviation, "Abbrev", "nvarchar(100)", "''");
        builder.Column(x => x.LatinAbbreviation, "LatinAbbrev", "nvarchar(100)", "''");
        builder.Column(x => x.DbTerm, "DbTerm", "nvarchar(100)", "''");
        builder.Column(x => x.CrTerm, "CrTerm", "nvarchar(100)", "''");
        builder.Column(x => x.Color1, "Color1", "int", "(0)");
        builder.Column(x => x.Color2, "Color2", "int", "(0)");
        builder.Column(x => x.AcceptCostAccount, "bAcceptCostAcc", "bit", "(0)");
        builder.Column(x => x.AutoPost, "bAutoPost", "bit", "(0)");
        builder.Column(x => x.Detailed, "bDetailed", "bit", "(0)");
        builder.Column(x => x.FieldAccountName, "FldAccName", "int", "(0)");
        builder.Column(x => x.FieldDebit, "FldDebit", "int", "(0)");
        builder.Column(x => x.FieldCredit, "FldCredit", "int", "(0)");
        builder.Column(x => x.FieldNotes, "FldNotes", "int", "(0)");
        builder.Column(x => x.FieldCurrencyName, "FldCurName", "int", "(0)");
        builder.Column(x => x.FieldCurrencyRate, "FldCurVal", "int", "(0)");
        builder.Column(x => x.FieldClass, "FldStat", "int", "(0)");
        builder.Column(x => x.FieldCostCenter, "FldCostPtr", "int", "(0)");
        builder.Column(x => x.FieldDate, "FldDate", "int", "(0)");
        builder.Column(x => x.FieldVendor, "FldVendor", "int", "(0)");
        builder.Column(x => x.FieldSalesman, "FldSalesMan", "int", "(0)");
        builder.Column(x => x.FieldAccountParent, "FldAccParent", "int", "(0)");
        builder.Column(x => x.FieldAccountFinal, "FldAccFinal", "int", "(0)");
        builder.Column(x => x.FieldAccountCredit, "FldAccCredit", "int", "(0)");
        builder.Column(x => x.FieldAccountDebit, "FldAccDebit", "int", "(0)");
        builder.Column(x => x.FieldAccountBalance, "FldAccBalance", "int", "(0)");
        builder.Column(x => x.FieldContraAccount, "FldContraAcc", "int", "(0)");
        builder.Column(x => x.DefaultAccountId, "DefAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchMask, "branchMask", "bigint", "(0)");
        builder.Column(x => x.FieldCurrencyEquivalent, "FldCurEqu", "int", "(0)");
        builder.Column(x => x.ShowDiscountGrid, "ShowDiscGrid", "bit", "(0)");
        builder.Column(x => x.CostForBothAccount, "CostForBothAcc", "bit", "(0)");
        builder.Column(x => x.MenuName, "MenuName", "nvarchar(250)", "''");
        builder.Column(x => x.MenuLatinName, "MenuLatinName", "nvarchar(250)", "''");
        builder.Column(x => x.DefaultCurrencyId, "DefCurrency", "uniqueidentifier", "0x00");
        builder.Column(x => x.FixedAccount, "FixedAccount", "bit", "(0)");
        builder.Column(x => x.FixedCurrency, "FixedCurrency", "bit", "(0)");
        builder.Column(x => x.DefaultBranchId, "DefBranchGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.FixedNumber, "FixedNumber", "bit", "(0)");
        builder.Column(x => x.FixedBranch, "FixedBranch", "bit", "(0)");
        builder.Column(x => x.FixedDate, "FixedDate", "bit", "(0)");
        builder.Column(x => x.IsStopDate, "IsStopDate", "bit", "(0)");
        builder.Column(x => x.StopDate, "StopDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.RepeatedPhrase, "bRepeatedPhrase", "bit", "(0)");
        builder.Column(x => x.ForceCostCenter, "ForceCostCenter", "bit", "(0)");
        builder.Column(x => x.IsUsingAddedValue, "IsUsingAddedValue", "bit", "(0)");
        builder.Column(x => x.FieldAddedValue, "FldAddedValue", "int", "(0)");

        builder.HasIndex(x => x.SortNumber, "et000_ndx_113");
        builder.HasIndex(x => x.BranchMask, "et000_ndx_114");
        builder.HasIndex(x => new { x.SortNumber, x.Id, x.BranchMask }, "et000_Key_0");
    }
}
