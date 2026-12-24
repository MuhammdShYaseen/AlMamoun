using AlMamoun.Domain.Branches;
using AlMamoun.Domain.Common;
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

    public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        await FillBranchesAsync(cancellationToken);
        return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    /// <summary>
    /// ما يُحفظ بلا فرع يأخذ الفرع الافتراضي، من أي خدمة أتى. المصدر: prcBranch_InstallMultiBranchTable
    /// و prcBranch_InstallSingleBranchTable، اللذان يضيفان هذه القاعدة إلى كل جدول.
    /// </summary>
    private async Task FillBranchesAsync(CancellationToken ct)
    {
        var saved = ChangeTracker.Entries<Entity>().Where(e => e.State is EntityState.Added or EntityState.Modified).Select(e => e.Entity).ToList();
        var cards = saved.OfType<IBranchCard>().Where(c => c.BranchMask == 0).ToList();
        var documents = saved.OfType<IBranchDocument>().Where(d => d.BranchId == Guid.Empty).ToList();
        if (cards.Count + documents.Count == 0 || Branch.DefaultOf(await Set<Branch>().AsNoTracking().ToListAsync(ct)) is not { } branch)
            return;
        cards.ForEach(c => c.SetBranches(branch.Mask));
        documents.ForEach(d => d.SetBranch(branch.Id));
    }
}
