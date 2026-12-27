namespace AlMamoun.Kernel.Enums;

/// <summary>ما رُبط من سطر دين أو دفعة.</summary>
public enum SettlementState
{
    /// <summary>لم يُربط منه شيء</summary>
    Open = 0,
    /// <summary>رُبط بعضه</summary>
    Partial = 1,
    /// <summary>رُبط كله</summary>
    Settled = 2
}
