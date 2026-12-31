using System.Data.Common;
using System.Globalization;
using System.Reflection;
using AlMamoun.Application.DatabaseBackup;
using AlMamoun.Contracts.DTOs.DatabaseBackup;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Domain.Common;
using AlMamoun.Kernel.Resources;
using AlMamoun.Infrastructure.DataAccess.ContextDb;
using AlMamoun.Infrastructure.Logins;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using static AlMamoun.Infrastructure.DatabaseBackup.DatabasePreparation;

namespace AlMamoun.Infrastructure.DatabaseBackup;

/// <summary>
/// النسخ الاحتياطي والاستعادة عبر أوامر SQL Server نفسها (BACKUP و RESTORE).
/// singleton، لأن عملية واحدة فقط تعمل في الوقت نفسه.
/// </summary>
public sealed class SqlServerBackupService : IBackupService, IDatabaseMaintenance
{
    private const int NotesLength = 255;
    private static readonly string[] Extensions = [".dat", ".bak"];

    private readonly IServiceScopeFactory _scopes;
    private readonly ILogger<SqlServerBackupService> _logger;
    private readonly string _connectionString;
    private readonly string _database;
    private readonly string _folder;
    private readonly SemaphoreSlim _oneAtATime = new(1, 1);
    private volatile bool _isRestoring;

