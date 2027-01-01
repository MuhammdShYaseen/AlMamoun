using AlMamoun.Contracts.DTOs.Orders;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>الجدول الزمني للطلبيات، وما تأخر منها.</summary>
[ApiController, Screen]
[Route("api/orders")]
public sealed class OrderSchedulesController(IOrderScheduleService service) : ControllerBase
{
    /// <summary>مراحل الطلبية بترتيبها.</summary>
    [HttpGet("{orderId:guid}/schedule")]
    public Task<IReadOnlyList<OrderStageResponse>> Get(Guid orderId, CancellationToken ct) =>
        service.GetAsync(orderId, ct);

    /// <summary>استبدال الجدول. الطلبية بعده تمر بحالاته وحدها. القائمة الفارغة تلغيه.</summary>
    [HttpPut("{orderId:guid}/schedule")]
    public Task Set(Guid orderId, IReadOnlyList<OrderStageRequest> stages, CancellationToken ct) =>
        service.SetAsync(orderId, stages, ct);

    /// <summary>نتيجة آخر حساب للتأخير.</summary>
    [HttpGet("delays")]
    public Task<IReadOnlyList<OrderDelayRow>> GetDelays(CancellationToken ct) =>
        service.GetDelaysAsync(ct);

    /// <summary>حساب ما تأخر من الطلبيات المفتوحة وحفظه.</summary>
    [HttpPost("delays/calculate")]
    public Task<IReadOnlyList<OrderDelayRow>> CalculateDelays(OrderDelayRequest request, CancellationToken ct) =>
        service.CalculateDelaysAsync(request, ct);
}
