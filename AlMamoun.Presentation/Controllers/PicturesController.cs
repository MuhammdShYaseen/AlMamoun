using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Settings;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Domain.Common;
using AlMamoun.Kernel.Enums;
using AlMamoun.Kernel.Resources;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Net.Http.Headers;

namespace AlMamoun.Presentation.Controllers;

/// <summary>صور المواد والبطاقات.</summary>
[ApiController, Screen(PermissionSubject.Pictures)]
[Route("api/pictures")]
public sealed class PicturesController(IPictureService service) : ControllerBase
{
    private static readonly FileExtensionContentTypeProvider ContentTypes = new();

    /// <summary>قائمة الصور. البحث في المسار واسم الملف.</summary>
    [HttpGet]
    public Task<PagedResult<PictureResponse>> GetList(string? search = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        service.GetListAsync(search, page, pageSize, ct);

    /// <summary>اسم ملف الصورة ومساره.</summary>
    [HttpGet("{id:guid}")]
    public Task<PictureResponse> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>ملف الصورة نفسه.</summary>
    [HttpGet("{id:guid}/content")]
    public async Task<IActionResult> GetContent(Guid id, CancellationToken ct)
    {
        var file = await service.GetContentAsync(id, ct);
        // نوع الملف من امتداده، ولا يُسمح للمتصفح أن يخمّن غيره
        Response.Headers.XContentTypeOptions = "nosniff";
        var name = new ContentDispositionHeaderValue("inline");
        name.SetHttpFileName(file.FileName);
        Response.Headers.ContentDisposition = name.ToString();
        return File(file.Content, ContentTypes.TryGetContentType(file.FileName, out var type) ? type : "application/octet-stream");
    }

    /// <summary>رفع صورة (jpg أو jpeg أو png أو bmp أو gif). ثم يُرسل معرّفها في بطاقة المادة أو الزبون.</summary>
    [HttpPost]
    public async Task<PictureResponse> Create(IFormFile file, CancellationToken ct)
    {
        await using var content = Open(file);
        return await service.CreateAsync(file.FileName, content, ct);
    }

    /// <summary>وضع ملف آخر مكان الصورة، فتتغير عند كل البطاقات التي تستعملها.</summary>
    [HttpPut("{id:guid}/content")]
    public async Task<PictureResponse> Replace(Guid id, IFormFile file, CancellationToken ct)
    {
        await using var content = Open(file);
        return await service.ReplaceAsync(id, file.FileName, content, ct);
    }

    /// <summary>حذف. يُرفض إذا كانت الصورة مستعملة.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);

    private static Stream Open(IFormFile file) =>
        file.Length > 0 ? file.OpenReadStream() : throw new DomainException("FileRequired", Messages.FileRequired);
}
