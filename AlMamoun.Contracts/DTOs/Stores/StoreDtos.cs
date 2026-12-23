namespace AlMamoun.Contracts.DTOs.Stores;

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record StoreRequest
{
    public string? Code { get; init; }
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    /// <summary>للإضافة فقط. لتغيير الأب بعدها استخدم النقل.</summary>
    public Guid? ParentId { get; init; }
    public string? Keeper { get; init; }
    public string? Address { get; init; }
    public string? Notes { get; init; }
}

public sealed record StoreResponse(
    Guid Id, string Code, string Name, string LatinName, Guid ParentId, string Keeper, string Address, string Notes);
