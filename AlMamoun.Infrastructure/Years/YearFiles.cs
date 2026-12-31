using AlMamoun.Application.Security;
using AlMamoun.Application.Years;
using AlMamoun.Contracts.DTOs.Files;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Infrastructure.DataAccess.ContextDb;
using AlMamoun.Infrastructure.DatabaseBackup;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AlMamoun.Infrastructure.Years;

/// <summary>ينشئ قاعدة السنة الجديدة بجانب الحالية.</summary>
public sealed class YearFiles(SqlServerBackupService databases, IServiceScopeFactory scopes) : IYearFiles
{
    public async Task<IReadOnlyList<string>> FindUnsupportedAsync(CancellationToken ct)
    {
        await using var connection = await databases.OpenAsync(databases.Database, ct);
        return await UnsupportedSectors.FindAsync(connection, databases.Database, ct);
    }

    public Task<YearDocuments> CreateAsync(string database, YearKeep keep, Func<YearOpening, Task<YearDocuments>> fill, CancellationToken ct) =>
        databases.CopyAsync(database, async (connectionString, connection) =>
        {
            await YearCleaner.CleanAsync(connection, keep, ct);
            YearDocuments documents;
            await using (var scope = scopes.CreateAsyncScope())
            {
                // قبل أول استعمال للـ context، فتعمل كل خدمات هذا النطاق على القاعدة الجديدة
                scope.ServiceProvider.GetRequiredService<AlMamounContext>().Database.SetConnectionString(connectionString);
                scope.ServiceProvider.GetRequiredService<UserAccess>().Trust();
                documents = await fill(scope.ServiceProvider.GetRequiredService<YearOpening>());
            }
            await YearCleaner.RegisterAsync(connection, documents, ct);
            await LinkPreviousAsync(connectionString, ct);
            return documents;
        }, ct);

    public async Task<YearUpdated> UpdateAsync(
        string database, YearKeep keep, Func<YearReplacement, YearTarget, Task<YearDocuments>> replace, CancellationToken ct)
    {
        await using (var target = await databases.OpenAsync(database, ct))
            await YearUpdater.EnsureCreatedFromAsync(target, databases.Database, database, ct);

        var (updated, backup) = await databases.ReplaceAsync(database, async (connectionString, connection) =>
        {
            var updater = new YearUpdater(connection, databases.Database);
            var cards = await updater.CopyCardsAsync(ct);
            var (map, cheques, changed) = await updater.CopyDocumentsAsync(keep.Cheques, ct);
            var (bills, entries, dues) = await updater.ReadOpeningsAsync(ct);
            var documents = await updater.WithoutStopDatesAsync(async () =>
            {
                await using var scope = scopes.CreateAsyncScope();
                scope.ServiceProvider.GetRequiredService<AlMamounContext>().Database.SetConnectionString(connectionString);
                scope.ServiceProvider.GetRequiredService<UserAccess>().Trust();
                return await replace(scope.ServiceProvider.GetRequiredService<YearReplacement>(), new YearTarget(bills, entries, dues, map, cheques));
            }, ct);
            await updater.ForgetOpeningsAsync(ct);
            await YearCleaner.RegisterAsync(connection, documents, ct);
            return new YearUpdated(documents, cards, changed, await updater.CountMissingOrdersAsync(keep.Orders, ct), cheques.Count, "");
        }, ct);
        return updated with { BackupFile = backup };
    }

    /// <summary>السنة الجديدة تعرف سابقتها، فتُفتح منها وتُدمج معها.</summary>
    private async Task LinkPreviousAsync(string connectionString, CancellationToken ct)
    {
        await using var scope = scopes.CreateAsyncScope();
        scope.ServiceProvider.GetRequiredService<AlMamounContext>().Database.SetConnectionString(connectionString);
        scope.ServiceProvider.GetRequiredService<UserAccess>().Trust();
        var links = scope.ServiceProvider.GetRequiredService<ILinkedFileService>();
        if (!(await links.GetListAsync(ct)).Any(f => f.DatabaseName.Equals(databases.Database, StringComparison.OrdinalIgnoreCase)))
            await links.LinkAsync(new LinkedFileRequest { DatabaseName = databases.Database }, ct);
    }
}
