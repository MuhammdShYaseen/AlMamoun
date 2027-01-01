using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>التبادل الديناميكي للمعطيات: قيمة واحدة لخلية Excel. الواجهة على جهاز المستخدم هي التي تصل Excel بها.</summary>
[ApiController, Screen(PermissionSubject.DataExchange)]
[Route("api/data-exchange")]
public sealed class DataExchangeController(IDataExchangeService service) : ControllerBase
{
    /// <summary>كل الدوال وفئاتها وحقولها.</summary>
    [HttpGet("functions")]
    public Task<IReadOnlyList<DataFunctionInfo>> GetFunctions(CancellationToken ct) => service.GetFunctionsAsync(ct);

    /// <summary>مثال: values/AcnBal?account=1211 مع from وto.</summary>
    [HttpGet("values/{function}")]
    public Task<DataValue> GetValue(DataFunction function, [FromQuery] DataValueRequest request, CancellationToken ct) => service.GetValueAsync(function, request, ct);
}
