namespace AlMamoun.Domain.Settings;

/// <summary>صورة بطاقة. القاعدة تحفظ مسار الملف فقط، والملف نفسه على القرص. الجدول: bm000</summary>
public class Picture : AggregateRoot
{
    public string Path { get; private set; } = string.Empty;  // Name

    /// <summary>اسم الملف دون المجلد.</summary>
    public string FileName => Path[(Path.LastIndexOfAny(['\\', '/']) + 1)..];

    private Picture() { }

    public Picture(string path)
    {
        SetPath(path);
    }

    public void SetPath(string path) => Path = NotBlank(path, Path, 260);

    public override string ToString() => FileName;
}
