using AlMamoun.Domain.Distribution.Discounts;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Distribution/Discounts مع جداولها.

public class DistributionDiscountConfiguration : IEntityTypeConfiguration<DistributionDiscount>
{
    public void Configure(EntityTypeBuilder<DistributionDiscount> builder)
    {
        builder.ToTable("DistDisc000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.GivingType, "GivingType", "int", "(0)");
        builder.Column(x => x.CalculationType, "CalcType", "int", "(0)");
        builder.Column(x => x.Percent, "Percent", "float", "(0)");
        builder.Column(x => x.Value, "Value", "float", "(0)");
        builder.Column(x => x.ConditionValue, "CondValue", "float", "(0)");
        builder.Column(x => x.AccountId, "AccountGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.StartDate, "StartDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.EndDate, "EndDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.MaterialId, "MatGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.OneTime, "OneTime", "int", "(0)");
        builder.Column(x => x.ChangeValue, "ChangeVal", "int", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.ConditionValueTo, "CondValueTo", "float", "(0)");
        builder.Column(x => x.GroupId, "GroupGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialTemplateId, "MatTemplateGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CustomerConditionId, "CustCondGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchMask, "branchMask", "bigint", "(0)");
        builder.Column(x => x.DiscountForItems, "DiscForItems", "bit", "(0)");
        builder.Column(x => x.MaterialConditionId, "MatCondGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.RoundDiscountType, "RoundDiscType", "uniqueidentifier", "0x00");
        builder.Column(x => x.AroundType, "AroundType", "int", "(0)");
    }
}

public class DistributionDiscountDistributorConfiguration : IEntityTypeConfiguration<DistributionDiscountDistributor>
{
    public void Configure(EntityTypeBuilder<DistributionDiscountDistributor> builder)
    {
        builder.ToTable("DistDiscDistributor000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.DistributorId, "DistGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Value, "Value", "bit", "(0)");
    }
}

public class PromotionConfiguration : IEntityTypeConfiguration<Promotion>
{
    public void Configure(EntityTypeBuilder<Promotion> builder)
    {
        builder.ToTable("DistPromotions000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.StartDate, "FDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.EndDate, "LDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Name, "Name", "nvarchar(100)", "''");
        builder.Column(x => x.ConditionQuantity, "CondQty", "float", "(0)");
        builder.Column(x => x.FreeQuantity, "FreeQty", "float", "(0)");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.DiscountType, "DiscType", "int", "(0)");
        builder.Column(x => x.ConditionType, "CondType", "int", "(0)");
        builder.Column(x => x.FreeType, "FreeType", "int", "(0)");
        builder.Column(x => x.IsActive, "IsActive", "bit", "(0)");
        builder.Column(x => x.CheckExactQuantity, "ChkExactlyQty", "bit", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.CustomerConditionId, "CustCondGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchMask, "branchMask", "bigint", "(0)");
        builder.Column(x => x.ImagePath, "ImagePath", "nvarchar(1000)", "''");
        builder.Column(x => x.MaterialConditionId, "MatCondGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ConditionUnit, "CondUnity", "int", "(0)");
        builder.Column(x => x.FreeUnit, "FreeUnity", "int", "(0)");

        builder.Children(x => x.Items, x => x.ParentId);
        builder.Children(x => x.Budgets, x => x.ParentId);
        builder.Children(x => x.CustomerTypes, x => x.ParentId);
    }
}

public class PromotionBudgetConfiguration : IEntityTypeConfiguration<PromotionBudget>
{
    public void Configure(EntityTypeBuilder<PromotionBudget> builder)
    {
        builder.ToTable("DistPromotionsBudget000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DistributorId, "DistributorGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
        builder.Column(x => x.RealPromQuantity, "RealPromQty", "float", "(0)");
    }
}

public class PromotionCustomerTypeConfiguration : IEntityTypeConfiguration<PromotionCustomerType>
{
    public void Configure(EntityTypeBuilder<PromotionCustomerType> builder)
    {
        builder.ToTable("DistPromotionsCustType000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.CustomerTypeId, "CustTypeGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
    }
}

public class PromotionItemConfiguration : IEntityTypeConfiguration<PromotionItem>
{
    public void Configure(EntityTypeBuilder<PromotionItem> builder)
    {
        builder.ToTable("DistPromotionsDetail000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialId, "MatGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Unit, "Unity", "int", "(0)");
        builder.Column(x => x.MaterialType, "MatType", "int", "(0)");
    }
}
