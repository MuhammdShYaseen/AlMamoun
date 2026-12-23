using AlMamoun.Domain.Hospital.Pharmacy;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Hospital/Pharmacy مع جداولها.

public class DrugCompositionConfiguration : IEntityTypeConfiguration<DrugComposition>
{
    public void Configure(EntityTypeBuilder<DrugComposition> builder)
    {
        builder.ToTable("DrugCompositions000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.MaterialId, "MatGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Composition, "Composition", "nvarchar(1000)", "''");
    }
}

public class DrugEquivalentConfiguration : IEntityTypeConfiguration<DrugEquivalent>
{
    public void Configure(EntityTypeBuilder<DrugEquivalent> builder)
    {
        builder.ToTable("DrugEquivalents000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.MaterialId, "MatGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.EquivalentId, "EquivalentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Note, "Note", "nvarchar(250)", "''");
    }
}

public class DrugIndicationConfiguration : IEntityTypeConfiguration<DrugIndication>
{
    public void Configure(EntityTypeBuilder<DrugIndication> builder)
    {
        builder.ToTable("DrugIndications000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.MaterialId, "MatGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Indication, "Indication", "nvarchar(1000)", "''");
    }
}
