using AlMamoun.Domain.Accounting.CostCenters;

namespace AlMamoun.Application.CostCenters;

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record CostCenterRequest
{
    public string? Code { get; init; }
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    /// <summary>للإضافة فقط. لتغيير الأب بعدها استخدم النقل.</summary>
    public Guid? ParentId { get; init; }
    public CostCenterType? Type { get; init; }
    public string? Notes { get; init; }
}

public sealed record CostCenterResponse(
    Guid Id, string Code, string Name, string LatinName, Guid ParentId, CostCenterType Type, decimal Debit, decimal Credit)
{
    public decimal Balance => Debit - Credit;
}
