using System.Linq.Expressions;
using System.Reflection;
using AlMamoun.Application.Common;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Common;
using AlMamoun.Infrastructure.DataAccess.ContextDb;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace AlMamoun.Infrastructure.Repositories;

/// <summary>
/// يبحث عن معرّف البطاقة في كل الأعمدة التي قد تشير إليها. المعرّفات GUID لا تتكرر،
/// فالبحث في عمود لا يخص البطاقة لا يعطي نتيجة خاطئة.
/// </summary>
public class UsageChecker(AlMamounContext context) : IUsageChecker
{
    private const int Chunk = 1000;

    public async Task<bool> IsUsedAsync<TEntity>(Guid id, CancellationToken ct = default, params Type[] ignored)
        where TEntity : AggregateRoot
    {
        foreach (var (type, references) in ReferencesTo(typeof(TEntity).Name, ignored))
            if (await (Task<bool>)AnyMethod.MakeGenericMethod(type).Invoke(this, [references, id, ct])!)
                return true;
        return false;
    }

    public async Task<HashSet<Guid>> FindUsedAsync<TEntity>(IReadOnlyCollection<Guid> ids, CancellationToken ct = default, params Type[] ignored)
        where TEntity : AggregateRoot
    {
        var used = new HashSet<Guid>();
        foreach (var (type, references) in ReferencesTo(typeof(TEntity).Name, ignored))
        foreach (var reference in references)
        foreach (var part in ids.Where(id => !used.Contains(id)).Chunk(Chunk).ToList())
            used.UnionWith(await (Task<List<Guid>>)FindMethod.MakeGenericMethod(type).Invoke(this, [reference, part.ToList(), ct])!);
        return used;
    }

    private IEnumerable<(Type Type, List<IProperty> References)> ReferencesTo(string name, Type[] ignored)
    {
        var word = name[name.LastIndexOf(name.Last(char.IsUpper))..];
        return context.Model.GetEntityTypes().Where(e => typeof(Entity).IsAssignableFrom(e.ClrType) && !ignored.Contains(e.ClrType))
            .Select(e => (e.ClrType, e.GetProperties().Where(p => p.ClrType == typeof(Guid) && p.Name != nameof(Entity.Id)
                && (p.Name.Contains(word) || p.Name == nameof(DistributionRatioOverride.ItemId))).ToList()))
            .Where(e => e.Item2.Count > 0);
    }

    private static readonly MethodInfo FindMethod =
        typeof(UsageChecker).GetMethod(nameof(FindAsync), BindingFlags.Instance | BindingFlags.NonPublic)!;

    private Task<List<Guid>> FindAsync<T>(IProperty reference, List<Guid> ids, CancellationToken ct) where T : class
    {
        var row = Expression.Parameter(typeof(T));
        var value = Expression.Lambda<Func<T, Guid>>(Expression.Property(row, reference.PropertyInfo!), row);
        return context.Set<T>().IgnoreAutoIncludes().Select(value).Where(id => ids.Contains(id)).Distinct().ToListAsync(ct);
    }

    private static readonly MethodInfo AnyMethod =
        typeof(UsageChecker).GetMethod(nameof(AnyAsync), BindingFlags.Instance | BindingFlags.NonPublic)!;

    private Task<bool> AnyAsync<T>(List<IProperty> references, Guid id, CancellationToken ct) where T : class
    {
        var row = Expression.Parameter(typeof(T));
        // متغير لا ثابت: الثابت يجعل EF يجهّز الاستعلام من جديد لكل بطاقة
        Expression<Func<Guid>> wanted = () => id;
        var condition = references
            .Select(p => (Expression)Expression.Equal(Expression.Property(row, p.PropertyInfo!), wanted.Body))
            .Aggregate(Expression.OrElse);
        return context.Set<T>().AnyAsync(Expression.Lambda<Func<T, bool>>(condition, row), ct);
    }
}
