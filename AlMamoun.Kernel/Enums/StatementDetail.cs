namespace AlMamoun.Kernel.Enums;

/// <summary>ما يظهر تحت كل سطر في القوائم المالية.</summary>
public enum StatementDetail
{
    None = 0,
    /// <summary>بنود القوائم المالية، مثل: عقارات، سيارات.</summary>
    Sections = 1,
    Accounts = 2
}
