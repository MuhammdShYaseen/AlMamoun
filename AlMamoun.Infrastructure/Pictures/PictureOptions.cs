namespace AlMamoun.Infrastructure.Pictures;

/// <summary>إعدادات الصور، من القسم Pictures في appsettings.json.</summary>
public sealed class PictureOptions
{
    /// <summary>مجلد الصور. إذا تُرك فارغاً فهو داخل "المستندات العامة".</summary>
    public string Folder { get; set; } = string.Empty;
}
