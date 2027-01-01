using AlMamoun.Contracts.DTOs.Allotments;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>تخصيص مصروف مدفوع مقدماً، كإيجار سنة، على أشهره.</summary>
[ApiController, Screen(PermissionSubject.Allotments)]
[Route("api/allotments")]
public sealed class AllotmentsController(IAllotmentService service) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<AllotmentSummary>> GetAll(CancellationToken ct) =>
        service.GetAllAsync(ct);

    /// <summary>البطاقة وأسطرها وأشهرها وقيد كل شهر.</summary>
    [HttpGet("{id:guid}")]
    public Task<AllotmentDetails> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(AllotmentRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: ما لا يُرسل يبقى كما هو. السطر الذي وُلّدت قيوده لا يتغير قبل حذفها.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, AllotmentRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذف. يُرفض ما دامت للبطاقة قيود.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);

    /// <summary>توليد قيد شهر واحد (date)، أو قيود كل أشهر المدة المالية.</summary>
    [HttpPost("{id:guid}/entries")]
    public Task<IReadOnlyList<AllotmentMonthResult>> GenerateEntries(Guid id, AllotmentEntriesRequest request, CancellationToken ct) =>
        service.GenerateEntriesAsync(id, request, ct);

    /// <summary>حذف قيد شهر، أو كل قيود البطاقة. يعيد عدد المحذوف.</summary>
    [HttpDelete("{id:guid}/entries")]
    public Task<int> DeleteEntries(Guid id, [FromQuery] DateTime? month, CancellationToken ct) =>
        service.DeleteEntriesAsync(id, month, ct);
}
