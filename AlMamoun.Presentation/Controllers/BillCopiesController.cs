using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>توليد فواتير من فواتير: النسخ إلى نمط آخر، والتجميع في فاتورة واحدة، والمرتجع من المبيع.</summary>
[ApiController, Screen]
[Route("api/bill-copies")]
public sealed class BillCopiesController(IBillCopyService service) : ControllerBase
{
    /// <summary>الفواتير التي يشملها الاختيار، وما نُسخ أو جُمع منها من قبل. لا يغيّر شيئاً.</summary>
    [HttpPost("find")]
    public Task<IReadOnlyList<SelectedBill>> Find(BillSelection selection, CancellationToken ct) =>
        service.FindAsync(selection, ct);

    /// <summary>نسخة من كل فاتورة بنمط آخر، بتاريخها وأقلامها وأرقامها التسلسلية وحقولها الإضافية.</summary>
    [HttpPost]
    public Task<BillCopyResult> Copy(BillCopyRequest request, CancellationToken ct) =>
        service.CopyAsync(request, ct);

    /// <summary>تجميع الفواتير: واحدة لكل زبون وحساب وعملة ومستودع وفرع ومركز كلفة وطريقة دفع وحالة ترحيل.</summary>
    [HttpPost("collect")]
    public Task<BillCopyResult> Collect(BillCollectRequest request, CancellationToken ct) =>
        service.CollectAsync(request, ct);

    /// <summary>فاتورة من فاتورة واحدة كلها أو من بعض أقلامها. دون نمط: المرتجع المرتبط بنمط البيع.</summary>
    [HttpPost("from/{billId:guid}")]
    public Task<SaveResult> Generate(Guid billId, GenerateBillRequest request, CancellationToken ct) =>
        service.GenerateAsync(billId, request, ct);
}
