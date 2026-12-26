using AlMamoun.Domain.Offers;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Offers مع جداولها.

public class ContractBillItemConfiguration : IEntityTypeConfiguration<ContractBillItem>
{
    public void Configure(EntityTypeBuilder<ContractBillItem> builder)
    {
        builder.ToTable("ContractBillItems000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ContractItemId, "ContractItemGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.BillItemId, "BillItemGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Discount, "Discount", "float", "(0)");
    }
}

public class LegacySpecialOfferConfiguration : IEntityTypeConfiguration<LegacySpecialOffer>
{
    public void Configure(EntityTypeBuilder<LegacySpecialOffer> builder)
    {
        builder.ToTable("sm000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
        builder.Column(x => x.Unit, "Unity", "int", "(0)");
        builder.Column(x => x.Price, "Price", "float", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.StartDate, "StartDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.EndDate, "EndDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Date1, "Date1", "datetime", "'1/1/1980'");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.AddMain, "bAddMain", "bit", "(0)");
        builder.Column(x => x.MaterialId, "MatGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.StoreId, "StoreGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.GroupId, "GroupGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.IncludeGroups, "bIncludeGroups", "bit", "(0)");
        builder.Column(x => x.PriceType, "PriceType", "int", "(0)");
        builder.Column(x => x.Discount, "Discount", "float", "(0)");
        builder.Column(x => x.CustomerAccountId, "CustAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.OfferAccountId, "OfferAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AllBillType, "bAllBt", "int", "(0)");
        builder.Column(x => x.IOfferAccountId, "IOfferAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialConditionId, "MatCondGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CustomerConditionId, "CustCondGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CostCenterId, "CostGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Active, "bActive", "bit", "(0)");
        builder.Column(x => x.ClassStr, "ClassStr", "nvarchar(250)", "''");
        builder.Column(x => x.GroupStr, "GroupStr", "nvarchar(250)", "''");
        builder.Column(x => x.BranchMask, "branchMask", "bigint", "(0)");
        builder.Column(x => x.DiscountType, "DiscountType", "int", "(0)");

        builder.HasIndex(x => x.MaterialId, "sm000_ndx_78");
        builder.Children(x => x.Items, x => x.ParentId);
        builder.Children(x => x.BillTypes, x => x.ParentId);
    }
}

public class LegacySpecialOfferBillTypeConfiguration : IEntityTypeConfiguration<LegacySpecialOfferBillType>
{
    public void Configure(EntityTypeBuilder<LegacySpecialOfferBillType> builder)
    {
        builder.ToTable("smBt000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BillTypeId, "BtGUID", "uniqueidentifier", "0x00");
    }
}

public class LegacySpecialOfferItemConfiguration : IEntityTypeConfiguration<LegacySpecialOfferItem>
{
    public void Configure(EntityTypeBuilder<LegacySpecialOfferItem> builder)
    {
        builder.ToTable("sd000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Item, "Item", "float", "(0)");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
        builder.Column(x => x.Unit, "Unity", "float", "(0)");
        builder.Column(x => x.Price, "Price", "float", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.PriceFlag, "PriceFlag", "int", "(0)");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.PolicyType, "PolicyType", "int", "(0)");
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialId, "MatGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Bonus, "bBonus", "bit", "(0)");

        builder.HasIndex(x => x.ParentId, "sd000_ndx_79");
        builder.HasIndex(x => x.Item, "sd000_ndx_80");
        builder.HasIndex(x => x.MaterialId, "sd000_ndx_81");
    }
}

public class SpecialOfferConfiguration : IEntityTypeConfiguration<SpecialOffer>
{
    public void Configure(EntityTypeBuilder<SpecialOffer> builder)
    {
        builder.ToTable("SpecialOffers000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Kind, "Type", "int", "(0)");
        builder.Column(x => x.StartDate, "StartDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.EndDate, "EndDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.AccountId, "AccountGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CostCenterId, "CostGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.IsAllBillTypes, "IsAllBillTypes", "bit", "(0)");
        builder.Column(x => x.CustomerConditionId, "CustCondGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.IsActive, "IsActive", "bit", "(0)");
        builder.Column(x => x.Class, "Class", "nvarchar(250)", "''");
        builder.Column(x => x.Group, "Group", "nvarchar(250)", "''");
        builder.Column(x => x.ItemsCondition, "ItemsCondition", "int", "(0)");
        builder.Column(x => x.GiftsCondition, "OfferedItemsCondition", "int", "(0)");
        builder.Column(x => x.Quantity, "Quantity", "float", "(0)");
        builder.Column(x => x.Unit, "Unit", "int", "(0)");
        builder.Column(x => x.ItemsAccount, "ItemsAccount", "uniqueidentifier", "0x00");
        builder.Column(x => x.ItemsDiscountAccount, "ItemsDiscountAccount", "uniqueidentifier", "0x00");
        builder.Column(x => x.GiftsAccount, "OfferedItemsAccount", "uniqueidentifier", "0x00");
        builder.Column(x => x.GiftsDiscountAccount, "OfferedItemsDiscountAccount", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchMask, "BranchMask", "bigint", "(0)");
        builder.Column(x => x.IsApplicableToCombine, "IsApplicableToCombine", "bit", "(0)");

        builder.HasIndex(x => x.Kind, "SpecialOffers000_ndx_439");
        builder.Children(x => x.Items, x => x.SpecialOfferId);
        builder.Children(x => x.Gifts, x => x.SpecialOfferId);
        builder.Children(x => x.BillTypes, x => x.SpecialOfferId);
        builder.Children(x => x.ConditionalDiscounts, x => x.SpecialOfferId);
        builder.Children(x => x.Budgets, x => x.SpecialOfferId);
    }
}

public class SpecialOfferBillTypeConfiguration : IEntityTypeConfiguration<SpecialOfferBillType>
{
    public void Configure(EntityTypeBuilder<SpecialOfferBillType> builder)
    {
        builder.ToTable("SOBillTypes000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.SpecialOfferId, "SpecialOfferGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BillTypeId, "BillTypeGUID", "uniqueidentifier", "0x00");
    }
}

public class SpecialOfferConditionalDiscountConfiguration : IEntityTypeConfiguration<SpecialOfferConditionalDiscount>
{
    public void Configure(EntityTypeBuilder<SpecialOfferConditionalDiscount> builder)
    {
        builder.ToTable("SOConditionalDiscounts000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.SpecialOfferId, "SpecialOfferGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ItemType, "ItemType", "int", "(0)");
        builder.Column(x => x.ItemId, "ItemGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ThresholdKind, "ConditionType", "int", "(0)");
        builder.Column(x => x.Value, "Value", "float", "(0)");
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Unit, "Unit", "int", "(0)");
        builder.Column(x => x.DiscountRatio, "DiscountRatio", "float", "(0)");
    }
}

public class SpecialOfferGiftConfiguration : IEntityTypeConfiguration<SpecialOfferGift>
{
    public void Configure(EntityTypeBuilder<SpecialOfferGift> builder)
    {
        builder.ToTable("SOOfferedItems000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.SpecialOfferId, "SpecialOfferGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ItemType, "ItemType", "int", "(0)");
        builder.Column(x => x.ItemId, "ItemGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.IsIncludeGroups, "IsIncludeGroups", "bit", "(0)");
        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Quantity, "Quantity", "float", "(0)");
        builder.Column(x => x.Unit, "Unit", "int", "(0)");
        builder.Column(x => x.PriceKind, "PriceKind", "int", "(0)");
        builder.Column(x => x.PriceType, "PriceType", "int", "(0)");
        builder.Column(x => x.Price, "Price", "float", "(0)");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyValue", "float", "(0)");
        builder.Column(x => x.IsBonus, "IsBonus", "bit", "(0)");
        builder.Column(x => x.DiscountKind, "DiscountType", "int", "(0)");
        builder.Column(x => x.Discount, "Discount", "float", "(0)");

        builder.HasIndex(x => x.SpecialOfferId, "SOOfferedItems000_ndx_442");
        builder.HasIndex(x => x.ItemId, "SOOfferedItems000_ndx_443");
    }
}

public class SpecialOfferItemConfiguration : IEntityTypeConfiguration<SpecialOfferItem>
{
    public void Configure(EntityTypeBuilder<SpecialOfferItem> builder)
    {
        builder.ToTable("SOItems000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.SpecialOfferId, "SpecialOfferGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ItemType, "ItemType", "int", "(0)");
        builder.Column(x => x.ItemId, "ItemGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.IsSpecified, "IsSpecified", "bit", "(0)");
        builder.Column(x => x.IsIncludeGroups, "IsIncludeGroups", "bit", "(0)");
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Quantity, "Quantity", "float", "(0)");
        builder.Column(x => x.Unit, "Unit", "int", "(0)");
        builder.Column(x => x.PriceKind, "PriceKind", "int", "(0)");
        builder.Column(x => x.PriceType, "PriceType", "int", "(0)");
        builder.Column(x => x.Price, "Price", "float", "(0)");
        builder.Column(x => x.DiscountKind, "DiscountType", "int", "(0)");
        builder.Column(x => x.Discount, "Discount", "float", "(0)");
        builder.Column(x => x.GiftId, "OfferedItemGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BonusQuantity, "BonusQuantity", "float", "(0)");
        builder.Column(x => x.DiscountRatio, "DiscountRatio", "float", "(0)");

        builder.HasIndex(x => x.SpecialOfferId, "SOItems000_ndx_440");
        builder.HasIndex(x => x.ItemId, "SOItems000_ndx_441");
    }
}

public class SpecialOfferPeriodBudgetConfiguration : IEntityTypeConfiguration<SpecialOfferPeriodBudget>
{
    public void Configure(EntityTypeBuilder<SpecialOfferPeriodBudget> builder)
    {
        builder.ToTable("SOPeriodBudgetItem000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.SpecialOfferId, "SpecialOfferGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.PeriodId, "PeriodGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Budget, "Budget", "float", "(0)");
    }
}

public class SpecialOfferPeriodEntryConfiguration : IEntityTypeConfiguration<SpecialOfferPeriodEntry>
{
    public void Configure(EntityTypeBuilder<SpecialOfferPeriodEntry> builder)
    {
        builder.ToTable("SOContractPeriodEntries000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.EntryId, "EntryGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.FromDate, "FromDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.ToDate, "ToDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Kind, "Type", "int", "(0)");
        builder.Column(x => x.BranchId, "BranchGUID", "uniqueidentifier", "0x00");
    }
}
