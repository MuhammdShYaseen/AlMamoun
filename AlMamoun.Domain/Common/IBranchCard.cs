namespace AlMamoun.Domain.Common;

/// <summary>بطاقة تظهر في فرع أو أكثر. لكل فرع خانة في BranchMask، والصفر يعني أن البطاقة لم تُربط بفرع.</summary>
public interface IBranchCard
{
    long BranchMask { get; }

    void SetBranches(long mask);
}

/// <summary>بطاقة يمكن حجبها عن مستخدم بعينه، في الجدول isx000. المصدر: prcItemSecurityExtended_InstallISRTs.</summary>
public interface IGuardedCard : IBranchCard
{
    Guid Id { get; }

    /// <summary>البطاقة الجديدة يصل إليها من يصل إلى أبيها.</summary>
    Guid ParentCardId { get; }
}

/// <summary>مستند ينتمي إلى فرع واحد.</summary>
public interface IBranchDocument
{
    Guid BranchId { get; }

    void SetBranch(Guid branchId);
}
