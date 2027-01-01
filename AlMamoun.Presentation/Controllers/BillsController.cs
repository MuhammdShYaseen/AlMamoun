using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Contracts.DTOs.Security;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>الفواتير.</summary>
[ApiController, Screen]
[Route("api/bills")]
public sealed class BillsController(IBillService service) : ControllerBase
{
    /// <summary>قائمة الفواتير، الأحدث أولاً.</summary>
    /// <param name="number">رقم الفاتورة.</param>
    /// <param name="notes">جزء من البيان.</param>
    /// <param name="conditionId">شرط فواتير محفوظ، يكفي أن يطابقه قلم واحد.</param>
    /// <param name="isRelated">المرتبطة بفواتير أخرى فقط، أو غير المرتبطة فقط.</param>
    [HttpGet]
    public Task<PagedResult<BillSummary>> GetList(Guid? billTypeId = null, Guid? customerId = null, DateTime? from = null,
        DateTime? to = null, bool? isPosted = null, Guid? branchId = null, int? number = null, string? notes = null, Guid? conditionId = null,
        bool? isRelated = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        service.GetListAsync(billTypeId, customerId, from, to, isPosted, branchId, number, notes, conditionId, isRelated, page, pageSize, ct);

    /// <summary>فاتورة كاملة مع أقلامها.</summary>
    [HttpGet("{id:guid}")]
    public Task<BillResponse> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة فاتورة. تُرحّل ويُولّد قيدها حسب خيارات النمط.</summary>
    [HttpPost]
    public Task<SaveResult> Create(BillRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>استبدال محتوى الفاتورة، مع بقاء رقمها ونمطها.</summary>
    [HttpPut("{id:guid}")]
    public Task<SaveResult> Update(Guid id, BillRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذف الفاتورة مع أثرها في المستودع وقيدها.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);

    /// <summary>ترحيل إلى المستودع.</summary>
    [HttpPost("{id:guid}/post")]
    public Task<SaveResult> Post(Guid id, CancellationToken ct) =>
        service.PostAsync(id, ct);

    /// <summary>فك الترحيل من المستودع.</summary>
    [HttpPost("{id:guid}/unpost")]
    public Task<SaveResult> Unpost(Guid id, CancellationToken ct) =>
        service.UnpostAsync(id, ct);

    /// <summary>توليد قيد الفاتورة، أو إعادة توليده.</summary>
    [HttpPost("{id:guid}/entry")]
    public Task<SaveResult> GenerateEntry(Guid id, CancellationToken ct) =>
        service.GenerateEntryAsync(id, ct);

    /// <summary>حذف قيد الفاتورة مع بقائها.</summary>
    [HttpDelete("{id:guid}/entry")]
    public Task DeleteEntry(Guid id, CancellationToken ct) =>
        service.DeleteEntryAsync(id, ct);

    /// <summary>تعديل البيان وملاحظات الأقلام دون فك الترحيل. القيد لا يتغير.</summary>
    [HttpPut("{id:guid}/notes")]
    public Task UpdateNotes(Guid id, BillNotesRequest request, CancellationToken ct) =>
        service.UpdateNotesAsync(id, request, ct);

    /// <summary>الفواتير المرتبطة بهذه الفاتورة، من أي جهة كان الربط.</summary>
    [HttpGet("{id:guid}/related")]
    public Task<IReadOnlyList<BillSummary>> GetRelated(Guid id, CancellationToken ct) =>
        service.GetRelatedAsync(id, ct);

    /// <summary>ربط فاتورتين.</summary>
    [HttpPost("{id:guid}/related/{relatedId:guid}")]
    public Task Relate(Guid id, Guid relatedId, CancellationToken ct) =>
        service.RelateAsync(id, relatedId, ct);

    /// <summary>إلغاء الربط، من أي جهة كان.</summary>
    [HttpDelete("{id:guid}/related/{relatedId:guid}")]
    public Task Unrelate(Guid id, Guid relatedId, CancellationToken ct) =>
        service.UnrelateAsync(id, relatedId, ct);

    /// <summary>تغيير سرية فواتير نمط في مدة، ومعها قيودها إذا طُلب. تعيد عدد ما تغيّر.</summary>
    [HttpPut("security")]
    public Task<int> SetSecurity(DocumentSecurityRequest request, CancellationToken ct) => service.SetSecurityAsync(request, ct);
}
