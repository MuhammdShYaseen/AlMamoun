using AlMamoun.Application.Common;
using AlMamoun.Application.DatabaseBackup;
using AlMamoun.Application.Files;
using AlMamoun.Application.Pictures;
using AlMamoun.Application.Security;
using AlMamoun.Application.Years;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Domain.Interfaces.Repositories;
using AlMamoun.Infrastructure.CustomFields;
using AlMamoun.Infrastructure.DatabaseBackup;
using AlMamoun.Infrastructure.DataAccess.ContextDb;
using AlMamoun.Infrastructure.DataChecks;
using AlMamoun.Infrastructure.Files;
using AlMamoun.Infrastructure.Logins;
using AlMamoun.Infrastructure.Pictures;
using AlMamoun.Infrastructure.Repositories;
using AlMamoun.Infrastructure.Years;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AlMamoun.Infrastructure;

public static class ServiceCollectionExtensions
{
    /// <summary>يسجل الاتصال بالقاعدة والمستودعات والنسخ الاحتياطي والصور.</summary>
    /// <param name="connectionString">
    /// قاعدة المأمون: أنشأها الـ migration، أو استُعيدت من نسخة احتياطية عبر IBackupService.
    /// </param>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, string connectionString, BackupOptions backup, PictureOptions pictures)
    {
        services.AddDbContext<AlMamounContext>(options => options.UseSqlServer(connectionString, sql => sql
            .UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)
            // القاعدة المستعادة من البرنامج الأصلي تبقى على مستوى توافقها القديم، فلا يستخدم EF أوامر أحدث منه
            .UseCompatibilityLevel(100)));
        services.AddDbContext<LoginContext>(options => options.UseSqlServer(connectionString, sql => sql.UseCompatibilityLevel(100)));
        services.AddScoped<ILoginStore>(provider => provider.GetRequiredService<LoginContext>());
        services.AddSingleton<IPasswordHash, PasswordHash>();
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IUsageChecker, UsageChecker>();
        services.AddScoped<IBranchLinks, BranchLinks>();
        services.AddScoped<ICustomFieldStore, CustomFieldStore>();
        services.AddSingleton(provider => ActivatorUtilities.CreateInstance<SqlServerBackupService>(
            provider, connectionString, backup));
        services.AddSingleton<IBackupService>(provider => provider.GetRequiredService<SqlServerBackupService>());
        services.AddSingleton<IDatabaseMaintenance>(provider => provider.GetRequiredService<SqlServerBackupService>());
        services.AddSingleton(provider => ActivatorUtilities.CreateInstance<BackupScheduleService>(
            provider, provider.GetRequiredService<SqlServerBackupService>().Folder));
        services.AddSingleton<IBackupScheduleService>(provider => provider.GetRequiredService<BackupScheduleService>());
        services.AddSingleton<IBackupScheduler>(provider => provider.GetRequiredService<BackupScheduleService>());
        services.AddScoped<IDataCheckService, DataCheckService>();
        services.AddSingleton<IYearFiles, YearFiles>();
        services.AddScoped<IFileDatabases, FileDatabases>();
        services.AddSingleton<IPictureStorage>(new PictureStorage(pictures));
        return services;
    }
}
