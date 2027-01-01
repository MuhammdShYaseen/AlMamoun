using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>تعديل أسعار المواد بالجملة، وسجل أسعارها.</summary>
[ApiController, Screen(PermissionSubject.MaterialPriceHistory)]
[Route("api/material-prices")]
public sealed class MaterialPricesController(IMaterialPriceService service) : ControllerBase
{
    /// <summary>تعديل سعر في كل المواد المختارة، أو معاينة النتيجة دون حفظ. تعيد المواد التي تغيّر سعرها.</summary>
    [HttpPost("update"), Screen]
    public Task<IReadOnlyList<MaterialPriceChange>> Update(MaterialPriceUpdateRequest request, CancellationToken ct) =>
        service.UpdateAsync(request, ct);

    /// <summary>سجل أسعار مادة، الأحدث أولاً.</summary>
    [HttpGet("history")]
    public Task<IReadOnlyList<MaterialPriceHistoryRow>> GetHistory(Guid materialId, CancellationToken ct) =>
        service.GetHistoryAsync(materialId, ct);

    /// <summary>تسجيل أسعار كل المواد كما هي الآن بتاريخ معيّن. إذا لم يُرسل التاريخ فهو اليوم.</summary>
    [HttpPost("history")]
    public Task<int> RecordHistory(DateTime? date = null, CancellationToken ct = default) =>
        service.RecordHistoryAsync(date, ct);

    /// <summary>حذف سجل تاريخ كامل.</summary>
    [HttpDelete("history")]
    public Task DeleteHistory(DateTime date, CancellationToken ct) =>
        service.DeleteHistoryAsync(date, ct);
}
