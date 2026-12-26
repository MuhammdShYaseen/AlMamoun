using AlMamoun.Contracts.DTOs.Bills;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>توليد فواتير من فواتير: نسخها إلى نمط آخر، وتجميع عدة فواتير في واحدة، وتوليد مرتجع من مبيع.</summary>
public interface IBillCopyService
{
    /// <summary>الفواتير التي يشملها الاختيار، وما نُسخ أو جُمع منها من قبل. للعرض قبل التنفيذ.</summary>
    Task<IReadOnlyList<SelectedBill>> FindAsync(BillSelection selection, CancellationToken ct = default);

    /// <summary>نسخة من كل فاتورة بنمط آخر، بتاريخها وأقلامها وأرقامها التسلسلية وحقولها الإضافية.</summary>
    Task<BillCopyResult> CopyAsync(BillCopyRequest request, CancellationToken ct = default);

    /// <summary>
    /// فاتورة واحدة لكل زبون وحساب وعملة ومستودع وفرع ومركز كلفة وطريقة دفع وحالة ترحيل. الأقلام المتطابقة تصير قلماً واحداً.
    /// </summary>
    Task<BillCopyResult> CollectAsync(BillCollectRequest request, CancellationToken ct = default);

    /// <summary>فاتورة من فاتورة واحدة كلها أو من بعض أقلامها.</summary>
    Task<SaveResult> GenerateAsync(Guid billId, GenerateBillRequest request, CancellationToken ct = default);
}
