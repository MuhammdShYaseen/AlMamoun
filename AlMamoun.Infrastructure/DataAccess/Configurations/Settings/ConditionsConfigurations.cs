using AlMamoun.Domain.Settings.Conditions;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Settings/Conditions مع جداولها.

public class SavedConditionConfiguration : IEntityTypeConfiguration<SavedCondition>
{
    public void Configure(EntityTypeBuilder<SavedCondition> builder)
    {
        builder.ToTable("Cond000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.Description, "Desc", "nvarchar(250)", "''");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.State, "State", "bit", "(0)");

        builder.Children(x => x.Items, x => x.ParentId);
    }
}

public class SavedConditionItemConfiguration : IEntityTypeConfiguration<SavedConditionItem>
{
    public void Configure(EntityTypeBuilder<SavedConditionItem> builder)
    {
        builder.ToTable("CondItems000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.SearchStr, "SearchStr", "nvarchar(250)", "''");
        builder.Column(x => x.FieldNumber, "FieldNum", "int", "(0)");
        builder.Column(x => x.ConditionType, "CondType", "int", "(0)");
        builder.Column(x => x.Link, "Link", "int", "(0)");
        builder.Column(x => x.Number, "Number", "int", "(0)");

        builder.HasIndex(x => x.ParentId, "CondItems000_ndx_150");
    }
}
