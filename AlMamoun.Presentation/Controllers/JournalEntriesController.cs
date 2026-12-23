using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.JournalEntries;
using AlMamoun.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>قيود اليومية.</summary>
[ApiController]
[Route("api/journal-entries")]
public sealed class JournalEntriesController(IJournalEntryService service) : ControllerBase
{
    /// <summary>قائمة القيود، الأحدث أولاً.</summary>
    [HttpGet]
    public Task<PagedResult<JournalEntrySummary>> GetList(DateTime? from = null, DateTime? to = null, bool? isPosted = null,
        int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        service.GetListAsync(from, to, isPosted, page, pageSize, ct);

    /// <summary>قيد كامل مع أسطره.</summary>
    [HttpGet("{id:guid}")]
    public Task<JournalEntryResponse> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>القيود المولّدة من فاتورة أو سند أو شيك.</summary>
    [HttpGet("by-document/{documentId:guid}")]
    public Task<IReadOnlyList<JournalEntryResponse>> GetByDocument(Guid documentId, CancellationToken ct) =>
        service.GetByDocumentAsync(documentId, ct);

    /// <summary>إضافة قيد يدوي.</summary>
    [HttpPost]
    public Task<SaveResult> Create(JournalEntryRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>استبدال قيد يدوي بقيد جديد يحمل رقمه. يعيد معرّف القيد الجديد.</summary>
    [HttpPut("{id:guid}")]
    public Task<SaveResult> Replace(Guid id, JournalEntryRequest request, CancellationToken ct) =>
        service.ReplaceAsync(id, request, ct);

    /// <summary>ترحيل القيد إلى الحسابات.</summary>
    [HttpPost("{id:guid}/post")]
    public Task<SaveResult> Post(Guid id, CancellationToken ct) =>
        service.PostAsync(id, ct);

    /// <summary>فك ترحيل القيد.</summary>
    [HttpPost("{id:guid}/unpost")]
    public Task Unpost(Guid id, CancellationToken ct) =>
        service.UnpostAsync(id, ct);

    /// <summary>حذف قيد يدوي.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
