using AlMamoun.Contracts.DTOs.Currencies;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>العملات وأسعارها.</summary>
[ApiController, Screen(PermissionSubject.Currencies)]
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

    /// <summary>سجل أسعار العملة، الأحدث أولاً.</summary>
    [HttpGet("{id:guid}/rates")]
    public Task<IReadOnlyList<CurrencyRateResponse>> GetRates(Guid id, DateTime? from = null, DateTime? to = null, CancellationToken ct = default) =>
        service.GetRatesAsync(id, from, to, ct);

    /// <summary>السعر المعتمد في تاريخ معيّن، أو اليوم.</summary>
    [HttpGet("{id:guid}/rate")]
    public Task<decimal> GetRate(Guid id, DateTime? date = null, CancellationToken ct = default) =>
        service.GetRateAsync(id, date, ct);

    /// <summary>تسجيل سعر العملة من تاريخ معيّن فصاعداً. إذا كان للتاريخ سعر يلزم overwrite = true.</summary>
    [HttpPost("{id:guid}/rates")]
    public Task SetRate(Guid id, DateTime date, decimal rate, bool overwrite = false, CancellationToken ct = default) =>
        service.SetRateAsync(id, date, rate, overwrite, ct);

    /// <summary>حذف سعر من السجل.</summary>
    [HttpDelete("{id:guid}/rates/{rateId:guid}")]
    public Task DeleteRate(Guid id, Guid rateId, CancellationToken ct) =>
        service.DeleteRateAsync(id, rateId, ct);

    /// <summary>ملء سجل الأسعار من أسعار العملات المستعملة في القيود. يعيد عدد الأسعار المسجّلة.</summary>
    [HttpPost("rates/generate")]
    public Task<int> GenerateRates(GenerateRatesRequest request, CancellationToken ct) =>
        service.GenerateRatesAsync(request, ct);

    /// <summary>حذف. يُرفض إذا كان السجل مستخدماً.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
