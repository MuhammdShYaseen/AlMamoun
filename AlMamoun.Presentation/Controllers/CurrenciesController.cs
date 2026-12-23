using AlMamoun.Contracts.DTOs.Currencies;
using AlMamoun.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>العملات وأسعارها.</summary>
[ApiController]
[Route("api/currencies")]
public sealed class CurrenciesController(ICurrencyService service) : ControllerBase
{
    /// <summary>كل العملات.</summary>
    [HttpGet]
    public Task<IReadOnlyList<CurrencyResponse>> GetAll(CancellationToken ct) =>
        service.GetAllAsync(ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(CurrencyRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, CurrencyRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>تسجيل سعر العملة من تاريخ معيّن فصاعداً.</summary>
    [HttpPost("{id:guid}/rates")]
    public Task AddRate(Guid id, DateTime date, decimal rate, CancellationToken ct) =>
        service.AddRateAsync(id, date, rate, ct);

    /// <summary>حذف. يُرفض إذا كان السجل مستخدماً.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
