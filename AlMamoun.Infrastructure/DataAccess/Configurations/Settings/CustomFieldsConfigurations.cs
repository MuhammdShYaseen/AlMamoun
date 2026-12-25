using AlMamoun.Domain.Settings.CustomFields;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Settings/CustomFields مع جداولها.

public class BillTypeCustomFieldConfiguration : IEntityTypeConfiguration<BillTypeCustomField>
{
    public void Configure(EntityTypeBuilder<BillTypeCustomField> builder)
    {
        builder.ToTable("BTCF000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.BillTypeId, "BTGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CustomFieldId, "CFGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Visible, "Visible", "bit", "(0)");

        builder.HasIndex(x => x.BillTypeId, "BTCF000_ndx_228");
        builder.HasIndex(x => x.CustomFieldId, "BTCF000_ndx_229");
        builder.HasIndex(x => x.Visible, "BTCF000_ndx_230");
    }
}

public class CustomFieldConfiguration : IEntityTypeConfiguration<CustomField>
{
    public void Configure(EntityTypeBuilder<CustomField> builder)
    {
        builder.ToTable("CFFlds000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.FieldType, "FldType", "int", "(0)");
        builder.Column(x => x.CustomFieldGroupId, "GGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Format, "Format", "int", "(0)");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.SortNumber, "SortNumber", "int", "(0)");
        builder.Column(x => x.IsMandatory, "Mandatory", "int", "(0)");
        builder.Column(x => x.ColumnName, "ColumnName", "nvarchar(250)", "''");
        builder.Column(x => x.TextDefaultValue, "TextDefaultValue", "nvarchar(250)", "''");
        builder.Column(x => x.IntDefaultValue, "IntDefaultValue", "int", "(0)");
        builder.Column(x => x.FloatDefaultValue, "FloatDefaultValue", "float", "(0)");
        builder.Column(x => x.IsUnique, "IsUnique", "int", "(0)");

        builder.HasIndex(x => x.Number, "CFFlds000_ndx_152");
    }
}

public class CustomFieldGroupConfiguration : IEntityTypeConfiguration<CustomFieldGroup>
{
    public void Configure(EntityTypeBuilder<CustomFieldGroup> builder)
    {
        builder.ToTable("CFGroup000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.TableName, "TableName", "nvarchar(250)", "''");
    }
}

public class CustomFieldMappingConfiguration : IEntityTypeConfiguration<CustomFieldMapping>
{
    public void Configure(EntityTypeBuilder<CustomFieldMapping> builder)
    {
        builder.ToTable("CFMapping000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.CustomFieldGroupId, "CFGroup_Guid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CustomFieldTable, "CFGroup_Table", "nvarchar(250)", "''");
        builder.Column(x => x.OriginalTable, "Orginal_Table", "nvarchar(250)", "''");
        builder.Column(x => x.IsMapped, "isMapped", "int", "(0)");
    }
}

public class CustomFieldSelectionConfiguration : IEntityTypeConfiguration<CustomFieldSelection>
{
    public void Configure(EntityTypeBuilder<CustomFieldSelection> builder)
    {
        builder.ToTable("CFSelFlds000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.CustomFieldId, "CFGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.TypeId, "BTGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.IsSelected, "Selected", "int", "(0)");
    }
}

public class CustomFieldValueConfiguration : IEntityTypeConfiguration<CustomFieldValue>
{
    public void Configure(EntityTypeBuilder<CustomFieldValue> builder)
    {
        builder.ToTable("CFMultiVal000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.CustomFieldId, "CFGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Value, "Value", "nvarchar(250)", "''");
    }
}
