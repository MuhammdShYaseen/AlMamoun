using AlMamoun.Domain.Accounting.Allotments;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Accounting/Allotments مع جداولها.

public class AllocationConfiguration : IEntityTypeConfiguration<Allocation>
{
    public void Configure(EntityTypeBuilder<Allocation> builder)
    {
        builder.ToTable("Allocations000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.AllotmentId, "AllotmentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CreditAccountId, "AccountGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Total, "Total", "float", "(0)");
        builder.Column(x => x.DebitAccountId, "CounterAccountGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.PaymentsCount, "PaymentsCount", "int", "(0)");
        builder.Column(x => x.MonthPortion, "MonthPortion", "float", "(0)");
        builder.Column(x => x.FromMonth, "FromMonth", "datetime", "'1/1/1980'");
        builder.Column(x => x.ToMonth, "ToMonth", "datetime", "'1/1/1980'");
        builder.Column(x => x.BranchId, "BranchGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchName, "BranchName", "nvarchar(250)", "''");
        builder.Column(x => x.EntryGenerated, "EntryGenrated", "int", "(0)");
        builder.Column(x => x.BranchMask, "BranchMask", "bigint", "(0)");
        builder.Column(x => x.RowState, "RowState", "int", "(0)");
        builder.Column(x => x.AllocNumber, "AllocNumber", "int", "(0)");
    }
}

public class AllocationEntryConfiguration : IEntityTypeConfiguration<AllocationEntry>
{
    public void Configure(EntityTypeBuilder<AllocationEntry> builder)
    {
        builder.ToTable("AllocationEntries000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.JournalEntryId, "BondGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.AllocationId, "AllocationGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CreditAccountId, "AccountGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.DebitAccountId, "CounterAccountGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.BranchId, "BranchGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.MonthPortion, "MonthPortion", "float", "(0)");
        builder.Column(x => x.StateFlag, "StateFlag", "int", "(0)");
    }
}

public class AllotmentConfiguration : IEntityTypeConfiguration<Allotment>
{
    public void Configure(EntityTypeBuilder<Allotment> builder)
    {
        builder.ToTable("Allotment000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.BranchMask, "BranchMask", "bigint", "(0)");
        builder.Column(x => x.BranchId, "BranchGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");

        builder.Children(x => x.Allocations, x => x.AllotmentId);
    }
}
