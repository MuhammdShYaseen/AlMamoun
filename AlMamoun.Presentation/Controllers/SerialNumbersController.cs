using AlMamoun.Contracts.DTOs.Stores;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>الأرقام التسلسلية. إدخالها وإخراجها من الفواتير نفسها.</summary>
[ApiController, Screen(PermissionSubject.SerialNumbers)]
[Route("api/serial-numbers")]
public sealed class SerialNumbersController(ISerialNumberService service) : ControllerBase
{
    /// <summary>الأرقام الموجودة في المستودعات، وآخر فاتورة أدخلت كلاً منها.</summary>
    [HttpGet]
    public Task<IReadOnlyList<SerialNumberRow>> GetInStock([FromQuery] SerialNumberFilter filter, CancellationToken ct) =>
        service.GetInStockAsync(filter, ct);

    /// <summary>حركة الأرقام في الفواتير، لرقم واحد أو لكل الأرقام.</summary>
    [HttpGet("movements")]
    public Task<IReadOnlyList<SerialMovementRow>> GetMovements([FromQuery] SerialNumberFilter filter, bool includeUnposted = false, CancellationToken ct = default) =>
        service.GetMovementsAsync(filter, includeUnposted, ct);

    /// <summary>لكل رقم في فاتورة: الفاتورة التي أدخلته إذا كان خارجاً، أو التي أخرجته إذا كان داخلاً.</summary>
    [HttpGet("counterparts/{billId:guid}")]
    public Task<IReadOnlyList<SerialCounterpart>> GetCounterparts(Guid billId, CancellationToken ct) =>
        service.GetCounterpartsAsync(billId, ct);

    /// <summary>فحص أرقام قبل إدخالها في فاتورة: هل هي معروفة؟ وأين هي؟</summary>
    [HttpPost("status/{materialId:guid}"), Screen]
    public Task<IReadOnlyList<SerialNumberStatus>> GetStatus(Guid materialId, IReadOnlyList<string> values, CancellationToken ct) =>
        service.GetStatusAsync(materialId, values, ct);

    /// <summary>أقلام الفواتير التي ينقصها أو يزيد فيها أرقام، في المواد الإلزامية.</summary>
    [HttpGet("missing")]
    public Task<IReadOnlyList<MissingSerialsRow>> GetMissing([FromQuery] SerialNumberFilter filter, bool includeUnposted = false, CancellationToken ct = default) =>
        service.GetMissingAsync(filter, includeUnposted, ct);

    /// <summary>الحركات التي أخرجت رقماً من مستودع لم يكن فيه.</summary>
    [HttpGet("negative")]
    public Task<IReadOnlyList<SerialMovementRow>> GetNegative([FromQuery] SerialNumberFilter filter, CancellationToken ct) =>
        service.GetNegativeAsync(filter, ct);

    /// <summary>ربح كل رقم خرج: سعر خروجه ناقص سعر دخوله.</summary>
    [HttpGet("profits")]
    public Task<IReadOnlyList<SerialProfitRow>> GetProfits([FromQuery] SerialNumberFilter filter, CancellationToken ct) =>
        service.GetProfitsAsync(filter, ct);

    /// <summary>تصحيح رقم في كل فواتيره وفي بطاقة أصله الثابت.</summary>
    [HttpPut("{id:guid}")]
    public Task Rename(Guid id, RenameSerialRequest request, CancellationToken ct) =>
        service.RenameAsync(id, request, ct);

    /// <summary>مقارنة كميات الأرقام وحركاتها بالفواتير، دون تغيير.</summary>
    [HttpGet("check")]
    public Task<SerialCheckResult> Check(CancellationToken ct) =>
        service.CheckAsync(ct);

    /// <summary>تصحيح ما يظهر في الفحص. يعيد ما صُحّح.</summary>
    [HttpPost("repair"), Screen(PermissionSubject.SerialNumbers, PermissionOperation.Modify)]
    public Task<SerialCheckResult> Repair(CancellationToken ct) =>
        service.RepairAsync(ct);
}
