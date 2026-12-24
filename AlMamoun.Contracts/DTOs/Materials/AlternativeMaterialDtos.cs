namespace AlMamoun.Contracts.DTOs.Materials;

/// <summary>بطاقة مواد يحل بعضها محل بعض. في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record AlternativeMaterialsRequest
{
    public string? Code { get; init; }
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    public string? Notes { get; init; }
    /// <summary>درجة السرية المطلوبة لرؤية البطاقة.</summary>
    public int? Security { get; init; }
    /// <summary>المادة لا تكون في أكثر من بطاقة. القائمة المرسلة تحل محل القائمة السابقة كلها.</summary>
    public IReadOnlyList<AlternativeMaterialRequest>? Items { get; init; }
}

public sealed record AlternativeMaterialRequest
{
    public required Guid MaterialId { get; init; }
    /// <summary>الكمية التي تكافئ كميات بقية مواد البطاقة.</summary>
    public required decimal Quantity { get; init; }
    public MaterialUnit Unit { get; init; } = MaterialUnit.First;
    public decimal Price { get; init; }
}

public sealed record AlternativeMaterialsResponse(Guid Id, string Code, string Name, string LatinName, string Notes);

public sealed record AlternativeMaterialResponse(
    Guid MaterialId, string Code, string Name, decimal Quantity, MaterialUnit Unit, string UnitName, decimal Price);

public sealed record AlternativeMaterialsDetails(
    Guid Id, int Number, string Code, string Name, string LatinName, string Notes, int Security, IReadOnlyList<AlternativeMaterialResponse> Items);
