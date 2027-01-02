using System.Linq.Expressions;
using AlMamoun.Domain.Accounting.Accounts;

namespace AlMamoun.Application.Common;

/// <summary>أدوات قراءة مشتركة بين الخدمات.</summary>
internal static class RepositoryExtensions
{
    private const int MaxPageSize = 500;
    /// <summary>قائمة طويلة من المعرّفات في استعلام واحد أبطأ من عدة استعلامات.</summary>
    private const int Chunk = 1000;
    private const int MaxChunks = 5;

    /// <summary>يعيد السجل، أو يرمي خطأ "غير موجود" باسم نوعه.</summary>
    public static async Task<TEntity> GetRequiredAsync<TEntity>(
        this IRepository<TEntity> repository, Guid id, CancellationToken ct) where TEntity : AggregateRoot =>
        await repository.GetByIdAsync(id, ct) ?? throw NotFound<TEntity>();

    public static DomainException NotFound<TEntity>() where TEntity : AggregateRoot =>
        new("NotFound", Messages.RecordNotFound,
            Messages.ResourceManager.GetString($"Entity_{typeof(TEntity).Name}", Messages.Culture) ?? typeof(TEntity).Name);

    /// <summary>يحمّل السجلات المطلوبة دفعة واحدة. السجل غير الموجود يرمي خطأ.</summary>
    public static async Task<Dictionary<Guid, TEntity>> LoadRequiredAsync<TEntity>(
        this IRepository<TEntity> repository, IEnumerable<Guid> ids, CancellationToken ct) where TEntity : AggregateRoot
    {
        var wanted = ids.Distinct().ToList();
        var found = await repository.Query().Where(e => wanted.Contains(e.Id)).ToDictionaryAsync(e => e.Id, ct);
        return found.Count == wanted.Count ? found : throw NotFound<TEntity>();
    }

    /// <summary>الصفوف التي معرّفها من القائمة. القائمة الطويلة جداً تُقرأ لها الصفوف كلها مرة واحدة وتُصفّى هنا، لأن مئات الاستعلامات أبطأ من ذلك بكثير.</summary>
    /// <param name="key">عمود المعرّف، ويجب أن يكون مما يقرؤه الاستعلام.</param>
    public static async Task<List<T>> WithIdsAsync<T>(this IQueryable<T> query, IEnumerable<Guid> ids, Expression<Func<T, Guid>> key, CancellationToken ct)
    {
        var wanted = ids.ToHashSet();
        var result = new List<T>();
        if (wanted.Count <= Chunk * MaxChunks)
        {
            foreach (var part in wanted.Chunk(Chunk))
            {
                Expression<Func<Guid, bool>> isWanted = id => part.Contains(id);
                var body = new ReplaceParameter(isWanted.Parameters[0], key.Body).Visit(isWanted.Body);
                result.AddRange(await query.Where(Expression.Lambda<Func<T, bool>>(body, key.Parameters)).ToListAsync(ct));
            }
            return result;
        }
        var idOf = key.Compile();
        await foreach (var row in query.AsAsyncEnumerable().WithCancellation(ct))
            if (wanted.Contains(idOf(row)))
                result.Add(row);
        return result;
    }

    private sealed class ReplaceParameter(ParameterExpression parameter, Expression value) : ExpressionVisitor
    {
        protected override Expression VisitParameter(ParameterExpression node) => node == parameter ? value : base.VisitParameter(node);
    }

    /// <summary>مراجع اختيارية: ما لم يُرسل وما أُرسل فارغاً يُتجاوز، وغيره يجب أن يكون موجوداً.</summary>
    public static async Task EnsureExistAsync<TEntity>(this IRepository<TEntity> repository, CancellationToken ct, params IEnumerable<Guid?> ids) where TEntity : AggregateRoot
    {
        var wanted = ids.OfType<Guid>().Where(id => id != Guid.Empty).Distinct().ToList();
        if (wanted.Count > 0 && await repository.Query().IgnoreAutoIncludes().CountAsync(e => wanted.Contains(e.Id), ct) < wanted.Count)
            throw NotFound<TEntity>();
    }

