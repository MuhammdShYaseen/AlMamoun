namespace AlMamoun.Contracts.DTOs.Currencies;

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record CurrencyRequest
{
    public string? Code { get; init; }
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    /// <summary>كم تساوي وحدة منها بالعملة الأساسية. العملة الأساسية سعرها 1.</summary>
    public decimal? Rate { get; init; }
    public string? PartName { get; init; }
    public string? LatinPartName { get; init; }
}

public sealed record CurrencyResponse(Guid Id, int Number, string Code, string Name, string LatinName, decimal Rate);
