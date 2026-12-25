using AlMamoun.Contracts.DTOs.Settings;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Pictures;

/// <summary>
/// صور المواد والبطاقات. المسار ينتج عن رفع الملف فقط ولا يُقبل من المستخدم، وإلا أمكن قراءة أي ملف على السيرفر.
/// </summary>
public sealed class PictureService(
    IRepository<Picture> pictures, IPictureStorage storage, IUsageChecker usage, IUnitOfWork unitOfWork) : IPictureService
{
    public async Task<PagedResult<PictureResponse>> GetListAsync(
        string? search = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
    {
        var found = await pictures.Query().AsNoTracking().Where(p => search == null || p.Path.Contains(search))
            .OrderBy(p => p.Path).ToPagedAsync(page, pageSize, ct);
        return new PagedResult<PictureResponse>([.. found.Items.Select(ToResponse)], found.TotalCount, found.Page, found.PageSize);
    }

    public async Task<PictureResponse> GetAsync(Guid id, CancellationToken ct = default) =>
        ToResponse(await pictures.GetRequiredAsync(id, ct));

    public async Task<PictureFile> GetContentAsync(Guid id, CancellationToken ct = default)
    {
        var picture = await pictures.GetRequiredAsync(id, ct);
        return new PictureFile(picture.FileName, storage.Open(picture.Path));
    }

    public Task<PictureResponse> CreateAsync(string fileName, Stream content, CancellationToken ct = default) =>
        SaveAsync(fileName, content, async path =>
        {
            var picture = new Picture(path);
            await pictures.AddAsync(picture, ct);
            return picture;
        }, ct);

    public async Task<PictureResponse> ReplaceAsync(Guid id, string fileName, Stream content, CancellationToken ct = default)
    {
        var oldPath = "";
        var saved = await SaveAsync(fileName, content, async path =>
        {
            var picture = await pictures.GetRequiredAsync(id, ct);
            oldPath = picture.Path;
            picture.SetPath(path);
            return picture;
        }, ct);
        storage.Delete(oldPath);
        return saved;
    }

    public async Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var path = await unitOfWork.ExecuteAsync(async () =>
        {
            var picture = await pictures.GetRequiredAsync(id, ct);
            if (await usage.IsUsedAsync<Picture>(id, ct))
                throw new DomainException("InUse", Messages.CardInUse, picture);
            pictures.Remove(picture);
            return picture.Path;
        }, ct);
        storage.Delete(path);
    }

    /// <summary>الملف يُحفظ قبل القاعدة، ويُحذف إذا فشل الحفظ فيها.</summary>
    private async Task<PictureResponse> SaveAsync(string fileName, Stream content, Func<string, Task<Picture>> save, CancellationToken ct)
    {
        var path = await storage.SaveAsync(fileName, content, ct);
        try
        {
            return ToResponse(await unitOfWork.ExecuteAsync(() => save(path), ct));
        }
        catch
        {
            storage.Delete(path);
            throw;
        }
    }

    private static PictureResponse ToResponse(Picture p) => new(p.Id, p.FileName, p.Path);
}
