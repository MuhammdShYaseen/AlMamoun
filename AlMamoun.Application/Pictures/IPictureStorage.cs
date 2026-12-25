namespace AlMamoun.Application.Pictures;

/// <summary>ملفات الصور على القرص.</summary>
public interface IPictureStorage
{
    /// <summary>يحفظ الملف في مجلد الصور باسم لا يتكرر، ويعيد مساره الكامل. يرمي خطأ إذا لم يكن من أنواع الصور المقبولة.</summary>
    Task<string> SaveAsync(string fileName, Stream content, CancellationToken ct);

    /// <summary>يفتح ملف الصورة للقراءة، أو يرمي خطأ إذا لم يكن موجوداً.</summary>
    Stream Open(string path);

    /// <summary>يحذف الملف إذا كان في مجلد الصور. ما عداه من ملفات المستخدم لا يُحذف.</summary>
    void Delete(string path);
}
