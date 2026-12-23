using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace AlMamoun.Infrastructure.DataAccess.ContextDb;

/// <summary>
/// تستخدمها أوامر EF فقط (Add-Migration و Update-Database).
/// تنشئ قاعدة جديدة باسم AlMamoun ولا تلمس MamDb004. عدّل اسم السيرفر إذا لزم.
/// </summary>
public class AlMamounContextFactory : IDesignTimeDbContextFactory<AlMamounContext>
{
    private const string ConnectionString =
        "Server=.;Database=AlMamoun;Trusted_Connection=True;TrustServerCertificate=True";

    public AlMamounContext CreateDbContext(string[] args) =>
        new(new DbContextOptionsBuilder<AlMamounContext>()
            .UseSqlServer(ConnectionString, sql => sql.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery))
            .Options);
}
