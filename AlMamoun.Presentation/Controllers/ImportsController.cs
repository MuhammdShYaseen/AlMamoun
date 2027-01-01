using AlMamoun.Contracts.DTOs.Import;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>
/// الاستيراد من ملف نصي (Tab أو فاصلة أو غيرهما). يُرسل الملف ووصفه في نموذج واحد (multipart/form-data)، والأعمدة بترتيبها: columns=Name وcolumns=Phone...
/// مع preview=true يعيد ما سيحدث لكل سطر ولا يحفظ.
/// </summary>
[ApiController, Screen]
[Route("api/imports")]
public sealed class ImportsController(IImportService service) : ControllerBase
{
    /// <summary>الأعمدة المقبولة لكل نوع واللازم منها.</summary>
    [HttpGet("columns")]
    public Task<IReadOnlyList<ImportColumnInfo>> GetColumns(ImportKind kind, CancellationToken ct) => service.GetColumnsAsync(kind, ct);

    [HttpPost("customers"), Screen(PermissionSubject.ImportCustomers)]
    public async Task<ImportReport> ImportCustomers(IFormFile file, [FromForm] CustomerImportRequest request, CancellationToken ct)
    {
        await using var content = file.OpenReadStream();
        return await service.ImportCustomersAsync(content, request, ct);
    }

    [HttpPost("accounts"), Screen(PermissionSubject.ImportAccounts)]
    public async Task<ImportReport> ImportAccounts(IFormFile file, [FromForm] AccountImportRequest request, CancellationToken ct)
    {
        await using var content = file.OpenReadStream();
        return await service.ImportAccountsAsync(content, request, ct);
    }

    [HttpPost("materials"), Screen(PermissionSubject.ImportMaterials)]
    public async Task<ImportReport> ImportMaterials(IFormFile file, [FromForm] MaterialImportRequest request, CancellationToken ct)
    {
        await using var content = file.OpenReadStream();
        return await service.ImportMaterialsAsync(content, request, ct);
    }

    /// <summary>الفواتير تُرحّل وتُولَّد قيودها حسب خيارات النمط. خذ نسخة احتياطية قبلها.</summary>
    [HttpPost("bills"), Screen(PermissionSubject.ImportBills)]
    public async Task<ImportReport> ImportBills(IFormFile file, [FromForm] BillImportRequest request, CancellationToken ct)
    {
        await using var content = file.OpenReadStream();
        return await service.ImportBillsAsync(content, request, ct);
    }
}
