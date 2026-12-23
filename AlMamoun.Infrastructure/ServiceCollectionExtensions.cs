using AlMamoun.Application.Common;
using AlMamoun.Domain.Interfaces.Repositories;
using AlMamoun.Infrastructure.DataAccess.ContextDb;
using AlMamoun.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AlMamoun.Infrastructure;

public static class ServiceCollectionExtensions
{
    /// <summary>يسجل الاتصال بالقاعدة والمستودعات.</summary>
    /// <param name="connectionString">
    /// قاعدة أنشأها migration المأمون. لا تستخدم قاعدة المأمون نفسها: الـ triggers فيها ترحّل أيضاً، فتتضاعف الأرصدة.
    /// </param>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AlMamounContext>(options => options.UseSqlServer(connectionString,
            sql => sql.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)));
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IUsageChecker, UsageChecker>();
        return services;
    }
}
