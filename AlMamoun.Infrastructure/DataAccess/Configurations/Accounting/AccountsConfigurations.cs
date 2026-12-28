using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Accounting/Accounts مع جداولها.

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("ac000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.Code, "Code", "nvarchar(250)", "''");
        builder.Column(x => x.CreatedDate, "CDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.ChildrenCount, "NSons", "int", "(0)");
        builder.Column(x => x.Debit, "Debit", "float", "(0)");
        builder.Column(x => x.Credit, "Credit", "float", "(0)");
        builder.Column(x => x.InitDebit, "InitDebit", "float", "(0)");
        builder.Column(x => x.InitCredit, "InitCredit", "float", "(0)");
        builder.Column(x => x.UsageCount, "UseFlag", "int", "(0)");
        builder.Column(x => x.BalanceLimit, "MaxDebit", "float", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.BalanceLimitSide, "Warn", "float", "(0)");
        builder.Column(x => x.CheckDate, "CheckDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.DebitOrCredit, "DebitOrCredit", "int", "(0)");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.State, "State", "int", "(0)");
        builder.Column(x => x.Number1, "Num1", "float", "(0)");
        builder.Column(x => x.Number2, "Num2", "float", "(0)");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.FinalAccountId, "FinalGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchId, "BranchGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchMask, "branchMask", "bigint", "(0)");
        builder.Column(x => x.IncomeType, "IncomeType", "int", "(0)");
        builder.Column(x => x.CashFlowActivity, "CashFlowType", "int", "(0)");
        builder.Column(x => x.BalanceSheetSectionId, "BalsheetGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ForceCostCenter, "ForceCostCenter", "bit", "(0)");
        builder.Column(x => x.CostCenterId, "CostGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.AddedValueAccountId, "AddedValueAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.IsUsingAddedValue, "IsUsingAddedValue", "bit", "(0)");
        builder.Column(x => x.DefaultAddedValue, "DefaultAddedValue", "float", "(0)");
        builder.Column(x => x.IsDefaultAddedValueFixed, "IsDefaultAddedValueFixed", "bit", "(0)");
        builder.Column(x => x.IsSync, "IsSync", "bit", "(0)");
        builder.Column(x => x.IsChangeableRatio, "IsChangeableRatio", "bit", "(0)");
        builder.Column(x => x.ConsiderChecksInBudget, "ConsiderChecksInBudget", "bit", "(0)");

        builder.HasIndex(x => x.Number, "ac000_ndx_3");
        builder.HasIndex(x => x.Code, "ac000_ndx_4");
        builder.HasIndex(x => x.Name, "ac000_ndx_5");
        builder.HasIndex(x => x.ParentId, "ac000_ndx_6");
        builder.HasIndex(x => x.FinalAccountId, "ac000_ndx_7");
        builder.HasIndex(x => x.BranchId, "ac000_ndx_8");
        builder.HasIndex(x => x.BranchMask, "ac000_ndx_9");
        builder.HasIndex(x => new { x.Number, x.Id, x.BranchMask }, "ac000_Key_0");
    }
}

public class AccountReconciliationConfiguration : IEntityTypeConfiguration<AccountReconciliation>
{
    public void Configure(EntityTypeBuilder<AccountReconciliation> builder)
    {
        builder.ToTable("CheckAcc000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.AccountId, "AccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.UserId, "UserGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Debit, "Debit", "float", "(0)");
        builder.Column(x => x.Credit, "Credit", "float", "(0)");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.CheckedToDate, "CheckedToDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.CostCenterId, "CostGUID", "uniqueidentifier", "0x00");
    }
}

public class BalanceSheetSectionConfiguration : IEntityTypeConfiguration<BalanceSheetSection>
{
    public void Configure(EntityTypeBuilder<BalanceSheetSection> builder)
    {
        builder.ToTable("BalSheet000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Group, "Parent", "int", "(0)");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.IsCash, "IsCash", "bit", "(0)");
    }
}

public class CashFlowCorrectiveAccountConfiguration : IEntityTypeConfiguration<CashFlowCorrectiveAccount>
{
    public void Configure(EntityTypeBuilder<CashFlowCorrectiveAccount> builder)
    {
        builder.ToTable("CorrectiveAccount000");
        builder.HasKey(x => x.AccountId).IsClustered(true);
        builder.Ignore(x => x.Id);

        builder.Column(x => x.AccountId, "AccountGuid", "uniqueidentifier", "0x00", nullable: false);
        builder.Column(x => x.OperatingEffect, "OperationalAffect", "int", "(0)");
        builder.Column(x => x.Destination, "Destination", "int", "(0)");

        builder.HasIndex(x => x.AccountId, "CorrectiveAccount000_ndx_186");
    }
}

public class CompositeAccountItemConfiguration : IEntityTypeConfiguration<CompositeAccountItem>
{
    public void Configure(EntityTypeBuilder<CompositeAccountItem> builder)
    {
        builder.ToTable("ci000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Item, "Item", "int", "(0)");
        builder.Column(x => x.Number1, "Num1", "float", "(0)");
        builder.Column(x => x.Number2, "Num2", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ItemAccountId, "SonGUID", "uniqueidentifier", "0x00");
    }
}

public class DebtAgeConfiguration : IEntityTypeConfiguration<DebtAge>
{
    public void Configure(EntityTypeBuilder<DebtAge> builder)
    {
        builder.ToTable("Ages000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ReferenceId, "RefGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Value, "Val", "float", "(0)");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.Type, "Type", "int", "(0)");

        builder.HasIndex(x => x.ReferenceId, "Ages000_ndx_151");
    }
}

public class FavoriteAccountConfiguration : IEntityTypeConfiguration<FavoriteAccount>
{
    public void Configure(EntityTypeBuilder<FavoriteAccount> builder)
    {
        builder.ToTable("FavAcc000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.AccountId, "AccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CostCenterId, "CostGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.UserId, "UserGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Number, "Num", "int", "(0)");
    }
}
