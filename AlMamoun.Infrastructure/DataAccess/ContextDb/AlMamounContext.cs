using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AlMamoun.Infrastructure.DataAccess.ContextDb;

public class AlMamounContext(DbContextOptions<AlMamounContext> options) : DbContext(options)
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) =>
        optionsBuilder.ReplaceService<IMigrationsModelDiffer, SchemaModelDiffer>();

    /// <summary>الفهارس معرّفة كلها صراحة، فلا نريد أن يضيف EF فهرساً على كل علاقة.</summary>
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder) =>
        configurationBuilder.Conventions.Remove(typeof(ForeignKeyIndexConvention));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Arabic_CI_AI");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AlMamounContext).Assembly);
        LegacyTables.Map(modelBuilder);
    }
}
