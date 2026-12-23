using AlMamoun.Domain.Distribution.Targets;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Distribution/Targets مع جداولها.

public class CustomerClassTargetConfiguration : IEntityTypeConfiguration<CustomerClassTarget>
{
    public void Configure(EntityTypeBuilder<CustomerClassTarget> builder)
    {
        builder.ToTable("DistCustClassesTarget000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.PeriodId, "PeriodGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CustomerClassId, "CustClassGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialTemplateId, "MatTemplateGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurVal", "float", "(0)");
        builder.Column(x => x.TargetValue, "TargetVal", "float", "(0)");
        builder.Column(x => x.BranchId, "BranchGUID", "uniqueidentifier", "0x00");
    }
}

public class CustomerMaterialHistoryTargetConfiguration : IEntityTypeConfiguration<CustomerMaterialHistoryTarget>
{
    public void Configure(EntityTypeBuilder<CustomerMaterialHistoryTarget> builder)
    {
        builder.ToTable("DistMatCustTarget000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.PeriodId, "PeriodGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CustomerId, "CustGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialId, "MatGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.GroupId, "GroupGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Unit, "Unit", "int", "(0)");
        builder.Column(x => x.SalesQuantity, "SalesQty", "float", "(0)");
        builder.Column(x => x.SalesValue, "SalesVal", "float", "(0)");
        builder.Column(x => x.AverageQuantity, "AvgQty", "float", "(0)");
        builder.Column(x => x.AverageValue, "AvgVal", "float", "(0)");
        builder.Column(x => x.TargetQuantity, "TargetQty", "float", "(0)");
        builder.Column(x => x.TargetValue, "TargetVal", "float", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
    }
}

public class CustomerMaterialTargetConfiguration : IEntityTypeConfiguration<CustomerMaterialTarget>
{
    public void Configure(EntityTypeBuilder<CustomerMaterialTarget> builder)
    {
        builder.ToTable("DistCustMatTarget000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.PeriodId, "PeriodGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CustomerId, "CustGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialId, "MatGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CustomerRatio, "CustRatio", "float", "(0)");
        builder.Column(x => x.CustomerTarget, "CustTarget", "float", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(100)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.ExpectedCustomerTarget, "ExpectedCustTarget", "float", "(0)");
        builder.Column(x => x.Unit, "Unit", "int", "(0)");
        builder.Column(x => x.BranchId, "BranchGUID", "uniqueidentifier", "0x00");
    }
}

public class CustomerTargetConfiguration : IEntityTypeConfiguration<CustomerTarget>
{
    public void Configure(EntityTypeBuilder<CustomerTarget> builder)
    {
        builder.ToTable("DistCustTarget000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.PeriodId, "PeriodGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CustomerId, "CustGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CustomerCalculatedTarget, "CustCalcedTarget", "float", "(0)");
        builder.Column(x => x.CustomerTargetValue, "CustTarget", "float", "(0)");
        builder.Column(x => x.TotalCustomerCalculatedTarget, "TotalCustCalcedTarget", "float", "(0)");
        builder.Column(x => x.TotalCustomerTarget, "TotalCustTarget", "float", "(0)");
        builder.Column(x => x.Unit, "Unity", "nvarchar(100)", "''");
        builder.Column(x => x.Notes, "Notes", "nvarchar(100)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.DistributorId, "DistGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurVal", "float", "(0)");
        builder.Column(x => x.BranchId, "BranchGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.PriceType, "PriceType", "int", "(0)");
        builder.Column(x => x.CustomerDistributorRatio, "CustDistRatio", "float", "(0)");
    }
}

public class DistributionTargetPlanConfiguration : IEntityTypeConfiguration<DistributionTargetPlan>
{
    public void Configure(EntityTypeBuilder<DistributionTargetPlan> builder)
    {
        builder.ToTable("DistTargetByGroupOrDistributor000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.PeriodId, "PeriodGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Unit, "Unit", "int", "(0)");
        builder.Column(x => x.ParentDisGroupId, "ParentDisGroupGUID", "uniqueidentifier", "0x00");
    }
}

public class DistributionTargetPlanItemConfiguration : IEntityTypeConfiguration<DistributionTargetPlanItem>
{
    public void Configure(EntityTypeBuilder<DistributionTargetPlanItem> builder)
    {
        builder.ToTable("DistTargetByGroupOrDistributorDetails000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.MaterialGeneralTargetId, "MatGeneralTargetGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
    }
}

public class DistributionTargetPlanQuantityConfiguration : IEntityTypeConfiguration<DistributionTargetPlanQuantity>
{
    public void Configure(EntityTypeBuilder<DistributionTargetPlanQuantity> builder)
    {
        builder.ToTable("DistTargetByGroupOrDistributorQty000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DistributorGroupId, "DistGroupGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DistributorId, "DistGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
    }
}

public class DistributorTargetConfiguration : IEntityTypeConfiguration<DistributorTarget>
{
    public void Configure(EntityTypeBuilder<DistributorTarget> builder)
    {
        builder.ToTable("DistDistributorTarget000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.PeriodId, "PeriodGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DistributorId, "DistGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialId, "MatGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.TargetQuantity, "TargetQty", "float", "(0)");
        builder.Column(x => x.TargetValue, "TargetVal", "float", "(0)");
        builder.Column(x => x.GeneralTargetValue, "GeneralTargetVal", "float", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(100)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.CurrencyId, "CurGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurVal", "float", "(0)");
        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.BranchId, "BranchGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.PriceType, "PriceType", "int", "(0)");
    }
}

public class MaterialGeneralTargetConfiguration : IEntityTypeConfiguration<MaterialGeneralTarget>
{
    public void Configure(EntityTypeBuilder<MaterialGeneralTarget> builder)
    {
        builder.ToTable("DisGeneralTarget000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.PeriodId, "PeriodGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.StartDate, "StartDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.EndDate, "EndDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.MaterialId, "MatGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(100)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.SalesQuantity, "SalesQty", "float", "(0)");
        builder.Column(x => x.Unit, "Unit", "int", "(0)");
        builder.Column(x => x.SalesUnit, "SalesUnit", "int", "(0)");
        builder.Column(x => x.BranchId, "BranchGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.PeriodsMask, "PeriodsMask", "bigint", "(0)");
    }
}

public class TradeChannelTargetConfiguration : IEntityTypeConfiguration<TradeChannelTarget>
{
    public void Configure(EntityTypeBuilder<TradeChannelTarget> builder)
    {
        builder.ToTable("DisTChTarget000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.TradeChannelId, "TCHGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialId, "MatGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(100)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.Unit, "Unit", "int", "(0)");
        builder.Column(x => x.BranchId, "BranchGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.PeriodId, "PeriodGUID", "uniqueidentifier", "0x00");
    }
}
