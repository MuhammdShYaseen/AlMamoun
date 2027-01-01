using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>تقريب أرصدة الزبائن والحسابات، وتصفير الصغير منها.</summary>
[ApiController, Screen(PermissionSubject.Closing)]
[Route("api/account-rounding")]
public sealed class AccountRoundingController(IAccountRoundingService service) : ControllerBase
{
    /// <summary>الأرصدة التي تتغير، دون تسجيل.</summary>
    [HttpGet]
    public Task<IReadOnlyList<AccountRoundingRow>> Preview([FromQuery] AccountRoundingFilter filter, CancellationToken ct) => service.PreviewAsync(filter, ct);

    /// <summary>يسجّل قيد الفروق.</summary>
    [HttpPost("entries")]
    public Task<SaveResult> CreateEntry(RoundingEntryRequest request, CancellationToken ct) => service.CreateEntryAsync(request, ct);
}
