using AlMamoun.Domain.Inventory.SerialNumbers;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Inventory/SerialNumbers مع جداولها.

public class LegacySerialNumberConfiguration : IEntityTypeConfiguration<LegacySerialNumber>
{
    public void Configure(EntityTypeBuilder<LegacySerialNumber> builder)
    {
        builder.ToTable("sn000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Item, "Item", "int", "(0)");
        builder.Column(x => x.Value, "SN", "nvarchar(100)", "''");
        builder.Column(x => x.InId, "InGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.OutId, "OutGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.MaterialId, "MatGUID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.MaterialId, "sn000_ndx_87");
        builder.HasIndex(x => x.Value, "sn000_ndx_88");
        builder.HasIndex(x => x.InId, "sn000_ndx_89");
        builder.HasIndex(x => x.OutId, "sn000_ndx_90");
    }
}

public class SerialNumberConfiguration : IEntityTypeConfiguration<SerialNumber>
{
    public void Configure(EntityTypeBuilder<SerialNumber> builder)
    {
        builder.ToTable("snc000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Value, "SN", "nvarchar(100)", "''");
        builder.Column(x => x.MaterialId, "MatGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");

        builder.HasIndex(x => x.MaterialId, "snc000_ndx_91");
        builder.HasIndex(x => x.Value, "snc000_ndx_92");
        builder.HasIndex(x => new { x.MaterialId, x.Value }, "snc000_Key_0").IsUnique().HasFilter(null);
        builder.Children(x => x.Movements, x => x.SerialNumberId);
    }
}

public class SerialNumberMovementConfiguration : IEntityTypeConfiguration<SerialNumberMovement>
{
    public void Configure(EntityTypeBuilder<SerialNumberMovement> builder)
    {
        builder.ToTable("snt000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Item, "Item", "float", "(0)");
        builder.Column(x => x.BillItemId, "biGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.StoreId, "stGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.SerialNumberId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.BillId, "buGuid", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.Item, "snt000_ndx_93");
        builder.HasIndex(x => x.SerialNumberId, "snt000_ndx_94");
        builder.HasIndex(x => x.BillId, "snt000_ndx_95");
        builder.HasIndex(x => new { x.SerialNumberId, x.BillItemId }, "snt000_Key_0").IsUnique().HasFilter(null);
    }
}
