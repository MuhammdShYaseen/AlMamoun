using AlMamoun.Domain.Accounting.Payments;

namespace AlMamoun.Domain.Accounting.JournalEntries;

/// <summary>
/// ناتج توليد القيد من مستند. تُحفظ أجزاؤه معاً، ثم يُرحَّل القيد عبر JournalEntryPosting إذا كان النمط يرحّل آلياً.
/// </summary>
/// <param name="Entry">القيد، وهو غير مرحّل.</param>
/// <param name="Source">الربط بين القيد والمستند.</param>
/// <param name="Settlements">ربط الدفعة الأولى بدين الفاتورة، إن وجدت.</param>
public sealed record GeneratedEntry(JournalEntry Entry, JournalEntrySource Source, IReadOnlyList<DebtSettlement> Settlements);
