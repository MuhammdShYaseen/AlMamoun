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
    public async Task<bool> IsUsedAsync<TEntity>(Guid id, CancellationToken ct = default, params Type[] ignored)
        where TEntity : AggregateRoot
    {
        var name = typeof(TEntity).Name;
        var word = name[name.LastIndexOf(name.Last(char.IsUpper))..];

        foreach (var entity in context.Model.GetEntityTypes().Where(e => typeof(Entity).IsAssignableFrom(e.ClrType) && !ignored.Contains(e.ClrType)))
        {
            var references = entity.GetProperties()
                .Where(p => p.ClrType == typeof(Guid) && p.Name != nameof(Entity.Id)
                    && (p.Name.Contains(word) || p.Name == nameof(DistributionRatioOverride.ItemId)))
                .ToList();
            if (references.Count == 0)
                continue;

            var search = (Task<bool>)AnyMethod.MakeGenericMethod(entity.ClrType).Invoke(this, [references, id, ct])!;
            if (await search)
                return true;
        }
        return false;
    }

    private static readonly MethodInfo AnyMethod =
        typeof(UsageChecker).GetMethod(nameof(AnyAsync), BindingFlags.Instance | BindingFlags.NonPublic)!;

    private Task<bool> AnyAsync<T>(List<IProperty> references, Guid id, CancellationToken ct) where T : class
    {
        var row = Expression.Parameter(typeof(T));
        var condition = references
            .Select(p => (Expression)Expression.Equal(Expression.Property(row, p.PropertyInfo!), Expression.Constant(id)))
            .Aggregate(Expression.OrElse);
        return context.Set<T>().AnyAsync(Expression.Lambda<Func<T, bool>>(condition, row), ct);
    }
}
