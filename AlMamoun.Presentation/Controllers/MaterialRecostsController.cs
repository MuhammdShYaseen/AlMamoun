using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Costing;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>بطاقات إعادة تكليف المواد: تغيّر السعر الوسطي دون الكمية.</summary>
[ApiController, Screen]
[Route("api/material-recosts")]
public sealed class MaterialRecostsController(IMaterialRecostService service) : ControllerBase
{
    /// <summary>قائمة البطاقات.</summary>
    [HttpGet]
    public Task<PagedResult<MaterialRecostSummary>> GetList(DateTime? from = null, DateTime? to = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        service.GetListAsync(from, to, page, pageSize, ct);

    /// <summary>بطاقة واحدة مع موادها وكلفتها القديمة والجديدة.</summary>
    [HttpGet("{id:guid}")]
    public Task<MaterialRecostDetails> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>تكليف الكمية الموجودة كلها بكلفة جديدة. للتعديل: احذف البطاقة وأضف غيرها.</summary>
    [HttpPost]
    public Task<SaveResult> Create(MaterialRecostRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>حذف البطاقة مع فاتورتيها، وإعادة حساب السعر الوسطي لموادها من الفواتير.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
