namespace AlMamoun.Kernel.Enums;

/// <summary>نوع البند في سجل الصيانة.</summary>
public enum MaintenanceSeverity : byte
{
    None = 0,
    Changed = 1,
    Corrected = 2,
    Problem = 3
}
