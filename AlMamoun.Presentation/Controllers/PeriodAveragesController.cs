using AlMamoun.Contracts.DTOs.Costing;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>الوسطي المرجح الثابت: سعر واحد للمادة في كل شهر.</summary>
[ApiController, Screen(PermissionSubject.CostPrices)]
[Route("api/period-averages")]
public sealed class PeriodAveragesController(IPeriodAverageService service) : ControllerBase
{
    /// <summary>الأسعار المحسوبة لكل مادة في كل فترة.</summary>
    [HttpGet]
    public Task<IReadOnlyList<PeriodAverageRow>> GetList(DateTime? from, DateTime? to, Guid? materialId, Guid? groupId, Guid? conditionId, CancellationToken ct) =>
        service.GetListAsync(from, to, materialId, groupId, conditionId, ct);

    /// <summary>الأسعار المخزّنة التي تخالف الفواتير.</summary>
    [HttpGet("check")]
    public Task<IReadOnlyList<PeriodAverageDifference>> Check([FromQuery] PeriodAverageRequest request, CancellationToken ct) =>
        service.CheckAsync(request, ct);

    /// <summary>حساب الأسعار لفترات متتالية، وحذف الفترات التي بعدها للمواد نفسها. يعيد عدد الأسعار.</summary>
    [HttpPost("calculate"), Screen(PermissionSubject.CostPrices, PermissionOperation.Modify)]
    public Task<int> Calculate(PeriodAverageRequest request, CancellationToken ct) =>
        service.CalculateAsync(request, ct);
}
