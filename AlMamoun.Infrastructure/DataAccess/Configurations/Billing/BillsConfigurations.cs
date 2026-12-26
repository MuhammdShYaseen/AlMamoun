using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Billing/Bills مع جداولها.

public class AssemblyBillConfiguration : IEntityTypeConfiguration<AssemblyBill>
{
    public void Configure(EntityTypeBuilder<AssemblyBill> builder)
    {
        builder.ToTable("AssemBill000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.OutBillId, "OutBillGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.InBillId, "InBillGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.FinalBillId, "FinalBillGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Old, "bOld", "int", "(0)");
        builder.Column(x => x.VirtualFinalBillId, "VirtualFinalBillGUID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.OutBillId, "AssemBill000_ndx_436");
        builder.HasIndex(x => x.InBillId, "AssemBill000_ndx_437");
        builder.HasIndex(x => x.FinalBillId, "AssemBill000_ndx_438");
    }
}

public class BillConfiguration : IEntityTypeConfiguration<Bill>
{
    public void Configure(EntityTypeBuilder<Bill> builder)
    {
        builder.ToTable("bu000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.CustomerName, "Cust_Name", "nvarchar(250)", "''");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(1000)", "''");
        builder.Column(x => x.Total, "Total", "float", "(0)");
        builder.Column(x => x.PaymentMethod, "PayType", "int", "(0)");
        builder.Column(x => x.TotalDiscount, "TotalDisc", "float", "(0)");
        builder.Column(x => x.TotalExtra, "TotalExtra", "float", "(0)");
        builder.Column(x => x.ItemsDiscount, "ItemsDisc", "float", "(0)");
        builder.Column(x => x.BonusDiscount, "BonusDisc", "float", "(0)");
        builder.Column(x => x.FirstPayment, "FirstPay", "float", "(0)");
        builder.Column(x => x.Profits, "Profits", "float", "(0)");
        builder.Column(x => x.IsPosted, "IsPosted", "int", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.VendorNumber, "Vendor", "bigint", "(0)");
        builder.Column(x => x.SalesmanNumber, "SalesManPtr", "bigint", "(0)");
        builder.Column(x => x.BranchId, "Branch", "uniqueidentifier", "0x00");
        builder.Column(x => x.Vat, "VAT", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.BillTypeId, "TypeGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CustomerId, "CustGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.StoreId, "StoreGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CustomerAccountId, "CustAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialAccountId, "MatAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ItemsDiscountAccountId, "ItemsDiscAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BonusDiscountAccountId, "BonusDiscAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.FirstPaymentAccountId, "FPayAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CostCenterId, "CostGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.UserId, "UserGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ChequeTypeId, "CheckTypeGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.TextField1, "TextFld1", "nvarchar(100)", "''");
        builder.Column(x => x.TextField2, "TextFld2", "nvarchar(100)", "''");
        builder.Column(x => x.TextField3, "TextFld3", "nvarchar(100)", "''");
        builder.Column(x => x.TextField4, "TextFld4", "nvarchar(100)", "''");
        builder.Column(x => x.ReconciliationState, "RecState", "int", "(0)");
        builder.Column(x => x.ItemsExtra, "ItemsExtra", "float", "(0)");
        builder.Column(x => x.ItemsExtraAccountId, "ItemsExtraAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CostAccountId, "CostAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.StockAccountId, "StockAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.VatAccountId, "VATAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BonusAccountId, "BonusAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BonusContraAccountId, "BonusContraAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.IsPrinted, "IsPrinted", "bit", "(0)");
        builder.Column(x => x.IsGeneratedByPocket, "IsGeneratedByPocket", "bit", "(0)");
        builder.Column(x => x.TotalSalesTax, "TotalSalesTax", "float", "(0)");

        builder.HasIndex(x => x.BillTypeId, "bu000_ndx_50");
        builder.HasIndex(x => x.Number, "bu000_ndx_51");
        builder.HasIndex(x => x.CustomerId, "bu000_ndx_52");
        builder.HasIndex(x => x.Date, "bu000_ndx_53");
        builder.HasIndex(x => x.StoreId, "bu000_ndx_54");
        builder.HasIndex(x => x.BranchId, "bu000_ndx_55");
        builder.HasIndex(x => new { x.BillTypeId, x.Number, x.BranchId }, "bu000_Key_0").IsUnique().HasFilter(null);
        builder.Children(x => x.Items, x => x.BillId);
        builder.Children(x => x.Adjustments, x => x.BillId);
    }
}

public class BillAdjustmentConfiguration : IEntityTypeConfiguration<BillAdjustment>
{
    public void Configure(EntityTypeBuilder<BillAdjustment> builder)
    {
        builder.ToTable("di000");
        builder.HasKey(x => x.Id).IsClustered(false);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Discount, "Discount", "float", "(0)");
        builder.Column(x => x.Extra, "Extra", "float", "(0)");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Flag, "Flag", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ClassName, "ClassPtr", "nvarchar(250)", "''");
        builder.Column(x => x.BillId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AccountId, "AccountGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CostCenterId, "CostGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ContraAccountId, "ContraAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.IsGeneratedByPayTerms, "IsGeneratedByPayTerms", "bit", "(0)");

        builder.HasIndex(x => x.BillId, "di000_ndx_65").IsClustered();
        builder.HasIndex(x => x.Number, "di000_ndx_66");
        builder.HasIndex(x => x.AccountId, "di000_ndx_67");
    }
}

public class BillItemConfiguration : IEntityTypeConfiguration<BillItem>
{
    public void Configure(EntityTypeBuilder<BillItem> builder)
    {
        builder.ToTable("bi000");
        builder.HasKey(x => x.Id).IsClustered(false);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
        builder.Column(x => x.OrderIndex, "Order", "float", "(0)");
        builder.Column(x => x.OrderQuantity, "OrderQnt", "float", "(0)");
        builder.Column(x => x.Unit, "Unity", "float", "(0)");
        builder.Column(x => x.Price, "Price", "float", "(0)");
        builder.Column(x => x.BonusQuantity, "BonusQnt", "float", "(0)");
        builder.Column(x => x.Discount, "Discount", "float", "(0)");
        builder.Column(x => x.BonusDiscount, "BonusDisc", "float", "(0)");
        builder.Column(x => x.Extra, "Extra", "float", "(0)");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(1000)", "''");
        builder.Column(x => x.Profits, "Profits", "float", "(0)");
        builder.Column(x => x.Number1, "Num1", "float", "(0)");
        builder.Column(x => x.Number2, "Num2", "float", "(0)");
        builder.Column(x => x.Quantity2, "Qty2", "float", "(0)");
        builder.Column(x => x.Quantity3, "Qty3", "float", "(0)");
        builder.Column(x => x.ClassName, "ClassPtr", "nvarchar(250)", "''");
        builder.Column(x => x.ExpireDate, "ExpireDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.ProductionDate, "ProductionDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Length, "Length", "float", "(0)");
        builder.Column(x => x.Width, "Width", "float", "(0)");
        builder.Column(x => x.Height, "Height", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Vat, "VAT", "float", "(0)");
        builder.Column(x => x.VatRatio, "VATRatio", "float", "(0)");
        builder.Column(x => x.BillId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialId, "MatGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.StoreId, "StoreGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CostCenterId, "CostGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.SpecialOfferType, "SOType", "int", "(0)");
        builder.Column(x => x.SpecialOfferId, "SOGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Count, "Count", "float", "(0)");
        builder.Column(x => x.SpecialOfferGroup, "SOGroup", "int", "(0)");
        builder.Column(x => x.TotalDiscountPercent, "TotalDiscountPercent", "float", "(0)");
        builder.Column(x => x.TotalExtraPercent, "TotalExtraPercent", "float", "(0)");

        builder.HasIndex(x => x.BillId, "bi000_ndx_56").IsClustered();
        builder.HasIndex(x => x.Number, "bi000_ndx_57");
        builder.HasIndex(x => x.MaterialId, "bi000_ndx_58");
        builder.HasIndex(x => x.StoreId, "bi000_ndx_59");
        builder.HasIndex(x => x.CostCenterId, "bi000_ndx_60");
        builder.HasIndex(x => x.ClassName, "bi000_ndx_61");
        builder.HasIndex(x => x.ExpireDate, "bi000_ndx_62");
        builder.HasIndex(x => x.ProductionDate, "bi000_ndx_63");
        builder.HasIndex(x => x.SpecialOfferId, "bi000_ndx_64");
    }
}

public class BillCollectionConfiguration : IEntityTypeConfiguration<BillCollection>
{
    public void Configure(EntityTypeBuilder<BillCollection> builder)
    {
        builder.ToTable("BillColected000");
        builder.HasKey(x => x.Number).IsClustered(true);
        builder.Ignore(x => x.Id);

        builder.Column(x => x.Number, "Id", "int", "(0)", nullable: false);
        builder.Column(x => x.SourceBillId, "CollectedGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.NewBillId, "NewCollectedGUID", "uniqueidentifier", "0x00");
    }
}

public class BillCopyConfiguration : IEntityTypeConfiguration<BillCopy>
{
    public void Configure(EntityTypeBuilder<BillCopy> builder)
    {
        builder.ToTable("BillCopied000");
        builder.HasKey(x => x.Number).IsClustered(true);
        builder.Ignore(x => x.Id);

        builder.Column(x => x.Number, "Id", "int", "(0)", nullable: false);
        builder.Column(x => x.SourceBillId, "CopiedGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.NewBillId, "NewCopiedGUID", "uniqueidentifier", "0x00");
    }
}

public class BillItemComponentConfiguration : IEntityTypeConfiguration<BillItemComponent>
{
    public void Configure(EntityTypeBuilder<BillItemComponent> builder)
    {
        builder.ToTable("bmd000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.MaterialId, "MatGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BillItemId, "BiGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ParentMaterialId, "ParentMatGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
        builder.Column(x => x.BonusValue, "BounsFld", "float", "(0)");
        builder.Column(x => x.Unit, "Unity", "int", "(0)");
        builder.Column(x => x.Price, "Price", "float", "(0)");
        builder.Column(x => x.DiscountRatio, "DiscRatio", "float", "(0)");
        builder.Column(x => x.ExtraRatio, "ExtraRatio", "float", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Class, "Class", "nvarchar(250)", "''");
        builder.Column(x => x.PrintInBill, "bPrintInBill", "int", "(0)");
        builder.Column(x => x.PrintPriceInBill, "bPrintPriceInBill", "int", "(0)");
        builder.Column(x => x.BillItemParentId, "BiParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.IsFlexible, "bFlexible", "int", "(0)");
        builder.Column(x => x.IsRequired, "bRequired", "int", "(0)");
        builder.Column(x => x.SharedField, "bSharedFld", "int", "(0)");
        builder.Column(x => x.AssemblyInBillId, "AssemInBillGuid", "uniqueidentifier", "0x00");
    }
}

public class BillOperationStateConfiguration : IEntityTypeConfiguration<BillOperationState>
{
    public void Configure(EntityTypeBuilder<BillOperationState> builder)
    {
        builder.ToTable("BillOperationState000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.InBillId, "InBillGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.OutBillId, "OutBillGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.UserId, "UserGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BillState, "BuState", "int", "(0)");
    }
}

public class BillRelationConfiguration : IEntityTypeConfiguration<BillRelation>
{
    public void Configure(EntityTypeBuilder<BillRelation> builder)
    {
        builder.ToTable("BillRelations000");
        builder.HasKey(x => new { x.BillId, x.RelatedBillId }).IsClustered(true);
        builder.Ignore(x => x.Id);

        builder.Column(x => x.BillId, "BillGuid", "uniqueidentifier", "0x00", nullable: false);
        builder.Column(x => x.RelatedBillId, "RelatedBillGuid", "uniqueidentifier", "0x00", nullable: false);
    }
}

public class BillSourceConfiguration : IEntityTypeConfiguration<BillSource>
{
    public void Configure(EntityTypeBuilder<BillSource> builder)
    {
        builder.ToTable("BillRel000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.BillId, "BillGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ParentNumber, "ParentNumber", "int", "(0)");

        builder.HasIndex(x => x.Type, "BillRel000_ndx_144");
        builder.HasIndex(x => x.BillId, "BillRel000_ndx_145");
        builder.HasIndex(x => x.ParentId, "BillRel000_ndx_146");
    }
}
