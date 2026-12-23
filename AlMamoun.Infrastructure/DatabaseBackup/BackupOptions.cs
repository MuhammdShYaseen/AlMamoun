namespace AlMamoun.Infrastructure.DatabaseBackup;

/// <summary>إعدادات النسخ الاحتياطي، من القسم Backup في appsettings.json.</summary>
public sealed class BackupOptions
{
    /// <summary>
    /// مجلد النسخ. يقرؤه SQL Server ويكتب فيه بحسابه هو، فيجب أن يكون على جهاز السيرفر وأن يملك الصلاحية عليه.
    /// إذا تُرك فارغاً فهو داخل "المستندات العامة"، وهو مسموح لخدمة SQL Server عادة.
    /// </summary>
    public string Folder { get; set; } = string.Empty;
}
