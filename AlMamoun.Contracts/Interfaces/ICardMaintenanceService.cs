using AlMamoun.Contracts.DTOs.Maintenance;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>ترميز البطاقات وحذف ما لا يُستعمل منها. خذ نسخة احتياطية قبلها.</summary>
public interface ICardMaintenanceService
{
    /// <summary>الرموز الجديدة، دون حفظها. ما لا يتغير لا يرد.</summary>
    Task<IReadOnlyList<CodeChange>> PreviewAccountCodesAsync(AccountCodesRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<CodeChange>> ChangeAccountCodesAsync(AccountCodesRequest request, CancellationToken ct = default);

    /// <summary>الرموز الجديدة، دون حفظها. ما لا يتغير لا يرد.</summary>
    Task<IReadOnlyList<CodeChange>> PreviewMaterialCodesAsync(MaterialCodesRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<CodeChange>> ChangeMaterialCodesAsync(MaterialCodesRequest request, CancellationToken ct = default);

    /// <summary>البطاقات التي لا رصيد لها، ولا ترد في أي مستند أو نمط أو بطاقة أخرى.</summary>
    Task<IReadOnlyList<UnusedCard>> GetUnusedAsync(UnusedCardsFilter filter, CancellationToken ct = default);

    /// <summary>كل بطاقة تُحذف وحدها، وتُفحص من جديد قبل حذفها.</summary>
    Task<DeleteUnusedCardsResult> DeleteUnusedAsync(DeleteUnusedCardsRequest request, CancellationToken ct = default);
}
