namespace AlMamoun.Kernel.Enums;

/// <summary>المقارنة في بند الشرط المحفوظ. المصدر: fnGetConditionStr2.</summary>
public enum ConditionOperator
{
    Contains = 0,
    NotContains = 1,
    StartsWith = 2,
    NotStartsWith = 3,
    EndsWith = 4,
    NotEndsWith = 5,
    Equal = 6,
    NotEqual = 7,
    Greater = 8,
    GreaterOrEqual = 9,
    Less = 10,
    LessOrEqual = 11
}
