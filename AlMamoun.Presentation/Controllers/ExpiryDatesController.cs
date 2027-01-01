using AlMamoun.Contracts.DTOs.Stores;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>تواريخ صلاحية المواد.</summary>
[ApiController, Screen(PermissionSubject.SerialNumbers)]
[Route("api/expiry-dates")]
public sealed class ExpiryDatesController(IExpiryDateService service) : ControllerBase
{
    /// <summary>التواريخ الموجودة في مستودع من الأقرب انتهاءً، وما يؤخذ من كل منها لإخراج كمية.</summary>
    [HttpGet("suggest"), Screen]
    public Task<IReadOnlyList<ExpirySuggestion>> Suggest(Guid materialId, Guid storeId, decimal? quantity = null, DateTime? date = null, bool includeExpired = false, CancellationToken ct = default) =>
        service.SuggestAsync(materialId, storeId, quantity, date, includeExpired, ct);

    /// <summary>الباقي من كل تاريخ أو من كل فاتورة إدخال، مع الأيام الباقية.</summary>
    [HttpGet]
    public Task<IReadOnlyList<ExpiryRow>> GetList([FromQuery] ExpiryFilter filter, CancellationToken ct) =>
        service.GetListAsync(filter, ct);

    /// <summary>المنتهي وما يقترب انتهاؤه. المدة من خيار المستخدم إذا لم تُرسل، وإلا فهي 15 يوماً.</summary>
    [HttpGet("alerts")]
    public Task<IReadOnlyList<ExpiryRow>> GetAlerts(int? days, CancellationToken ct) =>
        service.GetAlertsAsync(days, ct);

    /// <summary>الكميات التي تنتهي في كل يوم أو شهر أو سنة.</summary>
    [HttpGet("by-period")]
    public Task<IReadOnlyList<ExpiryPeriodRow>> GetByPeriod([FromQuery] ExpiryFilter filter, ExpiryPeriod period = ExpiryPeriod.Month, CancellationToken ct = default) =>
        service.GetByPeriodAsync(filter, period, ct);

    /// <summary>كتابة التاريخ في أقلام الإخراج التي بلا تاريخ، من الأقرب انتهاءً، مع تقسيم القلم إذا لزم.</summary>
    [HttpPost("assign-missing"), Screen(PermissionSubject.SerialNumbers, PermissionOperation.Modify)]
    public Task<AssignExpiryResult> AssignMissing(AssignExpiryRequest request, CancellationToken ct) =>
        service.AssignMissingAsync(request, ct);
}
