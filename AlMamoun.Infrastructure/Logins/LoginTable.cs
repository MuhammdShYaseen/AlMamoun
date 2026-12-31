using System.Data.Common;
using AlMamoun.Infrastructure.DatabaseBackup;

namespace AlMamoun.Infrastructure.Logins;

/// <summary>
/// ينشئ جدول كلمات المرور إذا لم يوجد، عند التشغيل وبعد كل استعادة، لأن نسخة البرنامج القديم تأتي بدونه.
/// بلا علاقة مع us000 في القاعدة، حتى لا يمنع البرنامج القديم من حذف مستخدم.
/// </summary>
internal static class LoginTable
{
    /// <summary>لا يعمل على قاعدة لم تُنشأ جداولها بعد، ولا على قاعدة triggers فيها فعّالة: هي قاعدة البرنامج القديم نفسها.</summary>
    public static Task CreateAsync(DbConnection connection, CancellationToken ct) => connection.ExecuteAsync("""
        IF OBJECT_ID(N'dbo.UserLogins') IS NULL AND OBJECT_ID(N'dbo.us000') IS NOT NULL
            AND NOT EXISTS (SELECT 1 FROM sys.triggers WHERE is_disabled = 0 AND is_ms_shipped = 0 AND parent_class = 1)
            CREATE TABLE dbo.UserLogins (
                UserId uniqueidentifier NOT NULL CONSTRAINT PK_UserLogins PRIMARY KEY,
                PasswordHash nvarchar(500) NOT NULL,
                SecurityStamp uniqueidentifier NOT NULL,
                IsActive bit NOT NULL,
                FailedAttempts int NOT NULL,
                LockedUntil datetime2 NULL,
                CreatedAt datetime2 NOT NULL,
                LastLoginAt datetime2 NULL);
        """, ct);
}
