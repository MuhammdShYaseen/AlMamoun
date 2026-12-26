namespace AlMamoun.Contracts.DTOs.Costing;

public sealed record MaterialRecostLine
{
    public required Guid MaterialId { get; init; }
    /// <summary>الكلفة الجديدة للوحدة الأولى، بالعملة الأساسية.</summary>
    public required decimal Cost { get; init; }
}

public sealed record MaterialRecostRequest
{
    /// <summary>إذا لم يُرسل فكل المستودعات، ويصير السعر الوسطي هو الكلفة الجديدة تماماً. وإلا فيُرجّح مع بقية المستودعات.</summary>
    public Guid? StoreId { get; init; }
    /// <summary>إذا لم يُرسل فهو اليوم. تُكلّف الكمية الموجودة في نهايته كلها.</summary>
    public DateTime? Date { get; init; }
    public Guid? BranchId { get; init; }
    public string? Notes { get; init; }
    public required IReadOnlyList<MaterialRecostLine> Items { get; init; }
}

/// <param name="StoreId">Guid.Empty لكل المستودعات.</param>
public sealed record MaterialRecostSummary(
    Guid Id, int Number, DateTime Date, Guid StoreId, Guid BranchId, Guid OutBillId, Guid InBillId, decimal OldValue, decimal NewValue)
{
    /// <summary>زيادة قيمة المخزون، وتكون سالبة إذا نقصت.</summary>
    public decimal Difference => NewValue - OldValue;
}

public sealed record MaterialRecostItem(
    Guid MaterialId, string Code, string Name, decimal Quantity, decimal OldCost, decimal NewCost)
{
    public decimal Difference => Quantity * (NewCost - OldCost);
}

public sealed record MaterialRecostDetails(MaterialRecostSummary Card, string Notes, IReadOnlyList<MaterialRecostItem> Items);
