using AlMamoun.Domain.Manufacturing.Operations;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Manufacturing/Operations مع جداولها.

public class ManufacturingBillConfiguration : IEntityTypeConfiguration<ManufacturingBill>
{
    public void Configure(EntityTypeBuilder<ManufacturingBill> builder)
    {
        builder.ToTable("MB000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.ManufacturingOperationId, "ManGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BillId, "BillGUID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.ManufacturingOperationId, "MB000_ndx_348");
        builder.HasIndex(x => x.BillId, "MB000_ndx_349");
    }
}

public class ManufacturingCostConfiguration : IEntityTypeConfiguration<ManufacturingCost>
{
    public void Configure(EntityTypeBuilder<ManufacturingCost> builder)
    {
        builder.ToTable("MX000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Discount, "Discount", "float", "(0)");
        builder.Column(x => x.Extra, "Extra", "float", "(0)");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Flag, "Flag", "int", "(0)");
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AccountId, "AccountGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Class, "Class", "nvarchar(250)", "''");
        builder.Column(x => x.CostCenterId, "CostGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ContraAccountId, "ContraAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ReadyMaterialId, "ReadyMatGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.IsValue, "IsValue", "bit", "(0)");
        builder.Column(x => x.IsRatio, "IsRatio", "bit", "(0)");

        builder.HasIndex(x => x.ParentId, "MX000_ndx_346");
        builder.HasIndex(x => x.AccountId, "MX000_ndx_347");
    }
}

public class ManufacturingItemConfiguration : IEntityTypeConfiguration<ManufacturingItem>
{
    public void Configure(EntityTypeBuilder<ManufacturingItem> builder)
    {
        builder.ToTable("MI000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Type, "Type", "float", "(0)");
        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Unit, "Unity", "float", "(0)");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.Price, "Price", "float", "(0)");
        builder.Column(x => x.Class, "Class", "nvarchar(250)", "''");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Quantity2, "Qty2", "float", "(0)");
        builder.Column(x => x.Quantity3, "Qty3", "float", "(0)");
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialId, "MatGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.StoreId, "StoreGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ExpireDate, "ExpireDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.ProductionDate, "ProductionDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Length, "Length", "float", "(0)");
        builder.Column(x => x.Width, "Width", "float", "(0)");
        builder.Column(x => x.Height, "Height", "float", "(0)");
        builder.Column(x => x.CostCenterId, "CostGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Percentage, "Percentage", "float", "(0)");
        builder.Column(x => x.ReadyMaterialId, "ReadyMatGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AltMainId, "AltMainGuid", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.Number, "MI000_ndx_333");
        builder.HasIndex(x => x.Type, "MI000_ndx_334");
        builder.HasIndex(x => x.MaterialId, "MI000_ndx_335");
        builder.HasIndex(x => x.ParentId, "MI000_ndx_336");
    }
}

public class ManufacturingOperationConfiguration : IEntityTypeConfiguration<ManufacturingOperation>
{
    public void Configure(EntityTypeBuilder<ManufacturingOperation> builder)
    {
        builder.ToTable("MN000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.InDate, "InDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.OutDate, "OutDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.Flags, "Flags", "int", "(0)");
        builder.Column(x => x.PriceType, "PriceType", "float", "(0)");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.UnitPrice, "UnitPrice", "float", "(0)");
        builder.Column(x => x.TotalPrice, "TotalPrice", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.FormId, "FormGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.InStoreId, "InStoreGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.OutStoreId, "OutStoreGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.InAccountId, "InAccountGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.OutAccountId, "OutAccountGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.InCostCenterId, "InCostGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.OutCostCenterId, "OutCostGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.InTempAccountId, "InTempAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.OutTempAccountId, "OutTempAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Lot, "LOT", "nvarchar(100)", "''");
        builder.Column(x => x.ProductionTime, "ProductionTime", "float", "(0)");
        builder.Column(x => x.BranchId, "BranchGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CostSemiId, "CostSemiGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ActualTime, "ActualTime", "float", "(0)");
        builder.Column(x => x.PhaseNumber, "PhaseNumber", "bigint", "(0)");

        builder.HasIndex(x => x.Number, "MN000_ndx_340");
        builder.HasIndex(x => x.FormId, "MN000_ndx_341");
        builder.HasIndex(x => x.Date, "MN000_ndx_342");
        builder.HasIndex(x => x.InDate, "MN000_ndx_343");
        builder.HasIndex(x => x.OutDate, "MN000_ndx_344");
        builder.HasIndex(x => x.BranchId, "MN000_ndx_345");
        builder.Children(x => x.Items, x => x.ParentId);
        builder.Children(x => x.Costs, x => x.ParentId);
        builder.Children(x => x.Bills, x => x.ManufacturingOperationId);
    }
}

public class ManufacturingSerialNumberConfiguration : IEntityTypeConfiguration<ManufacturingSerialNumber>
{
    public void Configure(EntityTypeBuilder<ManufacturingSerialNumber> builder)
    {
        builder.ToTable("MISN000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.ManufacturingItemId, "miGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Value, "SN", "nvarchar(250)", "''");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");

        builder.HasIndex(x => x.Number, "MISN000_ndx_351");
        builder.HasIndex(x => x.ManufacturingItemId, "MISN000_ndx_352");
        builder.HasIndex(x => x.Value, "MISN000_ndx_353");
    }
}
