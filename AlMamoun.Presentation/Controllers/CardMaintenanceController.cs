using AlMamoun.Contracts.DTOs.Maintenance;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>ترميز البطاقات وحذف غير المستعمل منها. خذ نسخة احتياطية قبلها.</summary>
[ApiController, Screen(PermissionSubject.Maintenance)]
[Route("api/card-maintenance")]
public sealed class CardMaintenanceController(ICardMaintenanceService service) : ControllerBase
{
    /// <summary>رموز الحسابات الجديدة تحت حساب، دون حفظها.</summary>
    [HttpGet("account-codes")]
    public Task<IReadOnlyList<CodeChange>> PreviewAccountCodes([FromQuery] AccountCodesRequest request, CancellationToken ct) => service.PreviewAccountCodesAsync(request, ct);

    /// <summary>إعادة ترميز الحسابات تحت حساب.</summary>
    [HttpPost("account-codes"), Screen(PermissionSubject.Maintenance, PermissionOperation.Modify)]
    public Task<IReadOnlyList<CodeChange>> ChangeAccountCodes(AccountCodesRequest request, CancellationToken ct) => service.ChangeAccountCodesAsync(request, ct);

    /// <summary>رموز المواد الجديدة في مجموعة، دون حفظها.</summary>
    [HttpGet("material-codes")]
    public Task<IReadOnlyList<CodeChange>> PreviewMaterialCodes([FromQuery] MaterialCodesRequest request, CancellationToken ct) => service.PreviewMaterialCodesAsync(request, ct);

    /// <summary>إعادة ترميز مواد مجموعة.</summary>
    [HttpPost("material-codes"), Screen(PermissionSubject.Maintenance, PermissionOperation.Modify)]
    public Task<IReadOnlyList<CodeChange>> ChangeMaterialCodes(MaterialCodesRequest request, CancellationToken ct) => service.ChangeMaterialCodesAsync(request, ct);

    /// <summary>البطاقات غير المستعملة.</summary>
    [HttpGet("unused-cards")]
    public Task<IReadOnlyList<UnusedCard>> GetUnused([FromQuery] UnusedCardsFilter filter, CancellationToken ct) => service.GetUnusedAsync(filter, ct);

    /// <summary>حذف البطاقات غير المستعملة، كلها أو ما حُدد منها.</summary>
    [HttpPost("unused-cards/delete"), Screen(PermissionSubject.Maintenance, PermissionOperation.Modify)]
    public Task<DeleteUnusedCardsResult> DeleteUnused(DeleteUnusedCardsRequest request, CancellationToken ct) => service.DeleteUnusedAsync(request, ct);
}
