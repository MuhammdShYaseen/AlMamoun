using AlMamoun.Domain.Distribution.Orders;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Distribution/Orders مع جداولها.

public class DistributorOrderItemConfiguration : IEntityTypeConfiguration<DistributorOrderItem>
{
    public void Configure(EntityTypeBuilder<DistributorOrderItem> builder)
    {
        builder.ToTable("DistOrdersDetails000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialId, "MatGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
        builder.Column(x => x.Unit, "Unity", "int", "(0)");
    }
}

public class DistributorOrderSettingsConfiguration : IEntityTypeConfiguration<DistributorOrderSettings>
{
    public void Configure(EntityTypeBuilder<DistributorOrderSettings> builder)
    {
        builder.ToTable("DistOrders000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.DistributorId, "DistGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.BillTypeId, "BillTypeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.TransferTypeId, "TransferTypeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.StoreTransferId, "StoreTransferGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaxStoreBalance, "MaxStoreBalance", "float", "(0)");
        builder.Column(x => x.PriceType, "PriceType", "int", "(0)");
        builder.Column(x => x.AutoGenerateOrder, "AutoGenOrder", "bit", "(0)");
        builder.Column(x => x.CanUpdateOrder, "CanUpdateOrder", "bit", "(0)");
        builder.Column(x => x.AutoGenerateTransfer, "AutoGenTransfer", "bit", "(0)");
        builder.Column(x => x.OutNegative, "OutNegative", "bit", "(0)");
        builder.Column(x => x.ExportTransfer, "ExportTransfer", "bit", "(0)");
        builder.Column(x => x.AutoPostTransfer, "AutoPostTransfer", "bit", "(0)");
    }
}
