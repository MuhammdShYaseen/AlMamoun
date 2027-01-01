using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>فروق أسعار الصرف.</summary>
[ApiController, Screen(PermissionSubject.Closing)]
[Route("api/exchange-differences")]
public sealed class ExchangeDifferencesController(IExchangeDifferenceService service) : ControllerBase
{
    /// <summary>فرق كل حساب أجنبي بسعر اليوم المطلوب.</summary>
    [HttpGet]
    public Task<IReadOnlyList<ExchangeDifferenceRow>> Get([FromQuery] ExchangeDifferenceFilter filter, CancellationToken ct) => service.GetAsync(filter, ct);

    /// <summary>يسجّل الفروق نفسها بقيد.</summary>
    [HttpPost("entry")]
    public Task<SaveResult> CreateEntry(ExchangeDifferenceEntryRequest request, CancellationToken ct) => service.CreateEntryAsync(request, ct);
}
