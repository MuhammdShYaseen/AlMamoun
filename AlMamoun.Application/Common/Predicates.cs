using System.Linq.Expressions;

namespace AlMamoun.Application.Common;

/// <summary>تركيب شروط LINQ أثناء التشغيل بشكل يترجمه EF.</summary>
internal static class Predicates
{
    /// <summary>يطبّق الشرط على حقل: ‏m => m.Name مع ‏s => s == "x" تعطي ‏m => m.Name == "x".</summary>
    public static Expression<Func<T, TResult>> Then<T, TField, TResult>(
        this Expression<Func<T, TField>> field, Expression<Func<TField, TResult>> next) =>
        Expression.Lambda<Func<T, TResult>>(Replace(next, field.Body), field.Parameters);

    public static Expression<Func<T, bool>> And<T>(Expression<Func<T, bool>> left, Expression<Func<T, bool>> right) =>
        Expression.Lambda<Func<T, bool>>(Expression.AndAlso(left.Body, Replace(right, left.Parameters[0])), left.Parameters);

    public static Expression<Func<T, bool>> Or<T>(Expression<Func<T, bool>> left, Expression<Func<T, bool>> right) =>
        Expression.Lambda<Func<T, bool>>(Expression.OrElse(left.Body, Replace(right, left.Parameters[0])), left.Parameters);

    private static Expression Replace(LambdaExpression lambda, Expression value) =>
        new Replacer(lambda.Parameters[0], value).Visit(lambda.Body);

    private sealed class Replacer(ParameterExpression from, Expression to) : ExpressionVisitor
    {
        protected override Expression VisitParameter(ParameterExpression node) => node == from ? to : node;
    }
}
