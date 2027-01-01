using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Stores;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>الجرد: ما في المستودع، ومحاضر الجرد، وتسوية الفرق بفاتورتي إدخال وإخراج.</summary>
[ApiController, Screen(PermissionSubject.StockCounts)]
[Route("api/stock-counts")]
public sealed class StockCountsController(IStockCountService service) : ControllerBase
{
    /// <summary>قائمة الجرد: ما في المستودع حتى نهاية يوم، مفصّلاً حسب الصلاحية والرقم التسلسلي.</summary>
    [HttpGet("sheet")]
    public Task<IReadOnlyList<StockSheetRow>> GetSheet(Guid storeId, DateTime? date = null, Guid? materialId = null, Guid? groupId = null, Guid? conditionId = null, bool includeEmpty = false, CancellationToken ct = default) =>
        service.GetSheetAsync(storeId, date, materialId, groupId, conditionId, includeEmpty, ct);

    /// <summary>قائمة المحاضر.</summary>
    [HttpGet]
    public Task<PagedResult<StockCountSummary>> GetList(DateTime? from = null, DateTime? to = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        service.GetListAsync(from, to, page, pageSize, ct);

    /// <summary>محضر واحد مع أسطره والفرق في كل سطر.</summary>
    [HttpGet("{id:guid}")]
    public Task<StockCountDetails> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة محضر. لا تغيّر الكميات حتى تُنفّذ التسوية.</summary>
    [HttpPost]
    public Task<Guid> Create(StockCountRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل محضر لم يُسوَّ: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, StockCountRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذف محضر لم يُسوَّ.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);

    /// <summary>تسوية الفرق: فاتورة إدخال للزيادة وفاتورة إخراج للنقص، بتاريخ المحضر.</summary>
    [HttpPost("{id:guid}/adjustment")]
    public Task<StockAdjustmentResult> Adjust(Guid id, Guid storeId, CancellationToken ct) =>
        service.AdjustAsync(id, storeId, ct);

    /// <summary>إلغاء التسوية: حذف فاتورتيها مع أثرهما.</summary>
    [HttpDelete("{id:guid}/adjustment")]
    public Task CancelAdjustment(Guid id, CancellationToken ct) =>
        service.CancelAdjustmentAsync(id, ct);

    /// <summary>إعدادات فاتورتي التسوية: العام، والخاص بكل مستودع.</summary>
    [HttpGet("settings")]
    public Task<IReadOnlyList<StockAdjustmentSettingsResponse>> GetSettings(CancellationToken ct) =>
        service.GetSettingsAsync(ct);

    /// <summary>حفظ إعداد مستودع. المعرّف الصفري للإعداد العام.</summary>
    [HttpPut("settings/{storeId:guid}")]
    public Task SaveSettings(Guid storeId, StockAdjustmentSettingsRequest request, CancellationToken ct) =>
        service.SaveSettingsAsync(storeId, request, ct);

    /// <summary>حذف إعداد مستودع، فيعود إلى الإعداد العام أو إلى نمطي إدخال المستودع وإخراجه.</summary>
    [HttpDelete("settings/{storeId:guid}")]
    public Task DeleteSettings(Guid storeId, CancellationToken ct) =>
        service.DeleteSettingsAsync(storeId, ct);
}
