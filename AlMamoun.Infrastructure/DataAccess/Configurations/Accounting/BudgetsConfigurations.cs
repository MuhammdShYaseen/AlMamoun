using AlMamoun.Domain.Accounting.Budgets;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Accounting/Budgets مع جداولها.

public class AccountBudgetConfiguration : IEntityTypeConfiguration<AccountBudget>
{
    public void Configure(EntityTypeBuilder<AccountBudget> builder)
    {
        builder.ToTable("ab000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.AccountId, "AccGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Security, "Security", "int", "(0)");

        builder.HasIndex(x => x.AccountId, "ab000_ndx_181");
        builder.Children(x => x.Lines, x => x.ParentId);
    }
}

public class AccountBudgetLineConfiguration : IEntityTypeConfiguration<AccountBudgetLine>
{
    public void Configure(EntityTypeBuilder<AccountBudgetLine> builder)
    {
        builder.ToTable("abd000");
        builder.HasKey(x => x.Id).IsClustered(false);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.CostCenterId, "CostGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.PeriodId, "PeriodGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Debit, "Debit", "float", "(0)");
        builder.Column(x => x.Credit, "Credit", "float", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchId, "Branch", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.ParentId, "abd000_ndx_182").IsClustered();
    }
}

public class BudgetPeriodConfiguration : IEntityTypeConfiguration<BudgetPeriod>
{
    public void Configure(EntityTypeBuilder<BudgetPeriod> builder)
    {
        builder.ToTable("bdp000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.StartDate, "StartDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.EndDate, "EndDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.Number, "bdp000_ndx_177");
        builder.HasIndex(x => x.Code, "bdp000_ndx_178");
        builder.HasIndex(x => x.Name, "bdp000_ndx_179");
        builder.HasIndex(x => x.LatinName, "bdp000_ndx_180");
    }
}

public class CostCenterBudgetOrderConfiguration : IEntityTypeConfiguration<CostCenterBudgetOrder>
{
    public void Configure(EntityTypeBuilder<CostCenterBudgetOrder> builder)
    {
        builder.ToTable("CostBugetOrderCard000");
        builder.HasKey(x => new { x.CostCenterId, x.Number }).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.CostCenterId, "Cost", "uniqueidentifier", "0x00", nullable: false);
        builder.Column(x => x.Number, "Number", "int", "(0)", nullable: false);

        builder.HasIndex(x => x.Id, "CostBugetOrderCard000_ndx_185");
    }
}
