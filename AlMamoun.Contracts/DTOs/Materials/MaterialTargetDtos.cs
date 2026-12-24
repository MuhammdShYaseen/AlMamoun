namespace AlMamoun.Contracts.DTOs.Materials;

/// <summary>هدف مبيعات مادة في مستودع وفترة. إذا كانت الكمية والقيمة صفراً يُحذف الهدف.</summary>
public sealed record MaterialTargetRequest
{
    public required Guid MaterialId { get; init; }
    public required Guid StoreId { get; init; }
    public required Guid PeriodId { get; init; }
    public decimal TargetQuantity { get; init; }
    public decimal SalesPrice { get; init; }
    public decimal TargetPrice { get; init; }
}

public sealed record MaterialTargetResponse(
    Guid MaterialId, string MaterialCode, string MaterialName, Guid StoreId, string StoreName, Guid PeriodId, string PeriodName,
    DateTime PeriodStart, DateTime PeriodEnd, decimal TargetQuantity, decimal SalesPrice, decimal TargetPrice);
