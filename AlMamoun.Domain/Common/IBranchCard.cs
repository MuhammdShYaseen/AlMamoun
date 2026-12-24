namespace AlMamoun.Domain.Common;

/// <summary>بطاقة تظهر في فرع أو أكثر. لكل فرع خانة في BranchMask، والصفر يعني أن البطاقة لم تُربط بفرع.</summary>
public interface IBranchCard
{
    long BranchMask { get; }

    void SetBranches(long mask);
}

/// <summary>مستند ينتمي إلى فرع واحد.</summary>
public interface IBranchDocument
{
    Guid BranchId { get; }

    void SetBranch(Guid branchId);
}
