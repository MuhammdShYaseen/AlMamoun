using AlMamoun.Contracts.DTOs.Files;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>مجموعات الملفات ودمجها.</summary>
[ApiController, Screen(PermissionSubject.LinkedFiles)]
[Route("api/file-groups")]
public sealed class FileGroupsController(IFileGroupService service) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<FileGroupResponse>> GetAll(CancellationToken ct) => service.GetAllAsync(ct);

    [HttpGet("{id:guid}")]
    public Task<FileGroupResponse> Get(Guid id, CancellationToken ct) => service.GetAsync(id, ct);

    [HttpPost]
    public Task<Guid> Create(FileGroupRequest request, CancellationToken ct) => service.CreateAsync(request, ct);

    [HttpPut("{id:guid}")]
    public Task Update(Guid id, FileGroupRequest request, CancellationToken ct) => service.UpdateAsync(id, request, ct);

    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) => service.DeleteAsync(id, ct);

    /// <summary>
    /// يدمج الملف الحالي وملفات المجموعة في قاعدة جديدة للقراءة فقط. بعدها أرسل اسمها في الترويسة X-Database مع أي تقرير، فيشمل كل السنوات.
    /// </summary>
    [HttpPost("{id:guid}/merge")]
    public Task<MergeFilesResult> Merge(Guid id, MergeFilesRequest request, CancellationToken ct) => service.MergeAsync(id, request, ct);
}
