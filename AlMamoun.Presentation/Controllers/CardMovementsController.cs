using AlMamoun.Contracts.DTOs.Maintenance;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>نقل حركات بطاقة إلى أخرى. خذ نسخة احتياطية قبله.</summary>
[ApiController, Screen(PermissionSubject.Maintenance)]
[Route("api/card-movements")]
public sealed class CardMovementsController(ICardMovementService service) : ControllerBase
{
    /// <summary>نقل حركات حساب إلى حساب آخر.</summary>
    [HttpPost("accounts"), Screen(PermissionSubject.Maintenance, PermissionOperation.Modify)]
    public Task<CardMovementsResult> MoveAccount(CardMovementsRequest request, CancellationToken ct) => service.MoveAccountAsync(request, ct);

    /// <summary>نقل حركات مادة إلى مادة أخرى.</summary>
    [HttpPost("materials"), Screen(PermissionSubject.Maintenance, PermissionOperation.Modify)]
    public Task<CardMovementsResult> MoveMaterial(CardMovementsRequest request, CancellationToken ct) => service.MoveMaterialAsync(request, ct);

    /// <summary>نقل حركات مستودع إلى مستودع آخر.</summary>
    [HttpPost("stores"), Screen(PermissionSubject.Maintenance, PermissionOperation.Modify)]
    public Task<CardMovementsResult> MoveStore(CardMovementsRequest request, CancellationToken ct) => service.MoveStoreAsync(request, ct);
}
