using AlMamoun.Application.Security;
using AlMamoun.Domain.Security;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.Logins;

/// <summary>
/// جدول كلمات المرور، على القاعدة نفسها. في context مستقل حتى لا يدخل في الـ migration ولا في فحص توافق النسخ الاحتياطية:
/// جداول AlMamounContext تطابق القاعدة الأصلية. والجدول ينشئه LoginTable.
/// </summary>
public sealed class LoginContext(DbContextOptions<LoginContext> options) : DbContext(options), ILoginStore
{
    protected override void OnModelCreating(ModelBuilder modelBuilder) => modelBuilder.Entity<UserLogin>(login =>
    {
        login.ToTable("UserLogins");
        login.HasKey(l => l.Id);
        login.Property(l => l.Id).HasColumnName("UserId").ValueGeneratedNever();
        login.Property(l => l.PasswordHash).HasMaxLength(500);
    });

    public IQueryable<UserLogin> Query() => Set<UserLogin>();
    public void Add(UserLogin login) => Set<UserLogin>().Add(login);
    void ILoginStore.Remove(UserLogin login) => Set<UserLogin>().Remove(login);
    public Task SaveAsync(CancellationToken ct) => SaveChangesAsync(ct);
}
