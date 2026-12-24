namespace AlMamoun.Contracts.DTOs.Cheques;

/// <summary>المصرف. في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record BankRequest
{
    public string? Code { get; init; }
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    /// <summary>درجة السرية المطلوبة لرؤية البطاقة.</summary>
    public int? Security { get; init; }
}

public sealed record BankResponse(Guid Id, int Number, string Code, string Name, string LatinName, int Security);
