namespace AlMamoun.Application.Common;

/// <summary>تعديل فروع البطاقات والمستندات في كل الجداول معاً. تنفذه طبقة الـ Infrastructure.</summary>
public interface IBranchLinks
{
    /// <summary>هل ارتبطت بالفرع أي بطاقة؟</summary>
    Task<bool> HasCardsAsync(long mask, CancellationToken ct = default);

    /// <summary>يلغي ربط كل البطاقات بالفرع.</summary>
    Task UnlinkCardsAsync(long mask, CancellationToken ct = default);

    /// <summary>يعطي الفرع لكل بطاقة بلا فرع، ولكل مستند ليس فرعه من الفروع الموجودة. المصدر: prcBranch_Fix.</summary>
    /// <returns>عدد ما تغيّر.</returns>
    Task<int> FillMissingAsync(Guid branchId, long mask, IReadOnlyCollection<Guid> existing, CancellationToken ct = default);
}
