using AlMamoun.Application.Pictures;
using AlMamoun.Domain.Common;
using AlMamoun.Kernel.Resources;

namespace AlMamoun.Infrastructure.Pictures;

public sealed class PictureStorage(PictureOptions options) : IPictureStorage
{
    private static readonly string[] Extensions = [".jpg", ".jpeg", ".png", ".bmp", ".gif"];

    /// <summary>طول اسم الملف دون الامتداد، حتى يتسع المسار الكامل في عموده (260).</summary>
    private const int MaxNameLength = 60;

    private readonly string _folder = Path.TrimEndingDirectorySeparator(Path.GetFullPath(options.Folder.Length > 0
        ? options.Folder
        : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments), "AlMamoun", "Pictures")));

    public async Task<string> SaveAsync(string fileName, Stream content, CancellationToken ct)
    {
        var extension = ExtensionOf(fileName);
        var name = Path.GetFileNameWithoutExtension(fileName);
        name = string.Concat(name.Split(Path.GetInvalidFileNameChars()));
        name = name[..Math.Min(name.Length, MaxNameLength)];
        var path = Path.Combine(_folder, $"{name}_{Guid.NewGuid():N}{extension}");

        Directory.CreateDirectory(_folder);
        try
        {
            await using var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write);
            await content.CopyToAsync(file, ct);
        }
        catch
        {
            File.Delete(path);
            throw;
        }
        return path;
    }

    public Stream Open(string path)
    {
        ExtensionOf(path);
        return File.Exists(path)
            ? new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete)
            : throw new DomainException("NotFound", Messages.PictureFileMissing, path);
    }

    public void Delete(string path)
    {
        if (path.Length > 0 && string.Equals(Path.GetDirectoryName(Path.GetFullPath(path)), _folder, StringComparison.OrdinalIgnoreCase))
            File.Delete(path);
    }

    private static string ExtensionOf(string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        return Extensions.Contains(extension)
            ? extension
            : throw new DomainException("PictureType", Messages.PictureTypeNotSupported, string.Join(" ", Extensions));
    }
}
