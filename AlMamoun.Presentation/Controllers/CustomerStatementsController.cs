using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>كشوف حسابات الزبائن.</summary>
[ApiController, Screen(PermissionSubject.CustomerReports)]
[Route("api/customer-statements")]
public sealed class CustomerStatementsController(ICustomerStatementService service) : ControllerBase
{
    /// <summary>كشف حساب زبون، أو كل زبائن حساب.</summary>
    [HttpGet]
    public Task<IReadOnlyList<CustomerStatement>> Get([FromQuery] CustomerStatementFilter filter, CancellationToken ct) => service.GetAsync(filter, ct);
}
