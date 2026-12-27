namespace AlMamoun.Contracts.DTOs.Orders;

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record OrderDocumentRequest
{
    public string? Name { get; init; }
    public string? LatinName { get; init; }
}

public sealed record OrderDocumentResponse(Guid Id, int Number, string Name, string LatinName);
