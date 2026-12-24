namespace AlMamoun.Contracts.Common;

/// <summary>فرع في بطاقة تجميعية أو توزيعية: حساب أو مركز كلفة أو مستودع.</summary>
public sealed record CompositeItemRequest
{
    public required Guid Id { get; init; }
    /// <summary>النسبة المئوية. تلزم في البطاقة التوزيعية فقط، ومجموع النسب فيها 100.</summary>
    public decimal Ratio { get; init; }
}

public sealed record CompositeItemResponse(Guid Id, string Code, string Name, decimal Ratio);
