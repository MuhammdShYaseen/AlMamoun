using AlMamoun.Domain.Accounting.Accounts;

namespace AlMamoun.Application.Accounts;

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record AccountRequest
{
    public string? Code { get; init; }
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    /// <summary>للإضافة فقط. لتغيير الأب بعدها استخدم النقل.</summary>
    public Guid? ParentId { get; init; }
    public AccountType? Type { get; init; }
    /// <summary>الحساب الختامي الذي يصب فيه.</summary>
    public Guid? FinalAccountId { get; init; }
    public Guid? CurrencyId { get; init; }
    public BalanceLimitSide? BalanceLimitSide { get; init; }
    public decimal? BalanceLimit { get; init; }
    public bool? ForceCostCenter { get; init; }
    public Guid? CostCenterId { get; init; }
    public string? Notes { get; init; }
}

/// <summary>الأرصدة بالعملة الأساسية، ورصيد الأب يشمل أبناءه.</summary>
public sealed record AccountResponse(
    Guid Id, string Code, string Name, string LatinName, Guid ParentId, AccountType Type, Guid FinalAccountId,
    int ChildrenCount, decimal Debit, decimal Credit, string Notes)
{
    /// <summary>موجب للمدين وسالب للدائن.</summary>
    public decimal Balance => Debit - Credit;
}
