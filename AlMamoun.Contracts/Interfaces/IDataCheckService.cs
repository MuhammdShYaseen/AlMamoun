using AlMamoun.Contracts.DTOs.Maintenance;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>فحص سلامة البيانات وتصحيحها. يلزم بعد استعادة ملف قديم، أو بعد عطل في السيرفر.</summary>
public interface IDataCheckService
{
    /// <summary>كل الفحوص.</summary>
    Task<IReadOnlyList<DataCheckResponse>> GetListAsync(CancellationToken ct = default);

    /// <summary>ينفّذ الفحوص المطلوبة، أو كلها، ويعيد ما وجد مشكلة منها. لا يغيّر شيئاً.</summary>
    /// <param name="top">أكبر عدد من السجلات لكل فحص.</param>
    Task<IReadOnlyList<DataCheckResult>> RunAsync(IReadOnlyCollection<DataCheck>? checks = null, int top = 100, CancellationToken ct = default);

    /// <summary>يصحح مشاكل الفحوص المطلوبة كلها في عملية واحدة، ويسجّلها في سجل الصيانة، ويعيد حساب الأرصدة إذا تأثرت.</summary>
    Task<IReadOnlyList<DataFixResult>> FixAsync(DataFixRequest request, CancellationToken ct = default);
}
