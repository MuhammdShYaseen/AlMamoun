namespace AlMamoun.Application.Files;

/// <summary>يفتح الطلب الحالي على ملف آخر. ليس في Contracts: الـ client يطلبه بترويسة.</summary>
public interface ILinkedFileReader
{
    /// <summary>يحوّل قراءة هذا الطلب إلى ملف مرتبط، أو إلى قاعدة دمج أُنشئت من هذا الملف. غيرهما يُرفض.</summary>
    Task OpenAsync(string databaseName, CancellationToken ct = default);
}
