using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Internal;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.EntityFrameworkCore.Update;
using Microsoft.EntityFrameworkCore.Update.Internal;

namespace AlMamoun.Infrastructure.DataAccess.Schema;

/// <summary>
/// يجعل الـ migration مطابقاً للقاعدة الأصلية في ما لا يعبّر عنه EF مباشرة:
/// أعمدة تقبل NULL لخصائص لا تقبله، و ROWGUIDCOL، وجداول بلا مفتاح أساسي، وعلاقات بلا مفتاح أجنبي.
/// يعمل عند إنشاء الـ migrations فقط، ولا أثر له عند تشغيل البرنامج.
/// </summary>
#pragma warning disable EF1001 // MigrationsModelDiffer صنف داخلي في EF: راجع هذا الملف عند الترقية إلى إصدار رئيسي جديد.
public sealed class SchemaModelDiffer(
    IRelationalTypeMappingSource typeMappingSource,
    IMigrationsAnnotationProvider migrationsAnnotationProvider,
    IRelationalAnnotationProvider relationalAnnotationProvider,
    IRowIdentityMapFactory rowIdentityMapFactory,
    CommandBatchPreparerDependencies commandBatchPreparerDependencies)
    : MigrationsModelDiffer(typeMappingSource, migrationsAnnotationProvider, relationalAnnotationProvider,
        rowIdentityMapFactory, commandBatchPreparerDependencies)
{
    public override bool HasDifferences(IRelationalModel? source, IRelationalModel? target) =>
        GetDifferences(source, target).Count > 0;

    public override IReadOnlyList<MigrationOperation> GetDifferences(IRelationalModel? source, IRelationalModel? target)
    {
        var result = new List<MigrationOperation>();
        foreach (var operation in base.GetDifferences(source, target))
        {
            switch (operation)
            {
                case CreateTableOperation create:
                    Adjust(create, target!.FindTable(create.Name, create.Schema)!);
                    break;
                case AddColumnOperation add:
                    Adjust(add, target, add.Table, add.Schema);
                    break;
                case AlterColumnOperation alter:
                    Adjust(alter, target, alter.Table, alter.Schema);
                    Adjust(alter.OldColumn, source, alter.Table, alter.Schema, alter.Name);
                    break;
                case AddForeignKeyOperation key when !IsReal(target, key.Table, key.Schema, key.Name):
                case DropForeignKeyOperation drop when !IsReal(source, drop.Table, drop.Schema, drop.Name):
                    continue;
            }
            result.Add(operation);
        }
        return result;
    }

    private static void Adjust(CreateTableOperation create, ITable table)
    {
        foreach (var column in create.Columns)
            Adjust(column, table.FindColumn(column.Name));

        create.ForeignKeys.RemoveAll(k => !IsReal(table, k.Name));

        var entity = table.EntityTypeMappings.First().TypeBase;
        if (entity.FindAnnotation(SchemaMapping.NoPrimaryKey) is not null)
            create.PrimaryKey = null;
        if (entity.FindAnnotation(SchemaMapping.UniqueName)?.Value is string name)
            create.UniqueConstraints.Add(new AddUniqueConstraintOperation
            {
                Name = name,
                Table = create.Name,
                Schema = create.Schema,
                Columns = ((string)entity.FindAnnotation(SchemaMapping.UniqueColumns)!.Value!).Split(',')
            });
    }

    private static void Adjust(
        ColumnOperation operation, IRelationalModel? model, string table, string? schema, string? name = null) =>
        Adjust(operation, model?.FindTable(table, schema)?.FindColumn(name ?? operation.Name));

    private static void Adjust(ColumnOperation operation, IColumn? column)
    {
        var property = column?.PropertyMappings.FirstOrDefault()?.Property;
        if (property?.FindAnnotation(SchemaMapping.Nullable) is not null)
            operation.IsNullable = true;
        if (property?.FindAnnotation(SchemaMapping.RowGuid) is not null)
            operation.ColumnType += " ROWGUIDCOL";
    }

    private static bool IsReal(IRelationalModel? model, string table, string? schema, string name) =>
        model?.FindTable(table, schema) is { } found && IsReal(found, name);

    private static bool IsReal(ITable table, string name) =>
        table.ForeignKeyConstraints.FirstOrDefault(k => k.Name == name)?.MappedForeignKeys
            .Any(k => k.FindAnnotation(SchemaMapping.RealForeignKey) is not null) == true;
}
#pragma warning restore EF1001
