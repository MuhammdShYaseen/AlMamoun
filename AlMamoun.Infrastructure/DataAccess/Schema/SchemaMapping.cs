using System.Globalization;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace AlMamoun.Infrastructure.DataAccess.Schema;

/// <summary>أدوات كتابة المطابقة بين الكيانات وأعمدة القاعدة الأصلية.</summary>
public static class SchemaMapping
{
    internal const string Nullable = "Schema:Nullable";
    internal const string RowGuid = "Schema:RowGuid";
    internal const string NoPrimaryKey = "Schema:NoPrimaryKey";
    internal const string RealForeignKey = "Schema:RealForeignKey";
    internal const string UniqueName = "Schema:UniqueName";
    internal const string UniqueColumns = "Schema:UniqueColumns";

    private static readonly ValueConverter<decimal, double> FloatToDecimal = new(d => (double)d, f => ToDecimal(f));

    /// <summary>
    /// يربط خاصية بعمودها: الاسم، والنوع، والقيمة الافتراضية، وقبول NULL. ترتيب الأعمدة هو ترتيب الاستدعاء.
    /// الخاصية في الدومين لا تقبل null حتى لو كان العمود يقبله، فيُحفظ ذلك كملاحظة يقرؤها SchemaModelDiffer.
    /// </summary>
    public static PropertyBuilder<TProperty> Column<TEntity, TProperty>(
        this EntityTypeBuilder<TEntity> builder, Expression<Func<TEntity, TProperty>> property,
        string name, string type, string? defaultSql = null, bool nullable = true)
        where TEntity : class
    {
        var column = builder.Property(property);
        if (type == "float" && typeof(TProperty) == typeof(decimal))
            column.HasConversion(FloatToDecimal);
        else if (ProviderType(typeof(TProperty), type) is { } provider)
            column.HasConversion(provider);
        if (typeof(TProperty) == typeof(string))
            column.IsRequired(!nullable || column.Metadata.IsKey()); // نص داخل المفتاح: EF لا يقبله اختيارياً
        Describe(column, name, type, defaultSql, nullable, builder.Metadata.GetProperties().Count(p => p.GetColumnOrder() is not null));
        return column;
    }

    /// <summary>عمود معرّف السجل (ROWGUIDCOL).</summary>
    public static void IsRowGuid<TProperty>(this PropertyBuilder<TProperty> column) => column.HasAnnotation(RowGuid, true);

    /// <summary>
    /// يربط مجموعة تابعة بصاحبها، ويحمّلها معه دائماً حتى تكون حسابات الـ aggregate على بيانات كاملة.
    /// لا ينتج عنها مفتاح أجنبي في القاعدة، لأن القاعدة الأصلية لا تحتوي عليه.
    /// </summary>
    public static void Children<TEntity, TChild>(
        this EntityTypeBuilder<TEntity> builder,
        Expression<Func<TEntity, IEnumerable<TChild>?>> collection, Expression<Func<TChild, object?>> foreignKey)
        where TEntity : class where TChild : class
    {
        var relation = builder.HasMany(collection).WithOne().HasForeignKey(foreignKey);
        builder.Navigation(relation.Metadata.PrincipalToDependent!.Name).AutoInclude();
    }

    /// <summary>جدول أصلي بلا مفتاح أساسي. يحتاج EF إلى مفتاح ليتتبع السجل، لكنه لا يُنشأ في القاعدة.</summary>
    public static void WithoutPrimaryKey<TEntity>(this EntityTypeBuilder<TEntity> builder) where TEntity : class =>
        builder.HasAnnotation(NoPrimaryKey, true);

    /// <summary>قيد UNIQUE على مستوى الجدول.</summary>
    public static void HasUniqueConstraint<TEntity>(this EntityTypeBuilder<TEntity> builder, string name, params string[] columns)
        where TEntity : class =>
        builder.HasAnnotation(UniqueName, name).HasAnnotation(UniqueColumns, string.Join(',', columns));

    internal static void Describe(
        PropertyBuilder column, string name, string type, string? defaultSql, bool nullable, int order)
    {
        column.HasColumnName(name).HasColumnType(type).HasColumnOrder(order);
        if (defaultSql is not null)
            column.HasDefaultValueSql(defaultSql);
        // القيمة تأتي من الدومين دائماً. دون هذا يستبدل EF الصفر و false بالقيمة الافتراضية للعمود.
        column.ValueGeneratedNever();
        if (nullable)
            column.HasAnnotation(Nullable, true);
    }

    /// <summary>
    /// يقرّب إلى 15 رقماً، وهي دقة float المضمونة. التحويل المباشر (decimal) في .NET 11 ينقل خطأ التقريب أيضاً، فيصير 374605.61 مثلاً 374605.60999999998603.
    /// </summary>
    /// <remarks>يُستدعى ملايين المرات في تقرير واحد، فالعدد الصحيح وما له خانات عشرية قليلة لا يمران بالنص.</remarks>
    internal static decimal ToDecimal(double value)
    {
        if (Math.Abs(value) < 1e15 && (long)value is var whole && whole == value)
            return whole;
        if (Math.Abs(value) is var size and >= 1 and < 1e13)
        {
            // العدد بخمس عشرة خانة يساوي القيمة المخزّنة تماماً: هو ما كُتب فيها
            var places = 15 - DigitsOf((long)size);
            var scaled = Math.Round(size * DoublePowers[places]);
            if (scaled / DoublePowers[places] == size)
                return (value < 0 ? -(long)scaled : (long)scaled) / DecimalPowers[places];
        }
        return decimal.Parse(value.ToString("G15", CultureInfo.InvariantCulture), NumberStyles.Float, CultureInfo.InvariantCulture);
    }

    private static readonly double[] DoublePowers = [.. Enumerable.Range(0, 15).Select(i => Math.Pow(10, i))];
    private static readonly decimal[] DecimalPowers = [.. Enumerable.Range(0, 15).Select(i => (decimal)Math.Pow(10, i))];

    private static int DigitsOf(long value)
    {
        var digits = 0;
        for (; value > 0; value /= 10)
            digits++;
        return digits;
    }

    private static Type? ProviderType(Type property, string column) => column switch
    {
        "float" when property != typeof(double) => typeof(double),
        "int" when property == typeof(bool) || property.IsEnum => typeof(int),
        _ => null
    };
}
