using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.JournalEntries;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>قيود اليومية.</summary>
[ApiController, Screen]
[Route("api/journal-entries")]
public sealed class JournalEntriesController(IJournalEntryService service) : ControllerBase
{
    /// <summary>قائمة القيود المطابقة للشروط، الأحدث أولاً.</summary>
    [HttpGet]
    public Task<PagedResult<JournalEntrySummary>> GetList([FromQuery] JournalEntryFilter filter,
        int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        service.GetListAsync(filter, page, pageSize, ct);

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

    /// <summary>تعديل بيان القيد أو أسطره دون فك ترحيله. يتعدل معه بيان سند القبض أو الدفع.</summary>
    [HttpPut("{id:guid}/notes")]
    public Task UpdateNotes(Guid id, EntryNotesRequest request, CancellationToken ct) =>
        service.UpdateNotesAsync(id, request, ct);

    /// <summary>استنتاج الحساب المقابل لأسطر القيد. يعيد عدد الأسطر التي تغيّرت.</summary>
    [HttpPost("{id:guid}/contra-accounts")]
    public Task<int> AssignContraAccounts(Guid id, bool overwrite = false, CancellationToken ct = default) =>
        service.AssignContraAccountsAsync(id, overwrite, ct);

    /// <summary>تعليم القيد بأنه طُبع.</summary>
    [HttpPost("{id:guid}/printed")]
    public Task MarkPrinted(Guid id, CancellationToken ct) =>
        service.MarkPrintedAsync(id, ct);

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