    /// <summary>يفحص الحسابات الافتراضية لنمط أو محفظة. ما لم يُرسل منها وما أُرسل فارغاً يُتجاوز.</summary>
    public static async Task EnsureUsableAsDefaultAsync(this IRepository<Account> accounts, CancellationToken ct, params Guid?[] accountIds)
    {
        var wanted = accountIds.OfType<Guid>().Where(id => id != Guid.Empty).ToList();
        if (wanted.Count == 0)
            return;
        foreach (var account in (await accounts.LoadRequiredAsync(wanted, ct)).Values)
            account.EnsureUsableAsDefault();
    }

    /// <summary>الرقم التالي: أكبر رقم مستخدم + 1.</summary>
    public static async Task<int> NextNumberAsync<TEntity>(
        this IQueryable<TEntity> query, Expression<Func<TEntity, int>> number, CancellationToken ct) where TEntity : AggregateRoot =>
        await query.IgnoreAutoIncludes().OrderByDescending(number).Select(number).FirstOrDefaultAsync(ct) + 1;

    /// <summary>الرقم الذي طلبه المستخدم إذا لم يكن مستعملاً، أو الرقم التالي إذا لم يطلب رقماً.</summary>
    public static async Task<int> NumberOrNextAsync<TEntity>(
        this IQueryable<TEntity> query, int? wanted, Expression<Func<TEntity, int>> number, CancellationToken ct) where TEntity : AggregateRoot
    {
        if (wanted is not > 0)
            return await query.NextNumberAsync(number, ct);
        if (await query.IgnoreAutoIncludes().Select(number).AnyAsync(n => n == wanted, ct))
            throw new DomainException("NumberUsed", Messages.NumberAlreadyUsed, wanted);
        return wanted.Value;
    }

    /// <summary>رمز البطاقة لا يتكرر.</summary>
    public static async Task EnsureCodeIsFreeAsync<TCard>(
        this IRepository<TCard> repository, string? code, Guid cardId, CancellationToken ct) where TCard : CardEntity
    {
        if (code is not null && await repository.Query().AnyAsync(c => c.Code == code && c.Id != cardId, ct))
            throw new DomainException("CodeUsed", Messages.CodeAlreadyUsed, code);
    }

    public static async Task EnsureNotUsedAsync<TCard>(
        this IUsageChecker usage, TCard card, CancellationToken ct) where TCard : CardEntity
    {
        if (await usage.IsUsedAsync<TCard>(card.Id, ct))
            throw new DomainException("InUse", Messages.CardInUse, card);
    }

    /// <summary>يعيد دالة تعطي أب كل بطاقة، لفحص الشجرة عند النقل.</summary>
    public static async Task<Func<Guid, Guid?>> LoadParentsAsync<TCard>(
        this IRepository<TCard> repository, Expression<Func<TCard, CardParent>> parent, CancellationToken ct) where TCard : CardEntity
    {
        var parents = await repository.Query().Select(parent).ToDictionaryAsync(p => p.Id, p => p.ParentId, ct);
        return id => parents.TryGetValue(id, out var parentId) ? parentId : null;
    }

    public static async Task<PagedResult<T>> ToPagedAsync<T>(
        this IQueryable<T> query, int page, int pageSize, CancellationToken ct)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);
        var total = await query.CountAsync(ct);
        // OFFSET غير متاح في قاعدة مستوى توافقها قديم، فتُقرأ الصفحات السابقة أيضاً ثم تُترك
        var items = await query.Take(page * pageSize).ToListAsync(ct);
        return new PagedResult<T>([.. items.Skip((page - 1) * pageSize)], total, page, pageSize);
    }
}

internal sealed record CardParent(Guid Id, Guid ParentId);
