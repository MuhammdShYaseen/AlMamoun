using AlMamoun.Domain.Manufacturing.Planning;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Manufacturing/Planning مع جداولها.

public class ConsumptionVarianceConfiguration : IEntityTypeConfiguration<ConsumptionVariance>
{
    public void Configure(EntityTypeBuilder<ConsumptionVariance> builder)
    {
        builder.ToTable("expQtyRepHdr000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.StartDate, "StartDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.EndDate, "EndDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.CostCenter, "CostCenter", "uniqueidentifier", "0x00");
        builder.Column(x => x.GroupId, "GrpGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.RepSourceId, "RepSrcGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.SemiMaterialRequiredFlag, "SemiMatReqFlag", "int", "(0)");
        builder.Column(x => x.SecLevel, "SecLevel", "int", "(0)");
        builder.Column(x => x.InBillId, "InBillGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.InBillTypeId, "InBillTypeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.InStoreId, "InStoreGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.InRepDate, "InRepDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.InAgentAccount, "InAgentAcc", "uniqueidentifier", "0x00");
        builder.Column(x => x.OutBillId, "OutBillGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.OutBillTypeId, "OutBillTypeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.OutStoreId, "OutStoreGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.OutRepDate, "OutRepDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.OutAgentAccount, "OutAgentAcc", "uniqueidentifier", "0x00");
        builder.Column(x => x.InGenerateBill, "InGenBill", "int", "(0)");
        builder.Column(x => x.OutGenerateBill, "OutGenBill", "int", "(0)");

        builder.HasIndex(x => x.Id, "expQtyRepHdr000_ndx_354");
        builder.HasIndex(x => x.Number, "expQtyRepHdr000_ndx_355");
        builder.HasIndex(x => x.CostCenter, "expQtyRepHdr000_ndx_356");
        builder.Children(x => x.Items, x => x.ParentId);
    }
}

public class ConsumptionVarianceItemConfiguration : IEntityTypeConfiguration<ConsumptionVarianceItem>
{
    public void Configure(EntityTypeBuilder<ConsumptionVarianceItem> builder)
    {
        builder.ToTable("expQtyRepDetails000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "parentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.RawMaterialId, "RawMatGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ActualOutput, "ActualOutput", "float", "(0)");
        builder.Column(x => x.StandardOutput, "StdOutput", "float", "(0)");
        builder.Column(x => x.ExpectedQuantity, "ExpQty", "float", "(0)");
        builder.Column(x => x.InventoryQuantity, "InventoryQty", "float", "(0)");
        builder.Column(x => x.Deviance, "Deviance", "float", "(0)");

        builder.HasIndex(x => x.Id, "expQtyRepDetails000_ndx_357");
        builder.HasIndex(x => x.RawMaterialId, "expQtyRepDetails000_ndx_358");
        builder.HasIndex(x => x.ParentId, "expQtyRepDetails000_ndx_359");
    }
}

public class MainProductionPlanConfiguration : IEntityTypeConfiguration<MainProductionPlan>
{
    public void Configure(EntityTypeBuilder<MainProductionPlan> builder)
    {
        builder.ToTable("MainProductionPlan000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.Number, "MainProductionPlan000_ndx_371");
        builder.Children(x => x.Items, x => x.ParentId);
    }
}

public class MainProductionPlanItemConfiguration : IEntityTypeConfiguration<MainProductionPlanItem>
{
    public void Configure(EntityTypeBuilder<MainProductionPlanItem> builder)
    {
        builder.ToTable("MainProductionPlanItem000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ProductionLineId, "ProductionLineGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialId, "MaterialGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.PlannedQuantity, "PlanedQty", "float", "(0)");
        builder.Column(x => x.JobOrderQuantity, "JobOrderQty", "float", "(0)");
        builder.Column(x => x.JobOrderAverage, "JobOrderAvarage", "float", "(0)");
        builder.Column(x => x.MinLimit, "MinLimit", "float", "(0)");
        builder.Column(x => x.SafeStock, "SafeStock", "float", "(0)");
    }
}

public class MainProductionPlanPeriodConfiguration : IEntityTypeConfiguration<MainProductionPlanPeriod>
{
    public void Configure(EntityTypeBuilder<MainProductionPlanPeriod> builder)
    {
        builder.ToTable("MainProductionPlanDetail000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.PeriodId, "PeriodGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.FirstPeriodQuantity, "FirstPeriodQty", "float", "(0)");
        builder.Column(x => x.PlannedQuantity, "PlanedQty", "float", "(0)");
        builder.Column(x => x.JobOrderQuantity, "JobOrderQty", "float", "(0)");
        builder.Column(x => x.TargetQuantity, "TargetQty", "float", "(0)");
    }
}

public class ManufacturingPlanConfiguration : IEntityTypeConfiguration<ManufacturingPlan>
{
    public void Configure(EntityTypeBuilder<ManufacturingPlan> builder)
    {
        builder.ToTable("MNPS000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.StartDate, "StartDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.EndDate, "EndDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.State, "State", "int", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.BranchId, "BranchGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Number, "Number", "float", "(0)");

        builder.Children(x => x.Items, x => x.ParentId);
    }
}

public class ManufacturingPlanItemConfiguration : IEntityTypeConfiguration<ManufacturingPlanItem>
{
    public void Configure(EntityTypeBuilder<ManufacturingPlanItem> builder)
    {
        builder.ToTable("PSI000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.StartDate, "StartDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.EndDate, "EndDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
        builder.Column(x => x.FormId, "FormGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Priority, "priority", "int", "(0)");
        builder.Column(x => x.StoreId, "StoreGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.State, "State", "int", "(0)");
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.OperationId, "operationGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Deviation, "deviation", "float", "(0)");
        builder.Column(x => x.Done, "Done", "float", "(0)");
        builder.Column(x => x.OrderNo, "orderNo", "nvarchar(250)", "''");
        builder.Column(x => x.OrderId, "orderNumGuid", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.ParentId, "PSI000_ndx_350");
    }
}

public class ModifiedProductionPlanConfiguration : IEntityTypeConfiguration<ModifiedProductionPlan>
{
    public void Configure(EntityTypeBuilder<ModifiedProductionPlan> builder)
    {
        builder.ToTable("ModifiedProductionPlan000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.Number, "ModifiedProductionPlan000_ndx_372");
    }
}

public class ModifiedProductionPlanItemConfiguration : IEntityTypeConfiguration<ModifiedProductionPlanItem>
{
    public void Configure(EntityTypeBuilder<ModifiedProductionPlanItem> builder)
    {
        builder.ToTable("ModifiedProductionPlanItem000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ProductionLineId, "ProductionLineGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialId, "MaterialGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.PlannedQuantity, "PlanedQty", "float", "(0)");
        builder.Column(x => x.JobOrderQuantity, "JobOrderQty", "float", "(0)");
        builder.Column(x => x.JobOrderAverage, "JobOrderAvarage", "float", "(0)");
        builder.Column(x => x.MinLimit, "MinLimit", "float", "(0)");
        builder.Column(x => x.SafeStock, "SafeStock", "float", "(0)");
    }
}

public class ModifiedProductionPlanPeriodConfiguration : IEntityTypeConfiguration<ModifiedProductionPlanPeriod>
{
    public void Configure(EntityTypeBuilder<ModifiedProductionPlanPeriod> builder)
    {
        builder.ToTable("ModifiedProductionPlanDetail000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.PeriodId, "PeriodGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.FirstPeriodQuantity, "FirstPeriodQty", "float", "(0)");
        builder.Column(x => x.PlannedQuantity, "PlanedQty", "float", "(0)");
        builder.Column(x => x.JobOrderQuantity, "JobOrderQty", "float", "(0)");
        builder.Column(x => x.TargetQuantity, "TargetQty", "float", "(0)");
    }
}

public class PlanDeviationReasonConfiguration : IEntityTypeConfiguration<PlanDeviationReason>
{
    public void Configure(EntityTypeBuilder<PlanDeviationReason> builder)
    {
        builder.ToTable("DeviationReasons000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.PlanId, "PlanGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.PlanItemId, "PlanItemGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.DeviationReason, "DeviationReason", "nvarchar(100)", "''");
    }
}

public class PlannedOperationLinkConfiguration : IEntityTypeConfiguration<PlannedOperationLink>
{
    public void Configure(EntityTypeBuilder<PlannedOperationLink> builder)
    {
        builder.ToTable("ManOperationNumInPlan000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.PlanId, "PlanGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.PlanItemId, "PlanItemGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ManufacturingOperationId, "MnGuid", "uniqueidentifier", "0x00");
    }
}

public class ProductionLineConfiguration : IEntityTypeConfiguration<ProductionLine>
{
    public void Configure(EntityTypeBuilder<ProductionLine> builder)
    {
        builder.ToTable("ProductionLine000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Security, "Security", "float", "(0)");
        builder.Column(x => x.Code, "Code", "nvarchar(250)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.ActualCost, "ActualCost", "float", "(0)");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.ExpensesAccount, "ExpensesAccount", "uniqueidentifier", "0x00");
        builder.Column(x => x.EstimatedCost, "EstimatedCost", "float", "(0)");
        builder.Column(x => x.CalculationMethod, "CalculationMethod", "float", "(0)");
        builder.Column(x => x.IndustrialAccount, "IndustrialAccount", "uniqueidentifier", "0x00");
        builder.Column(x => x.DeviationAccount, "DeviationAccount", "uniqueidentifier", "0x00");
        builder.Column(x => x.ProductionCapacity, "ProductionCapacity", "float", "(0)");

        builder.HasIndex(x => x.Number, "ProductionLine000_ndx_364");
    }
}

public class ProductionLineCostConfiguration : IEntityTypeConfiguration<ProductionLineCost>
{
    public void Configure(EntityTypeBuilder<ProductionLineCost> builder)
    {
        builder.ToTable("Plcosts000");
        builder.HasKey(x => new { x.ProductionLine, x.Period }).IsClustered(true);
        builder.Ignore(x => x.Id);

        builder.Column(x => x.ProductionLine, "ProductionLine", "uniqueidentifier", "0x00", nullable: false);
        builder.Column(x => x.Period, "Period", "uniqueidentifier", "0x00", nullable: false);
        builder.Column(x => x.EstimatedCost, "EstimatedCost", "float", "(0)");
        builder.Column(x => x.ActualCost, "ActualCost", "float", "(0)");

        builder.HasIndex(x => x.ProductionLine, "Plcosts000_ndx_368");
    }
}

public class ProductionLineGroupConfiguration : IEntityTypeConfiguration<ProductionLineGroup>
{
    public void Configure(EntityTypeBuilder<ProductionLineGroup> builder)
    {
        builder.ToTable("ProductionLineGroup000");
        builder.HasKey(x => x.GroupId).IsClustered(true);
        builder.Ignore(x => x.Id);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.ProductionLine, "ProductionLine", "uniqueidentifier", "0x00");
        builder.Column(x => x.GroupId, "GroupGuid", "uniqueidentifier", "0x00", nullable: false);
        builder.Column(x => x.ProductionCapacity, "ProductionCapacity", "float", "(0)");
        builder.Column(x => x.ConversionFactor, "ConversionFactor", "float", "(0)");
    }
}

public class ProductionPlanConfiguration : IEntityTypeConfiguration<ProductionPlan>
{
    public void Configure(EntityTypeBuilder<ProductionPlan> builder)
    {
        builder.ToTable("ProductionPlan000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.PlannedQuantityTolerance, "PlanedQtyTolerance", "float", "(0)");
        builder.Column(x => x.TargetQuantityTolerance, "TargetQtyTolerance", "float", "(0)");
        builder.Column(x => x.JobOrdersQuantity, "JobOrdersQty", "float", "(0)");
        builder.Column(x => x.FromPeriod, "FromPeriod", "uniqueidentifier", "0x00");
        builder.Column(x => x.ToPeriod, "ToPeriod", "uniqueidentifier", "0x00");
        builder.Column(x => x.ProductionLineId, "ProductionLineGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.GroupId, "GroupGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Unit, "Unit", "int", "(0)");
        builder.Column(x => x.QuantityAvailabilityOption, "QuantityAvailabilityOption", "int", "(0)");
        builder.Column(x => x.ShowJobOrderAverage, "ShowJobOrderAvarage", "bit", "(0)");
        builder.Column(x => x.ShowSafeStock, "ShowSafeStock", "bit", "(0)");
        builder.Column(x => x.ShowMaterialLimit, "ShowMaterialLimit", "bit", "(0)");
        builder.Column(x => x.ShowJobOrderAverageQuantity, "ShowJobOrderAvarageQty", "bit", "(0)");

        builder.HasIndex(x => x.Number, "ProductionPlan000_ndx_370");
    }
}

public class ProductionPlanApprovalConfiguration : IEntityTypeConfiguration<ProductionPlanApproval>
{
    public void Configure(EntityTypeBuilder<ProductionPlanApproval> builder)
    {
        builder.ToTable("ProductionPlanApproval000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.UserId, "UserGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Approval, "Approval", "int", "(0)");
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
    }
}

public class ProductionPlanGroupConfiguration : IEntityTypeConfiguration<ProductionPlanGroup>
{
    public void Configure(EntityTypeBuilder<ProductionPlanGroup> builder)
    {
        builder.ToTable("ProductionPlanGroups000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.PlanId, "PlanGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.GroupId, "GroupGuid", "uniqueidentifier", "0x00");
    }
}

public class StandardCostAccountConfiguration : IEntityTypeConfiguration<StandardCostAccount>
{
    public void Configure(EntityTypeBuilder<StandardCostAccount> builder)
    {
        builder.ToTable("man_ActualStdAcc000");
        builder.HasKey(x => new { x.ActualAccountId, x.StandardAccountId }).IsClustered(true);
        builder.Ignore(x => x.Id);

        builder.Column(x => x.ActualAccountId, "ActualAccountGuid", "uniqueidentifier", "0x00", nullable: false);
        builder.Column(x => x.StandardAccountId, "StandardAccountGuid", "uniqueidentifier", "0x00", nullable: false);
        builder.Column(x => x.AccountName, "AccountName", "ntext", "''");
    }
}
