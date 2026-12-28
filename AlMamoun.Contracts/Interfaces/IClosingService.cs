using AlMamoun.Contracts.DTOs.Closing;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>إغلاق الفترات وقيود الإقفال. تاريخ الإيقاف نفسه في إعدادات الملف.</summary>
public interface IClosingService
{
    /// <summary>ما لم يُرحّل أو لم يولَّد قيده قبل تاريخ الإيقاف المقترح.</summary>
    Task<ClosingCheck> CheckAsync(DateTime stopDate, CancellationToken ct = default);

    /// <summary>أسطر قيد الإقفال، دون حفظ.</summary>
    Task<ClosingPreview> PreviewEntryAsync(ClosingEntryRequest request, CancellationToken ct = default);

    /// <summary>يسجّل قيد الإقفال. يعيد القيد، أو السند إذا طُلب نمط سند.</summary>
    Task<SaveResult> CreateEntryAsync(ClosingEntryRequest request, CancellationToken ct = default);
}
