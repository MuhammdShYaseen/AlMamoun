namespace AlMamoun.Contracts.DTOs.Materials;

/// <summary>رمز قيمة من قيم خصائص المادة، مثل: اللون، أحمر، 01. في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record MaterialCodeRequest
{
    public MaterialCodingField? Field { get; init; }
    public string? Code { get; init; }
    /// <summary>القيمة كما تُكتب في بطاقة المادة.</summary>
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    public string? Notes { get; init; }
}

public sealed record MaterialCodeResponse(
    Guid Id, MaterialCodingField Field, int Number, string Code, string Name, string LatinName, string Notes);
