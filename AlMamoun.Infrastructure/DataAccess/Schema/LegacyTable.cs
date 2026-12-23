using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlMamoun.Infrastructure.DataAccess.Schema;

/// <summary>يصف جدولاً ليس له كيان في الدومين، حتى يُنشأ مع بقية الجداول بالأعمدة نفسها.</summary>
public sealed class LegacyTable
{
    private readonly EntityTypeBuilder<Dictionary<string, object>> _entity;
    private int _order;

    public LegacyTable(ModelBuilder modelBuilder, string name)
    {
        _entity = modelBuilder.SharedTypeEntity<Dictionary<string, object>>(name);
        _entity.ToTable(name);
    }

    public LegacyTable Column(string name, string type, string? defaultSql = null, bool nullable = true,
        bool rowGuid = false, bool identity = false, string? collation = null)
    {
        var column = _entity.IndexerProperty(ClrType(type), name);
        SchemaMapping.Describe(column, name, type, defaultSql, nullable, _order++);
        if (column.Metadata.ClrType == typeof(string))
            column.IsRequired(!nullable);
        if (rowGuid)
            column.HasAnnotation(SchemaMapping.RowGuid, true);
        if (identity)
            column.UseIdentityColumn();
        if (collation is not null)
            column.UseCollation(collation);
        return this;
    }

    public LegacyTable Key(bool clustered, params string[] columns)
    {
        _entity.HasKey(columns).IsClustered(clustered);
        return this;
    }

    public LegacyTable NoKey()
    {
        _entity.HasNoKey();
        return this;
    }

    public LegacyTable Index(string name, bool unique, bool clustered, params string[] columns)
    {
        _entity.HasIndex(columns, name).IsUnique(unique).IsClustered(clustered).HasFilter(null);
        return this;
    }

    private static Type ClrType(string type) => type.Split('(')[0] switch
    {
        "uniqueidentifier" => typeof(Guid),
        "int" => typeof(int),
        "bigint" => typeof(long),
        "tinyint" => typeof(byte),
        "bit" => typeof(bool),
        "float" => typeof(double),
        "datetime" => typeof(DateTime),
        "nvarchar" or "ntext" => typeof(string),
        _ => throw new NotSupportedException($"Unknown column type: {type}")
    };
}
