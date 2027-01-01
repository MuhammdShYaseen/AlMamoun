using AlMamoun.Contracts.DTOs.Maintenance;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>فحص سلامة البيانات وتصحيحها.</summary>
[ApiController, Screen(PermissionSubject.Maintenance)]
[Route("api/data-checks")]
public sealed class DataChecksController(IDataCheckService service) : ControllerBase
{
    /// <summary>كل الفحوص، وما يمكن تصحيحه آلياً منها.</summary>
    [HttpGet]
    public Task<IReadOnlyList<DataCheckResponse>> GetList(CancellationToken ct) => service.GetListAsync(ct);

    /// <summary>ينفّذ الفحوص، كلها إذا لم تُرسل checks، ويعيد ما وجد مشكلة منها.</summary>
    [HttpGet("run")]
    public Task<IReadOnlyList<DataCheckResult>> Run([FromQuery] DataCheck[]? checks, int top = 100, CancellationToken ct = default) => service.RunAsync(checks, top, ct);

    /// <summary>يصحح مشاكل الفحوص المطلوبة. خذ نسخة احتياطية قبلها، فلا يمكن التراجع عنها.</summary>
    [HttpPost("fix"), Screen(PermissionSubject.Maintenance, PermissionOperation.Modify)]
    public Task<IReadOnlyList<DataFixResult>> Fix(DataFixRequest request, CancellationToken ct) => service.FixAsync(request, ct);
}
