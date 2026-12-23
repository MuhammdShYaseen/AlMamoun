using AlMamoun.Domain.Distribution.Commissions;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Distribution/Commissions مع جداولها.

public class CommissionIncentiveConfiguration : IEntityTypeConfiguration<CommissionIncentive>
{
    public void Configure(EntityTypeBuilder<CommissionIncentive> builder)
    {
        builder.ToTable("DistCommIncentive000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.PeriodId, "PeriodGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.DistributorId, "DistGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.IncPoint, "IncPoint", "float", "(0)");
    }
}

public class CommissionPointRangeConfiguration : IEntityTypeConfiguration<CommissionPointRange>
{
    public void Configure(EntityTypeBuilder<CommissionPointRange> builder)
    {
        builder.ToTable("DistPrPoint000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.RatioFrom, "PrFrom", "int", "(0)");
        builder.Column(x => x.RatioTo, "PrTo", "int", "(0)");
        builder.Column(x => x.Points, "POINT", "float", "(0)");
    }
}

public class CommissionPointResultConfiguration : IEntityTypeConfiguration<CommissionPointResult>
{
    public void Configure(EntityTypeBuilder<CommissionPointResult> builder)
    {
        builder.ToTable("DistCommPointPeriods000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.DistributorId, "DistGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.PeriodId, "PeriodGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Efficiency, "Efficiency", "float", "(0)");
        builder.Column(x => x.Target, "Target", "float", "(0)");
        builder.Column(x => x.Priority, "Priority", "float", "(0)");
        builder.Column(x => x.Incentive, "Incentive", "float", "(0)");
        builder.Column(x => x.Total, "Total", "float", "(0)");
    }
}

public class CommissionPointRuleConfiguration : IEntityTypeConfiguration<CommissionPointRule>
{
    public void Configure(EntityTypeBuilder<CommissionPointRule> builder)
    {
        builder.ToTable("DistCommPoint000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.HierarchyTypeId, "HtGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Efficiency, "Efficiency", "float", "(0)");
        builder.Column(x => x.Target, "Target", "float", "(0)");
        builder.Column(x => x.Priority, "Priority", "float", "(0)");
        builder.Column(x => x.Incentive, "Incentive", "float", "(0)");
    }
}

public class CommissionPriceConfiguration : IEntityTypeConfiguration<CommissionPrice>
{
    public void Configure(EntityTypeBuilder<CommissionPrice> builder)
    {
        builder.ToTable("DistCommissionPrice000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.HierarchyTypeId, "HtGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.PointFrom, "PointFrom", "float", "(0)");
        builder.Column(x => x.Price, "Price", "float", "(0)");
        builder.Column(x => x.CurrencyId, "CurrencyGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.PeriodId, "PeriodGuid", "uniqueidentifier", "0x00");
    }
}

public class CompetitorCompanyConfiguration : IEntityTypeConfiguration<CompetitorCompany>
{
    public void Configure(EntityTypeBuilder<CompetitorCompany> builder)
    {
        builder.ToTable("DistCompanies000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
    }
}
