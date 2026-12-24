using AlMamoun.Contracts.DTOs.Branches;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>الفروع، والبطاقات التي تظهر في كل فرع.</summary>
public interface IBranchService
{
    /// <summary>كل الفروع. الشجرة تُبنى من ParentId.</summary>
    Task<IReadOnlyList<BranchResponse>> GetAllAsync(CancellationToken ct = default);

    /// <summary>بطاقة فرع واحد كاملة.</summary>
    Task<BranchDetails> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// إضافة. تعيد معرّف السجل الجديد. عند إضافة الفرع الثاني يبدأ عمل الفروع:
    /// كل مستند وبطاقة بلا فرع يأخذان الفرع الافتراضي، وهو صاحب أصغر رقم.
    /// </summary>
    Task<Guid> CreateAsync(BranchRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, BranchRequest request, CancellationToken ct = default);

    /// <summary>نقل تحت أب آخر. اتركه فارغاً ليصبح جذراً. الفرع المستعمل لا يُنقل تحته فرع.</summary>
    Task MoveAsync(Guid id, Guid newParentId, CancellationToken ct = default);

    /// <summary>حذف. يُرفض إذا كان الفرع مستعملاً في مستند أو نمط. البطاقات التي لا تظهر إلا فيه تأخذ الفرع الافتراضي.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);

    /// <summary>بطاقات نوع واحد، ومع كل منها هل تظهر في الفرع.</summary>
    /// <param name="linked">true للمربوطة بالفرع فقط، و false لغير المربوطة، و null للكل.</param>
    Task<PagedResult<BranchCardResponse>> GetCardsAsync(
        Guid id, BranchCardKind kind, bool? linked = null, int page = 1, int pageSize = 100, CancellationToken ct = default);

    /// <summary>ربط بطاقات بالفرع أو إلغاء ربطها.</summary>
    Task UpdateCardsAsync(Guid id, BranchCardsRequest request, CancellationToken ct = default);

    /// <summary>الفروع التي تظهر فيها بطاقة واحدة.</summary>
    Task<IReadOnlyList<Guid>> GetCardBranchesAsync(BranchCardKind kind, Guid cardId, CancellationToken ct = default);

    /// <summary>تحديد الفروع التي تظهر فيها بطاقة واحدة. القائمة تحل محل السابقة كلها.</summary>
    Task SetCardBranchesAsync(BranchCardKind kind, Guid cardId, IReadOnlyList<Guid> branchIds, CancellationToken ct = default);

    /// <summary>يعطي الفرع الافتراضي لكل مستند أو بطاقة بلا فرع، أو بفرع محذوف. يعيد عدد ما أصلحه.</summary>
    Task<int> RepairAsync(CancellationToken ct = default);
}
