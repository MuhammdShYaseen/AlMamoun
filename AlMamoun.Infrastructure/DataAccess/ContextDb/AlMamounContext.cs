using AlMamoun.Domain.Branches;
using AlMamoun.Domain.Common;
using AlMamoun.Domain.Security;
using AlMamoun.Domain.Settings;
using AlMamoun.Infrastructure.DataAccess.Schema;
using AlMamoun.Kernel.Enums;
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
        MergeLogs();
        await FillBranchesAsync(cancellationToken);
        await FillCardPermissionsAsync(cancellationToken);
        return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    /// <summary>العملية الواحدة قد تحفظ الفاتورة عدة مرات، ويُكتب لها سطر واحد في سجل العمليات.</summary>
    private void MergeLogs()
    {
        foreach (var group in ChangeTracker.Entries<UserLog>().Where(e => e.State != EntityState.Deleted && e.Entity.RecordId != Guid.Empty)
            .GroupBy(e => (e.Entity.Operation, e.Entity.RecordId)).Where(g => g.Count() > 1).ToList())
        {
            var rows = group.OrderBy(e => e.Entity.Order).ToList();
            var first = rows[0];
            foreach (var later in rows.Skip(1))
            {
                var remains = first.State == EntityState.Detached || first.Entity.Absorb(later.Entity);
                later.State = EntityState.Detached;
                if (!remains)
                    Remove(first.Entity);
            }
        }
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

    /// <summary>
    /// إذا كان حجب البطاقات بعينها مفعّلاً، فالبطاقة الجديدة يصل إليها من يصل إلى أبيها، أو المدراء وحدهم إذا كانت بلا أب.
    /// والبطاقة المحذوفة يُحذف سطرها. المصدر: الـ triggers التي يضيفها prcItemSecurityExtended_InstallTable.
    /// </summary>
    private async Task FillCardPermissionsAsync(CancellationToken ct)
    {
        var changed = ChangeTracker.Entries<IGuardedCard>().Where(e => e.State is EntityState.Added or EntityState.Deleted).ToList();
        if (changed.Count == 0 || !await Set<Option>().AnyAsync(o => o.Type == (int)OptionScope.File && o.Name == "EnableItemSecurity" && o.Value == "1", ct))
            return;
        var removed = changed.Where(e => e.State == EntityState.Deleted).Select(e => e.Entity.Id).ToList();
        RemoveRange(await Set<CardPermission>().Where(p => removed.Contains(p.ObjectId)).ToListAsync(ct));

        var added = changed.Where(e => e.State == EntityState.Added).Select(e => e.Entity).ToDictionary(c => c.Id);
        if (added.Count == 0)
            return;
        var ids = added.Keys.Concat(added.Values.Select(c => c.ParentCardId)).Distinct().ToList();
        var known = await Set<CardPermission>().Where(p => ids.Contains(p.ObjectId)).ToDictionaryAsync(p => p.ObjectId, ct);
        var admins = await Set<User>().Where(u => u.Admin && u.Type == User.UserType).Select(u => u.Number).ToListAsync(ct);
        foreach (var card in added.Values)
            Fill(card);

        // الأب قد يكون مضافاً في العملية نفسها
        CardPermission Fill(IGuardedCard card)
        {
            if (known.TryGetValue(card.Id, out var found))
                return found;
            var parent = known.GetValueOrDefault(card.ParentCardId) ?? (added.TryGetValue(card.ParentCardId, out var above) ? Fill(above) : null);
            var row = parent is null ? CardPermission.ForAdmins(card.Id, admins) : CardPermission.LikeParent(card.Id, parent);
            Add(row);
            return known[card.Id] = row;
        }
    }
}
