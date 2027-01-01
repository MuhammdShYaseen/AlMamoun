using AlMamoun.Domain.Common;
using AlMamoun.Domain.Interfaces.Repositories;
using AlMamoun.Kernel.Resources;
using AlMamoun.Infrastructure.DataAccess.ContextDb;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.Repositories;

public class UnitOfWork(AlMamounContext context) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => context.SaveChangesAsync(ct);

    public async Task SaveAndForgetAsync(CancellationToken ct = default)
    {
        await context.SaveChangesAsync(ct);
        context.ChangeTracker.Clear();
    }

    public async Task<TResult> ExecuteAsync<TResult>(Func<Task<TResult>> operation, CancellationToken ct = default)
    {
        context.ChangeTracker.Clear();
        try
        {
            await using var transaction = await context.Database.BeginTransactionAsync(ct);
            await LockAsync(ct);
            var result = await operation();
            await context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
            return result;
        }
        catch
        {
            // حتى لا تُحفظ تغييرات العملية الفاشلة مع العملية التالية
            context.ChangeTracker.Clear();
            throw;
        }
    }

    /// <summary>
    /// قفل واحد على مستوى القاعدة، يتحرر وحده عند نهاية الـ transaction. ينتظر 30 ثانية ثم يفشل.
    /// ويرفض الكتابة في قاعدة فيها triggers فعّالة: هي قاعدة البرنامج الأصلي نفسها، وستُرحّل كل حركة مرتين.
    /// </summary>
    private async Task LockAsync(CancellationToken ct)
    {
        var results = await context.Database.SqlQueryRaw<int>("""
            DECLARE @result int;
            EXEC @result = sp_getapplock @Resource = 'AlMamoun', @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 30000;
            IF @result >= 0 AND EXISTS (SELECT 1 FROM sys.triggers WHERE is_disabled = 0 AND is_ms_shipped = 0 AND parent_class = 1)
                SET @result = -100;
            SELECT @result AS [Value];
            """).ToListAsync(ct);
        if (results.Single() == -100)
            throw new DomainException("DatabaseNotPrepared", Messages.DatabaseNotPrepared);
        if (results.Single() < 0)
            throw new DomainException("Busy", Messages.SystemBusy);
    }
}