    public SqlServerBackupService(
        string connectionString, BackupOptions options, IServiceScopeFactory scopes, ILogger<SqlServerBackupService> logger)
    {
        _scopes = scopes;
        _logger = logger;
        _connectionString = connectionString;
        _database = new SqlConnectionStringBuilder(connectionString).InitialCatalog;
        var root = options.Folder.Length > 0
            ? options.Folder
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments), "AlMamoun", "Backup");
        _folder = Path.Combine(root, _database);
    }

    public bool IsRestoring => _isRestoring;

    /// <summary>القاعدة التي يعمل عليها البرنامج.</summary>
    internal string Database => _database;

    /// <summary>مجلد نسخ هذه القاعدة.</summary>
    internal string Folder => _folder;

    // ── القائمة والملفات ─────────────────────────────────────────────────────

    public async Task<IReadOnlyList<BackupInfo>> GetListAsync(CancellationToken ct = default)
    {
        if (!Directory.Exists(_folder))
            return [];

        await using var master = await OpenAsync("master", ct);
        var list = new List<BackupInfo>();
        foreach (var path in Directory.EnumerateFiles(_folder).Where(HasBackupExtension))
        {
            try
            {
                list.Add(await ReadInfoAsync(master, path, ct));
            }
            catch (DbException exception)
            {
                // ملف تالف أو ليس نسخة: يظهر في القائمة حتى يُحذف، لكنه لا يُستعاد
                _logger.LogWarning(exception, "Unreadable backup file {File}", path);
                var file = new FileInfo(path);
                list.Add(new BackupInfo(file.Name, file.Length, file.LastWriteTime, "", "", "", "", CanRestore: false));
            }
        }
        return [.. list.OrderByDescending(b => b.Date)];
    }

    private string GetPath(string fileName)
    {
        // اسم ملف فقط، دون مسار، حتى لا يصل الطلب إلى ملف خارج المجلد
        var path = Path.Combine(_folder, Path.GetFileName(fileName));
        if (Path.GetFileName(fileName) != fileName || !HasBackupExtension(fileName) || !File.Exists(path))
            throw new DomainException("NotFound", Messages.BackupNotFound, fileName);
        return path;
    }

    public Task<Stream> DownloadAsync(string fileName, CancellationToken ct = default) =>
        Task.FromResult<Stream>(new FileStream(
            GetPath(fileName), FileMode.Open, FileAccess.Read, FileShare.Read, 81920, FileOptions.Asynchronous | FileOptions.SequentialScan));

    public Task DeleteAsync(string fileName, CancellationToken ct = default)
    {
        File.Delete(GetPath(fileName));
        return Task.CompletedTask;
    }

    public async Task<BackupInfo> ImportAsync(string fileName, Stream content, CancellationToken ct = default)
    {
        fileName = Path.GetFileName(fileName);
        if (!HasBackupExtension(fileName))
            throw new DomainException("BackupFile", Messages.BackupFileInvalid, fileName);

        Directory.CreateDirectory(_folder);
        var path = Path.Combine(_folder, fileName);
        if (File.Exists(path))
            throw new DomainException("BackupFile", Messages.BackupAlreadyExists, fileName);

        try
        {
            await using (var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true))
                await content.CopyToAsync(file, ct);
            await using var master = await OpenAsync("master", ct);
            return await ReadInfoAsync(master, path, ct);
        }
        catch (Exception exception)
        {
            File.Delete(path);
            if (exception is DbException)
                throw new DomainException("BackupFile", Messages.BackupFileInvalid, fileName);
            throw;
        }
    }

    // ── النسخ ────────────────────────────────────────────────────────────────

    public Task<BackupInfo> CreateAsync(BackupRequest request, CancellationToken ct = default) =>
        RunAsync(() => BackupAsync(request.Notes, ct), ct);

    private async Task<BackupInfo> BackupAsync(string? notes, CancellationToken ct)
    {
        Directory.CreateDirectory(_folder);
        await using var connection = await OpenAsync(_database, ct);
        var server = await ServerNameAsync(connection, ct);
        var version = AppVersion;
        var now = DateTime.Now;
        var fileName = FileNameOf(server, _database, now);
        var path = Path.Combine(_folder, fileName);

        // القفل نفسه الذي تأخذه عمليات الحفظ: لا يُكتب شيء بينما الـ triggers فعّالة
        await connection.LockAsync(ct);
        var prepared = await IsPreparedAsync(connection, $"{server}.{_database}", ct);
        try
        {
            if (prepared)
            {
                await SetTriggersAsync(connection, enabled: true, ct);
                await connection.ExecuteAsync(BranchViews.Synchronize, ct);
            }
            await connection.ExecuteAsync(
                $"BACKUP DATABASE {Quote(_database)} TO DISK = @path WITH INIT, CHECKSUM, NAME = @name, DESCRIPTION = @notes", ct,
                ("@path", path), ("@name", _database), ("@notes", Notes(notes, fileName, server, version, now)));
        }
        catch
        {
            File.Delete(path);
            throw;
        }
        finally
        {
            // حتى لو أُلغي الطلب
            if (prepared)
                await SetTriggersAsync(connection, enabled: false, CancellationToken.None);
            await connection.UnlockAsync();
        }

        await using var master = await OpenAsync("master", ct);
        return await ReadInfoAsync(master, path, ct);
    }

    private static Version AppVersion => Assembly.GetEntryAssembly()?.GetName().Version ?? new Version(1, 0, 0, 0);

    private static string FileNameOf(string server, string database, DateTime now) => string.Create(CultureInfo.InvariantCulture,
        $"{server.Replace('\\', '_')}_{database}_{now:yyyy_MM_dd_HH_mm_ss}_____{AppVersion.ToString().Replace('.', '_')}.dat");

    private string Notes(string? notes, string fileName, string server, Version version, DateTime date)
    {
        var text = string.IsNullOrWhiteSpace(notes)
            ? string.Create(CultureInfo.InvariantCulture, $"{fileName}\r\n{_database}\r\n{server}\r\n{version}\r\n{date:yyyy-MM-dd HH:mm}")
            : notes.Trim();
        return text.Length <= NotesLength ? text : text[..NotesLength];
    }

    // ── الاستعادة ────────────────────────────────────────────────────────────

    public Task<RestoreResult> RestoreAsync(string fileName, RestoreRequest request, CancellationToken ct = default)
    {
        if (!request.Confirm)
            throw new DomainException("ConfirmationRequired", Messages.RestoreNotConfirmed);

        var path = GetPath(fileName);
        return RunAsync(async () =>
        {
            _isRestoring = true;
            try
            {
                return await RestoreCoreAsync(path, request.BackupFirst, ct);
            }
            finally
            {
                _isRestoring = false;
            }
        }, ct);
    }

    /// <summary>
    /// يستعيد النسخة إلى قاعدة مؤقتة، ويفحصها ويجهزها، ثم يضعها مكان الحالية بتغيير الاسم.
    /// بهذا لا تتأثر القاعدة الحالية إذا كان الملف تالفاً أو غير متوافق أو امتلأ القرص.
    /// </summary>
    private async Task<RestoreResult> RestoreCoreAsync(string path, bool backupFirst, CancellationToken ct)
    {
        await using var master = await OpenAsync("master", ct);
        var info = await ReadInfoAsync(master, path, ct);
        if (!info.CanRestore)
            throw new DomainException("BackupVersion", Messages.BackupFromNewerServer,
                info.ServerVersion, await ProductVersionAsync(master, ct));

        var exists = await ExistsAsync(master, _database, ct);
        var previous = exists && backupFirst ? (await BackupAsync(null, ct)).FileName : null;

        var stamp = DateTime.Now.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
        var incoming = $"{_database}_restore_{stamp}";
        var filledNulls = 0;
        try
        {
            await RestoreFilesAsync(master, path, incoming, stamp, ct);
            await using var connection = await OpenAsync(incoming, ct);
            await using (var scope = _scopes.CreateAsyncScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<AlMamounContext>();
                var missing = await FindMissingColumnsAsync(connection, context, ct);
                if (missing.Count > 0)
                    throw new DomainException("BackupSchema", Messages.BackupNotCompatible, missing.Count, string.Join(", ", missing.Take(5)));

                // قبل تعبئة الفراغات، حتى لا تعمل الـ triggers على هذا التعديل
                await PrepareAsync(connection, $"{await ServerNameAsync(connection, ct)}.{_database}", ct);
                filledNulls = await FillNullsAsync(connection, context, ct);
                await LoginTable.CreateAsync(connection, ct);
            }
        }
        catch
        {
            await DropAsync(master, incoming);
            throw;
        }

        // من هنا لا يُلغى: إما أن يتم التبديل كاملاً أو يعود كل شيء كما كان
        SqlConnection.ClearAllPools();
        await SwapAsync(master, _database, incoming, exists ? $"{_database}_old_{stamp}" : null);
        SqlConnection.ClearAllPools();
        _logger.LogWarning("Database {Database} was restored from {File}", _database, path);
        return new RestoreResult(info.FileName, previous, filledNulls);
    }

    private static async Task RestoreFilesAsync(DbConnection master, string path, string target, string stamp, CancellationToken ct)
    {
        // بجانب ملفات قاعدة master، لأن السيرفر يملك الصلاحية على هذا المجلد دائماً
        var folder = await master.ScalarAsync<string>(
            "SELECT LEFT(physical_name, LEN(physical_name) - CHARINDEX('\\', REVERSE(physical_name))) FROM sys.master_files WHERE database_id = 1 AND file_id = 1", ct);
        var files = await master.RowsAsync("RESTORE FILELISTONLY FROM DISK = @path", ct, ("@path", path));

        var moves = files.Select((f, i) => (
            Logical: ((string)f["LogicalName"]!).Replace("'", "''"),
            Physical: $"{folder}\\{target}_{i}{((string)f["Type"]! == "L" ? ".ldf" : i == 0 ? ".mdf" : ".ndf")}".Replace("'", "''")));
        await master.ExecuteAsync(
            $"RESTORE DATABASE {Quote(target)} FROM DISK = @path WITH {string.Join(", ", moves.Select(m => $"MOVE N'{m.Logical}' TO N'{m.Physical}'"))}",
            ct, ("@path", path));
    }

    /// <summary>يضع قاعدة مكان أخرى بتغيير الاسم.</summary>
    /// <param name="holder">اتصال مفتوح على القاعدة القديمة ويحمل قفل الحفظ: يبقى وحده عليها، فلا يُحفظ شيء بين أخذ البيانات منها واستبدالها.</param>
    private async Task SwapAsync(DbConnection master, string target, string incoming, string? old, DbConnection? holder = null)
    {
        var none = CancellationToken.None;
        try
        {
            if (old is not null && holder is not null)
                await holder.ExecuteAsync($"""
                    ALTER DATABASE {Quote(target)} SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                    EXEC sp_releaseapplock @Resource = 'AlMamoun', @LockOwner = 'Session';
                    USE master;
                    ALTER DATABASE {Quote(target)} MODIFY NAME = {Quote(old)};
                    ALTER DATABASE {Quote(old)} SET MULTI_USER WITH ROLLBACK IMMEDIATE;
                    """, none);
            else if (old is not null)
                await RenameAsync(target, old);
            await RenameAsync(incoming, target);
        }
        catch
        {
            // نعيد القاعدة القديمة إلى اسمها، سواء فشل التغيير الأول أو الثاني
            if (old is not null && !await ExistsAsync(master, target, none))
                await RenameAsync(old, target);
            else if (holder is not null)
                await holder.ExecuteAsync($"ALTER DATABASE {Quote(target)} SET MULTI_USER WITH ROLLBACK IMMEDIATE;", none);
            await DropAsync(master, incoming);
            throw;
        }
        if (old is not null)
            await DropAsync(master, old);

        // SINGLE_USER يقطع أي اتصال مفتوح على القاعدة. الأمران في دفعة واحدة حتى لا يدخل اتصال آخر بينهما
        async Task RenameAsync(string from, string to)
        {
            try
            {
                await master.ExecuteAsync($"""
                    ALTER DATABASE {Quote(from)} SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                    ALTER DATABASE {Quote(from)} MODIFY NAME = {Quote(to)};
                    """, none);
            }
            catch
            {
                await master.ExecuteAsync($"ALTER DATABASE {Quote(from)} SET MULTI_USER WITH ROLLBACK IMMEDIATE;", none);
                throw;
            }
            await master.ExecuteAsync($"ALTER DATABASE {Quote(to)} SET MULTI_USER WITH ROLLBACK IMMEDIATE;", none);
        }
    }

    /// <summary>رقم خطأ SQL Server: القاعدة قيد الاستعمال.</summary>
    private const int DatabaseInUse = 3702;
    private const int DropAttempts = 6;

    private async Task DropAsync(DbConnection master, string database)
    {
        try
        {
            for (var attempt = 1; await ExistsAsync(master, database, CancellationToken.None); attempt++)
            {
                SqlConnection.ClearAllPools();
                try
                {
                    await master.ExecuteAsync($"DROP DATABASE {Quote(database)}", CancellationToken.None);
                }
                catch (SqlException exception) when (exception.Number == DatabaseInUse && attempt < DropAttempts)
                {
                    // اتصال أُغلق الآن قد يبقى على القاعدة لحظة. لا يُقطع اتصال أحد
                    await Task.Delay(TimeSpan.FromMilliseconds(500), CancellationToken.None);
                }
            }
        }
        catch (DbException exception)
        {
            // لا تمنع نجاح الاستعادة: يبقى اسم القاعدة الزائدة في السجل لتُحذف يدوياً
            _logger.LogError(exception, "Could not drop database {Database}", database);
        }
    }

    // ── نسخة باسم آخر ────────────────────────────────────────────────────────

    /// <summary>ينسخ القاعدة الحالية إلى قاعدة جديدة، ثم ينفّذ عليها fill. إذا فشل شيء تُحذف الجديدة. القاعدة الحالية تُقرأ فقط.</summary>
    /// <param name="fill">يأخذ نص الاتصال بالقاعدة الجديدة، واتصالاً مفتوحاً عليها.</param>
    /// <param name="canReplace">هل يجوز حذف قاعدة موجودة بهذا الاسم؟ يُسأل باتصال مفتوح عليها. إذا لم يُمرَّر فلا تُحذف أبداً.</param>
    internal Task<T> CopyAsync<T>(
        string target, Func<string, DbConnection, Task<T>> fill, CancellationToken ct, Func<DbConnection, Task<bool>>? canReplace = null) =>
        RunAsync(async () =>
        {
            await using var master = await OpenAsync("master", ct);
            if (canReplace is not null && await ExistsAsync(master, target, ct))
            {
                bool allowed;
                await using (var old = await OpenAsync(target, ct))
                    allowed = await canReplace(old);
                if (allowed)
                    await DropAsync(master, target);
            }
            if (await ExistsAsync(master, target, ct))
                throw new DomainException("DatabaseExists", Messages.DatabaseExists, target);
            Directory.CreateDirectory(_folder);
            var stamp = DateTime.Now.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
            var path = Path.Combine(_folder, $"copy_{target}_{stamp}.tmp");
            try
            {
                string server;
                bool prepared;
                await using (var source = await OpenAsync(_database, ct))
                {
                    server = await ServerNameAsync(source, ct);
                    prepared = await IsPreparedAsync(source, $"{server}.{_database}", ct);
                    // COPY_ONLY لا يؤثر في سلسلة النسخ الاحتياطي إذا كان السيرفر يأخذها بنفسه
                    await source.ExecuteAsync($"BACKUP DATABASE {Quote(_database)} TO DISK = @path WITH COPY_ONLY, INIT, CHECKSUM", ct, ("@path", path));
                }
                await RestoreFilesAsync(master, path, target, stamp, ct);
                await using var connection = await OpenAsync(target, ct);
                if (prepared)
                    await DatabasePreparation.RenameAsync(connection, $"{server}.{target}", ct);
                var result = await fill(ConnectionStringOf(target), connection);
                _logger.LogWarning("Database {Target} was created from {Database}", target, _database);
                return result;
            }
            catch
            {
                await DropAsync(master, target);
                throw;
            }
            finally
            {
                File.Delete(path);
            }
        }, ct);

    /// <summary>
    /// يغيّر قاعدة أخرى على السيرفر: ينفّذ change على نسخة منها، ثم يضع النسخة مكانها. إذا فشل شيء تبقى كما كانت.
    /// الحفظ فيها متوقف من أول النسخ حتى الاستبدال.
    /// </summary>
    /// <returns>نتيجة change، واسم النسخة الاحتياطية التي أُخذت قبله في مجلد نسخها.</returns>
    internal Task<(T Result, string BackupFile)> ReplaceAsync<T>(string target, Func<string, DbConnection, Task<T>> change, CancellationToken ct) =>
        RunAsync(async () =>
        {
            await using var master = await OpenAsync("master", ct);
            var server = await ServerNameAsync(master, ct);
            var now = DateTime.Now;
            var stamp = now.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
            var folder = Path.Combine(Path.GetDirectoryName(_folder)!, target);
            Directory.CreateDirectory(folder);
            var fileName = FileNameOf(server, target, now);
            var path = Path.Combine(folder, fileName);
            var work = $"{target}_update_{stamp}";

            await using var holder = await OpenAsync(target, ct);
            await holder.LockAsync(ct);
            try
            {
                await holder.ExecuteAsync($"BACKUP DATABASE {Quote(target)} TO DISK = @path WITH INIT, CHECKSUM, NAME = @name, DESCRIPTION = @notes", ct,
                    ("@path", path), ("@name", target), ("@notes", Notes(null, fileName, server, AppVersion, now)));
            }
            catch
            {
                File.Delete(path);
                throw;
            }

            T result;
            try
            {
                await RestoreFilesAsync(master, path, work, stamp, ct);
                await using var connection = await OpenAsync(work, ct);
                result = await change(ConnectionStringOf(work), connection);
            }
            catch
            {
                await DropAsync(master, work);
                throw;
            }
            // من هنا لا يُلغى
            SqlConnection.ClearAllPools();
            await SwapAsync(master, target, work, $"{target}_old_{stamp}", holder);
            SqlConnection.ClearAllPools();
            _logger.LogWarning("Database {Target} was updated from {Database}. Backup: {File}", target, _database, path);
            return (result, fileName);
        }, ct);

    // ── نقل البيانات إلى سيرفر أقدم ──────────────────────────────────────────

    public async Task<Stream> GetDataScriptAsync(CancellationToken ct = default)
    {
        // إلى ملف مؤقت يُحذف وحده عند إغلاقه: إذا حدث خطأ يصل كخطأ، لا كملف ناقص
        var file = new FileStream(Path.GetTempFileName(), FileMode.Create, FileAccess.ReadWrite, FileShare.None, 81920,
            FileOptions.Asynchronous | FileOptions.DeleteOnClose);
        try
        {
            await WriteDataScriptAsync(file, ct);
            file.Position = 0;
            return file;
        }
        catch
        {
            await file.DisposeAsync();
            throw;
        }
    }

    private Task WriteDataScriptAsync(Stream destination, CancellationToken ct) =>
        RunAsync(async () =>
        {
            await using var connection = await OpenAsync(_database, ct);
            if (!await IsPreparedAsync(connection, $"{await ServerNameAsync(connection, ct)}.{_database}", ct))
                throw new DomainException("DataScript", Messages.DataScriptNeedsOriginal);

            await connection.LockAsync(ct);
            try
            {
                await using var scope = _scopes.CreateAsyncScope();
                var context = scope.ServiceProvider.GetRequiredService<AlMamounContext>();
                await DataScript.WriteAsync(connection, context, destination, ct);
            }
            finally
            {
                await connection.UnlockAsync();
            }
            return true;
        }, ct);

    // ── أدوات ────────────────────────────────────────────────────────────────

    public async Task RecoverAsync(CancellationToken ct = default)
    {
        await using var master = await OpenAsync("master", ct);
        if (!await ExistsAsync(master, _database, ct))
            return;
        await using var connection = await OpenAsync(_database, ct);
        if (await IsPreparedAsync(connection, $"{await ServerNameAsync(connection, ct)}.{_database}", ct))
            await SetTriggersAsync(connection, enabled: false, ct);
        await LoginTable.CreateAsync(connection, ct);
    }

    private async Task<T> RunAsync<T>(Func<Task<T>> operation, CancellationToken ct)
    {
        if (!await _oneAtATime.WaitAsync(0, ct))
            throw new DomainException("Busy", Messages.SystemBusy);
        try
        {
            return await operation();
        }
        catch (DbException exception)
        {
            _logger.LogError(exception, "Backup operation failed");
            throw new DomainException("SqlServer", Messages.BackupServerError, exception.Message);
        }
        finally
        {
            _oneAtATime.Release();
        }
    }

    private async Task<BackupInfo> ReadInfoAsync(DbConnection master, string path, CancellationToken ct)
    {
        var header = (await master.RowsAsync("RESTORE HEADERONLY FROM DISK = @path", ct, ("@path", path)))[0];
        var version = new Version(Number("SoftwareVersionMajor"), Number("SoftwareVersionMinor"), Number("SoftwareVersionBuild"));
        var server = Version.Parse(await ProductVersionAsync(master, ct));
        var isFull = Number("BackupType") == 1 && header.GetValueOrDefault("IsDamaged") is not true;

        return new BackupInfo(Path.GetFileName(path), new FileInfo(path).Length, (DateTime)header["BackupFinishDate"]!,
            Text("DatabaseName"), Text("ServerName"), version.ToString(), Text("BackupDescription"),
            CanRestore: isFull && (version.Major, version.Minor).CompareTo((server.Major, server.Minor)) <= 0);

        int Number(string name) => Convert.ToInt32(header.GetValueOrDefault(name) ?? 0, CultureInfo.InvariantCulture);
        string Text(string name) => header.GetValueOrDefault(name) as string ?? "";
    }

    private static async Task<bool> ExistsAsync(DbConnection master, string database, CancellationToken ct) =>
        await master.ScalarAsync<int>("SELECT COUNT(*) FROM sys.databases WHERE name = @name", ct, ("@name", database)) > 0;

    private static async Task<string> ServerNameAsync(DbConnection connection, CancellationToken ct) =>
        await connection.ScalarAsync<string>("SELECT CAST(SERVERPROPERTY('ServerName') AS nvarchar(256))", ct) ?? "";

    private static async Task<string> ProductVersionAsync(DbConnection connection, CancellationToken ct) =>
        await connection.ScalarAsync<string>("SELECT CAST(SERVERPROPERTY('ProductVersion') AS nvarchar(128))", ct) ?? "0.0";

    internal string ConnectionStringOf(string database) => new SqlConnectionStringBuilder(_connectionString) { InitialCatalog = database }.ConnectionString;

    internal async Task<DbConnection> OpenAsync(string database, CancellationToken ct)
    {
        var connection = new SqlConnection(ConnectionStringOf(database));
        await connection.OpenAsync(ct);
        return connection;
    }

    private static bool HasBackupExtension(string path) =>
        Extensions.Contains(Path.GetExtension(path), StringComparer.OrdinalIgnoreCase);
}
