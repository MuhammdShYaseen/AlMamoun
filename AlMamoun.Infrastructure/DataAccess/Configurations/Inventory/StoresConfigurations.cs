using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Inventory/Stores مع جداولها.

public class InventoryAdjustmentSettingsConfiguration : IEntityTypeConfiguration<InventoryAdjustmentSettings>
{
    public void Configure(EntityTypeBuilder<InventoryAdjustmentSettings> builder)
    {
        builder.ToTable("ReconcileInOutBill000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.StoreId, "stGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.InBillTypeId, "inBillTypeGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.OutBillTypeId, "outBillTypeGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.InCostCenterId, "inBillCostGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.OutCostCenterId, "outBillCostGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.InVendor, "inVendor", "float", "(0)");
        builder.Column(x => x.OutVendor, "outVendor", "float", "(0)");
        builder.Column(x => x.InSalesman, "inSalaesMan", "float", "(0)");
        builder.Column(x => x.OutSalesman, "outSalaesMan", "float", "(0)");
        builder.Column(x => x.InPrice, "InPrice", "int", "(0)");
        builder.Column(x => x.OutPrice, "outPrice", "int", "(0)");
        builder.Column(x => x.InCustomerId, "InCustGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.OutCustomerId, "OutCustGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.OutPaymentMethod, "OutPayType", "int", "(0)");
        builder.Column(x => x.InPaymentMethod, "InPayType", "int", "(0)");

        builder.HasIndex(x => x.StoreId, "ReconcileInOutBill000_Key_0").IsUnique().HasFilter(null);
    }
}

public class MaterialRecostConfiguration : IEntityTypeConfiguration<MaterialRecost>
{
    public void Configure(EntityTypeBuilder<MaterialRecost> builder)
    {
        builder.ToTable("RecostMaterials000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.InBillId, "InBillGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.OutBillId, "OutBillGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.StoreId, "StoreGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchId, "BranchGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
    }
}

public class StockCountConfiguration : IEntityTypeConfiguration<StockCount>
{
    public void Configure(EntityTypeBuilder<StockCount> builder)
    {
        builder.ToTable("InvReconcileHeader000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Description, "Desc", "nvarchar(250)", "''");
        builder.Column(x => x.Number, "Num", "int", "(0)");
        builder.Column(x => x.UserId, "UserGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Note, "Note", "nvarchar(250)", "''");

        builder.Children(x => x.Items, x => x.ParentId);
    }
}

public class StockCountItemConfiguration : IEntityTypeConfiguration<StockCountItem>
{
    public void Configure(EntityTypeBuilder<StockCountItem> builder)
    {
        builder.ToTable("InvReconcileItem000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialId, "MatGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
        builder.Column(x => x.StockQuantity, "StkQty", "float", "(0)");
        builder.Column(x => x.Flag, "Flag", "int", "(0)");
        builder.Column(x => x.Unit, "Unit", "int", "(0)");
        builder.Column(x => x.Unit2Factor, "Unit2Fact", "float", "(0)");
        builder.Column(x => x.Unit3Factor, "Unit3Fact", "float", "(0)");
        builder.Column(x => x.ExpireDate, "ExpireDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Number, "Num", "int", "(0)");
        builder.Column(x => x.Quantity2, "Qty2", "float", "(0)");
        builder.Column(x => x.StockQuantity2, "StkQty2", "float", "(0)");
        builder.Column(x => x.Quantity3, "Qty3", "float", "(0)");
        builder.Column(x => x.StockQuantity3, "StkQty3", "float", "(0)");
        builder.Column(x => x.SerialNumber, "StkSN", "nvarchar(250)", "''");
    }
}

public class StoreConfiguration : IEntityTypeConfiguration<Store>
{
    public void Configure(EntityTypeBuilder<Store> builder)
    {
        builder.ToTable("st000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Address, "Address", "nvarchar(250)", "''");
        builder.Column(x => x.Keeper, "Keeper", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AccountId, "AccountGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.BranchMask, "branchMask", "bigint", "(0)");
        builder.Column(x => x.Kind, "Kind", "tinyint", "(0)");
        builder.Column(x => x.StorageCapacity, "StorageCapacity", "float", "(0)");
        builder.Column(x => x.IsActive, "IsActive", "bit", "(0)");

        builder.HasIndex(x => x.Number, "st000_ndx_68");
        builder.HasIndex(x => x.Code, "st000_ndx_69");
        builder.HasIndex(x => x.Name, "st000_ndx_70");
        builder.HasIndex(x => x.ParentId, "st000_ndx_71");
        builder.HasIndex(x => x.BranchMask, "st000_ndx_72");
        builder.HasIndex(x => new { x.Number, x.Id, x.BranchMask }, "st000_Key_0");
    }
}

public class StoreBalanceConfiguration : IEntityTypeConfiguration<StoreBalance>
{
    public void Configure(EntityTypeBuilder<StoreBalance> builder)
    {
        builder.ToTable("ms000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
        builder.Column(x => x.Booked, "Book", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.StoreId, "StoreGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialId, "MatGUID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => new { x.MaterialId, x.StoreId }, "ms000_Key_0").IsUnique().HasFilter(null);
    }
}

public class StoreItemConfiguration : IEntityTypeConfiguration<StoreItem>
{
    public void Configure(EntityTypeBuilder<StoreItem> builder)
    {
        builder.ToTable("sti000");
        builder.HasKey(x => new { x.StoreId, x.ParentId }).IsClustered(true);
        builder.Ignore(x => x.Id);

        builder.Column(x => x.StoreId, "StoreGuid", "uniqueidentifier", "0x00", nullable: false);
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00", nullable: false);
    }
}

public class StoreTransferConfiguration : IEntityTypeConfiguration<StoreTransfer>
{
    public void Configure(EntityTypeBuilder<StoreTransfer> builder)
    {
        builder.ToTable("ts000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.OutBillId, "OutBillGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.InBillId, "InBillGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.FinalBillId, "FinalBillGuid", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.OutBillId, "ts000_ndx_142");
        builder.HasIndex(x => x.InBillId, "ts000_ndx_143");
    }
}

public class StoreTransferTypeConfiguration : IEntityTypeConfiguration<StoreTransferType>
{
    public void Configure(EntityTypeBuilder<StoreTransferType> builder)
    {
        builder.ToTable("tt000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.OutTypeId, "OutTypeGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.InTypeId, "InTypeGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ExtraBelongsToIn, "ExtraBelongsToIn", "bit", "(0)");
        builder.Column(x => x.ExtraBelongsToOut, "ExtraBelongsToOut", "bit", "(0)");
        builder.Column(x => x.DiscountBelongsToIn, "DiscBelongsToIn", "bit", "(0)");
        builder.Column(x => x.DiscountBelongsToOut, "DiscBelongsToOut", "bit", "(0)");
        builder.Column(x => x.ClassBelongsToIn, "ClassBelongsToIn", "bit", "(0)");
        builder.Column(x => x.ClassBelongsToOut, "ClassBelongsToOut", "bit", "(0)");

        builder.HasIndex(x => x.OutTypeId, "tt000_ndx_140");
        builder.HasIndex(x => x.InTypeId, "tt000_ndx_141");
    }
}
